---
title: "Quiz: aggregation"
lang: en
track: sql
kind: module
doc: quiz
slug: 04-aggregation
part: 1
tags: [aggregation, group-by, having, filter, distinct, grouping-sets, rollup, cube, string-agg, percentile]
status: draft
updated: 2026-12-15
---

# Quiz: aggregation

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `count(*)` count?

- A) non-empty values
- B) all rows
- C) unique values
- D) columns

<details><summary>Answer</summary>

**B.** 8 rows in the example.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `HAVING` filter?

- A) rows before grouping
- B) columns
- C) tables
- D) groups after aggregation

<details><summary>Answer</summary>

**D.** By an aggregate's value.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is needed to select a column next to an aggregate?

- A) include it in `GROUP BY`
- B) nothing
- C) `DISTINCT`
- D) `LIMIT`

<details><summary>Answer</summary>

**A.** Otherwise an error.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How to count distinct products?

- A) `count(product)`
- B) `sum(product)`
- C) `count(DISTINCT product)`
- D) `distinct(product)`

<details><summary>Answer</summary>

**C.** The result is 3.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 Does `sum` skip `NULL` values?

- A) no
- B) yes
- C) only `avg`
- D) an error

<details><summary>Answer</summary>

**B.** All aggregates except `count(*)`.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What does `sum(x)` return without `GROUP BY` over an empty set?

- A) zero rows
- B) 0
- C) one row with `NULL`
- D) an error

<details><summary>Answer</summary>

**C.** Verified.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is `FILTER (WHERE ...)` for?

- A) a conditional aggregate
- B) sorting
- C) a join
- D) an index

<details><summary>Answer</summary>

**A.** Pivot tables.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How to tell a total `NULL` in `ROLLUP`?

- A) by order
- B) by type
- C) by length
- D) with `GROUPING()`

<details><summary>Answer</summary>

**D.** 1 = aggregated column.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What does `CUBE (a, b)` do?

- A) only `a`
- B) all grouping combinations
- C) sorts
- D) joins

<details><summary>Answer</summary>

**B.** 14 rows in the example.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What is the median of 8 values?

- A) the arithmetic mean of all
- B) the maximum
- C) the mean of the two central ones (`percentile_cont`)
- D) the minimum

<details><summary>Answer</summary>

**C.** 3.5 in the example.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 Which plan is used for `ROLLUP`?

- A) Seq Scan
- B) Index Scan
- C) Hash Join
- D) `MixedAggregate`/`GroupAggregate`

<details><summary>Answer</summary>

**D.** Several levels in one pass.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 Can a column be selected without an aggregate when grouping by PK?

- A) yes, it functionally depends on the key
- B) never
- C) only for `text`
- D) only in `HAVING`

<details><summary>Answer</summary>

**A.** PostgreSQL knows the dependency.
→ [Expert](expert.en.md)

</details>
