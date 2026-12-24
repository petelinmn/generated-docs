---
title: "Partitioning: basics"
lang: en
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

# Partitioning: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [DDL and constraints](../03-data-modeling-ddl/basics.en.md), [indexes](../05-indexes/basics.en.md) · **Time:** ~2 h

## What this module is about

A log table grows without a stop and in a year it has hundreds of millions of rows: indexes swell and deleting old data turns into a long operation. In [module 03](../03-data-modeling-ddl/basics.en.md) tables were created as a whole and in [module 05](../05-indexes/basics.en.md) a search was sped up by an index. Now one logical table is divided into physical parts. By the end of the module the reader can:

- create a partitioned table and partitions by a date range;
- check by the plan that only the needed partitions are read (pruning);
- explain why a primary key must include the partition key;
- delete outdated data by detaching and dropping a partition;
- handle a missing partition and a default partition.

## The model: an archive with folders by month

**Partitioning** is dividing one logical table into several physical ones, **partitions**. It is like a cabinet with folders by month: the application puts a document into the "cabinet" (the parent table) and the server itself determines the folder by the date and when searching for February opens only the February one. The **partition key** is the column by which a row belongs to a partition; **partition pruning** is skipping partitions that cannot contain the needed rows.

```mermaid
flowchart TB
  P["logs (parent, no rows)"] --> A[logs_2026_01]
  P --> B[logs_2026_02]
  P --> C[logs_2026_03]
  P --> Z[logs_default]
  Q["WHERE created_at in February"] -.->|pruning| B
```

## Why it matters

A table of events, logs or measurements grows without end: its indexes get bigger, and removing old data with `DELETE` leaves dead rows for `VACUUM` to clean up. Partitioning splits one logical table into several physical ones, called partitions. The application works with the parent table, while PostgreSQL routes each row to the right partition and reads only the partitions a query needs.

## The first partitioned table

The parent declares the method with `PARTITION BY` and the partition key. It stores no rows itself.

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

- `tableoid::regclass` shows which table physically holds a row.
- The lower bound `FROM` is **inclusive**, the upper bound `TO` is **exclusive**. That is why midnight on 1 February went to February, and adjacent partitions meet without gaps or overlaps.
- Write `timestamptz` bounds with an explicit offset: without one the value is read in the session time zone.

If no partition fits, the insert fails:

```sql
INSERT INTO events (created_at, kind) VALUES ('2026-03-05 00:00+00', 'click');
```

```text
ERROR:  no partition of relation "events" found for row
DETAIL:  Partition key of the failing row contains (created_at) = (2026-03-05 00:00:00+00).
```

Create partitions ahead of time: on a schedule (cron, an application job) or with an extension such as `pg_partman`.

## Partition pruning

Partition pruning is the main gain for queries: from a condition on the key the planner knows which partitions to read.

```sql
EXPLAIN (COSTS OFF) SELECT * FROM events
WHERE created_at >= '2026-02-10 00:00+00' AND created_at < '2026-02-11 00:00+00';
```

```text
 Seq Scan on events_2026_02 events
   Filter: ((created_at >= '2026-02-10 00:00:00+00'::timestamp with time zone) AND (created_at < '2026-02-11 00:00:00+00'::timestamp with time zone))
```

The January partition is absent from the plan. Wrap the key in a function, though, and nothing can be pruned:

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

Write conditions as a range on the key itself. For reading plans see [Performance and EXPLAIN](../09-performance-explain/basics.en.md).

## Keys and indexes

An index created on the parent appears on every partition, including future ones:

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

Uniqueness is checked by the index inside each partition. So `PRIMARY KEY` and `UNIQUE` **must include all partition key columns**:

```sql
CREATE TABLE bad (id int PRIMARY KEY, d date) PARTITION BY RANGE (d);
```

```text
ERROR:  unique constraint on partitioned table must include all partitioning columns
DETAIL:  PRIMARY KEY constraint on table "bad" lacks column "d" which is part of the partition key.
```

## Removing old data

Removing a month means dropping a table. It is a fast catalog operation, with no row-by-row deletion and no dead rows:

```sql
DROP TABLE events_2026_01;
SELECT count(*) FROM events;
```

```text
 count
-------
     1
```

`DROP TABLE` of a partition takes an `ACCESS EXCLUSIVE` lock on the parent, so for a moment it stops all queries on the table. The gentler option, detaching, is in [advanced theory](advanced.en.md).

## When to partition

Partitioning pays off for **very large** tables (the documentation's rule of thumb is a table larger than the server's memory) when queries filter by the key or data is removed in whole chunks. For an ordinary table with a good index it only adds complexity.

## A scenario: logs for three months

The script creates in the schema `m10` a log table with three monthly partitions and inserts one row per minute (120,960 rows). Then it shows the distribution over partitions, pruning in the plan, the loss of pruning with a function over the key, the error when a partition is missing, a `DEFAULT` partition and detaching an old partition before dropping. The results were obtained on PostgreSQL 17.12:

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

### Walkthrough

- Rows were distributed over partitions by date: January — 44,640, February — 40,320, March — 36,000 (the last partition is filled partially).
- A query for the day of February 10 reads only `logs_2026_02`: there are no other partitions in the plan and only 38,880 rows of this partition were discarded (`Rows Removed by Filter`). The condition `date_trunc('month', created_at) = …` hides the key in a function so the plan contains `Append` over all three partitions.
- An insert for April 5 without a partition ends with the error `no partition of relation "logs" found for row`. After `CREATE TABLE … PARTITION OF … DEFAULT` the same row went to `logs_default`.
- `DETACH PARTITION` took January out of the parent (`in_parent` kept 76,321 rows) while the table `logs_2026_01` kept 44,640 rows: it can be exported to an archive and then removed with `DROP TABLE`.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| logs, events, measurements stored for "the last N months" | partitions by a time range | one table and `DELETE` by date |
| the table is big and queries almost always filter by the key | partitioning by this key | partitions by a column absent from the conditions |
| the table is small and an index copes | an ordinary table with an index | partitioning: extra complexity |
| data must be spread over different servers | sharding (see [system design](../../../system-design/modules/06-replication-and-partitioning/overview.en.md)) | partitions of one database |
| uniqueness by `id` alone | an ordinary table or a key together with the partition key | `PRIMARY KEY (id)` on a partitioned table |

Comparison with analogues: PostgreSQL partitions live in one database unlike shards that spread data over servers. In [ClickHouse](../../../clickhouse/overview.en.md) division by months is built into the table engine and is the main way to store time series.

## Try it yourself

1. With the existing `logs_default` holding an April row, create a partition `FOR VALUES FROM ('2026-04-01+00') TO ('2026-05-01+00')`. What happens?
2. Create a partition overlapping the March one. What does the server return?
3. What remains in the parent after `DETACH PARTITION` of a partition that is not dropped afterwards?

<details>
<summary>Answers</summary>

1. The error `updated partition constraint for default partition "logs_default" would be violated by some row`: the April row already lies in the default partition. The row must be moved (exported, deleted and inserted again after creating the partition).
2. The error `partition "logs_x" would overlap partition "logs_03"`: partition ranges do not overlap.
3. The partition rows disappear from the parent (queries to `logs` no longer see them) but stay in a standalone table: it can be queried directly, archived or dropped later.

</details>

## Beginner mistakes

- ❌ No partition for the next period → ✅ create it ahead of time and monitor that.
- ❌ A key that queries do not filter on → ✅ take the key from real query conditions and retention rules.
- ❌ Expecting `id` to be unique across the table on its own → ✅ a unique key includes the partition key.
- ❌ Treating `TO` as inclusive → ✅ the next partition starts exactly at the previous `TO`.

## Summary

- A partitioned table is a logical wrapper over physical partitions; rows are stored only in partitions.
- The `FROM` bound is inclusive and `TO` is exclusive; partition ranges do not overlap.
- Pruning works if the condition is written on the key itself; a function over the key disables it.
- `PRIMARY KEY` and `UNIQUE` must include the partition key columns.
- Partitions are created in advance; `DEFAULT` catches the rest but prevents adding new partitions while it holds suitable rows.
- Removing old data is `DETACH PARTITION` and `DROP TABLE`, without a row-by-row `DELETE`.

**Next:** partitions divide data inside one server. Copies of data on other servers for reading and fault tolerance — in [module 11](../11-replication/basics.en.md).

## Related materials

- [Indexes](../05-indexes/overview.en.md)
- [Performance and EXPLAIN](../09-performance-explain/overview.en.md)
- [Replication and partitioning: system design](../../../system-design/modules/06-replication-and-partitioning/overview.en.md)

## Sources

- [Table Partitioning](https://www.postgresql.org/docs/17/ddl-partitioning.html)
- [CREATE TABLE](https://www.postgresql.org/docs/17/sql-createtable.html)
