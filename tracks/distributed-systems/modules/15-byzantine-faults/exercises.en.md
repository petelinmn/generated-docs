---
title: "Exercises: byzantine faults"
lang: en
track: distributed-systems
kind: module
doc: exercises
slug: 15-byzantine-faults
part: 3
tags: [byzantine-faults, bft, pbft, quorum, consensus, blockchain, proof-of-work, message-authentication]
status: draft
updated: 2026-12-16
---

# Exercises: byzantine faults

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Seven nodes

Check that `n=7, f=2, q=5` is safe and `q=4` is not.

<details><summary>Hint</summary>

Call `min_honest_overlap`.

</details>

<details><summary>Solution</summary>

`min_honest_overlap(7, 2, 5)` gives 1, and `min_honest_overlap(7, 2, 4)` a negative value (an intersection of 1 node minus 2 traitors): the intersection may consist of traitors only.

</details>

## 2. Detecting equivocation

Write a check that finds a node which signed two different values for one number.

<details><summary>Hint</summary>

The key is the triple (node, view, number).

</details>

<details><summary>Solution</summary>

Keep a dictionary `(node, view, seq) -> value`. If another value with a valid signature arrives, the two signatures prove the node faulty.

</details>

## 3. Redoing the work

How many blocks must be recomputed after editing block 0 in a chain of three?

<details><summary>Hint</summary>

Every block holds the hash of the previous one.

</details>

<details><summary>Solution</summary>

All three: a new hash of block 0 changes the `prev` field of block 1, and that of block 2. Run `build` on the changed list and compare the hashes.

</details>
