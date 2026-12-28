---
title: "Exercises: consistency models"
lang: en
track: distributed-systems
kind: module
doc: exercises
slug: 06-consistency-models
part: 2
tags: [consistency-models, linearizability, sequential-consistency, causal-consistency, eventual-consistency, read-your-writes, monotonic-reads, session-guarantees, jepsen]
status: draft
updated: 2026-12-28
---

# Exercises: consistency models

🌐 [Русский](exercises.ru.md) · **English**

Design and analysis tasks; answers are under spoilers.

## 1. A new history

Devise a history that is linearizable but not sequentially consistent, or prove it is impossible.

<details><summary>Hint</summary>

Compare the definitions: which is stronger?

</details>

<details><summary>Solution</summary>

Impossible: a linearizable order already preserves process order (one process's operations do not overlap in time).

</details>

## 2. Read-your-writes

Design a client that remembers the version of its last write and reads only from replicas whose version is not less.

<details><summary>Hint</summary>

A replica's version grows monotonically.

</details>

<details><summary>Solution</summary>

On a read look for a replica whose version is not less than your own; if there is none, wait or read from the leader. This gives RYW without full linearizability.

</details>

## 3. A merge conflict

Show how a `max` merge differs from LWW for a "views" counter.

<details><summary>Hint</summary>

Two replicas independently added 1 each.

</details>

<details><summary>Solution</summary>

Both rules give 1 instead of 2: a loss. A counter that converges without loss is needed (G-Counter, [module 11](../11-crdt/overview.en.md)).

</details>

## 4. Causal delivery with a vector

Replace the `deps` list with vector clocks and deliver an update when the replica's vector ≥ the dependency vector.

<details><summary>Hint</summary>

The comparison is componentwise.

</details>

<details><summary>Solution</summary>

The delivery condition: `V_update[i] == V_replica[i] + 1` for the sender and `V_update[j] <= V_replica[j]` for the others.

</details>
