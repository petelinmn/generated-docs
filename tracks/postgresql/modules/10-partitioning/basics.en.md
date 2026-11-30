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
status: verified
updated: 2026-11-30
---

# Partitioning: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [DDL and constraints](../03-data-modeling-ddl/basics.en.md), [indexes](../05-indexes/basics.en.md) · **Time:** ~2 h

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

## Beginner mistakes

- ❌ No partition for the next period → ✅ create it ahead of time and monitor that.
- ❌ A key that queries do not filter on → ✅ take the key from real query conditions and retention rules.
- ❌ Expecting `id` to be unique across the table on its own → ✅ a unique key includes the partition key.
- ❌ Treating `TO` as inclusive → ✅ the next partition starts exactly at the previous `TO`.

## Related materials

- [Indexes](../05-indexes/overview.en.md)
- [Performance and EXPLAIN](../09-performance-explain/overview.en.md)
- [Replication and partitioning: system design](../../../system-design/modules/06-replication-and-partitioning/overview.en.md)

## Sources

- [Table Partitioning](https://www.postgresql.org/docs/17/ddl-partitioning.html)
- [CREATE TABLE](https://www.postgresql.org/docs/17/sql-createtable.html)
