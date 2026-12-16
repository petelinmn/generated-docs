---
title: "Exercises: partitioning and hashing"
lang: en
track: distributed-systems
kind: module
doc: exercises
slug: 12-partitioning-and-hashing
part: 3
tags: [partitioning, sharding, consistent-hashing, rendezvous-hashing, virtual-nodes, rebalancing, hot-key, range-partitioning]
status: draft
updated: 2026-12-16
---

# Exercises: partitioning and hashing

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Removing a node

Measure the share of moved keys going from 5 nodes to 4 on a ring.

<details><summary>Hint</summary>

Use `make_ring` and compare owners.

</details>

<details><summary>Solution</summary>

```python
print(sum(ring_owner(k, r5) != ring_owner(k, r4) for k in keys) / len(keys))
```

The result equals the share for addition — these are the same two rings: only the keys of the vanished node move.

</details>

## 2. Node weights

Give one node of the ring twice the share.

<details><summary>Hint</summary>

The number of points is proportional to the weight.

</details>

<details><summary>Solution</summary>

Pass a `{node: weight}` dictionary to `make_ring` and create `vnodes * weight` points. The share of keys becomes roughly proportional to the weight.

</details>

## 3. Replicas

Write a function returning 3 distinct nodes for a key on the ring.

<details><summary>Hint</summary>

Walk the ring and skip nodes already chosen.

</details>

<details><summary>Solution</summary>

Start with `bisect`, move over indexes modulo the ring length and add the owner if it is not in the list yet, until there are 3. With fewer than three nodes the loop must be bounded.

</details>
