---
title: "Exercises: mergeTree and the primary key"
lang: en
track: clickhouse
kind: module
doc: exercises
slug: 03-mergetree-and-primary-key
part: 1
tags: [clickhouse, mergetree, primary-key, sparse-index, partitioning, lsm-tree]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Exercises: mergeTree and the primary key

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Read part names

**Task:** Create a table partitioned by month, stop merges, make three inserts (January, February, January again) and print the active part names. Explain the numbers.

**Expected result:**

```text
┌─name─────────┐
│ 202601_1_1_0 │
│ 202601_3_3_0 │
│ 202602_2_2_0 │
└──────────────┘
```

<details><summary>Hint</summary>

The insert block number is global to the table, not per partition.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE visits (d Date) ENGINE = MergeTree PARTITION BY toYYYYMM(d) ORDER BY d;
SYSTEM STOP MERGES visits;

INSERT INTO visits VALUES ('2026-01-10');
INSERT INTO visits VALUES ('2026-02-10');
INSERT INTO visits VALUES ('2026-01-11');

SELECT name FROM system.parts
WHERE database = currentDatabase() AND table = 'visits' AND active
ORDER BY name;
```

```text
┌─name─────────┐
│ 202601_1_1_0 │
│ 202601_3_3_0 │
│ 202602_2_2_0 │
└──────────────┘
```

The January parts are blocks 1 and 3, the February one block 2; level 0 because nothing was merged.

</details>

## 2. 🟡 Choose the key

**Task:** Queries always filter by `tenant` (10 values) and a range of `id`. Load a million rows into a table with `ORDER BY (tenant, id)` and check that the filter `tenant = 3 AND id < 1000` reads at most two granules.

**Expected result:**

```text
┌─at_most_two_granules─┐
│                    1 │
└──────────────────────┘
```

<details><summary>Hint</summary>

`marks` in `EXPLAIN ESTIMATE` are granules.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE tenants (tenant UInt8, id UInt32) ENGINE = MergeTree ORDER BY (tenant, id);
INSERT INTO tenants SELECT number % 10, number FROM numbers(1000000);
OPTIMIZE TABLE tenants FINAL;

SELECT marks <= 2 AS at_most_two_granules
FROM (EXPLAIN ESTIMATE SELECT count(id) FROM tenants WHERE tenant = 3 AND id < 1000);
```

```text
┌─at_most_two_granules─┐
│                    1 │
└──────────────────────┘
```

Both key columns narrow the range, so one or two of about 123 granules remain.

</details>

## 3. 🔴 Change the key without losing data

**Task:** There is a table `old_log` with `ORDER BY id`. Recreate it with `ORDER BY (level, id)` under the same name and check that the rows are there and the key is new.

**Expected result:**

```text
┌─sorting_key─┬─total_rows─┐
│ level, id   │       1000 │
└─────────────┴────────────┘
```

<details><summary>Hint</summary>

`EXCHANGE TABLES a AND b` swaps names atomically.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE old_log (id UInt32, level String) ENGINE = MergeTree ORDER BY id;
INSERT INTO old_log SELECT number, if(number % 10 = 0, 'error', 'info') FROM numbers(1000);

CREATE TABLE new_log AS old_log ENGINE = MergeTree ORDER BY (level, id);
INSERT INTO new_log SELECT * FROM old_log;
EXCHANGE TABLES old_log AND new_log;
DROP TABLE new_log;

SELECT sorting_key, total_rows FROM system.tables
WHERE database = currentDatabase() AND name = 'old_log';
```

```text
┌─sorting_key─┬─total_rows─┐
│ level, id   │       1000 │
└─────────────┴────────────┘
```

While the move runs, new inserts into the old table must be paused or duplicated.

</details>
