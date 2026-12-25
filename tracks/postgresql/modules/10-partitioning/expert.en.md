---
title: "Partitioning: expert"
lang: en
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

# Partitioning: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A partitioned table (`relkind = 'p'`) is a catalog entry with no storage of its own. Each partition is an ordinary table with an implicit partition constraint. The planner builds an `Append` or `MergeAppend` over per-partition subplans, and pruning removes the unneeded ones using the bounds.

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

## Reference

### Bounds

| Form | Rules |
|---|---|
| `FOR VALUES FROM (a, ...) TO (b, ...)` | `FROM` inclusive, `TO` exclusive; several columns compare row-wise; no `NULL` in bounds |
| `MINVALUE`, `MAXVALUE` | no lower or upper bound; all following columns must use the same word |
| `FOR VALUES IN (...)` | a list; `NULL` may be accepted by only one partition |
| `FOR VALUES WITH (MODULUS m, REMAINDER r)` | each smaller modulus divides the next larger one, so partitions can be split gradually (8 → 16) |
| `DEFAULT` | everything else; not available for `HASH` |

Bound expressions are evaluated once at creation. A partition may itself be partitioned (sub-partitioning).

### Constraints and objects

| Object | Behaviour |
|---|---|
| `PRIMARY KEY`, `UNIQUE` | include all key columns; the key has no expressions |
| `EXCLUDE` | since 17; key columns compared for equality |
| `CHECK`, `NOT NULL` | inherited by all partitions; no `NO INHERIT` `CHECK` |
| `FOREIGN KEY` from a partitioned table | supported, but not `NOT VALID` |
| `FOREIGN KEY` to a partitioned table | supported |
| identity | allowed on partitioned tables since 17 |
| indexes | created on all partitions; a partition may have extra ones |
| row triggers | cloned to partitions; `DETACH` removes them |
| columns | partitions have exactly the parent's columns |

### Operations and locks

| Operation | Lock on the parent |
|---|---|
| `CREATE TABLE ... PARTITION OF` | `ACCESS EXCLUSIVE` |
| `DROP TABLE` of a partition | `ACCESS EXCLUSIVE` |
| `DETACH PARTITION` | `ACCESS EXCLUSIVE` |
| `DETACH PARTITION ... CONCURRENTLY` | `SHARE UPDATE EXCLUSIVE` |
| `ATTACH PARTITION` | `SHARE UPDATE EXCLUSIVE` (plus `ACCESS EXCLUSIVE` on the attached table and `DEFAULT`) |

`TRUNCATE ONLY` on a partitioned table is an error. Version 17 has no commands to merge or split partitions: use `DETACH`, move rows and `ATTACH`. A foreign table can be a partition: its rows are not checked against the bounds on attach, and it cannot be attached when the parent has unique indexes.

### Planner settings

| Setting | Default | Purpose |
|---|---|---|
| `enable_partition_pruning` | `on` | partition pruning |
| `enable_partitionwise_join` | `off` | join matching partitions pairwise |
| `enable_partitionwise_aggregate` | `off` | aggregate per partition |
| `constraint_exclusion` | `partition` | `CHECK`-based exclusion for inheritance and `UNION ALL`, planning time only |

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

## Table inheritance

Before declarative partitioning it was built on inheritance. Inheritance still exists and allows more (extra columns in children, multiple parents), but it does not route inserts.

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

`PRIMARY KEY`, `UNIQUE` and foreign keys are not inherited, so the duplicate `id = 1` is accepted. `ONLY` restricts a query to the parent. `ANALYZE` of the parent does not process the children, and a parent with children can be dropped only with `CASCADE`. Use the declarative syntax for partitioning.

## Sub-partitioning

A partition can itself be partitioned, for example by month and then by hash. A unique key must then include the columns of every level.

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

## Gotchas

### A BEFORE trigger cannot move a row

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

The partition was chosen before the trigger ran, and the changed row no longer fits it.

### LIKE INCLUDING ALL blocks ATTACH

`INCLUDING ALL` also copies identity, and a table being attached may not have it:

```sql
CREATE TABLE copy_all (LIKE events INCLUDING ALL);
ALTER TABLE events ATTACH PARTITION copy_all
    FOR VALUES FROM ('2026-04-01 00:00+00') TO ('2026-05-01 00:00+00');
```

```text
ERROR:  table "copy_all" being attached contains an identity column "id"
DETAIL:  The new partition may not contain an identity column.
```

Use `INCLUDING DEFAULTS INCLUDING CONSTRAINTS`: after `ATTACH` the partition uses the parent's identity.

### ON CONFLICT on id alone

```sql
INSERT INTO events (created_at, kind) VALUES ('2026-02-02 00:00+00', 'x')
ON CONFLICT (id) DO NOTHING;
```

```text
ERROR:  there is no unique or exclusion constraint matching the ON CONFLICT specification
```

Only `(id, created_at)` is unique. Idempotency on `id` alone needs a separate, non-partitioned key table.

### Detaching a partition whose rows are referenced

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

Remove or move the referencing rows first. Foreign keys that point at a partitioned table make retention harder.

### A range over two columns

Bounds compare as whole rows, not column by column:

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

`(1, 100)` fits although `100 > 5`: the first column already decided the comparison.

## Trade-offs and alternatives

| Option | Better when | Cost |
|---|---|---|
| Plain table + B-tree | most cases | removal with `DELETE` |
| [Partial index](../05-indexes/advanced.en.md) | queries read a small active part | does not help remove data |
| BRIN index | data is physically ordered by time | no replacement for dropping partitions |
| Partitioning | huge tables, retention, bulk loads | uniqueness limits, partition maintenance |
| Sharding | one server is not enough | distributed queries and transactions |

## Interview questions

**1. How does partitioning differ from sharding?**

<details><summary>Answer</summary>

Partitions are on one server; shards are on different ones. Partitions can be spread with foreign tables, with their own limits.

</details>

**2. Why must the primary key include the partition key?**

<details><summary>Answer</summary>

Indexes are local to partitions and there is no global unique index. Uniqueness holds only if duplicates are forced into one partition.

</details>

**3. Does partitioning by date speed up a lookup by `id`?**

<details><summary>Answer</summary>

No: without a date condition every partition's index is probed, which costs more than one index.

</details>

**4. Which bounds are inclusive?**

<details><summary>Answer</summary>

`FROM` is inclusive, `TO` is exclusive.

</details>

**5. What happens on an insert with no matching partition?**

<details><summary>Answer</summary>

The error `no partition of relation ... found for row`, unless there is a `DEFAULT`.

</details>

**6. Why can `DEFAULT` get in the way?**

<details><summary>Answer</summary>

A new partition cannot be created while `DEFAULT` holds its rows; `DEFAULT` is scanned when partitions are added; it forbids `DETACH CONCURRENTLY`.

</details>

**7. How do you attach a large table without a long lock?**

<details><summary>Answer</summary>

Add a `CHECK` matching the bounds first, then `ATTACH`: the scan is skipped.

</details>

**8. Why is dropping or detaching a partition better than `DELETE`?**

<details><summary>Answer</summary>

Rows are not deleted one by one, so there are no dead rows for `VACUUM`.

</details>

**9. How do you build an index without blocking writes?**

<details><summary>Answer</summary>

`CREATE INDEX ON ONLY`, then `CREATE INDEX CONCURRENTLY` on the partitions and `ALTER INDEX ... ATTACH PARTITION`.

</details>

**10. What is execution-time pruning?**

<details><summary>Answer</summary>

Discarding partitions using values known only at execution: parameters, `now()`, subqueries, nested loops.

</details>

**11. Trick: does autovacuum keep the parent statistics fresh?**

<details><summary>Answer</summary>

No. Autovacuum does not run `ANALYZE` on a partitioned table.

</details>

**12. What happens on an `UPDATE` of the partition key?**

<details><summary>Answer</summary>

The row moves to the matching partition; if none exists, it is an error.

</details>

**13. How many partitions is too many?**

<details><summary>Answer</summary>

There is no hard limit. The planner handles a few thousand if pruning leaves few; planning time and memory grow.

</details>

**14. Trick: is `UNIQUE` inherited with `INHERITS`?**

<details><summary>Answer</summary>

No, unlike `CHECK` and `NOT NULL`.

</details>

## Code review checklist

- The partition key is present in the conditions of the main queries.
- `PRIMARY KEY` and `UNIQUE` are compatible with the partition key.
- Partitions for future periods are created automatically, and `DEFAULT` is empty and monitored.
- `ATTACH` is done with a `CHECK` validated in advance, `DETACH` on a live table with `CONCURRENTLY`.
- There is a schedule for `ANALYZE` of the parent table.

## Cheat sheet

- `PARTITION BY RANGE | LIST | HASH (key)`.
- `CREATE TABLE p PARTITION OF t FOR VALUES ...`.
- `ATTACH PARTITION` with a `CHECK` added in advance.
- `DETACH PARTITION ... CONCURRENTLY` outside a transaction.
- A unique key contains the partition key.
- `ANALYZE` the parent manually.

## Related materials

- [Indexes](../05-indexes/overview.en.md)
- [Transactions](../06-transactions/overview.en.md)
- [Replication and partitioning: system design](../../../system-design/modules/06-replication-and-partitioning/overview.en.md)

## Sources

- [Table Partitioning](https://www.postgresql.org/docs/17/ddl-partitioning.html)
- [Inheritance](https://www.postgresql.org/docs/17/ddl-inherit.html)
- [ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [PostgreSQL 17 release notes](https://www.postgresql.org/docs/17/release-17.html)
