---
title: "Exercises: consensus and Raft"
lang: en
track: distributed-systems
kind: module
doc: exercises
slug: 08-consensus-and-raft
part: 2
tags: [consensus, raft, leader-election, log-replication, flp-impossibility, quorum, term, replicated-state-machine, split-vote]
status: draft
updated: 2026-12-28
---

# Exercises: consensus and Raft

🌐 [Русский](exercises.ru.md) · **English**

Design and analysis tasks; answers are under spoilers.

## 1. Voting safety

Show with a trace that a node with a lagging log does not win elections: two nodes are stopped, the leader writes new entries, the lagging one returns.

<details><summary>Hint</summary>

Compare `(last_term, last_index)`.

</details>

<details><summary>Solution</summary>

The lagging one does not get a majority of votes until it catches up; a node with the full log becomes the leader.

</details>

## 2. Snapshots

Design snapshots: when the log exceeds 100, the prefix up to `commit` is replaced with the state machine's state. What changes in `AppendEntries`?

<details><summary>Hint</summary>

A follower may lag behind the start of the log.

</details>

<details><summary>Solution</summary>

A separate snapshot transfer (`InstallSnapshot`) is needed if `next_index` points into the discarded part.

</details>

## 3. Reading through the log

Explain why a read is linearizable if the leader appends an empty entry and answers after it commits.

<details><summary>Hint</summary>

A deposed leader will not get a majority.

</details>

<details><summary>Solution</summary>

If the leader is deposed the entry will not commit — the read fails instead of returning a stale answer.

</details>

## 4. Cluster size

How many nodes are needed to survive 3 failures? What changes in write latency?

<details><summary>Hint</summary>

`2f + 1`.

</details>

<details><summary>Solution</summary>

7 nodes; a write waits for the 4th fastest answer instead of the 3rd: latency grows with the majority size.

</details>
