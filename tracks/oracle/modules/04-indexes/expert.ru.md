---
title: "Индексы: экспертная теория"
lang: ru
track: oracle
kind: module
doc: expert
slug: 04-indexes
part: 1
tags: [oracle, index, b-tree, composite-index, function-based-index, clustering-factor, execution-plan, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Индексы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Clustering factor

Показатель того, насколько порядок строк в таблице совпадает с порядком индекса: сколько раз пришлось бы перейти в другой блок, читая таблицу по индексу подряд.

```sql
CREATE TABLE orders (
  id NUMBER PRIMARY KEY, customer_id NUMBER NOT NULL, status VARCHAR2(10) NOT NULL,
  created DATE NOT NULL, email VARCHAR2(50), pad VARCHAR2(100));
INSERT INTO orders
SELECT level, MOD(level, 1000),
       CASE WHEN MOD(level, 100) = 0 THEN 'new' ELSE 'done' END,
       DATE '2026-01-01' + MOD(level, 365), 'user' || level || '@example.com', RPAD('x', 100, 'x')
FROM dual CONNECT BY level <= 100000;
COMMIT;
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'ORDERS'); END;
/
```

```sql
CREATE INDEX orders_customer_ix ON orders (customer_id);
EXPLAIN PLAN FOR SELECT * FROM orders WHERE customer_id = 42;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +PREDICATE'));
```

```sql
CREATE INDEX orders_email_ix ON orders (email);
EXPLAIN PLAN FOR SELECT id FROM orders WHERE UPPER(email) = 'USER42@EXAMPLE.COM';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
CREATE INDEX orders_email_up_ix ON orders (UPPER(email));
EXPLAIN PLAN FOR SELECT id FROM orders WHERE UPPER(email) = 'USER42@EXAMPLE.COM';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
```

```sql
SELECT i.index_name, i.blevel, i.leaf_blocks, i.clustering_factor, t.blocks AS table_blocks, t.num_rows
FROM user_indexes i JOIN user_tables t ON t.table_name = i.table_name
WHERE i.table_name = 'ORDERS' AND i.index_name IN ('ORDERS_CUSTOMER_IX', 'ORDERS_EMAIL_IX')
ORDER BY i.index_name;
```

```text
INDEX_NAME             BLEVEL LEAF_BLOCKS CLUSTERING_FACTOR TABLE_BLOCKS   NUM_ROWS
------------------ ---------- ----------- ----------------- ------------ ----------
ORDERS_CUSTOMER_IX          1         208            100000         2134     100000
ORDERS_EMAIL_IX             1         459             20871         2134     100000
```

У индекса по `email` фактор 20 871 при 2 134 блоках — строки с близкими адресами почты лежат рядом. У индекса по `customer_id` фактор равен числу строк: соседние в индексе строки разбросаны по разным блокам, и чтение диапазона обходится дорого. При большой доле строк оптимизатор выберет полное сканирование, и будет прав.

## Невидимый индекс

```sql
ALTER INDEX orders_customer_ix INVISIBLE;
EXPLAIN PLAN FOR SELECT * FROM orders WHERE customer_id = 42;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
ALTER INDEX orders_customer_ix VISIBLE;
```

```text
Index altered.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 1275100350

------------------------------------
| Id  | Operation         | Name   |
------------------------------------
|   0 | SELECT STATEMENT  |        |
|*  1 |  TABLE ACCESS FULL| ORDERS |
------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   1 - filter("CUSTOMER_ID"=42)

13 rows selected.

Index altered.
```

`INVISIBLE` выключает индекс для оптимизатора, но продолжает его поддерживать — безопасный способ проверить, нужен ли он, перед удалением.

## Какие индексы есть

```sql
CREATE INDEX orders_status_created_ix ON orders (status, created);
EXPLAIN PLAN FOR SELECT COUNT(*) FROM orders WHERE status = 'new' AND created >= DATE '2026-12-01';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
EXPLAIN PLAN FOR SELECT COUNT(*) FROM orders WHERE created = DATE '2026-12-01';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
```

```sql
SELECT index_name, column_name, column_position FROM user_ind_columns
WHERE table_name = 'ORDERS' ORDER BY index_name, column_position;
```

```text
INDEX_NAME         COLUMN_NAME  COLUMN_POSITION
------------------ ------------ ---------------
ORDERS_CUSTOMER_IX CUSTOMER_ID                1
ORDERS_EMAIL_IX    EMAIL                      1
ORDERS_EMAIL_UP_IX SYS_NC00007$               1
ORDERS_STATUS_CREA STATUS                     1
TED_IX

ORDERS_STATUS_CREA CREATED                    2
TED_IX

SYS_C008930        ID                         1

6 rows selected.
```

Индекс по выражению хранится как скрытый виртуальный столбец `SYS_NC…`; само выражение видно в `USER_IND_EXPRESSIONS`.

## Справочник

| Вид | Когда | Ограничения |
|---|---|---|
| B-tree | почти всегда | не хранит ключ из одних `NULL` |
| уникальный | ограничение целостности | — |
| составной | несколько столбцов в условии | порядок столбцов важен |
| function-based | условие по выражению | выражение детерминированное |
| reverse key | «горячий» правый край по последовательности | нет range scan по диапазону |
| bitmap | мало значений, хранилища данных | обновления блокируют много строк; не для OLTP |
| index-organized table | доступ по первичному ключу | строки лежат в самом индексе |
| локальный / глобальный | секционированные таблицы | см. [модуль 08](../08-partitioning/overview.ru.md) |

| Доступ в плане | Смысл |
|---|---|
| `INDEX UNIQUE SCAN` | не больше одной строки |
| `INDEX RANGE SCAN` | диапазон ключей |
| `INDEX FULL SCAN` | весь индекс по порядку, заменяет сортировку |
| `INDEX FAST FULL SCAN` | весь индекс как маленькую таблицу, без порядка |
| `INDEX SKIP SCAN` | первый столбец не задан |

`access` в разделе предикатов ограничивает обход дерева, `filter` отсеивает уже найденное.

## Подвохи

### Подвох 1. Функция или преобразование типа над столбцом

Индекс по столбцу не используется (пример `UPPER`). То же происходит при сравнении строкового столбца с числом: преобразуется столбец.

### Подвох 2. `IS NULL` не идёт по индексу

Одностолбцовый B-tree не содержит `NULL`; планировщик вынужден читать таблицу.

### Подвох 3. Индекс есть, а план — полное сканирование

Это не обязательно ошибка: при высокой доле строк или большом clustering factor полное сканирование дешевле.

## Чек-лист code review

- [ ] Под каждый частый запрос ясно, какой индекс он использует
- [ ] Порядок столбцов составного индекса: равенства, затем диапазон
- [ ] Нет функций над столбцом без соответствующего индекса
- [ ] Внешние ключи проиндексированы
- [ ] Нет дублирующих индексов (префикс другого)
- [ ] Bitmap-индексов нет на таблицах с конкурентным изменением

## Пример code review 1: индексы под запрос

Запрос приложения: `SELECT … FROM orders WHERE UPPER(email) = :mail`. Предложенное изменение:

```sql
CREATE INDEX orders_email_ix ON orders (email);
```

Замечания ревьюера: индекс не поможет, потому что условие задано по выражению. План после такого изменения остаётся `TABLE ACCESS FULL` (см. базовую теорию).

Исправление — индекс по выражению из запроса:

```sql
CREATE INDEX orders_email_up_ix ON orders (UPPER(email));
```

И проверка плана до и после: без неё замечание «индекс добавлен» ничего не доказывает.

## Вопросы с собеседований

**1. Что хранит B-tree индекс Oracle?**

<details><summary>Ответ</summary>

Значения ключа и `ROWID` строк, отсортированные по ключу.

</details>

**2. Почему запрос с `UPPER(col)` не использует индекс по `col`?**

<details><summary>Ответ</summary>

В дереве нет значений выражения; нужен function-based index.

</details>

**3. Что такое clustering factor?**

<details><summary>Ответ</summary>

Мера соответствия порядка строк порядку индекса; чем ближе к числу строк, тем дороже чтение диапазона.

</details>

**4. Как выбрать порядок столбцов?**

<details><summary>Ответ</summary>

Сначала те, что заданы равенством и есть в большинстве запросов, затем диапазонные.

</details>

**5. Что такое skip scan?**

<details><summary>Ответ</summary>

Обход индекса без условия на первый столбец путём перебора его значений.

</details>

**6. Подвох: попадают ли `NULL` в индекс?**

<details><summary>Ответ</summary>

Ключ, где все столбцы `NULL`, не попадает; если хотя бы один не `NULL` — попадает.

</details>

**7. Почему bitmap плох для OLTP?**

<details><summary>Ответ</summary>

Одна запись покрывает много строк, и изменение блокирует их все.

</details>

**8. Чем `FULL SCAN` отличается от `FAST FULL SCAN` индекса?**

<details><summary>Ответ</summary>

Первый идёт по порядку ключей, второй читает блоки индекса многоблочно и без порядка.

</details>

**9. Как проверить, можно ли удалить индекс?**

<details><summary>Ответ</summary>

Сделать `INVISIBLE` и понаблюдать; есть и мониторинг использования в `USER_OBJECT_USAGE` / `DBA_INDEX_USAGE`.

</details>

**10. Всегда ли индекс ускоряет запрос?**

<details><summary>Ответ</summary>

Нет: при большой доле строк быстрее полное сканирование.

</details>

## Шпаргалка

```text
equality columns first, then range
function on column -> function-based index
all-NULL keys are not indexed
clustering factor ~ blocks: good; ~ rows: bad
access = limits the index walk, filter = discards afterwards
INVISIBLE before DROP
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Database Concepts: Indexes and Index-Organized Tables](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/indexes-and-index-organized-tables.html)
- [SQL Language Reference: CREATE INDEX](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-INDEX.html)
