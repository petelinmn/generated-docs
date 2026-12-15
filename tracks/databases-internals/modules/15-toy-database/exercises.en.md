---
title: "Exercises: the toy database"
lang: en
track: databases-internals
kind: module
doc: exercises
slug: 15-toy-database
part: 3
tags: [write-ahead-log, memtable, sstable, lsm-tree, crash-recovery, compaction, tombstone, fsync, crc32, key-value-store]
status: draft
updated: 2026-12-15
---

# Exercises: the toy database

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. A test for every cut

Write a loop: for each length `n` from 0 to the log size, truncate the file to `n` bytes, open the database and check that the keys are always a prefix of the written ones.

<details><summary>Hint</summary>

Copy the directory before each truncation.

</details>

<details><summary>Solution</summary>

For each `n`: `shutil.copytree`, `truncate(n)`, `ToyDB(copy).scan()`; the set of keys must equal the keys of the first `k` records for some `k`.

</details>

## 2. Range scan

Add `range(lo, hi)` returning sorted pairs of keys in `[lo, hi)` with tombstones accounted for.

<details><summary>Hint</summary>

Merge tables and the memtable as in `scan()`.

</details>

<details><summary>Solution</summary>

`[(k, v) for k, v in self.scan() if lo <= k < hi]`; then replace the dict merge with a k-way merge over the sorted tables.

</details>

## 3. A Bloom filter

Add a Bloom filter to each table and skip the table in `get()` if the key is surely absent. Measure the number of tables examined.

<details><summary>Hint</summary>

Several hashes by `zlib.crc32(key + salt)`.

</details>

<details><summary>Solution</summary>

A bit array of `n·10` bits and 3 hashes; false positives are possible, false negatives are not; the counter of examined tables drops for absent keys.

</details>

## 4. Record number

Add a sequence number to each log record and make an "add" operation safe: store in the table the number of the last applied record.

<details><summary>Hint</summary>

Compare the record number with the number in the table.

</details>

<details><summary>Solution</summary>

On replay skip records numbered ≤ the one saved in tables: so a replay does not double the effect (the LSN idea).

</details>
