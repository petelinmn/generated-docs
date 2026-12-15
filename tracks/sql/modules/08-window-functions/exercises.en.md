---
title: "Exercises: window functions"
lang: en
track: sql
kind: module
doc: exercises
slug: 08-window-functions
part: 2
tags: [window-functions, over, partition-by, rank, lag, lead, frame, running-total, row-number]
status: draft
updated: 2026-12-15
---

# Exercises: window functions

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Sales rank

Number sales within each region by amount descending without gaps on ties.

<details><summary>Hint</summary>

`dense_rank()`.

</details>

<details><summary>Solution</summary>

`SELECT id, region, amount, dense_rank() OVER (PARTITION BY region ORDER BY amount DESC) FROM sales;`

</details>

## 2. Running total per region

For each sale show the cumulative sum within the region by date.

<details><summary>Hint</summary>

`PARTITION BY region ORDER BY day, id ROWS UNBOUNDED PRECEDING`.

</details>

<details><summary>Solution</summary>

`SELECT id, region, day, sum(amount) OVER (PARTITION BY region ORDER BY day, id ROWS UNBOUNDED PRECEDING) FROM sales;`

</details>

## 3. Growth over the previous day

Show the change in amount versus the region's previous sale.

<details><summary>Hint</summary>

`lag` with `PARTITION BY`.

</details>

<details><summary>Solution</summary>

`SELECT id, region, amount - lag(amount) OVER (PARTITION BY region ORDER BY day) AS diff FROM sales;`

</details>

## 4. Biggest sale of a region

Show the single biggest sale of each region in two ways.

<details><summary>Hint</summary>

`DISTINCT ON` and `row_number()`.

</details>

<details><summary>Solution</summary>

`SELECT DISTINCT ON (region) * FROM sales ORDER BY region, amount DESC, id;` and `SELECT * FROM (SELECT *, row_number() OVER (PARTITION BY region ORDER BY amount DESC, id) rn FROM sales) s WHERE rn = 1;`

</details>
