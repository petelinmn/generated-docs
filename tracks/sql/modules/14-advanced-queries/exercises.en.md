---
title: "Exercises: advanced queries"
lang: en
track: sql
kind: module
doc: exercises
slug: 14-advanced-queries
part: 3
tags: [gaps-and-islands, top-n-per-group, pivot, sessionization, deduplication, recursive-cte, window-functions, json-aggregation, percentile, generate-series]
status: draft
updated: 2026-12-15
---

# Exercises: advanced queries

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. A streak

Find each user's longest login streak.

<details><summary>Hint</summary>

Series + `max` per group.

</details>

<details><summary>Solution</summary>

`WITH s AS (...gaps and islands...) SELECT user_id, max(days) FROM s GROUP BY user_id;` (for the example data: 3 for user 1 and 2 for user 2).

</details>

## 2. Top-N

Show the cheapest product in each category.

<details><summary>Hint</summary>

`DISTINCT ON` or `row_number()` by price ascending.

</details>

<details><summary>Solution</summary>

`SELECT DISTINCT ON (category) category, name, price FROM products ORDER BY category, price;`

</details>

## 3. Pivot

Build a "region × quarter" table with a region total and zeros instead of gaps.

<details><summary>Hint</summary>

`coalesce(sum(...) FILTER (...), 0)`.

</details>

<details><summary>Solution</summary>

`SELECT region, coalesce(sum(amount) FILTER (WHERE quarter=1),0) q1, ..., sum(amount) total FROM sales GROUP BY region;`

</details>

## 4. Delete duplicates

Delete duplicate emails keeping the earliest record and add protection against repeats.

<details><summary>Hint</summary>

`rn > 1` by `created ASC`, then a unique index.

</details>

<details><summary>Solution</summary>

`DELETE ... WHERE id IN (SELECT id FROM (SELECT id, row_number() OVER (PARTITION BY email ORDER BY created) rn FROM dups) s WHERE rn > 1); CREATE UNIQUE INDEX ON dups (email);`

</details>
