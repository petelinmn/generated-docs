---
title: "Exercises: partitions, TTL and storage"
lang: en
track: clickhouse
kind: module
doc: exercises
slug: 09-partitioning-ttl-and-storage
part: 2
tags: [clickhouse, partitioning, ttl, storage-tiers, object-storage, data-retention]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Exercises: partitions, TTL and storage

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A partition inventory

**Task:** Create a table with three months of data and print the row count and boundary dates of every partition. Then drop the oldest one.

**Expected result:**

```text
┌─p──────┬─rows─┬──────first─┬───────last─┐
│ 202601 │   31 │ 2026-01-01 │ 2026-01-31 │
│ 202602 │   28 │ 2026-02-01 │ 2026-02-28 │
│ 202603 │   31 │ 2026-03-01 │ 2026-03-31 │
└────────┴──────┴────────────┴────────────┘
┌──────first─┐
│ 2026-02-01 │
└────────────┘
```

<details><summary>Hint</summary>

`_partition_id` is a virtual column available in queries.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE inv (d Date) ENGINE = MergeTree PARTITION BY toYYYYMM(d) ORDER BY d;
INSERT INTO inv SELECT toDate('2026-01-01') + number FROM numbers(90);

SELECT _partition_id AS p, count() AS rows, min(d) AS first, max(d) AS last
FROM inv GROUP BY p ORDER BY p;

ALTER TABLE inv DROP PARTITION 202601;
SELECT min(d) AS first FROM inv;
```

```text
┌─p──────┬─rows─┬──────first─┬───────last─┐
│ 202601 │   31 │ 2026-01-01 │ 2026-01-31 │
│ 202602 │   28 │ 2026-02-01 │ 2026-02-28 │
│ 202603 │   31 │ 2026-03-01 │ 2026-03-31 │
└────────┴──────┴────────────┴────────────┘
┌──────first─┐
│ 2026-02-01 │
└────────────┘
```

The same per-part information is in `system.parts` (`min_date`, `max_date`) without reading data.

</details>

## 2. 🟡 Anonymization

**Task:** A user email must disappear after 30 days while the registration record stays.

**Expected result:**

```text
┌─plan─┬─email─────────┐
│ free │               │
│ pro  │ b@example.com │
└──────┴───────────────┘
```

<details><summary>Hint</summary>

A column TTL.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE signups (ts DateTime('UTC'), email String TTL ts + INTERVAL 30 DAY, plan String)
ENGINE = MergeTree ORDER BY ts;

INSERT INTO signups VALUES ('2020-01-01 00:00:00', 'a@example.com', 'free');
INSERT INTO signups VALUES ('2100-01-01 00:00:00', 'b@example.com', 'pro');
OPTIMIZE TABLE signups FINAL;

SELECT plan, email FROM signups ORDER BY ts;
```

```text
┌─plan─┬─email─────────┐
│ free │               │
│ pro  │ b@example.com │
└──────┴───────────────┘
```

For legal deadlines do not rely on background merges alone: verify the result and run `MATERIALIZE TTL`.

</details>

## 3. 🔴 Adding TTL to an existing table

**Task:** A table already holds old data. Add one-year retention so that old rows are removed right away and check it.

**Expected result:**

```text
┌──────────d─┐
│ 2100-01-01 │
└────────────┘
```

<details><summary>Hint</summary>

`MODIFY TTL` with `mutations_sync = 2`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE old_data (d Date) ENGINE = MergeTree ORDER BY d;
INSERT INTO old_data VALUES ('2000-01-01'), ('2100-01-01');

ALTER TABLE old_data MODIFY TTL d + INTERVAL 1 YEAR SETTINGS mutations_sync = 2;

SELECT * FROM old_data;
```

```text
┌──────────d─┐
│ 2100-01-01 │
└────────────┘
```

`materialize_ttl_after_modify = 1` starts a mutation over existing parts: plan it ahead on a big table.

</details>
