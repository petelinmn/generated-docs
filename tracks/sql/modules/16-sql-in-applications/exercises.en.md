---
title: "Exercises: sQL in applications"
lang: en
track: sql
kind: module
doc: exercises
slug: 16-sql-in-applications
part: 3
tags: [sql-injection, parameterized-queries, prepared-statements, n-plus-one, migrations, connection-pooling, transactions, keyset-pagination, idempotency, orm]
status: draft
updated: 2026-12-15
---

# Exercises: sQL in applications

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Fix the injection

Rewrite `conn.execute(f"DELETE FROM users WHERE name = '{name}'")` safely.

<details><summary>Hint</summary>

A placeholder and a tuple of values.

</details>

<details><summary>Solution</summary>

`conn.execute("DELETE FROM users WHERE name = ?", (name,))`

</details>

## 2. Dynamic sorting

The user chooses the sort field in a form. How to build `ORDER BY` safely?

<details><summary>Hint</summary>

A dictionary of allowed values.

</details>

<details><summary>Solution</summary>

Map the input against a whitelist (`ALLOWED[order_by]`), reject everything else, and only then substitute the column name into the query text.

</details>

## 3. Remove N+1

A loop over orders runs a query for items on each. How to reduce the query count?

<details><summary>Hint</summary>

JOIN or `IN`.

</details>

<details><summary>Solution</summary>

One JOIN of `orders` with `order_items`, or two queries: the order list and `WHERE order_id IN (...)` for all items, then group in code.

</details>

## 4. A safe migration

You must add a `NOT NULL` column `status` to a large table without downtime. Describe the steps.

<details><summary>Hint</summary>

expand → backfill → contract.

</details>

<details><summary>Solution</summary>

1) `ADD COLUMN status text` (nullable); 2) the application writes `status`; 3) fill old rows in batches; 4) `SET NOT NULL` (or `CHECK … NOT VALID` and `VALIDATE` to shorten the lock).

</details>
