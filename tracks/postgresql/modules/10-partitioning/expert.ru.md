---
title: "Секционирование: экспертная теория"
lang: ru
track: postgresql
kind: module
doc: expert
slug: 10-partitioning
part: 3
tags: [partitioning, partition-pruning, retention, ddl]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Секционирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Секционированная таблица (`relkind = 'p'`) — запись в каталоге без своего хранилища. Каждая секция — обычная таблица с неявным ограничением секции (partition constraint). Планировщик строит `Append` или `MergeAppend` из подпланов по секциям, а отсечение убирает лишние по границам.

```mermaid
flowchart TD
  P["events (relkind p, no storage)"] --> A["events_2026_02"]
  P --> B["events_2026_03"]
  P --> D["DEFAULT (optional)"]
```

```sql
SELECT relid, parentrelid, isleaf, level FROM pg_partition_tree('events');
SELECT pg_get_partkeydef('events'::regclass);
SELECT relkind FROM pg_class WHERE relname = 'events';
```

```text
     relid      | parentrelid | isleaf | level
----------------+-------------+--------+-------
 events         |             | f      |     0
 events_2026_02 | events      | t      |     1
 events_2026_03 | events      | t      |     1

 pg_get_partkeydef
--------------------
 RANGE (created_at)

 relkind
---------
 p
```

## Справочник

### Границы

| Форма | Правила |
|---|---|
| `FOR VALUES FROM (a, ...) TO (b, ...)` | `FROM` включается, `TO` исключается; несколько столбцов сравниваются как строка; `NULL` в границах запрещён |
| `MINVALUE`, `MAXVALUE` | без нижней или верхней границы; все следующие столбцы должны быть тем же словом |
| `FOR VALUES IN (...)` | перечень; `NULL` может быть только в одной секции |
| `FOR VALUES WITH (MODULUS m, REMAINDER r)` | каждый меньший модуль делит следующий больший: так секции дробят постепенно (8 → 16) |
| `DEFAULT` | всё остальное; нет у `HASH` |

Выражения границ вычисляются один раз при создании. Секция сама может быть секционирована (подсекции).

### Ограничения и объекты

| Объект | Поведение |
|---|---|
| `PRIMARY KEY`, `UNIQUE` | включают все столбцы ключа; ключ без выражений |
| `EXCLUDE` | с 17; столбцы ключа сравниваются на равенство |
| `CHECK`, `NOT NULL` | наследуются всеми секциями; `NO INHERIT` для `CHECK` нельзя |
| `FOREIGN KEY` из секционированной таблицы | поддерживается, но без `NOT VALID` |
| `FOREIGN KEY` на секционированную таблицу | поддерживается |
| identity | с 17 можно на секционированной таблице |
| индексы | создаются на всех секциях; у секции могут быть свои дополнительные |
| триггеры строк | клонируются на секции; `DETACH` их удаляет |
| столбцы | у секций ровно те же, что у родителя |

### Операции и блокировки

| Операция | Блокировка на родителе |
|---|---|
| `CREATE TABLE ... PARTITION OF` | `ACCESS EXCLUSIVE` |
| `DROP TABLE` секции | `ACCESS EXCLUSIVE` |
| `DETACH PARTITION` | `ACCESS EXCLUSIVE` |
| `DETACH PARTITION ... CONCURRENTLY` | `SHARE UPDATE EXCLUSIVE` |
| `ATTACH PARTITION` | `SHARE UPDATE EXCLUSIVE` (плюс `ACCESS EXCLUSIVE` на присоединяемую и `DEFAULT`) |

`TRUNCATE ONLY` для секционированной таблицы — ошибка. Команд объединения и разделения секций в 17 нет: это делается через `DETACH`, перенос строк и `ATTACH`. Секцией может быть внешняя таблица (foreign table): границы при присоединении не проверяются, и присоединить её нельзя, если у родителя есть уникальные индексы.

### Параметры планировщика

| Параметр | По умолчанию | Назначение |
|---|---|---|
| `enable_partition_pruning` | `on` | отсечение секций |
| `enable_partitionwise_join` | `off` | соединять секции попарно |
| `enable_partitionwise_aggregate` | `off` | агрегировать по секциям |
| `constraint_exclusion` | `partition` | исключение по `CHECK` для наследования и `UNION ALL`, только при планировании |

```sql
CREATE TABLE a (k int, x int) PARTITION BY RANGE (k);
CREATE TABLE a1 PARTITION OF a FOR VALUES FROM (MINVALUE) TO (100);
CREATE TABLE a2 PARTITION OF a FOR VALUES FROM (100) TO (MAXVALUE);

SET enable_partitionwise_aggregate = on;
EXPLAIN (COSTS OFF) SELECT k, count(*) FROM a GROUP BY k;
RESET enable_partitionwise_aggregate;
```

```text
 Append
   ->  HashAggregate
         Group Key: a.k
         ->  Seq Scan on a1 a
   ->  HashAggregate
         Group Key: a_1.k
         ->  Seq Scan on a2 a_1
```

## Наследование таблиц

До декларативного секционирования его строили на наследовании (inheritance). Оно остаётся и позволяет больше (свои столбцы у потомков, несколько родителей), но не маршрутизирует вставки.

```sql
CREATE TABLE parent (id int PRIMARY KEY);
CREATE TABLE child (extra text) INHERITS (parent);
INSERT INTO parent VALUES (1);
INSERT INTO child VALUES (1, 'duplicate');

SELECT tableoid::regclass AS tbl, id FROM parent;
SELECT count(*) FROM ONLY parent;
```

```text
  tbl   | id
--------+----
 parent |  1
 child  |  1

 count
-------
     1
```

`PRIMARY KEY`, `UNIQUE` и внешние ключи не наследуются, поэтому дубликат `id = 1` принят. `ONLY` ограничивает запрос самим родителем. `ANALYZE` родителя не обрабатывает потомков, а удалить родителя с потомками можно только с `CASCADE`. Для секционирования используйте декларативный синтаксис.

## Подсекции

Секция может сама быть секционированной: например, сначала по месяцу, затем по хэшу. Ключ уникальности тогда обязан включать столбцы всех уровней.

```sql
CREATE TABLE m (id int, at date) PARTITION BY RANGE (at);
CREATE TABLE m_2026_01 PARTITION OF m FOR VALUES FROM ('2026-01-01') TO ('2026-02-01') PARTITION BY HASH (id);
CREATE TABLE m_2026_01_a PARTITION OF m_2026_01 FOR VALUES WITH (MODULUS 2, REMAINDER 0);
CREATE TABLE m_2026_01_b PARTITION OF m_2026_01 FOR VALUES WITH (MODULUS 2, REMAINDER 1);
SELECT relid, isleaf, level FROM pg_partition_tree('m') ORDER BY level, relid::text;
ALTER TABLE m ADD PRIMARY KEY (at);
```

```text
    relid    | isleaf | level
-------------+--------+-------
 m           | f      |     0
 m_2026_01   | f      |     1
 m_2026_01_a | t      |     2
 m_2026_01_b | t      |     2

ERROR:  unique constraint on partitioned table must include all partitioning columns
DETAIL:  PRIMARY KEY constraint on table "m_2026_01" lacks column "id" which is part of the partition key.
```

## Подвохи

### BEFORE-триггер не может переселить строку

```sql
CREATE TABLE t (d date) PARTITION BY RANGE (d);
CREATE TABLE t1 PARTITION OF t FOR VALUES FROM ('2026-01-01') TO ('2027-01-01');
CREATE TABLE t2 PARTITION OF t FOR VALUES FROM ('2027-01-01') TO ('2028-01-01');
CREATE FUNCTION add_year() RETURNS trigger LANGUAGE plpgsql AS
$$ BEGIN NEW.d := NEW.d + 365; RETURN NEW; END $$;
CREATE TRIGGER tg BEFORE INSERT ON t1 FOR EACH ROW EXECUTE FUNCTION add_year();

INSERT INTO t VALUES ('2026-05-01');
```

```text
ERROR:  new row for relation "t1" violates partition constraint
DETAIL:  Failing row contains (2027-05-01).
```

Секция выбрана до триггера, и изменённая строка в неё уже не подходит.

### LIKE INCLUDING ALL мешает ATTACH

`INCLUDING ALL` копирует и identity, а присоединяемая таблица не может его иметь:

```sql
CREATE TABLE copy_all (LIKE events INCLUDING ALL);
ALTER TABLE events ATTACH PARTITION copy_all
    FOR VALUES FROM ('2026-04-01 00:00+00') TO ('2026-05-01 00:00+00');
```

```text
ERROR:  table "copy_all" being attached contains an identity column "id"
DETAIL:  The new partition may not contain an identity column.
```

Используйте `INCLUDING DEFAULTS INCLUDING CONSTRAINTS`: после `ATTACH` секция пользуется identity родителя.

### ON CONFLICT только по id

```sql
INSERT INTO events (created_at, kind) VALUES ('2026-02-02 00:00+00', 'x')
ON CONFLICT (id) DO NOTHING;
```

```text
ERROR:  there is no unique or exclusion constraint matching the ON CONFLICT specification
```

Уникален только `(id, created_at)`. Идемпотентность по одному `id` придётся обеспечивать отдельной несекционированной таблицей ключей.

### Отсоединить секцию, на строки которой ссылаются

```sql
CREATE TABLE notes (
    event_id bigint, event_at timestamptz,
    FOREIGN KEY (event_id, event_at) REFERENCES events (id, created_at)
);
INSERT INTO notes SELECT id, created_at FROM events LIMIT 1;
ALTER TABLE events DETACH PARTITION events_2026_02;
```

```text
ERROR:  removing partition "events_2026_02" violates foreign key constraint "notes_event_id_event_at_fkey1"
DETAIL:  Key (event_id, event_at)=(2, 2026-02-01 00:00:00+00) is still referenced from table "notes".
```

Сначала удалите или перенесите ссылающиеся строки. Внешние ключи на секционированную таблицу усложняют удаление старых данных.

### Диапазон по двум столбцам

Границы сравниваются как строки целиком, а не по каждому столбцу:

```sql
CREATE TABLE r (a int, b int) PARTITION BY RANGE (a, b);
CREATE TABLE r1 PARTITION OF r FOR VALUES FROM (1, 1) TO (2, 5);
INSERT INTO r VALUES (1, 100), (2, 4);
SELECT * FROM r;
INSERT INTO r VALUES (2, 5);
```

```text
 a |  b
---+-----
 1 | 100
 2 |   4

ERROR:  no partition of relation "r" found for row
DETAIL:  Partition key of the failing row contains (a, b) = (2, 5).
```

`(1, 100)` подходит, хотя `100 > 5`: первый столбец уже решил сравнение.

## Компромиссы и альтернативы

| Вариант | Когда лучше | Цена |
|---|---|---|
| Обычная таблица + B-tree | большинство случаев | удаление через `DELETE` |
| [Частичный индекс](../05-indexes/advanced.ru.md) | запросы читают малую активную часть | не помогает удалять данные |
| BRIN-индекс | данные физически упорядочены по времени | не заменяет удаление секциями |
| Секционирование | огромные таблицы, retention, массовые загрузки | ограничения уникальности, обслуживание секций |
| Шардирование | не хватает одного сервера | распределённые запросы и транзакции |

## Вопросы с собеседований

**1. Чем секционирование отличается от шардирования?**

<details><summary>Ответ</summary>

Секции — на одном сервере; шарды — на разных. Секции можно разнести через внешние таблицы, но это отдельные ограничения.

</details>

**2. Почему первичный ключ должен включать ключ секционирования?**

<details><summary>Ответ</summary>

Индексы локальны для секций, глобального уникального индекса нет. Уникальность гарантирована, только если дубликаты обязаны попасть в одну секцию.

</details>

**3. Ускоряет ли секционирование запрос по первичному ключу `id`, если ключ — дата?**

<details><summary>Ответ</summary>

Нет: без условия на дату проверяется индекс каждой секции, это дороже, чем один индекс.

</details>

**4. Какие границы включаются?**

<details><summary>Ответ</summary>

`FROM` включается, `TO` исключается.

</details>

**5. Что произойдёт при вставке без подходящей секции?**

<details><summary>Ответ</summary>

Ошибка `no partition of relation ... found for row`, если нет `DEFAULT`.

</details>

**6. Почему `DEFAULT` может мешать?**

<details><summary>Ответ</summary>

Новую секцию нельзя создать, пока в `DEFAULT` есть её строки; `DEFAULT` сканируется при добавлении секций; при ней нельзя `DETACH CONCURRENTLY`.

</details>

**7. Как присоединить большую таблицу без долгой блокировки?**

<details><summary>Ответ</summary>

Заранее добавить `CHECK`, совпадающий с границами, затем `ATTACH`: сканирование пропускается.

</details>

**8. Чем `DROP`/`DETACH` секции лучше `DELETE`?**

<details><summary>Ответ</summary>

Не удаляются строки по одной, нет мёртвых строк и работы `VACUUM` по ним.

</details>

**9. Как построить индекс без блокировки записи?**

<details><summary>Ответ</summary>

`CREATE INDEX ON ONLY`, затем `CREATE INDEX CONCURRENTLY` на секциях и `ALTER INDEX ... ATTACH PARTITION`.

</details>

**10. Что такое отсечение при выполнении?**

<details><summary>Ответ</summary>

Отбрасывание секций по значениям, известным только при выполнении: параметры, `now()`, подзапросы, вложенные циклы.

</details>

**11. Подвох: гарантирует ли autovacuum свежую статистику родителя?**

<details><summary>Ответ</summary>

Нет. Autovacuum не запускает `ANALYZE` для секционированной таблицы.

</details>

**12. Что произойдёт при `UPDATE` ключа секционирования?**

<details><summary>Ответ</summary>

Строка переместится в подходящую секцию; если такой нет — ошибка.

</details>

**13. Сколько секций — это слишком много?**

<details><summary>Ответ</summary>

Жёсткого порога нет. Планировщик справляется с несколькими тысячами, если после отсечения остаётся немного; планирование и память растут.

</details>

**14. Подвох: наследуется ли `UNIQUE` при `INHERITS`?**

<details><summary>Ответ</summary>

Нет, в отличие от `CHECK` и `NOT NULL`.

</details>

## Чек-лист code review

- Ключ секционирования присутствует в условиях основных запросов.
- `PRIMARY KEY` и `UNIQUE` совместимы с ключом секционирования.
- Секции на будущие периоды создаются автоматически, а `DEFAULT` пуста и отслеживается.
- `ATTACH` выполняется с заранее проверенным `CHECK`, `DETACH` на рабочей таблице — `CONCURRENTLY`.
- Есть расписание `ANALYZE` родительской таблицы.

## Шпаргалка

- `PARTITION BY RANGE | LIST | HASH (key)`.
- `CREATE TABLE p PARTITION OF t FOR VALUES ...`.
- `ATTACH PARTITION` с заранее добавленным `CHECK`.
- `DETACH PARTITION ... CONCURRENTLY` вне транзакции.
- Уникальный ключ содержит ключ секционирования.
- `ANALYZE` родителя — вручную.

## Связанные материалы

- [Индексы](../05-indexes/overview.ru.md)
- [Транзакции](../06-transactions/overview.ru.md)
- [Репликация и шардирование: system design](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)

## Источники

- [Table Partitioning](https://www.postgresql.org/docs/17/ddl-partitioning.html)
- [Inheritance](https://www.postgresql.org/docs/17/ddl-inherit.html)
- [ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [PostgreSQL 17 release notes](https://www.postgresql.org/docs/17/release-17.html)
