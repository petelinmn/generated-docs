---
title: "Exercises: query plans"
lang: en
track: sql
kind: module
doc: exercises
slug: 11-query-plans
part: 2
tags: [explain, query-plan, statistics, cost-model, hash-join, nested-loop, merge-join, analyze, work-mem, query-optimization]
status: draft
updated: 2026-12-15
---

# Exercises: query plans

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Read the plan

Run `EXPLAIN ANALYZE SELECT * FROM orders WHERE amount > 400` and say how much the estimate differs from the fact.

<details><summary>Hint</summary>

Compare `rows` and `actual rows`.

</details>

<details><summary>Solution</summary>

Estimate 21,991, fact 21,800 — a difference on the order of a percent; 78,200 rows discarded.

</details>

## 2. Measure a delete

Measure the plan of `DELETE FROM orders WHERE amount > 500` without losing data.

<details><summary>Hint</summary>

A transaction.

</details>

<details><summary>Solution</summary>

`BEGIN; EXPLAIN (ANALYZE) DELETE ...; ROLLBACK;`

</details>

## 3. Fix an estimate

The estimate for `WHERE a = 1 AND b = 1` is 100 times too low, the columns are dependent. What to do?

<details><summary>Hint</summary>

Extended statistics.

</details>

<details><summary>Solution</summary>

`CREATE STATISTICS s (dependencies) ON a, b FROM t; ANALYZE t;`

</details>

## 4. Get off the disk

The plan has `Sort Method: external merge Disk: 2608kB`. What to check and change?

<details><summary>Hint</summary>

`work_mem`, whether a sort is needed at all.

</details>

<details><summary>Solution</summary>

Is `ORDER BY` needed / an index for it; otherwise raise `work_mem` for the session: `SET work_mem = '64MB'`.

</details>
