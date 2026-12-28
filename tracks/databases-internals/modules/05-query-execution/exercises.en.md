---
title: "Exercises: query execution"
lang: en
track: databases-internals
kind: module
doc: exercises
slug: 05-query-execution
part: 1
tags: [query-execution, volcano-model, iterator-model, explain, operators, cost-model, vectorized-execution, pipeline-breaker, query-plan]
status: draft
updated: 2026-12-28
---

# Exercises: query execution

🌐 [Русский](exercises.ru.md) · **English**

Design, calculation and database tasks; answers are under spoilers.

## 1. A Distinct operator

How does a `Distinct` operator that returns each row once work in the iterator model? Is it blocking or not?

<details><summary>Hint</summary>

A set of already seen rows is enough.

</details>

<details><summary>Solution</summary>

On every `next()` the operator pulls rows from the child until it gets one that is not in the set of rows already returned, adds it to the set and returns it. Not blocking (streaming): it returns a row at once but keeps a set that grows.

</details>

## 2. Merge join

Describe the `MergeJoin` algorithm for two sorted inputs. What are the input requirements?

<details><summary>Hint</summary>

Two pointers, as in merging.

</details>

<details><summary>Solution</summary>

Advance the smaller key; on equality emit pairs. Inputs must be sorted by the join key — an index or `Sort` provides them.

</details>

## 3. Cost by hand

For a table of 2000 pages and 500,000 rows compute the `Seq Scan` cost with two conditions in `WHERE`.

<details><summary>Hint</summary>

Each condition adds `cpu_operator_cost` per row.

</details>

<details><summary>Solution</summary>

2000 × 1.0 + 500,000 × 0.01 + 2 × 500,000 × 0.0025 = 2000 + 5000 + 2500 = 9500.

</details>

## 4. Early stop

Come up with a query where `Limit` does not speed anything up and check `EXPLAIN (ANALYZE)`.

<details><summary>Hint</summary>

Which operators are blocking?

</details>

<details><summary>Solution</summary>

`SELECT country_id, count(*) FROM users GROUP BY country_id LIMIT 3`: `HashAggregate` reads all rows before the first group, so `Limit` does not cut the work.

</details>
