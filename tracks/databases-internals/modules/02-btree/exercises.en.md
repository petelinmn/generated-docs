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
updated: 2026-12-15
---

# Exercises: b-trees

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Tree height

How many levels does a B-tree need for 50 million keys at fan-out 250? And for 20 billion?

<details><summary>Hint</summary>

`ceil(log(n, fanout))`.

</details>

<details><summary>Solution</summary>

`math.ceil(math.log(50e6, 250))` = 4; `math.ceil(math.log(20e9, 250))` = 5. Data grew 400-fold and there is one more level.

</details>

## 2. Delete in the model

Add a `delete(key)` method to `BPlusTree` that removes a key from a leaf without rebalancing, and show that `search` no longer finds it and `range` skips it.

<details><summary>Hint</summary>

Find the leaf and remove the element from `keys` and `kids` by index.

</details>

<details><summary>Solution</summary>

`leaf, _ = self._find_leaf(key); i = leaf.keys.index(key); del leaf.keys[i]; del leaf.kids[i]`. Leaves may become half empty — real DBMSs leave that to `VACUUM`.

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
