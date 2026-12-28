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
updated: 2026-12-28
---

# Exercises: time and ordering of events

🌐 [Русский](exercises.ru.md) · **English**

Design and analysis tasks; answers are under spoilers.

## 1. A property test of Lamport clocks

Explain why in any history with messages `a → b` implies `L(a) < L(b)`, and construct a counterexample to the converse.

<details><summary>Hint</summary>

Go through the three rules of the happened-before definition one by one.

</details>

<details><summary>Solution</summary>

Every step of a path increases the stamp: the next event of a process by 1, a receipt takes the maximum plus 1; by transitivity the inequality holds. A counterexample to the converse: two processes without messages, stamps 1 and 2.

</details>

## 2. Key versioning

Store a key's value with a vector and on concurrent writes keep both ("siblings"). Describe the merge rules.

<details><summary>Hint</summary>

The verdict of the vector comparison decides: replace or add.

</details>

<details><summary>Solution</summary>

If the new vector is `after` the old ones — replace; if `concurrent` — add a sibling; the client resolves and writes with the merged vector.

</details>

## 3. HLC and a jump forward

What happens if one node has a clock an hour ahead? Trace it step by step and propose a safeguard.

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
