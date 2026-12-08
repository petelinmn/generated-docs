---
title: "Quiz: queries and aggregations"
lang: en
track: clickhouse
kind: module
doc: quiz
slug: 04-queries-and-aggregations
part: 1
tags: [clickhouse, aggregations, combinators, window-functions, arrays, funnel, approximate-algorithms]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Quiz: queries and aggregations

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How do you count purchases and all events in one query?

a) `countIf(event = 'buy'), count()`
b) двумя запросами с `WHERE` / two queries with `WHERE`
c) `count(event = 'buy'), count()`

<details><summary>Answer</summary>

**a.** `count(condition)` would count every row where the condition is not null, that is all of them.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the code print?

```sql
SELECT sumIf(number, number % 2 = 0) AS a, countIf(number > 2) AS b FROM numbers(5);
```

<details><summary>Answer</summary>

`6` and `2`: the even numbers 0 + 2 + 4, and 3 and 4 are greater than two.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `argMax(name, score)` return?

a) наибольшее имя / the largest name
b) имя из строки с наибольшим `score` / the name from the row with the largest `score`
c) наибольший `score` / the largest `score`

<details><summary>Answer</summary>

**b.** The first argument is what to return, the second what to choose by.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the code print?

```sql
SELECT count(), count(x), avg(x) FROM values('x Nullable(UInt8)', 2, NULL, 4);
```

<details><summary>Answer</summary>

`3`, `2`, `3`: `count()` counts rows, the others skip `NULL`.

→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which functions are approximate? Choose all.

a) `uniq`
b) `uniqExact`
c) `quantile`
d) `quantileExact`

<details><summary>Answer</summary>

**a, c.** The `Exact` functions are precise and need more memory.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the problem: monthly unique users are computed as the sum of daily `uniqExact` values.

<details><summary>Answer</summary>

Users who came on several days are counted several times. Count over the raw rows or merge `uniqState` with `uniqMerge`.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does `ORDER BY day WITH FILL` add?

a) пропущенные даты со значениями по умолчанию / missing dates with default values
b) значения `NULL` вместо нулей / `NULL` instead of zeros
c) итоговую строку / a totals row

<details><summary>Answer</summary>

**a.** The missing sort keys appear and the other columns get default values.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `lag(x)` return for the first row of a window when `x` is `UInt32`?

a) `NULL`
b) `0`
c) ошибку / an error

<details><summary>Answer</summary>

**b.** The type default.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is `uniqMerge` of two states not the sum of two `uniq` values?

<details><summary>Answer</summary>

States keep information about the values themselves, so shared values count once; finished numbers no longer carry it.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: a dashboard counts unique users over 5 billion rows per request and runs out of memory. What do you suggest?

<details><summary>Key points of a good answer</summary>

- Replace `uniqExact` with `uniqCombined` or `uniq`, agreeing on the error.
- Pre-aggregate `uniqState` per day in a [materialized view](../06-materialized-views-and-projections/overview.en.md).
- Narrow the read by filtering on the key and partitions.
- If exactness is required, allow spilling to disk and compute in the background rather than on click.

→ [Expert](expert.en.md)

</details>
