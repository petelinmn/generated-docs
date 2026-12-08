---
title: "Exercises: materialized views and projections"
lang: en
track: clickhouse
kind: module
doc: exercises
slug: 06-materialized-views-and-projections
part: 2
tags: [clickhouse, materialized-view, projections, aggregatingmergetree, pre-aggregation, backfill]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Exercises: materialized views and projections

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 An error counter

**Task:** There is a table `logs (ts DateTime, level String)`. Build a view that keeps the number of errors per day and check it with two inserts.

**Expected result:**

```text
┌────────day─┬─errors─┐
│ 2026-12-08 │      2 │
│ 2026-12-09 │      1 │
└────────────┴────────┘
```

<details><summary>Hint</summary>

`WHERE level = 'error'` inside the view and `SummingMergeTree` as the target.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE logs (ts DateTime('UTC'), level LowCardinality(String))
ENGINE = MergeTree ORDER BY ts;
CREATE TABLE errors (day Date, n UInt64) ENGINE = SummingMergeTree ORDER BY day;
CREATE MATERIALIZED VIEW errors_mv TO errors AS
SELECT toDate(ts) AS day, count() AS n FROM logs WHERE level = 'error' GROUP BY day;

INSERT INTO logs VALUES ('2026-12-08 10:00:00', 'error'), ('2026-12-08 10:01:00', 'info');
INSERT INTO logs VALUES ('2026-12-08 11:00:00', 'error'), ('2026-12-09 09:00:00', 'error');

SELECT day, sum(n) AS errors FROM errors GROUP BY day ORDER BY day;
```

```text
┌────────day─┬─errors─┐
│ 2026-12-08 │      2 │
│ 2026-12-09 │      1 │
└────────────┴────────┘
```

The filter in the view shrinks the target: informational rows never reach it.

</details>

## 2. 🟡 An undistorted average

**Task:** Build a pre-aggregate of the average response time per site that stays correct for inserts of different sizes.

**Expected result:**

```text
┌─site─┬─average─┐
│ shop │    32.5 │
└──────┴─────────┘
```

<details><summary>Hint</summary>

`AggregateFunction(avg, UInt32)`, `avgState` on write and `avgMerge` on read.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE requests (site String, ms UInt32) ENGINE = MergeTree ORDER BY site;
CREATE TABLE latency (site String, ms AggregateFunction(avg, UInt32))
ENGINE = AggregatingMergeTree ORDER BY site;
CREATE MATERIALIZED VIEW latency_mv TO latency AS
SELECT site, avgState(ms) AS ms FROM requests GROUP BY site;

INSERT INTO requests VALUES ('shop', 100);
INSERT INTO requests VALUES ('shop', 10), ('shop', 10), ('shop', 10);

SELECT site, avgMerge(ms) AS average FROM latency GROUP BY site;
```

```text
┌─site─┬─average─┐
│ shop │    32.5 │
└──────┴─────────┘
```

The correct average is 32.5. Averaging the averages of the two inserts would give 55.

</details>

## 3. 🔴 A projection for a filter

**Task:** An events table is sorted by `id` but searched by `user_id`. Add a projection and confirm with `EXPLAIN ESTIMATE` that a user lookup reads less than a tenth of the rows.

**Expected result:**

```text
┌─reads_less_than_a_tenth─┐
│                       1 │
└─────────────────────────┘
```

<details><summary>Hint</summary>

Do not forget `MATERIALIZE PROJECTION … SETTINGS mutations_sync = 2`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE ev (id UInt64, user_id UInt32) ENGINE = MergeTree ORDER BY id;
INSERT INTO ev SELECT number, cityHash64(number) % 10000 FROM numbers(1000000);

ALTER TABLE ev ADD PROJECTION by_user (SELECT * ORDER BY user_id);
ALTER TABLE ev MATERIALIZE PROJECTION by_user SETTINGS mutations_sync = 2;

SELECT sum(rows) < 100000 AS reads_less_than_a_tenth
FROM (EXPLAIN ESTIMATE SELECT count(id) FROM ev WHERE user_id = 42);
```

```text
┌─reads_less_than_a_tenth─┐
│                       1 │
└─────────────────────────┘
```

Without the projection the query would read the whole million: `user_id` is not in the table key.

</details>
