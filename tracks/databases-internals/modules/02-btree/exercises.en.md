---
title: "Exercises: b-trees"
lang: en
track: databases-internals
kind: module
doc: exercises
slug: 02-btree
part: 1
tags: [btree, b-plus-tree, index, page-split, leaf-density, deduplication, amcheck, fan-out, uuid-keys]
status: draft
updated: 2026-12-28
---

# Exercises: b-trees

🌐 [Русский](exercises.ru.md) · **English**

Calculation tasks and checks in a database; answers are under spoilers.

## 1. Tree height

How many levels does a B-tree need for 50 million keys at fan-out 250? And for 20 billion?

<details><summary>Hint</summary>

The height is `ceil(log_fanout(n))`.

</details>

<details><summary>Solution</summary>

For 50 million: `250³ ≈ 15.6·10⁶ < 50·10⁶ ≤ 250⁴`, 4 levels; for 20 billion: `250⁴ ≈ 3.9·10⁹ < 20·10⁹ ≤ 250⁵`, 5 levels. Data grew 400-fold and there is one more level.

</details>

## 2. Deletion without rebalancing

Key 6 is deleted from the tree of the picture in the basics without rebalancing. What changes and what do a search for 6 and the range 5–10 return?

<details><summary>Hint</summary>

Do the root separators need to change?

</details>

<details><summary>Solution</summary>

The search goes down to the leaf `5 6 7` and removes the key with its value: `5 7` remains. The separators do not change. A search for 6 finds nothing, the range 5–10 returns 5, 7, 10. Leaves may become half empty; real database systems leave the cleanup for later (`VACUUM` in PostgreSQL).

</details>

## 3. An index with duplicates

Create a table of 100,000 rows with 10 distinct values, two indexes with `deduplicate_items = on` and `off`, and compare sizes.

<details><summary>Hint</summary>

`WITH (deduplicate_items = off)`.

</details>

<details><summary>Solution</summary>

The deduplicated index is several times smaller (in the module example — 1440 kB against 4416 kB). Verify exact numbers by running.

</details>

## 4. Index diagnostics

How to check that an index on a random key is fragmented and how to fix it?

<details><summary>Hint</summary>

`pgstatindex`.

</details>

<details><summary>Solution</summary>

`SELECT avg_leaf_density, leaf_fragmentation FROM pgstatindex('idx')`; low density and high fragmentation call for `REINDEX CONCURRENTLY idx`.

</details>
