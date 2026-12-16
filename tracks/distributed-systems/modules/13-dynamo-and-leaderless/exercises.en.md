---
title: "Exercises: leaderless systems"
lang: en
track: distributed-systems
kind: module
doc: exercises
slug: 13-dynamo-and-leaderless
part: 3
tags: [leaderless, dynamo, quorum, sloppy-quorum, hinted-handoff, read-repair, anti-entropy, merkle-tree, tombstone]
status: draft
updated: 2026-12-16
---

# Exercises: leaderless systems

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Quorum overlap

For N=5 list the overlapping (W, R) pairs that minimize W+R.

<details><summary>Hint</summary>

`W + R > N`.

</details>

<details><summary>Solution</summary>

`W + R = 6`: (1,5), (2,4), (3,3), (4,2), (5,1). The pair (3,3) survives two failures for both writes and reads.

</details>

## 2. A lost hint

What happens if node `D` loses its data before `handoff`? Check on the model.

<details><summary>Hint</summary>

Clear `nodes["D"].hints` before the handoff.

</details>

<details><summary>Solution</summary>

Node `B` does not get the write. It reaches it only through read repair or anti-entropy, if a copy exists elsewhere.

</details>

## 3. Safe tombstone collection

What condition must be checked before removing a tombstone?

<details><summary>Hint</summary>

Ask all replicas.

</details>

<details><summary>Solution</summary>

A tombstone is removed when every replica has confirmed a version not lower than its own. A replica unreachable beyond the period is evicted and rebuilt.

</details>
