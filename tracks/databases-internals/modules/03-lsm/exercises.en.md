---
title: "Exercises: lSM trees"
lang: en
track: databases-internals
kind: module
doc: exercises
slug: 03-lsm
part: 1
tags: [lsm-tree, memtable, sstable, compaction, bloom-filter, tombstone, write-amplification, read-amplification, rocksdb]
status: draft
updated: 2026-12-15
---

# Exercises: lSM trees

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Your own filter

Change `Bloom` to use a fixed number of hash functions (2) and measure the false positive rate at 10 bits per key. Does it match the optimal `k`?

<details><summary>Hint</summary>

Set `self.k = 2`.

</details>

<details><summary>Solution</summary>

The optimal `k = 7` gives about 0.8%, while `k = 2` gives noticeably more (about 3.3% by the formula `(1 − e^(−kn/m))^k`). Verify by running.

</details>

## 2. A range over an LSM

Add a `range(lo, hi)` method to `LSM` that combines the memtable and all tables and returns the current pairs without tombstones.

<details><summary>Hint</summary>

Go through the tables from old to new, updating a dict.

</details>

<details><summary>Solution</summary>

`merged = {}; for t in self.tables: merged.update(zip(t.keys, t.vals)); merged.update(self.mem); return sorted((k, v) for k, v in merged.items() if lo <= k <= hi and v is not TOMBSTONE)`. A real engine uses a k-way merge of streams instead of a dict.

</details>

## 3. Choosing a policy

For two workloads — an event log (99% writes, rare reads) and a reference table (100 times more reads than writes) — choose a compaction policy and justify it.

<details><summary>Hint</summary>

Match write and read amplification.

</details>

<details><summary>Solution</summary>

Log: size-tiered (or FIFO for TTL data) — less rewriting. Reference table: leveling — fewer files per read and less space.

</details>

## 4. Filter size

How much memory do Bloom filters take for 1 billion keys at 10 bits per key? And at 16?

<details><summary>Hint</summary>

Bits to bytes.

</details>

<details><summary>Solution</summary>

10 bits × 10⁹ = 10¹⁰ bits ≈ 1.25 GB; 16 bits — 2 GB. The gain from 0.8% to 0.04% costs 0.75 GB of memory.

</details>
