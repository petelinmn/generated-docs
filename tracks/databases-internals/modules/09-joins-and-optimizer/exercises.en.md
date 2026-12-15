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
updated: 2026-12-15
---

# Exercises: joins and the optimizer

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Left join in the model

Add a left join mode to `hash_join`: left rows without a match must stay (with `None` in place of the right part).

<details><summary>Hint</summary>

If `table.get(key)` is empty, add a row with `None`.

</details>

<details><summary>Solution</summary>

`matches = table.get(r[rk])`; `out += [r + s for s in matches] if matches else [r + (None,) * len(S[0])]` — every left row has at least one output row.

</details>

## 2. Your own estimates

Change the selectivities in `sel` so that the best join order becomes `CBDEA`. Check `best_plan`.

<details><summary>Hint</summary>

Make the `B–C` join very selective.

</details>

<details><summary>Solution</summary>

For example `sel[("B", "C")] = 1 / 100000`: the pair `B ⋈ C` gives a small result and is best joined first; `best_plan` will show which tree became the best.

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
