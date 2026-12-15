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
updated: 2026-12-15
---

# Exercises: columnar storage

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Your own encoding

Implement decoding of the dictionary encoding and check that `decode(encode(x)) == x` for the `country` column.

<details><summary>Hint</summary>

`dictionary(values)` returns the dictionary and the codes.

</details>

<details><summary>Solution</summary>

`d, codes, bits = dictionary(values); assert [d[c] for c in codes] == values` — decoding is indexing into the dictionary.

</details>

## 2. A sum over RLE

Compute the sum of a numeric column encoded with RLE without expanding the runs. What is the complexity?

<details><summary>Hint</summary>

A run `[v, n]` contributes `v × n`.

</details>

<details><summary>Solution</summary>

`sum(v * n for v, n in rle(values))` — the work is proportional to the number of runs, not values.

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

Sort the `country` column and measure the number of RLE runs. How will the size change?

<details><summary>Hint</summary>

There will be as many runs as distinct countries.

</details>

<details><summary>Solution</summary>

After `sorted(country)` there are 8 runs instead of 87,506: the size falls from a megabyte to ~100 bytes.

</details>
