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
updated: 2026-12-28
---

# Exercises: partitioning and hashing

🌐 [Русский](exercises.ru.md) · **English**

Design and analysis tasks; answers are under spoilers.

## 1. Removing a node

One node is removed from a ring of five. What share of keys moves and where?

<details><summary>Hint</summary>

Compare this with adding the same node.

</details>

<details><summary>Solution</summary>

Only the keys of the vanished node move, to the next nodes on the ring. The share is the same as when that node was added (22.0% in the example of the basics, about 1/5 on average): these are the same two rings compared in the opposite order.

</details>

## 2. Node weights

Give one node of the ring twice the share.

<details><summary>Hint</summary>

The number of points is proportional to the weight.

</details>

<details><summary>Solution</summary>

Give every node a weight and create `vnodes * weight` points on the ring for it. The share of keys becomes roughly proportional to the weight.

</details>

## 3. Replicas

Describe an algorithm that picks 3 distinct nodes for a key on the ring.

<details><summary>Hint</summary>

Walk the ring and skip nodes already chosen.

</details>

<details><summary>Solution</summary>

Find the first point after the key hash by binary search, move over indexes modulo the ring length and add the owner if it is not in the list yet, until there are 3. With fewer than three nodes the loop must be bounded.

</details>
