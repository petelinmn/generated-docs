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
updated: 2026-12-15
---

# Exercises: storage and pages

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Estimate the page count

A table of 1,000,000 rows with 100 bytes of data. Estimate its size in 8 KB pages counting row overhead (24 bytes), the slot (4 bytes) and a 24-byte page header.

<details><summary>Hint</summary>

How many bytes does a row take together with its slot?

</details>

<details><summary>Solution</summary>

Row: 24 + 100 = 124 bytes (aligned to 8 — 128), plus a 4-byte slot → 132. Per page: (8192 − 24) / 132 ≈ 61 rows. Pages: 1,000,000 / 61 ≈ 16,400, about 128 MB. The model gave 78 rows per 8 KB page because it has no 24-byte row header.

</details>

## 2. Compacting a page

Add a `free_total()` method to the `SlottedPage` model that returns total free space including the "holes" of deleted rows, and show that after `delete` it is larger than `free_space()`.

<details><summary>Hint</summary>

The sum of the lengths of live rows.

</details>

<details><summary>Solution</summary>

`def free_total(self): return self.size - self.HEADER - self.SLOT * len(self.slots) - sum(s[1] for s in self.slots if s)`. After deleting slot 1 from the example the result is larger than `free_space()` by the length of the removed row; `compact()` makes them equal.

</details>

## 3. Hit ratio

Change the `LRUPool` model so that it counts evictions, and find at what number of frames the hit ratio on the 90/10 workload from the example exceeds 95%.

<details><summary>Hint</summary>

Try pool sizes in steps of 50.

</details>

<details><summary>Solution</summary>

Add an `evictions` counter in the `popitem` branch. Trying `frames` from 100 to 2000 shows the hit ratio grows slowly once the pool already holds the hot set: further growth comes only from cold pages.

</details>

## 4. Row size

Create two PostgreSQL tables with one `bigint` and one `smallint` that differ in column order, insert 100,000 rows each and compare `pg_relation_size`.

<details><summary>Hint</summary>

Padding between columns.

</details>

<details><summary>Solution</summary>

`(smallint, bigint)` needs 6 bytes of alignment before `bigint`, `(bigint, smallint)` does not. The row-size difference is up to 8 bytes and shows in the table size. Verify the result by running on your version.

</details>
