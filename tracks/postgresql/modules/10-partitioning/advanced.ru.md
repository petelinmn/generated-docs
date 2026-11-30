---
title: "Секционирование: продвинутая теория"
lang: ru
track: postgresql
kind: module
doc: advanced
slug: 10-partitioning
part: 3
tags: [partitioning, partition-pruning, retention, ddl]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Секционирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Продолжаем с таблицей `events` из [базовой теории](basics.ru.md): после неё осталась секция `events_2026_02`.

## Три способа деления

| Способ | Строка попадает в секцию | Типичный случай |
|---|---|---|
| `RANGE` | значение в диапазоне `[FROM, TO)` | время, последовательные номера |
| `LIST` | значение из перечня | страна, тип, статус |
| `HASH` | остаток от хэша ключа | равномерно разнести без естественного деления |

```sql
CREATE TABLE users (id int, country text) PARTITION BY LIST (country);
CREATE TABLE users_eu      PARTITION OF users FOR VALUES IN ('DE', 'FR');
CREATE TABLE users_null    PARTITION OF users FOR VALUES IN (NULL);
CREATE TABLE users_default PARTITION OF users DEFAULT;

INSERT INTO users VALUES (1, 'DE'), (2, NULL), (3, 'JP');
SELECT tableoid::regclass AS partition, * FROM users ORDER BY id;

CREATE TABLE s (id int) PARTITION BY HASH (id);
CREATE TABLE s0 PARTITION OF s FOR VALUES WITH (MODULUS 4, REMAINDER 0);
CREATE TABLE s1 PARTITION OF s FOR VALUES WITH (MODULUS 4, REMAINDER 1);
CREATE TABLE s2 PARTITION OF s FOR VALUES WITH (MODULUS 4, REMAINDER 2);
CREATE TABLE s3 PARTITION OF s FOR VALUES WITH (MODULUS 4, REMAINDER 3);
INSERT INTO s SELECT generate_series(1, 1000);
SELECT tableoid::regclass AS partition, count(*) FROM s GROUP BY tableoid ORDER BY tableoid::regclass::text;
```

```text
 partition     | id | country
---------------+----+---------
 users_eu      |  1 | DE
 users_null    |  2 |
 users_default |  3 | JP

 partition | count
-----------+-------
 s0        |   259
 s1        |   234
 s2        |   276
 s3        |   231
```

У `LIST` ключ — один столбец; у `RANGE` и `HASH` столбцов может быть несколько. У хэш-секционирования не бывает секции `DEFAULT`.

## Секция DEFAULT и её цена

`DEFAULT` ловит всё, для чего нет секции. Но пока такие строки лежат в ней, секцию для них создать нельзя:

```sql
CREATE TABLE users_jp PARTITION OF users FOR VALUES IN ('JP');
```

```text
ERROR:  updated partition constraint for default partition "users_default" would be violated by some row
```

Строки нужно сначала переместить — в одной транзакции:

```sql
BEGIN;
CREATE TABLE users_jp (LIKE users INCLUDING DEFAULTS INCLUDING CONSTRAINTS);
WITH moved AS (DELETE FROM users_default WHERE country = 'JP' RETURNING *)
INSERT INTO users_jp SELECT * FROM moved;
ALTER TABLE users ATTACH PARTITION users_jp FOR VALUES IN ('JP');
COMMIT;
```

Кроме того, при добавлении любой новой секции `DEFAULT` сканируется на строки, которые должны уйти в новую. Избежать сканирования помогает `CHECK` на `DEFAULT`, исключающий новый диапазон.

## ATTACH без долгой блокировки

Данные можно загрузить в обычную таблицу и затем присоединить. `ATTACH` проверяет, что все строки подходят под границы, — полным сканированием, если нет действительного `CHECK`, который это уже доказывает.

```sql
SET timezone = 'UTC';
CREATE TABLE events_2026_03 (LIKE events INCLUDING DEFAULTS INCLUDING CONSTRAINTS);
ALTER TABLE events_2026_03 ADD CONSTRAINT events_2026_03_range
    CHECK (created_at >= '2026-03-01 00:00+00' AND created_at < '2026-04-01 00:00+00');
-- bulk load goes here
ALTER TABLE events ATTACH PARTITION events_2026_03
    FOR VALUES FROM ('2026-03-01 00:00+00') TO ('2026-04-01 00:00+00');
ALTER TABLE events_2026_03 DROP CONSTRAINT events_2026_03_range;
```

`ATTACH` берёт на родителя слабую блокировку `SHARE UPDATE EXCLUSIVE` (чтение и запись продолжаются), но `ACCESS EXCLUSIVE` — на присоединяемую таблицу и на `DEFAULT`, если она есть. `CREATE TABLE ... PARTITION OF` берёт `ACCESS EXCLUSIVE` на родителя. Поэтому на нагруженной таблице «создать отдельно и присоединить» мягче. Уровни блокировок — [Транзакции](../06-transactions/advanced.ru.md).

## DETACH CONCURRENTLY

Отсоединённая секция остаётся обычной таблицей: её можно заархивировать и удалить позже.

```sql
ALTER TABLE events DETACH PARTITION events_2026_03 CONCURRENTLY;
DROP TABLE events_2026_03;
```

- `CONCURRENTLY` берёт на родителя только `SHARE UPDATE EXCLUSIVE`.
- Нельзя выполнять внутри блока транзакции.
- Нельзя, если у таблицы есть секция `DEFAULT`.
- Прерванную операцию завершают `ALTER TABLE ... DETACH PARTITION ... FINALIZE`.

## Индекс на живой таблице

`CREATE INDEX CONCURRENTLY` на секционированной таблице не поддерживается:

```sql
CREATE INDEX CONCURRENTLY ON events (id);
```

```text
ERROR:  cannot create index on partitioned table "events" concurrently
```

Обход: пустой индекс на родителе `ON ONLY`, затем индексы секций по одному и их присоединение.

```sql
CREATE INDEX events_id_idx ON ONLY events (id);
SELECT indisvalid FROM pg_index WHERE indexrelid = 'events_id_idx'::regclass;

CREATE INDEX CONCURRENTLY events_2026_02_id_idx ON events_2026_02 (id);
ALTER INDEX events_id_idx ATTACH PARTITION events_2026_02_id_idx;
SELECT indisvalid FROM pg_index WHERE indexrelid = 'events_id_idx'::regclass;
```

```text
 indisvalid
------------
 f

 indisvalid
------------
 t
```

Родительский индекс становится действительным, когда присоединены индексы **всех** секций.

## Перемещение строк

`UPDATE` ключа секционирования переносит строку в другую секцию:

```sql
UPDATE users SET country = 'FR' WHERE id = 3;
SELECT tableoid::regclass AS partition, * FROM users WHERE id = 3;
```

```text
 partition | id | country
-----------+----+---------
 users_eu  |  3 | FR
```

## Отсечение при выполнении

Отсечение работает не только при планировании. С параметрами подготовленного запроса, `now()`, подзапросами и во вложенных циклах секции отбрасываются при выполнении:

```sql
CREATE TABLE events_2026_03 PARTITION OF events
    FOR VALUES FROM ('2026-03-01 00:00+00') TO ('2026-04-01 00:00+00');

PREPARE q(timestamptz) AS
    SELECT count(*) FROM events WHERE created_at >= $1 AND created_at < $1 + interval '1 day';
SET plan_cache_mode = force_generic_plan;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) EXECUTE q('2026-02-20 00:00+00');
RESET plan_cache_mode;
```

```text
 Aggregate (actual rows=1 loops=1)
   ->  Append (actual rows=0 loops=1)
         Subplans Removed: 1
         ->  Seq Scan on events_2026_02 events_1 (actual rows=0 loops=1)
               Filter: ((created_at >= $1) AND (created_at < ($1 + '1 day'::interval)))
               Rows Removed by Filter: 1
```

`Subplans Removed` — секции, отброшенные при инициализации. Секции, не выполнявшиеся ни разу, помечаются `(never executed)`. Отсечение управляется параметром `enable_partition_pruning` (по умолчанию `on`) и использует границы секций, а не индексы.

## Статистика

Autovacuum обрабатывает секции, но **не** запускает `ANALYZE` для самой секционированной таблицы. Статистику родителя, нужную планировщику, обновляйте вручную после загрузки и периодически:

```sql
ANALYZE events;
```

## Лучшие практики

- Ключ — из условий `WHERE` и правил удаления; проверьте, что уникальные ограничения с ним совместимы.
- Размер секции выбирайте так, чтобы их было не больше нескольких тысяч: при большом числе растут время планирования и память каждой сессии.
- Автоматизируйте создание будущих секций и удаление старых.
- Если есть сомнения, начинайте без секционирования: перевести большую таблицу потом можно, присоединив старую как одну из секций.

## Частые ошибки

- ❌ Держать `DEFAULT` как «склад» → ✅ следить, чтобы она была пустой.
- ❌ Тысячи мелких секций «на вырост» → ✅ крупнее диапазон.
- ❌ Запросы без условия на ключ → ✅ они читают все секции.
- ❌ Забыть `ANALYZE` родителя → ✅ запускать по расписанию.

## Сравнение с другими треками

Секции PostgreSQL живут на одном сервере. Шардирование, секции топиков [Kafka](../../../kafka/modules/04-topics-and-retention/overview.ru.md) и [шарды OpenSearch](../../../opensearch/modules/07-cluster-and-shards/overview.ru.md) распределяют данные по узлам; общие идеи ключа и перекоса — в [system design](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md). Удаление старых данных целой секцией похоже на удаление сегментов по retention в Kafka.

## Связанные материалы

- [Транзакции и блокировки](../06-transactions/overview.ru.md)
- [Производительность и EXPLAIN](../09-performance-explain/overview.ru.md)

## Источники

- [Table Partitioning](https://www.postgresql.org/docs/17/ddl-partitioning.html)
- [ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [Routine Vacuuming](https://www.postgresql.org/docs/17/routine-vacuuming.html)
