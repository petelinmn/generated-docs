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
updated: 2026-12-16
---

# Exercises: spanner and NewSQL

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Half the wait

What happens if you wait only `ε` instead of `2ε`? Check on the model.

<details><summary>Hint</summary>

Reduce `done` by `eps`.

</details>

<details><summary>Solution</summary>

With `done = s1 - e1` violations appear: the wait must guarantee `earliest > s`, not merely approach the timestamp. `run` prints the number of violations after the change.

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

Add exponential backoff with jitter to `transfer`.

<details><summary>Hint</summary>

Pass the sleep as a function so a test does not sleep.

</details>

<details><summary>Solution</summary>

Add a `sleep` parameter and call `sleep(random.uniform(0, base * 2 ** attempt))` after a conflict. In the test pass a function that records pauses into a list.

</details>
