---
title: "Exercises: sQL dialects"
lang: en
track: sql
kind: module
doc: exercises
slug: 15-dialects
part: 3
tags: [sql-dialects, portability, postgresql, sql-server, sqlite, mysql, t-sql, standard-sql, null-ordering, upsert]
status: draft
updated: 2026-12-15
---

# Exercises: sQL dialects

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Porting a query

Rewrite `SELECT ... ORDER BY id LIMIT 10 OFFSET 20` for SQL Server.

<details><summary>Hint</summary>

`OFFSET … FETCH`.

</details>

<details><summary>Solution</summary>

`SELECT ... ORDER BY id OFFSET 20 ROWS FETCH NEXT 10 ROWS ONLY;`

</details>

## 2. NULL in sorting

Make the `NULL` order identical in PostgreSQL and SQL Server.

<details><summary>Hint</summary>

`CASE WHEN col IS NULL THEN 1 ELSE 0 END` as the first key.

</details>

<details><summary>Solution</summary>

`ORDER BY CASE WHEN v IS NULL THEN 1 ELSE 0 END, v` — `NULL` last everywhere.

</details>

## 3. Safe concatenation

Concatenate first and last name where the last name may be `NULL`, portably.

<details><summary>Hint</summary>

`COALESCE`.

</details>

<details><summary>Solution</summary>

`first || ' ' || COALESCE(last, '')` (PostgreSQL/SQLite) or `CONCAT(first, ' ', last)` (PostgreSQL/SQL Server).

</details>

## 4. A test on SQLite

Why don't tests on SQLite prove query correctness for PostgreSQL?

<details><summary>Hint</summary>

Typing, `NULL`, division by zero.

</details>

<details><summary>Solution</summary>

SQLite is dynamically typed, `1/0` gives `NULL`, many types and functions are missing; errors PostgreSQL would catch pass silently.

</details>
