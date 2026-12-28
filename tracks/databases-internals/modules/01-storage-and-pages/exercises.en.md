---
title: "Exercises: storage and pages"
lang: en
track: databases-internals
kind: module
doc: exercises
slug: 01-storage-and-pages
part: 1
tags: [storage-engine, page, slotted-page, heap-file, buffer-pool, tuple, fillfactor, toast, clock-sweep]
status: draft
updated: 2026-12-28
---

# Exercises: storage and pages

🌐 [Русский](exercises.ru.md) · **English**

Calculation tasks and checks in a database; answers are under spoilers.

## 1. Estimate the page count

A table of 1,000,000 rows with 100 bytes of data. Estimate its size in 8 KB pages counting row overhead (24 bytes), the slot (4 bytes) and a 24-byte page header.

<details><summary>Hint</summary>

How many bytes does a row take together with its slot?

</details>

<details><summary>Solution</summary>

Row: 24 + 100 = 124 bytes (aligned to 8 — 128), plus a 4-byte slot → 132. Per page: (8192 − 24) / 132 ≈ 61 rows. Pages: 1,000,000 / 61 ≈ 16,400, about 128 MB. The example of the basics gave 78 rows per 8 KB page because it has no 24-byte row header.

</details>

## 2. Compacting a page

For the page of the basics derive a formula for the total free space including the "holes" of deleted rows and compare it with the contiguous free space after deleting slot 1.

<details><summary>Hint</summary>

Only the sum of the lengths of live rows and the number of slots are needed.

</details>

<details><summary>Solution</summary>

Total free space = page size − header − 4 × number of slots − sum of the lengths of live rows. After deleting slot 1: `8192 − 8 − 12 − (5 + 7) = 8160` bytes against 8149 contiguous — the difference equals the length of the removed row (11). Compaction makes the two numbers equal.

</details>

## 3. Hit ratio

For the 90/10 workload of the basics (100 hot and 9900 cold pages) estimate at what number of frames the hit ratio exceeds 95%.

<details><summary>Hint</summary>

The hot pages are already in the pool; what do the other frames give?

</details>

<details><summary>Solution</summary>

The hot pages give 90% of hits. The other frames hold cold pages, and the chance of a hit on a cold read is about the share of cold pages in the pool: `0.9 + 0.1 × (F − 100) / 9900`. To get 95% half of the cold pages must be held — about 5000 frames. This is a rough estimate, but the conclusion holds: once the hot set is in the pool the hit ratio grows slowly.

</details>

## 4. Row size

Create two PostgreSQL tables with one `bigint` and one `smallint` that differ in column order, insert 100,000 rows each and compare `pg_relation_size`.

<details><summary>Hint</summary>

Padding between columns.

</details>

<details><summary>Solution</summary>

`(smallint, bigint)` needs 6 bytes of alignment before `bigint`, `(bigint, smallint)` does not. The row-size difference is up to 8 bytes and shows in the table size. Verify the result by running on your version.

</details>
