---
title: "Partitioning: advanced"
lang: en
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

# Partitioning: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

We continue with the `events` table from [basics](basics.en.md): the `events_2026_02` partition is left.

## Three methods

| Method | A row goes to the partition where | Typical case |
|---|---|---|
| `RANGE` | the value is in `[FROM, TO)` | time, sequential numbers |
| `LIST` | the value is in a list | country, type, status |
| `HASH` | the key hash has this remainder | even spread with no natural split |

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

A `LIST` key is a single column; `RANGE` and `HASH` keys may have several. Hash partitioning has no `DEFAULT` partition.

## The DEFAULT partition and its price

`DEFAULT` catches everything that has no partition. But while such rows sit in it, a partition for them cannot be created:

```sql
CREATE TABLE users_jp PARTITION OF users FOR VALUES IN ('JP');
```

```text
ERROR:  updated partition constraint for default partition "users_default" would be violated by some row
```

Move the rows first, in one transaction:

```sql
BEGIN;
CREATE TABLE users_jp (LIKE users INCLUDING DEFAULTS INCLUDING CONSTRAINTS);
WITH moved AS (DELETE FROM users_default WHERE country = 'JP' RETURNING *)
INSERT INTO users_jp SELECT * FROM moved;
ALTER TABLE users ATTACH PARTITION users_jp FOR VALUES IN ('JP');
COMMIT;
```

Also, whenever a new partition is added, `DEFAULT` is scanned for rows that belong in the new one. A `CHECK` on `DEFAULT` that excludes the new range avoids the scan.

## ATTACH without a long lock

You can load data into an ordinary table and attach it afterwards. `ATTACH` verifies that all rows fit the bounds, with a full scan unless a valid `CHECK` already proves it.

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

`ATTACH` takes a weak `SHARE UPDATE EXCLUSIVE` lock on the parent (reads and writes continue), but `ACCESS EXCLUSIVE` on the table being attached and on `DEFAULT` if there is one. `CREATE TABLE ... PARTITION OF` takes `ACCESS EXCLUSIVE` on the parent. So on a busy table "create separately, then attach" is gentler. Lock levels: [Transactions](../06-transactions/advanced.en.md).

## DETACH CONCURRENTLY

A detached partition remains an ordinary table: you can archive it and drop it later.

```sql
ALTER TABLE events DETACH PARTITION events_2026_03 CONCURRENTLY;
DROP TABLE events_2026_03;
```

- `CONCURRENTLY` takes only `SHARE UPDATE EXCLUSIVE` on the parent.
- It cannot run inside a transaction block.
- It is not allowed when the table has a `DEFAULT` partition.
- An interrupted operation is completed with `ALTER TABLE ... DETACH PARTITION ... FINALIZE`.

## An index on a live table

`CREATE INDEX CONCURRENTLY` is not supported on a partitioned table:

```sql
CREATE INDEX CONCURRENTLY ON events (id);
```

```text
ERROR:  cannot create index on partitioned table "events" concurrently
```

The workaround: an empty parent index with `ON ONLY`, then per-partition indexes one by one, then attach them.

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

The parent index becomes valid once the indexes of **all** partitions are attached.

## Row movement

An `UPDATE` of the partition key moves the row to another partition:

```sql
UPDATE users SET country = 'FR' WHERE id = 3;
SELECT tableoid::regclass AS partition, * FROM users WHERE id = 3;
```

```text
 partition | id | country
-----------+----+---------
 users_eu  |  3 | FR
```

## Pruning at execution time

Pruning is not only a planning step. With prepared statement parameters, `now()`, subqueries and nested loops, partitions are discarded at execution:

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

`Subplans Removed` counts partitions discarded at initialization. Partitions that never ran are marked `(never executed)`. Pruning is controlled by `enable_partition_pruning` (default `on`) and uses partition bounds, not indexes.

## Statistics

Autovacuum processes partitions but does **not** run `ANALYZE` on the partitioned table itself. Refresh the parent statistics, which the planner needs, manually after loading and periodically:

```sql
ANALYZE events;
```

## Best practices

- Take the key from `WHERE` conditions and removal rules; check that unique constraints are compatible with it.
- Size partitions so that there are no more than a few thousand: with many, planning time and per-session memory grow.
- Automate creating future partitions and removing old ones.
- When in doubt, start without partitioning: a large table can be converted later by attaching the old one as a partition.

## Common mistakes

- ❌ Using `DEFAULT` as storage → ✅ keep it empty and monitor it.
- ❌ Thousands of tiny partitions "for the future" → ✅ use a wider range.
- ❌ Queries without a condition on the key → ✅ they read every partition.
- ❌ Forgetting `ANALYZE` on the parent → ✅ schedule it.

## Comparison with other tracks

PostgreSQL partitions live on one server. Sharding, [Kafka](../../../kafka/modules/04-topics-and-retention/overview.en.md) topic partitions and [OpenSearch shards](../../../opensearch/modules/07-cluster-and-shards/overview.en.md) spread data over nodes; the shared ideas of key choice and skew are in [system design](../../../system-design/modules/06-replication-and-partitioning/overview.en.md). Removing old data as a whole partition resembles segment deletion by retention in Kafka.

## Related materials

- [Transactions and locks](../06-transactions/overview.en.md)
- [Performance and EXPLAIN](../09-performance-explain/overview.en.md)

## Sources

- [Table Partitioning](https://www.postgresql.org/docs/17/ddl-partitioning.html)
- [ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [Routine Vacuuming](https://www.postgresql.org/docs/17/routine-vacuuming.html)
