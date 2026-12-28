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
updated: 2026-12-28
---

# Exercises: byzantine faults

🌐 [Русский](exercises.ru.md) · **English**

Design and analysis tasks; answers are under spoilers.

## 1. Seven nodes

Check that `n=7, f=2, q=5` is safe and `q=4` is not.

<details><summary>Hint</summary>

Compute `2q − n − f`.

</details>

<details><summary>Solution</summary>

With `q = 5`: `2·5 − 7 − 2 = 1`, the intersection has an honest node. With `q = 4`: `2·4 − 7 − 2 < 0` — an intersection of one node with two traitors may consist of traitors only.

</details>

## 2. Detecting equivocation

Describe a check that finds a node which signed two different values for one number.

<details><summary>Hint</summary>

The key is the triple (node, view, number).

</details>

<details><summary>Solution</summary>

Keep a table "(node, view, number) → value". If another value with a valid signature arrives, the two signatures prove the node faulty.

</details>

## 3. Redoing the work

How many blocks must be recomputed after editing block 0 in a chain of three?

<details><summary>Hint</summary>

Every block holds the hash of the previous one.

</details>

<details><summary>Solution</summary>

All three: a new hash of block 0 changes the `prev` field of block 1, and that of block 2. For each of them the `nonce` has to be found anew.

</details>
