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
updated: 2026-12-16
---

# Exercises: CRDT and conflict resolution

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. 2P-Set

Implement a 2P-Set and show that a removed element cannot be added again.

<details><summary>Hint</summary>

Two sets: `added` and `removed`; the value is the difference.

</details>

<details><summary>Solution</summary>

```python
class TwoPSet:
    def __init__(self): self.a, self.r = set(), set()
    def add(self, x): self.a.add(x)
    def remove(self, x):
        if x in self.a: self.r.add(x)
    def merge(self, o): self.a |= o.a; self.r |= o.r
    def value(self): return self.a - self.r
```

After `add`, `remove`, `add` the value is empty: the element stays in `removed`.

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

Write a check of the three laws for the OR-Set merge on random states.

<details><summary>Hint</summary>

The state is a pair of sets; the merge is a component-wise union.

</details>

<details><summary>Solution</summary>

Set union is commutative, associative and idempotent, so a pair of unions is too: all three violation counters must be zero.

</details>
