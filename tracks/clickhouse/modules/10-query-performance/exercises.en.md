---
title: "Exercises: query performance"
lang: en
track: clickhouse
kind: module
doc: exercises
slug: 10-query-performance
part: 3
tags: [clickhouse, query-performance, explain, query-log, skipping-index, bloom-filter, prewhere]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Exercises: query performance

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Measure a filter

**Task:** Create an events table with `ORDER BY (tenant, id)` and compare the rows to be read for a filter on `tenant` and on `id`.

**Expected result:**

```text
┌─tenant_is_cheap─┐
│               1 │
└─────────────────┘
┌─id_reads_everything─┐
│                   1 │
└─────────────────────┘
```

<details><summary>Hint</summary>

`EXPLAIN ESTIMATE` and `sum(rows)`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE ev (tenant UInt32, id UInt64) ENGINE = MergeTree ORDER BY (tenant, id);
INSERT INTO ev SELECT number % 1000, number FROM numbers(1000000);

SELECT sum(rows) < 20000 AS tenant_is_cheap
FROM (EXPLAIN ESTIMATE SELECT sum(id) FROM ev WHERE tenant = 7);

SELECT sum(rows) = 1000000 AS id_reads_everything
FROM (EXPLAIN ESTIMATE SELECT sum(tenant) FROM ev WHERE id = 7);
```

```text
┌─tenant_is_cheap─┐
│               1 │
└─────────────────┘
┌─id_reads_everything─┐
│                   1 │
└─────────────────────┘
```

The second key column helps little when the first one has many values.

</details>

## 2. 🟡 An index for rare errors

**Task:** Add an index so that a search for rare errors that happened in a short period reads less than 5% of the rows.

**Expected result:**

```text
┌─reads_under_5_percent─┐
│                     1 │
└───────────────────────┘
```

<details><summary>Hint</summary>

`set` or `minmax` on the code, then `MATERIALIZE INDEX`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE app (id UInt64, code UInt16) ENGINE = MergeTree ORDER BY id;
INSERT INTO app SELECT number, if(number BETWEEN 700000 AND 700200, 503, 200) FROM numbers(1000000);

ALTER TABLE app ADD INDEX code_set code TYPE set(10) GRANULARITY 1;
ALTER TABLE app MATERIALIZE INDEX code_set SETTINGS mutations_sync = 2;

SELECT sum(rows) < 50000 AS reads_under_5_percent
FROM (EXPLAIN ESTIMATE SELECT sum(id) FROM app WHERE code = 503);
```

```text
┌─reads_under_5_percent─┐
│                     1 │
└───────────────────────┘
```

The index worked because the errors are contiguous in sorting key order.

</details>

## 3. 🔴 A cheap distinct count

**Task:** Compare the memory of an exact and an approximate distinct count.

**Expected result:**

```text
┌─exact_needs_10x_more─┐
│                    1 │
└──────────────────────┘
```

<details><summary>Hint</summary>

`uniqExact` versus `uniq`, `memory_usage` from `query_log`.

</details>

<details><summary>Solution</summary>

```sql
SELECT uniqExact(number) FROM numbers(5000000) FORMAT Null SETTINGS log_comment = 'exact';
SELECT uniq(number) FROM numbers(5000000) FORMAT Null SETTINGS log_comment = 'approx';
SYSTEM FLUSH LOGS;

SELECT maxIf(memory_usage, log_comment = 'exact')
       > 10 * maxIf(memory_usage, log_comment = 'approx') AS exact_needs_10x_more
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = currentDatabase()
  AND log_comment IN ('exact', 'approx') AND event_time > now() - INTERVAL 1 MINUTE;
```

```text
┌─exact_needs_10x_more─┐
│                    1 │
└──────────────────────┘
```

`uniq` is off by a fraction of a percent, but its memory barely grows with the number of values.

</details>
