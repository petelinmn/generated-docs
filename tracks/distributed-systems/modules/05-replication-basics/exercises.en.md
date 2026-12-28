---
title: "Exercises: replication basics"
lang: en
track: distributed-systems
kind: module
doc: exercises
slug: 05-replication-basics
part: 1
tags: [replication, primary-backup, chain-replication, quorum, split-brain, fencing-token, state-machine-replication, read-quorum, write-quorum]
status: draft
updated: 2026-12-28
---

# Exercises: replication basics

🌐 [Русский](exercises.ru.md) · **English**

Design and analysis tasks; answers are under spoilers.

## 1. Freshness under failures

A write is acknowledged after `W` replicas and reaches the others later. Show a read anomaly.

<details><summary>Hint</summary>

A read between the write and the catch-up sees different versions.

</details>

<details><summary>Solution</summary>

With `W + R > N` a read still sees the acknowledged write, but an unacknowledged (partial) one may be visible to some readers and not to others.

</details>

## 2. Read repair

Add read repair: write the newest version to the lagging ones among the asked replicas. How did the share of stale reads at `W=1, R=2` change?

<details><summary>Hint</summary>

Repair after determining the maximum.

</details>

<details><summary>Solution</summary>

Over time the number of lagging replicas falls and the share of stale reads decreases, though it stays nonzero at `W + R ≤ N`.

</details>

## 3. Chain reconfiguration

The head of a chain has failed: what must the coordinator do so that clients write to the new head?

<details><summary>Hint</summary>

Clients learn the head from the coordinator.

</details>

<details><summary>Solution</summary>

Remove the head from the chain, declare the next node the head, update the configuration (with an epoch number); clients retry unacknowledged writes idempotently.

</details>

## 4. Cluster size

For the requirement "survive 2 failures" find the minimum N for a majority quorum and for W=N, R=1.

<details><summary>Hint</summary>

Compare `2f + 1` and an "all write" scheme.

</details>

<details><summary>Solution</summary>

Majority: N = 5 (both W and R = 3). With W = N a write survives no failures, so "write to all" does not fit.

</details>
