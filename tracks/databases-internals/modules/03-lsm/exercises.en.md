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
updated: 2026-12-28
---

# Exercises: lSM trees

🌐 [Русский](exercises.ru.md) · **English**

Calculation and design tasks; answers are under spoilers.

## 1. Your own filter

A filter uses only two hash functions instead of the optimal number. Estimate the false positive rate at 10 bits per key and compare it with the optimal `k`.

<details><summary>Hint</summary>

Substitute `k = 2` and `m/n = 10` into the formula.

</details>

<details><summary>Solution</summary>

The optimal `k = 7` gives about 0.8%, while `k = 2` gives noticeably more (about 3.3% by the formula `(1 − e^(−kn/m))^k`).

</details>

## 2. A range over an LSM

Describe an algorithm for a range query `[lo, hi]` that combines the memtable and all tables and returns the current pairs without tombstones.

<details><summary>Hint</summary>

For every key only the newest version matters.

</details>

<details><summary>Solution</summary>

All sources are sorted by key, so they are combined by a k-way merge: in each one find the first position not less than `lo`, then at every step take the smallest key among the current positions. If a key is in several sources the newest wins (the memtable, then tables from new to old) and the other positions are skipped. A tombstone in the winning version means the key is not in the answer. The merge ends when the keys exceed `hi`.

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
