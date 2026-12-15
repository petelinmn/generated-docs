---
title: "Partitioning and sharding: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 12-partitioning-and-sharding
part: 3
tags: [partitioning, sharding, partition-pruning, consistent-hashing, hash-partitioning, range-partitioning, shard-key, scatter-gather, postgres-fdw, hotspot]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Partitioning and sharding: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Storage and pages](../01-storage-and-pages/basics.en.md), [Replication](../11-replication/basics.en.md) · **Time:** ~2 h

Replication ([module 11](../11-replication/basics.en.md)) stores **copies** of the same data. When there is more data than fits on one server, or one machine lacks throughput, data is **split**: each piece is stored separately. If the pieces live in one database it is **partitioning**; if on different servers — **sharding**. The module shows both on PostgreSQL 17.5 and examines splitting strategies in Python 3.14. Output is copied from a run.

## Partitions in PostgreSQL

Let us declare an events table split by date ranges (by month) with a default partition for the rest:

```sql
CREATE TABLE events (id bigint, ts date NOT NULL, payload text) PARTITION BY RANGE (ts);
CREATE TABLE events_2024_01 PARTITION OF events FOR VALUES FROM ('2024-01-01') TO ('2024-02-01');
CREATE TABLE events_2024_02 PARTITION OF events FOR VALUES FROM ('2024-02-01') TO ('2024-03-01');
CREATE TABLE events_2024_03 PARTITION OF events FOR VALUES FROM ('2024-03-01') TO ('2024-04-01');
CREATE TABLE events_default PARTITION OF events DEFAULT;
INSERT INTO events SELECT g, DATE '2024-01-01' + (g % 95), 'x' FROM generate_series(1, 30000) g;
ANALYZE events;
SELECT tableoid::regclass AS partition, count(*) FROM events GROUP BY 1 ORDER BY 1;
```

```text
   partition    | count
----------------+-------
 events_2024_01 |  9795
 events_2024_02 |  9164
 events_2024_03 |  9781
 events_default |  1260
(4 rows)
```

The `events` table is only a "shell": rows live in partitions. `tableoid::regclass` shows which partition each row is in. Rows with dates after March went into `events_default`. The main gain is **partition pruning**: if a condition contains the partition key, the planner does not touch the extra partitions.

```sql
EXPLAIN (COSTS OFF) SELECT count(*) FROM events WHERE ts = '2024-02-10';
EXPLAIN (COSTS OFF) SELECT count(*) FROM events WHERE payload = 'x';
```

```text
                QUERY PLAN
-------------------------------------------
 Aggregate
   ->  Seq Scan on events_2024_02 events
         Filter: (ts = '2024-02-10'::date)
(3 rows)

                   QUERY PLAN
-------------------------------------------------
 Aggregate
   ->  Append
         ->  Seq Scan on events_2024_01 events_1
               Filter: (payload = 'x'::text)
         ->  Seq Scan on events_2024_02 events_2
               Filter: (payload = 'x'::text)
         ->  Seq Scan on events_2024_03 events_3
               Filter: (payload = 'x'::text)
         ->  Seq Scan on events_default events_4
               Filter: (payload = 'x'::text)
(10 rows)
```

A query by date reads one partition, `events_2024_02`; a query by `payload` (not the partition key) reads all four. So the partition key is chosen by the conditions that appear most often in queries.

## Constraints

Uniqueness is checked within each partition, so a unique key must include the partition columns:

```sql
CREATE TABLE bad (id bigint PRIMARY KEY, ts date NOT NULL) PARTITION BY RANGE (ts);
```

```text
ERROR:  unique constraint on partitioned table must include all partitioning columns
DETAIL:  PRIMARY KEY constraint on table "bad" lacks column "ts" which is part of the partition key.
```

PostgreSQL will not allow a primary key on `id` without `ts`: otherwise uniqueness would have to be checked across all partitions at once.

## Attach and detach

Partitions can be added and removed without blocking the bulk of the data. This is a convenient way to delete old data: detach a partition and drop it as a separate table without an expensive `DELETE` followed by `VACUUM`:

```sql
CREATE TABLE events_2023 (LIKE events);
INSERT INTO events_2023 SELECT g, DATE '2023-12-15', 'old' FROM generate_series(1, 5) g;
ALTER TABLE events ATTACH PARTITION events_2023 FOR VALUES FROM ('2023-12-01') TO ('2024-01-01');
SELECT tableoid::regclass AS partition, count(*) FROM events GROUP BY 1 ORDER BY 1;
ALTER TABLE events DETACH PARTITION events_2023;
SELECT count(*) AS rows_after_detach FROM events;
SELECT count(*) AS detached_table_rows FROM events_2023;
```

```text
   partition    | count
----------------+-------
 events_2024_01 |  9795
 events_2024_02 |  9164
 events_2024_03 |  9781
 events_default |  1260
 events_2023    |     5
(5 rows)

 rows_after_detach
-------------------
             30000
(1 row)

 detached_table_rows
---------------------
                   5
(1 row)
```

The partition `events_2023` was attached with the December 2023 range and then detached: `events` is back to 30,000 rows and the detached table stayed standalone (5 rows). A row that fits no range would raise an error without a default partition; with it, it lands in `events_default`:

```sql
INSERT INTO events VALUES (1, '2030-01-01', 'far future');
SELECT tableoid::regclass AS partition, count(*) FROM events WHERE ts >= '2030-01-01' GROUP BY 1;
SHOW enable_partition_pruning;
```

```text
   partition    | count
----------------+-------
 events_default |     1
(1 row)

 enable_partition_pruning
--------------------------
 on
(1 row)
```

## Hash partitioning

When there is no natural range, the key is hashed and the remainder of division is taken:

```sql
CREATE TABLE users_h (id int, name text) PARTITION BY HASH (id);
CREATE TABLE users_h0 PARTITION OF users_h FOR VALUES WITH (MODULUS 4, REMAINDER 0);
CREATE TABLE users_h1 PARTITION OF users_h FOR VALUES WITH (MODULUS 4, REMAINDER 1);
CREATE TABLE users_h2 PARTITION OF users_h FOR VALUES WITH (MODULUS 4, REMAINDER 2);
CREATE TABLE users_h3 PARTITION OF users_h FOR VALUES WITH (MODULUS 4, REMAINDER 3);
INSERT INTO users_h SELECT g, 'u' || g FROM generate_series(1, 40000) g;
SELECT tableoid::regclass AS partition, count(*) FROM users_h GROUP BY 1 ORDER BY 1;
```

```text
 partition | count
-----------+-------
 users_h0  | 10034
 users_h1  | 10067
 users_h2  | 10031
 users_h3  |  9868
(4 rows)
```

40,000 rows spread over four partitions almost evenly (9868–10067). A hash evens out the load but loses order: a range query by `id` reads all partitions.

## Key points

- Partitioning splits a table inside one database, sharding — across servers.
- Partition pruning works if the condition has the partition key; otherwise all are read.
- A unique key of a partitioned table includes the partition columns.
- `ATTACH`/`DETACH` let you quickly add and remove whole periods.
- Range keeps order, hash evens out load.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Table Partitioning](https://www.postgresql.org/docs/17/ddl-partitioning.html)
- [PostgreSQL 17: postgres_fdw](https://www.postgresql.org/docs/17/postgres-fdw.html)
- [PostgreSQL 17: CREATE TABLE (PARTITION BY, PARTITION OF)](https://www.postgresql.org/docs/17/sql-createtable.html)
- Karger et al. Consistent Hashing and Random Trees, STOC 1997
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 6 (O'Reilly)
- Alex Petrov. Database Internals, part II (O'Reilly)
