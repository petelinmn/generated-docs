---
title: "Exercises: CRDT and conflict resolution"
lang: en
track: distributed-systems
kind: module
doc: exercises
slug: 11-crdt
part: 2
tags: [crdt, conflict-resolution, last-write-wins, or-set, g-counter, operational-transformation, eventual-consistency, replication]
status: draft
updated: 2026-12-28
---

# Exercises: CRDT and conflict resolution

🌐 [Русский](exercises.ru.md) · **English**

Design and analysis tasks; answers are under spoilers.

## 1. 2P-Set

Describe a 2P-Set (two sets: added and removed) and show that a removed element cannot be added again.

<details><summary>Hint</summary>

Two sets: `added` and `removed`; the value is the difference.

</details>

<details><summary>Solution</summary>

| Operation | Rule |
|---|---|
| add `x` | `x` into `added` |
| remove `x` | if `x` is in `added`, put `x` into `removed` |
| merge | the union of each of the two sets |
| value | `added` minus `removed` |

After "add, remove, add" the value is empty: the element stays in `removed`, and nothing is ever taken out of that set.

</details>


## 2. A quota instead of shared stock

Two shops sell 10 units of a product without a connection. How do they avoid going negative?

<details><summary>Hint</summary>

Split the right to sell in advance.

</details>

<details><summary>Solution</summary>

Give each replica a quota (for example 5 and 5) and let it sell only within it. Moving quota between replicas is a separate operation that needs a connection. This is escrow: the invariant holds without coordination on every sale.

</details>

## 3. Checking the laws

Prove the three laws for the OR-Set merge.

<details><summary>Hint</summary>

The state is a pair of sets; the merge is a component-wise union.

</details>

<details><summary>Solution</summary>

Set union is commutative, associative and idempotent, so a pair of unions is too: none of the three laws is violated.

</details>
