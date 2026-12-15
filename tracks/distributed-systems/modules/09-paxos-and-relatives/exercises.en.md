---
title: "Exercises: paxos and relatives"
lang: en
track: distributed-systems
kind: module
doc: exercises
slug: 09-paxos-and-relatives
part: 2
tags: [paxos, multi-paxos, viewstamped-replication, zab, consensus, proposer, acceptor, ballot, flexible-paxos, livelock]
status: draft
updated: 2026-12-15
---

# Exercises: paxos and relatives

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Phase 2 without phase 1

Show what skipping phase 1 in single-decree Paxos leads to.

<details><summary>Hint</summary>

An acceptor accepts any `accept(n, v)` with `n ≥ promised`.

</details>

<details><summary>Solution</summary>

Two sides can write different values under non-intersecting majorities; safety is violated.

</details>

## 2. Three nodes, one failure

Check on the model that 3 acceptors survive one failure and two do not.

<details><summary>Hint</summary>

A majority of 3 is 2.

</details>

<details><summary>Solution</summary>

With 2 live of 3 a decision is made; with 1 — not.

</details>

## 3. A random pause

Add a random pause before a retry (`random.randint(0, k)` steps) and measure the number of steps on the "evil" schedule.

<details><summary>Hint</summary>

Pauses break the symmetry.

</details>

<details><summary>Solution</summary>

A decision is made in a few steps: the symmetry is broken like random timeouts in Raft.

</details>

## 4. Multiple instances

Run one Paxos instance per index 1…5 and assemble a log; how does this differ from Raft?

<details><summary>Hint</summary>

The instances are independent.

</details>

<details><summary>Solution</summary>

Indices may be decided in any order and with holes, while Raft guarantees a log without holes and the order.

</details>
