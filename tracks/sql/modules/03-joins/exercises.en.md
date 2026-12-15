---
title: "Exercises: joins"
lang: en
track: sql
kind: module
doc: exercises
slug: 03-joins
part: 1
tags: [join, inner-join, left-join, outer-join, cross-join, self-join, semi-join, anti-join, exists, sql]
status: draft
updated: 2026-12-15
---

# Exercises: joins

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. LEFT JOIN

List all customers and their order totals (0 for those without).

<details><summary>Hint</summary>

`COALESCE`, `GROUP BY`.

</details>

<details><summary>Solution</summary>

`SELECT c.name, COALESCE(sum(o.total),0) FROM customers c LEFT JOIN orders o ON o.customer_id=c.id GROUP BY c.name;`

</details>

## 2. ON and WHERE

List all customers and their orders over 50, keeping customers without such orders.

<details><summary>Hint</summary>

The condition in `ON`.

</details>

<details><summary>Solution</summary>

`... LEFT JOIN orders o ON o.customer_id=c.id AND o.total > 50`

</details>

## 3. Anti-join

Find orders without a customer.

<details><summary>Hint</summary>

`customer_id IS NULL` or `NOT EXISTS`.

</details>

<details><summary>Solution</summary>

`SELECT id FROM orders o WHERE NOT EXISTS (SELECT 1 FROM customers c WHERE c.id=o.customer_id);` — order 13.

</details>

## 4. Hierarchy

List employees who have subordinates.

<details><summary>Hint</summary>

Self join or `EXISTS`.

</details>

<details><summary>Solution</summary>

`SELECT name FROM employees m WHERE EXISTS (SELECT 1 FROM employees e WHERE e.manager_id=m.id);` — Ivan, Olga.

</details>
