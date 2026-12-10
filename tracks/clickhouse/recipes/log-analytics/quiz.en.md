---
title: "Quiz: log analytics"
lang: en
track: clickhouse
kind: recipe
doc: quiz
slug: log-analytics
part: 2
tags: [clickhouse, log-analytics]
status: draft
updated: 2026-12-10
---

# Quiz: log analytics

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first. Label: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Queries almost always read "errors of service X in the last hour". Which sorting key is better?

- A) `ORDER BY ts`
- B) `ORDER BY (service, ts)`
- C) `ORDER BY (ts, service)`
- D) `ORDER BY message`

<details><summary>Answer</summary>

**B.** The low-cardinality filter field first, then time: the primary index narrows reading to one service's range and interval.
→ [Basics](basics.en.md#table)

</details>

## 2. 🟢 How do you delete logs older than 30 days?

- A) A scheduled `DELETE FROM logs WHERE ts < now() - INTERVAL 30 DAY`
- B) `TTL toDateTime(ts) + INTERVAL 30 DAY` or `DROP PARTITION`
- C) `TRUNCATE TABLE` once a month
- D) You cannot, ClickHouse does not delete data

<details><summary>Answer</summary>

**B.** TTL deletes rows during merges, and `DROP PARTITION` removes a whole day instantly. A row-by-row `DELETE` is expensive, and `TRUNCATE` deletes everything.
→ [Basics](basics.en.md#storage)

</details>

## 3. 🟢 Which partitioning should logs with a 30-day retention use?

- A) By hour
- B) By service
- C) By day
- D) By `status`

<details><summary>Answer</summary>

**C.** About 30 partitions, and old days are dropped whole. Partitions by hour or by service multiply parts and slow down inserts and merges.
→ [Basics](basics.en.md#common-mistakes)

</details>

## 4. 🟢 Why look at `quantile(0.95)(ms)` for response time rather than `avg(ms)`?

<details><summary>Answer</summary>

The average blurs rare slow requests, while the 95th percentile shows the "tail" that users feel. In the example, p95 for `orders` is 936 ms against the usual 20–70 ms.
→ [Basics](basics.en.md#where-it-hurts)

</details>

## 5. 🟡 You created a materialized view for a per-minute summary, but the summary table only has data from after its creation. Why?

- A) The view is broken
- B) The view processes only new inserts; history has to be moved with `INSERT ... SELECT`
- C) You need to run `OPTIMIZE`
- D) You need to restart the server

<details><summary>Answer</summary>

**B.** A materialized view is a trigger on inserts into the source table.
→ [Advanced](advanced.en.md#summary-table-for-dashboards)

</details>

## 6. 🟡 What does `CODEC(Delta, ZSTD(1))` do for a time column?

- A) Encrypts the values
- B) Stores the difference between neighboring values and compresses it with ZSTD
- C) Rounds the time to seconds
- D) Removes duplicates

<details><summary>Answer</summary>

**B.** Neighboring timestamps are nearly identical, the differences are small and uniform — ZSTD compresses them many times better than the original numbers.
→ [Advanced](advanced.en.md#production-table)

</details>

## 7. 🟡 Which conditions can use a `text` index on `message`? (several correct)

- A) `hasToken(message, 'timeout')`
- B) `hasAllTokens(message, ['not', 'found'])`
- C) `length(message) > 100`
- D) `message = 'ok'`

<details><summary>Answer</summary>

**A, B and D.** The index stores words and can check whether they are present, including for exact equality. It knows nothing about string length.
→ [Advanced](advanced.en.md#index-for-text-search)

</details>

## 8. 🟡 `GROUP BY context.region` on a `JSON` column fails with an error about `Dynamic`. How do you fix it?

<details><summary>Answer</summary>

Cast the path to a concrete type: `GROUP BY context.region::String`. `JSON` paths have the `Dynamic` type, and the server does not allow grouping by it without a cast.
→ [Advanced](advanced.en.md#context-in-json)

</details>

## 9. 🟡 How do you keep `info` for 7 days and the other levels for 30?

- A) Two tables
- B) `TTL ts + INTERVAL 7 DAY DELETE WHERE level = 'info', ts + INTERVAL 30 DAY`
- C) `PARTITION BY level`
- D) `ALTER TABLE DELETE` once a week

<details><summary>Answer</summary>

**B.** There can be several TTL rules, each with its own condition.
→ [Advanced](advanced.en.md#different-retention-periods)

</details>

## 10. 🔴 Half a year of archived logs is loaded with a single `INSERT ... SELECT` into a table with `PARTITION BY toDate(ts)`. What happens?

- A) Everything loads
- B) A `TOO_MANY_PARTS` error: the block touches more than 100 partitions
- C) The server splits the insert into monthly parts itself
- D) The data is written into a single partition

<details><summary>Answer</summary>

**B.** The `max_partitions_per_insert_block` limit is 100. An archive is loaded in chunks by day or week.
→ [Expert](expert.en.md#2-loading-half-a-year-of-archive-in-one-query)

</details>

## 11. 🔴 A "yesterday's errors" report for the New York office does not match the chart. The table stores `DateTime64(3, 'UTC')`, and the report groups by `toDate(ts)`. What is wrong?

<details><summary>Answer</summary>

`toDate(ts)` computes the date in UTC, while a day in New York is shifted by 5 hours. You need `toDate(ts, 'America/New_York')`.
→ [Expert](expert.en.md#1-days-in-another-time-zone)

</details>
