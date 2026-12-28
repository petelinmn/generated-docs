---
title: "Exercises: spanner and NewSQL"
lang: en
track: distributed-systems
kind: module
doc: exercises
slug: 14-spanner-and-newsql
part: 3
tags: [spanner, newsql, truetime, commit-wait, external-consistency, distributed-sql, snapshot-isolation, two-phase-commit]
status: draft
updated: 2026-12-28
---

# Exercises: spanner and NewSQL

🌐 [Русский](exercises.ru.md) · **English**

Design and analysis tasks; answers are under spoilers.

## 1. Half the wait

What happens if you wait only `ε` instead of `2ε`?

<details><summary>Hint</summary>

Take the worst case: the clock of the first node is `ε` fast and that of the second `ε` slow.

</details>

<details><summary>Solution</summary>

Violations appear. Let the true time be `t = 0`: the first node takes `s1 = 2ε` and confirms the commit at `ε`. The second node, starting a transaction right after that, takes `s2 = ε − ε + ε = ε`, which is less than `s1`. The wait must guarantee `earliest > s` on any clock, and that needs `2ε`.

</details>

## 2. Three groups

Estimate the latency of 2PC over three groups whose leaders work in parallel.

<details><summary>Hint</summary>

A phase lasts as long as the slowest participant.

</details>

<details><summary>Solution</summary>

Prepare runs in parallel: take the maximum of the group latencies, then add committing the decision in the coordinator group. The number of groups matters through the maximum, not the sum.

</details>

## 3. Retry with backoff

Add exponential backoff with jitter to the transaction retry: what changes in the retry scheme and how to check it with a test that does not sleep?

<details><summary>Hint</summary>

Make the pause an external dependency.

</details>

<details><summary>Solution</summary>

After a conflict and before reading again there is a pause of random length from 0 to `base · 2^attempt` (full jitter) with a limited number of attempts. The pause function is passed in from outside; the test substitutes a stub that records the requested durations and checks their upper bounds and the number of attempts.

</details>
