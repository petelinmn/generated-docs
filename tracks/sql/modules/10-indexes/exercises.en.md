---
title: "Exercises: indexes"
lang: en
track: sql
kind: module
doc: exercises
slug: 10-indexes
part: 2
tags: [index, b-tree, composite-index, covering-index, partial-index, gin, brin, explain, selectivity]
status: draft
updated: 2026-12-15
---

# Exercises: indexes

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Speed up a lookup

The query `WHERE country = 'DE' AND age = 33` reads the whole table. Create an index and confirm with a plan.

<details><summary>Hint</summary>

A composite index, `EXPLAIN (ANALYZE)`.

</details>

<details><summary>Solution</summary>

`CREATE INDEX ON users (country, age);` then `EXPLAIN (ANALYZE, COSTS OFF) SELECT ...` — the plan shows `users_country_age_idx`.

</details>

## 2. Case-insensitive lookup

The search `WHERE lower(email) = ...` is slow. Fix it.

<details><summary>Hint</summary>

An expression index.

</details>

<details><summary>Solution</summary>

`CREATE INDEX ON users (lower(email));`

</details>

## 3. A rare subset

Inactive users (10%) are searched often. Build a compact index.

<details><summary>Hint</summary>

A partial index.

</details>

<details><summary>Solution</summary>

`CREATE INDEX ON users (id) WHERE NOT active;` and queries with `WHERE NOT active`.

</details>

## 4. Covering

The query `SELECT created, country WHERE created = ...` visits the table. Make it an `Index Only Scan`.

<details><summary>Hint</summary>

`INCLUDE`, then `VACUUM`.

</details>

<details><summary>Solution</summary>

`CREATE INDEX ON users (created) INCLUDE (country); VACUUM users;`

</details>
