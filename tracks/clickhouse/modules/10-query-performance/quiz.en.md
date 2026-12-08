---
title: "Quiz: query performance"
lang: en
track: clickhouse
kind: module
doc: quiz
slug: 10-query-performance
part: 3
tags: [clickhouse, query-performance, explain, query-log, skipping-index, bloom-filter, prewhere]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Quiz: query performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where do you see how many bytes an executed query read?

a) `system.parts`
b) `system.query_log`
c) `EXPLAIN`

<details><summary>Answer</summary>

**b.** `EXPLAIN` does not run the query and `system.parts` describes parts.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the code print (a granule is 8192 rows)?

```sql
CREATE TABLE q (id UInt64, flag UInt8, INDEX flag_mm flag TYPE minmax GRANULARITY 1)
ENGINE = MergeTree ORDER BY id;
INSERT INTO q SELECT number, number < 8192 FROM numbers(1000000);
SELECT sum(rows) AS rows_to_read FROM (EXPLAIN ESTIMATE SELECT sum(id) FROM q WHERE flag = 1);
```

<details><summary>Answer</summary>

`8192`: all rows with `flag = 1` are in the first granule, and `minmax` drops the rest.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `PREWHERE` do?

a) фильтрует после агрегации / filters after aggregation
b) читает колонки условия первыми / reads condition columns first
c) строит индекс / builds an index

<details><summary>Answer</summary>

**b.** `HAVING` filters after aggregation.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which index suits a `request_id = …` lookup over random values?

a) `minmax`
b) `set(100)`
c) `bloom_filter`

<details><summary>Answer</summary>

**c.** The minimum and maximum of random values cover everything, and a block has more than 100 of them.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is needed after `ADD INDEX` for old data?

a) `OPTIMIZE`
b) `MATERIALIZE INDEX`
c) ничего / nothing

<details><summary>Answer</summary>

**b.** Otherwise only new and re-merged parts have it.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What reduces `GROUP BY` memory? (several)

a) меньше ключей группировки / fewer grouping keys
b) сброс на диск / spilling to disk
c) `uniq` вместо `uniqExact` / `uniq` instead of `uniqExact`
d) больше потоков / more threads

<details><summary>Answer</summary>

**a, b, c.** More threads usually raise memory: each has its own hash table.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the problem: `ORDER BY (service, ts)`, a dashboard filters only by `ts` over the last hour.

<details><summary>Answer</summary>

The filter is not on a key prefix: filtering by `ts` is weak, especially with many services. A time partition, an `ORDER BY ts` projection or a different key would help.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 A `set(100)` index on `country` was added and nothing got faster. Why?

<details><summary>Answer</summary>

Countries are shuffled and the sought one occurs in almost every block, so nothing is dropped. A different order is needed (key or projection).
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 A query is fast the first time after a change and "even faster" the second. How do you compare two variants honestly?

<details><summary>Answer</summary>

Run each several times, turn the result and condition caches off, compare `read_bytes` and memory from `query_log`, not just time; use `clickhouse-benchmark`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: a `trace_id` lookup in a log table (50 billion rows, `ORDER BY (service, ts)`) takes minutes. What do you propose?

<details><summary>Key points of a good answer</summary>

- Measure how many granules are read now.
- A `bloom_filter` on `trace_id`: the rows of one trace are clustered in time, so filtering will be good.
- Or a projection / separate `trace_id → (service, ts)` table and a range query.
- Restrict the query by time (partitions).
- Compare space, insert cost and actual filtering.

→ [Expert](expert.en.md)

</details>
