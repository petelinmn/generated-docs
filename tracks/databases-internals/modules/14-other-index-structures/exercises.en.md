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
updated: 2026-12-15
---

# Exercises: other index structures

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Bitmaps

Build bitmap indexes over three columns and solve `A AND (B OR C)` with bitwise operations. Compare with a full scan.

<details><summary>Hint</summary>

`a & (b | c)`.

</details>

<details><summary>Solution</summary>

`hits = bm_a[x] & (bm_b[y] | bm_c[z])`; the check is a sum over rows with the same conditions; `hits.bit_count()` matches.

</details>

## 2. An inverted index with phrases

Extend the index with word positions and implement phrase search for "quick brown".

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
