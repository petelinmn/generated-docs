---
title: "Exercises: partitioning"
lang: en
track: postgresql
kind: module
doc: exercises
slug: 10-partitioning
part: 3
tags: [partitioning, partition-pruning, retention, ddl]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Exercises: partitioning

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Work in an empty database; the solutions run in order.

## 1. 🟢 Readings by month

**Task:** create `readings(sensor_id int, at date, value numeric)` partitioned by month, with partitions for January and February 2026 and a primary key. Insert one row into each and show where they live.

<details><summary>Hint</summary>

The primary key must contain `at`. January's upper bound is `2026-02-01`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE readings (
    sensor_id int NOT NULL, at date NOT NULL, value numeric NOT NULL,
    PRIMARY KEY (sensor_id, at)
) PARTITION BY RANGE (at);
CREATE TABLE readings_2026_01 PARTITION OF readings FOR VALUES FROM ('2026-01-01') TO ('2026-02-01');
CREATE TABLE readings_2026_02 PARTITION OF readings FOR VALUES FROM ('2026-02-01') TO ('2026-03-01');
INSERT INTO readings VALUES (1, '2026-01-31', 10), (1, '2026-02-01', 11);
SELECT tableoid::regclass AS partition, at FROM readings ORDER BY at;
```

31 January stays in the January partition, 1 February goes to February.

</details>

## 2. 🟢 Prove pruning

**Task:** write a query for February whose plan contains a single partition.

<details><summary>Hint</summary>

A range on `at`, not a function of it.

</details>

<details><summary>Solution</summary>

```sql
EXPLAIN (COSTS OFF)
SELECT * FROM readings WHERE at >= '2026-02-01' AND at < '2026-03-01';
```

The plan contains only `readings_2026_02`.

</details>

## 3. 🟡 Rescue rows from DEFAULT

**Task:** add a `DEFAULT` partition, insert a March row, then create the March partition and move the row without losing it.

<details><summary>Hint</summary>

A separate table, `DELETE ... RETURNING` and `ATTACH` in one transaction.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE readings_default PARTITION OF readings DEFAULT;
INSERT INTO readings VALUES (1, '2026-03-10', 12);

BEGIN;
CREATE TABLE readings_2026_03 (LIKE readings INCLUDING DEFAULTS INCLUDING CONSTRAINTS);
WITH moved AS (
    DELETE FROM readings_default WHERE at >= '2026-03-01' AND at < '2026-04-01' RETURNING *
)
INSERT INTO readings_2026_03 SELECT * FROM moved;
ALTER TABLE readings ATTACH PARTITION readings_2026_03 FOR VALUES FROM ('2026-03-01') TO ('2026-04-01');
COMMIT;

SELECT tableoid::regclass AS partition, at FROM readings ORDER BY at;
```

While the row is in `DEFAULT` the March partition cannot be attached, so the move and `ATTACH` go together.

</details>

## 4. 🟡 An index without blocking writes

**Task:** build an index on `value` for the whole table without a long write lock and check that it is valid.

<details><summary>Hint</summary>

`ON ONLY`, then one index for each of the four partitions.

</details>

<details><summary>Solution</summary>

```sql
CREATE INDEX readings_value ON ONLY readings (value);
CREATE INDEX CONCURRENTLY r01_value ON readings_2026_01 (value);
CREATE INDEX CONCURRENTLY r02_value ON readings_2026_02 (value);
CREATE INDEX CONCURRENTLY r03_value ON readings_2026_03 (value);
CREATE INDEX CONCURRENTLY rdef_value ON readings_default (value);
ALTER INDEX readings_value ATTACH PARTITION r01_value;
ALTER INDEX readings_value ATTACH PARTITION r02_value;
ALTER INDEX readings_value ATTACH PARTITION r03_value;
ALTER INDEX readings_value ATTACH PARTITION rdef_value;
SELECT indisvalid FROM pg_index WHERE indexrelid = 'readings_value'::regclass;
```

The result is `t`: the indexes of all partitions are attached.

</details>

## 5. 🔴 Archive a month

**Task:** remove January from the table with minimal locking, keeping the data in a separate table. Note that there is a `DEFAULT`.

<details><summary>Hint</summary>

`CONCURRENTLY` is forbidden with a `DEFAULT`. What can you do with an empty `DEFAULT`?

</details>

<details><summary>Solution</summary>

```sql
SELECT count(*) FROM readings_default;             -- must be 0 before dropping it
DROP TABLE readings_default;                       -- brief ACCESS EXCLUSIVE lock
ALTER TABLE readings DETACH PARTITION readings_2026_01 CONCURRENTLY;
ALTER TABLE readings_2026_01 RENAME TO readings_archive_2026_01;
SELECT count(*) FROM readings_archive_2026_01;
```

Dropping the empty `DEFAULT` costs a short lock, but after that detaching does not stop queries. The alternative is a plain `DETACH` in a maintenance window.

</details>
