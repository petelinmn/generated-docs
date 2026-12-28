---
title: "Exercises: joins and the optimizer"
lang: en
track: databases-internals
kind: module
doc: exercises
slug: 09-joins-and-optimizer
part: 2
tags: [joins, hash-join, merge-join, nested-loop, query-optimizer, cardinality-estimation, statistics, join-order, dynamic-programming, extended-statistics]
status: draft
updated: 2026-12-28
---

# Exercises: joins and the optimizer

🌐 [Русский](exercises.ru.md) · **English**

Analysis and database tasks; answers are under spoilers.

## 1. Left join

What has to change in the hash join to make it a left join: left rows without a match stay, with `NULL` in place of the right part?

<details><summary>Hint</summary>

What happens in the probe phase if the key is not in the hash table?

</details>

<details><summary>Solution</summary>

In the probe phase: if there are no matches, the left row is still emitted, padded with `NULL`. Every left row has at least one output row.

</details>

## 2. Your own estimates

In the chain from the section on join orders (level 2 of this module) the selectivity of `B–C` becomes 1/100,000. Which left-deep order is now the cheapest, and what does `CBDEA` cost?

<details><summary>Hint</summary>

Compute the size of `B ⋈ C`, then of `A ⋈ B ⋈ C`.

</details>

<details><summary>Solution</summary>

The cheapest are `BCADE` and `CBADE`, `C_out` = 450.5 (steps: 50 → 0.5 → 200 → 200): the pair `B ⋈ C` of 50 rows is best joined first. `CBDEA` costs 40,250 (50 → 20,000 → 20,000 → 200).

</details>

## 3. An estimation error

Create a table where two columns are related (for example `month` and `quarter`) and show the estimation error for `WHERE month = 2 AND quarter = 1`, then fix it.

<details><summary>Hint</summary>

`CREATE STATISTICS … (dependencies)`.

</details>

<details><summary>Solution</summary>

Before: the estimate ≈ `N/12 × 1/4`; after `CREATE STATISTICS` and `ANALYZE`: ≈ `N/12`, like the fact.

</details>

## 4. Algorithm for the condition

For a query joining on the inequality `a.x < b.y`, which algorithm will not do and why?

<details><summary>Hint</summary>

Hash uses key equality.

</details>

<details><summary>Solution</summary>

Hash join will not do: a hash table finds only equal keys. Nested loop remains (possibly with an index) and, for some range conditions, merge.

</details>
