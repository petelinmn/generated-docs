---
title: "Exercises: aggregation"
lang: en
track: sql
kind: module
doc: exercises
slug: 04-aggregation
part: 1
tags: [aggregation, group-by, having, filter, distinct, grouping-sets, rollup, cube, string-agg, percentile]
status: draft
updated: 2026-12-15
---

# Exercises: aggregation

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Groups

Count the number of sales and revenue (`qty*price`) per product.

<details><summary>Hint</summary>

`GROUP BY product`.

</details>

<details><summary>Solution</summary>

`SELECT product, count(*), sum(qty*price) FROM sales GROUP BY product ORDER BY 1;`

</details>

## 2. HAVING

Keep only regions with more than 20 units sold.

<details><summary>Hint</summary>

`sum(qty)`.

</details>

<details><summary>Solution</summary>

`... GROUP BY region HAVING sum(qty) > 20;` — `south` (25).

</details>

## 3. Pivot

Build a "region × product" table with quantities in the columns `pen`, `book`, `lamp`.

<details><summary>Hint</summary>

Three `FILTER`s.

</details>

<details><summary>Solution</summary>

`sum(qty) FILTER (WHERE product='pen') AS pen, ...` with `GROUP BY region`.

</details>

## 4. Totals

Add a grand total to revenue by region.

<details><summary>Hint</summary>

`ROLLUP`.

</details>

<details><summary>Solution</summary>

`SELECT COALESCE(region,'ALL'), sum(qty*price) FROM sales GROUP BY ROLLUP (region);`

</details>
