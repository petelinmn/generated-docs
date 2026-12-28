---
title: "Exercises: columnar storage"
lang: en
track: databases-internals
kind: module
doc: exercises
slug: 10-columnar-storage
part: 2
tags: [columnar-storage, row-store, column-store, compression, run-length-encoding, dictionary-encoding, late-materialization, olap, oltp, delta-encoding]
status: draft
updated: 2026-12-28
---

# Exercises: columnar storage

🌐 [Русский](exercises.ru.md) · **English**

Analysis and database tasks; answers are under spoilers.

## 1. Your own encoding

The column `NL DE NL FR DE` is dictionary-encoded. Write down the dictionary and the codes and explain how to get the source column back.

<details><summary>Hint</summary>

A code is the number of the value in the sorted dictionary.

</details>

<details><summary>Solution</summary>

Dictionary `DE, FR, NL`, codes `2 0 2 1 0`. Decoding is a dictionary lookup for every code: `d[2], d[0], d[2], d[1], d[0]`.

</details>

## 2. A sum over RLE

Compute the sum of a numeric column encoded with RLE without expanding the runs. What is the complexity?

<details><summary>Hint</summary>

A run `[v, n]` contributes `v × n`.

</details>

<details><summary>Solution</summary>

Add up `v × n` over all runs: the work is proportional to the number of runs, not values.

</details>

## 3. A wide table

Create a PostgreSQL table of 10 columns and 100,000 rows and compare the page count for a `sum` over one column with a one-column table and with an `Index Only Scan`.

<details><summary>Hint</summary>

`EXPLAIN (ANALYZE, BUFFERS)`.

</details>

<details><summary>Solution</summary>

The wide table is read whole; the narrow one in proportion to the column width; the index only its own column (a `VACUUM` is needed).

</details>

## 4. Order and compression

The `country` column (8 countries, 100,000 values) is sorted. How many RLE runs will there be and how will the size change?

<details><summary>Hint</summary>

There will be as many runs as distinct countries.

</details>

<details><summary>Solution</summary>

After sorting there are 8 runs instead of 87,506: the size falls from a megabyte to ~100 bytes.

</details>
