---
title: "Exercises: set operations and conditional expressions"
lang: en
track: sql
kind: module
doc: exercises
slug: 09-set-operations-and-conditionals
part: 2
tags: [union, intersect, except, case, coalesce, nullif, set-operations, conditional-expressions, null]
status: draft
updated: 2026-12-15
---

# Exercises: set operations and conditional expressions

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Merge without duplicates

List all values from `a` and `b` once each.

<details><summary>Hint</summary>

`UNION`.

</details>

<details><summary>Solution</summary>

`SELECT v FROM a UNION SELECT v FROM b ORDER BY v;`

</details>

## 2. Difference without NOT IN

Find values of `a` absent from `b`, safe for `NULL`.

<details><summary>Hint</summary>

`EXCEPT` or `NOT EXISTS`.

</details>

<details><summary>Solution</summary>

`SELECT v FROM a EXCEPT SELECT v FROM b;`

</details>

## 3. Order categories

Assign orders a category `free` (total=0), `small` (<50), `big`, accounting for `NULL` in `total`.

<details><summary>Hint</summary>

The first branch is `total IS NULL`.

</details>

<details><summary>Solution</summary>

`CASE WHEN total IS NULL THEN 'unknown' WHEN total = 0 THEN 'free' WHEN total < 50 THEN 'small' ELSE 'big' END`

</details>

## 4. Safe division

Compute `discount / total` share without failing on zero `total`, and substitute 0 for `NULL`.

<details><summary>Hint</summary>

`COALESCE(discount / NULLIF(total, 0), 0)`.

</details>

<details><summary>Solution</summary>

`SELECT id, COALESCE(discount / NULLIF(total, 0), 0) AS share FROM orders;`

</details>
