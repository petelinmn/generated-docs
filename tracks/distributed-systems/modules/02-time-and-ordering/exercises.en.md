---
title: "Exercises: time and ordering of events"
lang: en
track: distributed-systems
kind: module
doc: exercises
slug: 02-time-and-ordering
part: 1
tags: [logical-clocks, lamport-clock, vector-clock, hybrid-logical-clock, happens-before, clock-skew, last-write-wins, causality, ntp]
status: draft
updated: 2026-12-15
---

# Exercises: time and ordering of events

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. A property test of Lamport clocks

Generate random histories with messages and check: if `a → b`, then `L(a) < L(b)`.

<details><summary>Hint</summary>

Build the happened-before graph and compare.

</details>

<details><summary>Solution</summary>

For each pair of reachable events in the graph check the inequality; pairs `L(a) < L(b)` without a path are counterexamples, and they exist.

</details>

## 2. Key versioning

Store a key's value with a vector and on concurrent writes keep both ("siblings"). Implement merging.

<details><summary>Hint</summary>

`compare` decides: replace or add.

</details>

<details><summary>Solution</summary>

If the new vector is `after` the old ones — replace; if `concurrent` — add a sibling; the client resolves and writes with the merged vector.

</details>

## 3. HLC and a jump forward

What happens if one node has a clock an hour ahead? Simulate and propose a safeguard.

<details><summary>Hint</summary>

The timestamp pulls everyone up.

</details>

<details><summary>Solution</summary>

All nodes get `wall` an hour ahead; a safeguard is rejecting stamps that exceed local time by more than an allowed bound.

</details>

## 4. Concurrent writes in LWW

Show with a vector example how LWW differs from conflict detection.

<details><summary>Hint</summary>

Two clients write one key without seeing each other.

</details>

<details><summary>Solution</summary>

LWW chooses one write by a timestamp and silently loses the other; vectors give `concurrent` and the system keeps both.

</details>
