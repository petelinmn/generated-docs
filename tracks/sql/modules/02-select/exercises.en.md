---
title: "Exercises: sELECT"
lang: en
track: sql
kind: module
doc: exercises
slug: 02-select
part: 1
tags: [select, where, order-by, limit, offset, keyset-pagination, distinct, like, expressions, sql]
status: draft
updated: 2026-12-15
---

# Exercises: sELECT

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Filter

Select names of products costing more than 30 and less than 100, not in the `display` category, by ascending price.

<details><summary>Hint</summary>

`BETWEEN`/`AND`, `<>`.

</details>

<details><summary>Solution</summary>

`SELECT name FROM products WHERE price > 30 AND price < 100 AND category <> 'display' ORDER BY price;`

</details>

## 2. NULL

Show products without stock data and put them at the end of a list by stock.

<details><summary>Hint</summary>

`NULLS LAST`.

</details>

<details><summary>Solution</summary>

`SELECT name, stock FROM products ORDER BY stock DESC NULLS LAST;`; products with `stock IS NULL` are `USB hub`, `Laptop stand`.

</details>

## 3. Pagination

Write a keyset query for a page of 3 products after `id = 6`.

<details><summary>Hint</summary>

`WHERE id > ...`.

</details>

<details><summary>Solution</summary>

`SELECT id, name FROM products WHERE id > 6 ORDER BY id LIMIT 3;`

</details>

## 4. CASE

Split prices into `cheap` (<25), `mid` (<100), `premium`.

<details><summary>Hint</summary>

`CASE WHEN`.

</details>

<details><summary>Solution</summary>

`CASE WHEN price < 25 THEN 'cheap' WHEN price < 100 THEN 'mid' ELSE 'premium' END`.

</details>
