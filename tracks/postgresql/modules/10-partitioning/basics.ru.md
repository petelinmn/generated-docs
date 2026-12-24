---
title: "Секционирование: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 10-partitioning
part: 3
tags: [partitioning, partition-pruning, retention, ddl]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-30
---

# Секционирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [DDL и ограничения](../03-data-modeling-ddl/basics.ru.md), [индексы](../05-indexes/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Таблица логов растёт без остановки, и через год в ней сотни миллионов строк: индексы разрастаются, а удаление старых данных превращается в долгую операцию. В [модуле 03](../03-data-modeling-ddl/basics.ru.md) таблицы создавались целиком, а в [модуле 05](../05-indexes/basics.ru.md) ускорялся поиск индексом. Теперь одна логическая таблица делится на физические части. К концу модуля читатель умеет:

- создавать секционированную таблицу и секции по диапазону дат;
- проверять по плану, что читаются только нужные секции (отсечение);
- объяснять, почему первичный ключ должен включать ключ секционирования;
- удалять устаревшие данные отсоединением и удалением секции;
- обращаться с отсутствующей секцией и секцией по умолчанию.

## Модель: архив с папками по месяцам

**Секционирование (partitioning)** — деление одной логической таблицы на несколько физических, **секций**. Это как шкаф с папками по месяцам: приложение кладёт документ в «шкаф» (родительскую таблицу), а сервер сам определяет папку по дате, и при поиске за февраль открывает только февральскую. **Ключ секционирования** — столбец, по которому строка относится к секции; **отсечение секций (partition pruning)** — пропуск секций, которые не могут содержать нужные строки.

```mermaid
flowchart TB
  P["logs (parent, no rows)"] --> A[logs_2026_01]
  P --> B[logs_2026_02]
  P --> C[logs_2026_03]
  P --> Z[logs_default]
  Q["WHERE created_at in February"] -.->|pruning| B
```

## Зачем это нужно

Таблица событий, логов или измерений растёт без конца: индексы увеличиваются, а удаление старых данных через `DELETE` оставляет мёртвые строки, которые должен убирать `VACUUM`. Секционирование (partitioning) делит одну логическую таблицу на несколько физических — секции (partitions). Приложение работает с родительской таблицей, а PostgreSQL сам направляет строки в нужную секцию и читает только те, что нужны запросу.

## Первая секционированная таблица

Родитель объявляет способ деления `PARTITION BY` и ключ секционирования (partition key). Сам он строк не хранит.

```sql
SET timezone = 'UTC';

CREATE TABLE events (
    id         bigint GENERATED ALWAYS AS IDENTITY,
    created_at timestamptz NOT NULL,
    kind       text NOT NULL,
    PRIMARY KEY (id, created_at)
) PARTITION BY RANGE (created_at);

CREATE TABLE events_2026_01 PARTITION OF events
    FOR VALUES FROM ('2026-01-01 00:00+00') TO ('2026-02-01 00:00+00');
CREATE TABLE events_2026_02 PARTITION OF events
    FOR VALUES FROM ('2026-02-01 00:00+00') TO ('2026-03-01 00:00+00');

INSERT INTO events (created_at, kind) VALUES
    ('2026-01-15 10:00+00', 'click'),
    ('2026-02-01 00:00+00', 'view');

SELECT tableoid::regclass AS partition, id, created_at, kind FROM events ORDER BY id;
```

```text
   partition    | id |       created_at       | kind
----------------+----+------------------------+-------
 events_2026_01 |  1 | 2026-01-15 10:00:00+00 | click
 events_2026_02 |  2 | 2026-02-01 00:00:00+00 | view
```

- `tableoid::regclass` показывает, в какой таблице физически лежит строка.
- Нижняя граница `FROM` **включается**, верхняя `TO` **исключается**. Поэтому полночь 1 февраля попала в февраль, а соседние секции стыкуются без дыр и пересечений.
- Границы для `timestamptz` пишите с явным смещением: без него значение читается в часовом поясе сессии.

Если подходящей секции нет, вставка падает:

```sql
INSERT INTO events (created_at, kind) VALUES ('2026-03-05 00:00+00', 'click');
```

```text
ERROR:  no partition of relation "events" found for row
DETAIL:  Partition key of the failing row contains (created_at) = (2026-03-05 00:00:00+00).
```

Секции нужно создавать заранее: по расписанию (cron, задача приложения) или расширением вроде `pg_partman`.

## Отсечение секций

Отсечение секций (partition pruning) — главный выигрыш в запросах: по условию на ключ планировщик понимает, какие секции читать.

```sql
EXPLAIN (COSTS OFF) SELECT * FROM events
WHERE created_at >= '2026-02-10 00:00+00' AND created_at < '2026-02-11 00:00+00';
```

```text
 Seq Scan on events_2026_02 events
   Filter: ((created_at >= '2026-02-10 00:00:00+00'::timestamp with time zone) AND (created_at < '2026-02-11 00:00:00+00'::timestamp with time zone))
```

Январская секция в плане отсутствует. Но если обернуть ключ в функцию, отсечь нечего:

```sql
EXPLAIN (COSTS OFF) SELECT * FROM events
WHERE date_trunc('month', created_at) = '2026-02-01 00:00+00';
```

```text
 Append
   ->  Seq Scan on events_2026_01 events_1
         Filter: (date_trunc('month'::text, created_at) = '2026-02-01 00:00:00+00'::timestamp with time zone)
   ->  Seq Scan on events_2026_02 events_2
         Filter: (date_trunc('month'::text, created_at) = '2026-02-01 00:00:00+00'::timestamp with time zone)
```

Пишите условия диапазоном по самому ключу. Подробнее о чтении планов — [Производительность и EXPLAIN](../09-performance-explain/basics.ru.md).

## Ключи и индексы

Индекс, созданный на родителе, появляется на каждой секции, в том числе на будущих:

```sql
CREATE INDEX events_kind_idx ON events (kind);

SELECT indexrelid::regclass AS index, indrelid::regclass AS table
FROM pg_index WHERE indrelid IN ('events_2026_01'::regclass, 'events_2026_02'::regclass)
ORDER BY indexrelid::regclass::text;
```

```text
          index          |     table
-------------------------+----------------
 events_2026_01_kind_idx | events_2026_01
 events_2026_01_pkey     | events_2026_01
 events_2026_02_kind_idx | events_2026_02
 events_2026_02_pkey     | events_2026_02
```

Уникальность проверяется индексом внутри каждой секции. Поэтому `PRIMARY KEY` и `UNIQUE` **обязаны включать все столбцы ключа секционирования**:

```sql
CREATE TABLE bad (id int PRIMARY KEY, d date) PARTITION BY RANGE (d);
```

```text
ERROR:  unique constraint on partitioned table must include all partitioning columns
DETAIL:  PRIMARY KEY constraint on table "bad" lacks column "d" which is part of the partition key.
```

## Удаление старых данных

Удалить месяц — значит удалить таблицу. Это быстрая операция над каталогом, без построчного удаления и мёртвых строк:

```sql
DROP TABLE events_2026_01;
SELECT count(*) FROM events;
```

```text
 count
-------
     1
```

`DROP TABLE` секции берёт блокировку `ACCESS EXCLUSIVE` на родителя, то есть на мгновение останавливает все запросы к таблице. Мягкий вариант — отсоединение — в [продвинутой теории](advanced.ru.md).

## Когда секционировать

Секционирование окупается на **очень больших** таблицах (ориентир из документации — таблица больше объёма памяти сервера), когда запросы фильтруют по ключу или данные удаляются целыми порциями. Для обычной таблицы с хорошим индексом оно только добавит сложности.

## Сценарий: логи за три месяца

Скрипт создаёт в схеме `m10` таблицу логов с тремя месячными секциями и вставляет по одной строке в минуту (120 960 строк). Затем показывает распределение по секциям, отсечение в плане, потерю отсечения при функции над ключом, ошибку при отсутствии секции, секцию `DEFAULT` и отсоединение старой секции перед удалением. Результаты получены на PostgreSQL 17.12:

`part.sql`:

```sql
SET client_min_messages = warning;
DROP SCHEMA IF EXISTS m10 CASCADE;
CREATE SCHEMA m10;
SET search_path = m10;
SET timezone = 'UTC';
SET max_parallel_workers_per_gather = 0;

CREATE TABLE logs (
    id         bigint GENERATED ALWAYS AS IDENTITY,
    created_at timestamptz NOT NULL,
    level      text NOT NULL,
    PRIMARY KEY (id, created_at)
) PARTITION BY RANGE (created_at);

CREATE TABLE logs_2026_01 PARTITION OF logs FOR VALUES FROM ('2026-01-01+00') TO ('2026-02-01+00');
CREATE TABLE logs_2026_02 PARTITION OF logs FOR VALUES FROM ('2026-02-01+00') TO ('2026-03-01+00');
CREATE TABLE logs_2026_03 PARTITION OF logs FOR VALUES FROM ('2026-03-01+00') TO ('2026-04-01+00');

INSERT INTO logs (created_at, level)
SELECT timestamptz '2026-01-01+00' + (i * interval '1 minute'),
       CASE WHEN i % 10 = 0 THEN 'error' ELSE 'info' END
FROM generate_series(0, 120959) i;   -- 84 days of one row per minute
ANALYZE logs;

-- 1. Where the rows live
SELECT tableoid::regclass AS partition, count(*) FROM logs GROUP BY 1 ORDER BY 1;

-- 2. Pruning: only one partition is touched
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM logs WHERE created_at >= '2026-02-10+00' AND created_at < '2026-02-11+00';

-- 3. A function over the key defeats pruning
EXPLAIN (COSTS OFF)
SELECT * FROM logs WHERE date_trunc('month', created_at) = '2026-02-01+00';

-- 4. No partition for April
INSERT INTO logs (created_at, level) VALUES ('2026-04-05+00', 'info');

-- 5. A default partition catches everything else
CREATE TABLE logs_default PARTITION OF logs DEFAULT;
INSERT INTO logs (created_at, level) VALUES ('2026-04-05+00', 'info');
SELECT tableoid::regclass AS partition, count(*) FROM logs GROUP BY 1 ORDER BY 1;

-- 6. Retention: detach January, keep it as an ordinary table
ALTER TABLE logs DETACH PARTITION logs_2026_01;
SELECT count(*) AS in_parent FROM logs;
SELECT count(*) AS in_detached FROM logs_2026_01;
DROP TABLE logs_2026_01;
SELECT tableoid::regclass AS partition, count(*) FROM logs GROUP BY 1 ORDER BY 1;
RESET client_min_messages;
DROP SCHEMA m10 CASCADE;
```

```text
SET client_min_messages = warning;
SET
DROP SCHEMA IF EXISTS m10 CASCADE;
DROP SCHEMA
CREATE SCHEMA m10;
CREATE SCHEMA
SET search_path = m10;
SET
SET timezone = 'UTC';
SET
SET max_parallel_workers_per_gather = 0;
SET
CREATE TABLE logs (
    id         bigint GENERATED ALWAYS AS IDENTITY,
    created_at timestamptz NOT NULL,
    level      text NOT NULL,
    PRIMARY KEY (id, created_at)
) PARTITION BY RANGE (created_at);
CREATE TABLE
CREATE TABLE logs_2026_01 PARTITION OF logs FOR VALUES FROM ('2026-01-01+00') TO ('2026-02-01+00');
CREATE TABLE
CREATE TABLE logs_2026_02 PARTITION OF logs FOR VALUES FROM ('2026-02-01+00') TO ('2026-03-01+00');
CREATE TABLE
CREATE TABLE logs_2026_03 PARTITION OF logs FOR VALUES FROM ('2026-03-01+00') TO ('2026-04-01+00');
CREATE TABLE
INSERT INTO logs (created_at, level)
SELECT timestamptz '2026-01-01+00' + (i * interval '1 minute'),
       CASE WHEN i % 10 = 0 THEN 'error' ELSE 'info' END
FROM generate_series(0, 120959) i;   -- 84 days of one row per minute
INSERT 0 120960
ANALYZE logs;
ANALYZE
-- 1. Where the rows live
SELECT tableoid::regclass AS partition, count(*) FROM logs GROUP BY 1 ORDER BY 1;
  partition   | count 
--------------+-------
 logs_2026_01 | 44640
 logs_2026_02 | 40320
 logs_2026_03 | 36000
(3 rows)

-- 2. Pruning: only one partition is touched
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM logs WHERE created_at >= '2026-02-10+00' AND created_at < '2026-02-11+00';
                                                                      QUERY PLAN                                                                      
------------------------------------------------------------------------------------------------------------------------------------------------------
 Seq Scan on logs_2026_02 logs (actual rows=1440 loops=1)
   Filter: ((created_at >= '2026-02-10 00:00:00+00'::timestamp with time zone) AND (created_at < '2026-02-11 00:00:00+00'::timestamp with time zone))
   Rows Removed by Filter: 38880
(3 rows)

-- 3. A function over the key defeats pruning
EXPLAIN (COSTS OFF)
SELECT * FROM logs WHERE date_trunc('month', created_at) = '2026-02-01+00';
                                                  QUERY PLAN                                                  
--------------------------------------------------------------------------------------------------------------
 Append
   ->  Seq Scan on logs_2026_01 logs_1
         Filter: (date_trunc('month'::text, created_at) = '2026-02-01 00:00:00+00'::timestamp with time zone)
   ->  Seq Scan on logs_2026_02 logs_2
         Filter: (date_trunc('month'::text, created_at) = '2026-02-01 00:00:00+00'::timestamp with time zone)
   ->  Seq Scan on logs_2026_03 logs_3
         Filter: (date_trunc('month'::text, created_at) = '2026-02-01 00:00:00+00'::timestamp with time zone)
(7 rows)

-- 4. No partition for April
INSERT INTO logs (created_at, level) VALUES ('2026-04-05+00', 'info');
ERROR:  no partition of relation "logs" found for row
DETAIL:  Partition key of the failing row contains (created_at) = (2026-04-05 00:00:00+00).
-- 5. A default partition catches everything else
CREATE TABLE logs_default PARTITION OF logs DEFAULT;
CREATE TABLE
INSERT INTO logs (created_at, level) VALUES ('2026-04-05+00', 'info');
INSERT 0 1
SELECT tableoid::regclass AS partition, count(*) FROM logs GROUP BY 1 ORDER BY 1;
  partition   | count 
--------------+-------
 logs_2026_01 | 44640
 logs_2026_02 | 40320
 logs_2026_03 | 36000
 logs_default |     1
(4 rows)

-- 6. Retention: detach January, keep it as an ordinary table
ALTER TABLE logs DETACH PARTITION logs_2026_01;
ALTER TABLE
SELECT count(*) AS in_parent FROM logs;
 in_parent 
-----------
     76321
(1 row)

SELECT count(*) AS in_detached FROM logs_2026_01;
 in_detached 
-------------
       44640
(1 row)

DROP TABLE logs_2026_01;
DROP TABLE
SELECT tableoid::regclass AS partition, count(*) FROM logs GROUP BY 1 ORDER BY 1;
  partition   | count 
--------------+-------
 logs_2026_02 | 40320
 logs_2026_03 | 36000
 logs_default |     1
(3 rows)

RESET client_min_messages;
RESET
DROP SCHEMA m10 CASCADE;
NOTICE:  drop cascades to table logs
DROP SCHEMA
```

### Разбор

- Строки распределились по секциям по дате: январь — 44 640, февраль — 40 320, март — 36 000 (последняя секция заполнена частично).
- Запрос за сутки 10 февраля читает только `logs_2026_02`: в плане нет других секций, а отброшено 38 880 строк только этой секции (`Rows Removed by Filter`). Условие `date_trunc('month', created_at) = …` скрывает ключ в функции, поэтому план содержит `Append` по всем трём секциям.
- Вставка за 5 апреля без секции завершается ошибкой `no partition of relation "logs" found for row`. После `CREATE TABLE … PARTITION OF … DEFAULT` та же строка попала в `logs_default`.
- `DETACH PARTITION` вывел январь из родителя (в `in_parent` осталось 76 321 строка), а таблица `logs_2026_01` сохранила 44 640 строк: её можно выгрузить в архив и затем удалить `DROP TABLE`.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| журналы, события, измерения с хранением «последние N месяцев» | секции по диапазону времени | одна таблица и `DELETE` по дате |
| таблица большая, а запросы почти всегда фильтруют по ключу | секционирование по этому ключу | секции по столбцу, которого нет в условиях |
| таблица небольшая и индекс справляется | обычная таблица с индексом | секционирование: лишняя сложность |
| данные нужно разнести по разным серверам | шардирование (см. [system design](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)) | секции одной базы |
| уникальность только по `id` | обычная таблица или ключ вместе с ключом секции | `PRIMARY KEY (id)` на секционированной таблице |

Сравнение с аналогами: секции PostgreSQL живут в одной базе, в отличие от шардов, которые разносят данные по серверам. В [ClickHouse](../../../clickhouse/overview.ru.md) деление по месяцам встроено в движок таблицы и является основным способом хранения временных рядов.

## Попробуйте сами

1. При существующей `logs_default` с апрельской строкой создайте секцию `FOR VALUES FROM ('2026-04-01+00') TO ('2026-05-01+00')`. Что произойдёт?
2. Создайте секцию, пересекающуюся с мартовской. Что вернёт сервер?
3. Что останется в родителе после `DETACH PARTITION` секции, которую затем не удаляли?

<details>
<summary>Ответы</summary>

1. Ошибка `updated partition constraint for default partition "logs_default" would be violated by some row`: апрельская строка уже лежит в секции по умолчанию. Строку нужно перенести (выгрузить, удалить и вставить заново после создания секции).
2. Ошибка `partition "logs_x" would overlap partition "logs_03"`: диапазоны секций не пересекаются.
3. Строки секции исчезают из родителя (запросы к `logs` их больше не видят), но остаются в самостоятельной таблице: её можно запросить напрямую, архивировать или удалить позже.

</details>

## Ошибки новичка

- ❌ Не создать секцию на следующий период → ✅ создавать заранее и следить за этим.
- ❌ Выбрать ключ, по которому не фильтруют → ✅ ключ берётся из условий реальных запросов и правил хранения.
- ❌ Ждать глобальной уникальности `id` → ✅ уникальный ключ включает ключ секционирования.
- ❌ Считать `TO` включающей границей → ✅ следующая секция начинается ровно с `TO` предыдущей.

## Итоги

- Секционированная таблица — логическая обёртка над физическими секциями; строки хранятся только в секциях.
- Граница `FROM` включается, `TO` исключается; диапазоны секций не пересекаются.
- Отсечение работает, если условие написано по самому ключу; функция над ключом отключает его.
- `PRIMARY KEY` и `UNIQUE` обязаны включать столбцы ключа секционирования.
- Секции создаются заранее; `DEFAULT` ловит остальное, но мешает добавлять новые секции, пока в нём есть подходящие строки.
- Удаление старых данных — `DETACH PARTITION` и `DROP TABLE`, без построчного `DELETE`.

**Дальше:** секции делят данные внутри одного сервера. Копии данных на других серверах для чтения и отказоустойчивости — в [модуле 11](../11-replication/basics.ru.md).

## Связанные материалы

- [Индексы](../05-indexes/overview.ru.md)
- [Производительность и EXPLAIN](../09-performance-explain/overview.ru.md)
- [Репликация и шардирование: system design](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)

## Источники

- [Table Partitioning](https://www.postgresql.org/docs/17/ddl-partitioning.html)
- [CREATE TABLE](https://www.postgresql.org/docs/17/sql-createtable.html)
