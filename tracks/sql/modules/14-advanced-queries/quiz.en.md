---
title: "Quiz: advanced queries"
lang: en
track: sql
kind: module
doc: quiz
slug: 14-advanced-queries
part: 3
tags: [gaps-and-islands, top-n-per-group, pivot, sessionization, deduplication, recursive-cte, window-functions, json-aggregation, percentile, generate-series]
status: draft
updated: 2026-12-15
---

# Quiz: advanced queries

🌐 [Русский](quiz.ru.md) · **English**

> Answer yourself first, then open the answer. The icon shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How to get the top-2 in each category?

- A) `LIMIT 2`
- B) `GROUP BY` with `max`
- C) `row_number()` per category and the filter `rn <= 2`
- D) `DISTINCT`

<details><summary>Answer</summary>

**C.** Or `LATERAL ... LIMIT 2`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What builds a pivot in PostgreSQL?

- A) conditional aggregation with `FILTER`
- B) a `PIVOT` operator
- C) `UNION`
- D) `TRUNCATE`

<details><summary>Answer</summary>

**A.** There is no `PIVOT` operator.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does `row_number() ... rn > 1` give in deduplication?

- A) the newest records
- B) unique values
- C) all records
- D) the extra duplicates

<details><summary>Answer</summary>

**D.** We delete them.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How do `percentile_cont` and `percentile_disc` differ?

- A) no difference
- B) `cont` interpolates, `disc` takes an existing value
- C) `disc` is faster by an order of magnitude
- D) `cont` only for dates

<details><summary>Answer</summary>

**B.** 15 versus 10 in the example.
→ [Basics](basics.en.md)

</details>

## 5. 🟢 How to show days without events?

- A) `GROUP BY` days
- B) `DISTINCT`
- C) a `generate_series` calendar and `LEFT JOIN`
- D) `UNION ALL`

<details><summary>Answer</summary>

**C.** Otherwise empty days are not in the data.
→ [Basics](basics.en.md)

</details>

## 6. 🟡 What is constant within a series of consecutive days?

- A) the date itself
- B) date minus `row_number`
- C) row count
- D) a sum

<details><summary>Answer</summary>

**B.** It is the group key.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How are sessions numbered after `lag`?

- A) `rank()`
- B) `count(*)`
- C) `LIMIT`
- D) a running sum of start marks

<details><summary>Answer</summary>

**D.** `sum() OVER (ORDER BY ts)`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 When is `LATERAL` better than `row_number()` for top-N?

- A) there is an index and few groups
- B) always
- C) never
- D) if there is no `ORDER BY`

<details><summary>Answer</summary>

**A.** One indexed query per group.
→ [Advanced](advanced.en.md)

</details>

## 9. 🟡 What is dangerous in recursive traversal of a graph with a cycle?

- A) nothing
- B) it is too fast
- C) infinite recursion
- D) it deletes data

<details><summary>Answer</summary>

**C.** `CYCLE` or a path check is needed.
→ [Advanced](advanced.en.md)

</details>

## 10. 🟡 What does `LEFT JOIN` to a calendar do on a gap?

- A) skips the day
- B) keeps the day with `NULL`
- C) fails
- D) duplicates

<details><summary>Answer</summary>

**B.** Then `coalesce`.
→ [Advanced](advanced.en.md)

</details>

## 11. 🔴 Why did `jsonb_build_object` return `items` before `category`?

- A) a PostgreSQL bug
- B) because of alphabetical sort
- C) because of an index
- D) `jsonb` orders keys by length and value

<details><summary>Answer</summary>

**D.** `json` keeps insertion order.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What breaks the `date - row_number()` trick?

- A) several rows per day
- B) different users
- C) an index
- D) `NULL` in other columns

<details><summary>Answer</summary>

**A.** `DISTINCT` by day is needed.
→ [Expert](expert.en.md)

</details>
