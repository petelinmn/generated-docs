---
title: "Exercises: other index structures"
lang: en
track: databases-internals
kind: module
doc: exercises
slug: 14-other-index-structures
part: 3
tags: [hash-index, gin, gist, brin, bitmap-index, inverted-index, full-text-search, r-tree, trigram, exclusion-constraint, bloom-filter]
status: draft
updated: 2026-12-28
---

# Exercises: other index structures

🌐 [Русский](exercises.ru.md) · **English**

Design and database tasks; answers are under spoilers.

## 1. Bitmaps

Build masks for three conditions A, B and C over eight rows and solve `A AND (B OR C)` with bitwise operations. How do you check the answer?

<details><summary>Hint</summary>

`a & (b | c)`.

</details>

<details><summary>Solution</summary>

First the `OR` of masks B and C, then `AND` with mask A. To check, walk the rows and apply the same condition: the set of row numbers matches.

</details>

## 2. An inverted index with phrases

How would you extend the inverted index with word positions to find the phrase "quick brown"?

<details><summary>Hint</summary>

`term → {doc: [positions]}`.

</details>

<details><summary>Solution</summary>

For each document in the intersection, check that `quick` has a position `p` and `brown` has `p+1`.

</details>

## 3. Checking BRIN

Create a table by appending rows in increasing time order and a BRIN index. Then shuffle the data (`ORDER BY random()`) and compare plans.

<details><summary>Hint</summary>

Look at `Heap Blocks` and the correlation in `pg_stats`.

</details>

<details><summary>Solution</summary>

On ordered data — `Bitmap Index Scan on …brin`, few `lossy` blocks; on shuffled — a sequential scan.

</details>

## 4. An exclusion constraint

Create a bookings table with an exclusion constraint and check the boundary case: bookings `[10,12)` and `[12,14)`.

<details><summary>Hint</summary>

Half-open ranges do not include the right bound.

</details>

<details><summary>Solution</summary>

`EXCLUDE USING gist (room WITH =, during WITH &&)`; the ranges `[10,12)` and `[12,14)` do not overlap and both are inserted.

</details>
