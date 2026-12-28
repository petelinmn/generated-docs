---
title: "Exercises: distributed systems fundamentals"
lang: en
track: distributed-systems
kind: module
doc: exercises
slug: 01-fundamentals
part: 1
tags: [distributed-systems, failure-models, partial-failure, idempotency, tail-latency, availability, timeout, fallacies-of-distributed-computing]
status: draft
updated: 2026-12-28
---

# Exercises: distributed systems fundamentals

🌐 [Русский](exercises.ru.md) · **English**

Design and calculation tasks; answers are under spoilers.

## 1. Deduplication with a window

A server cannot store all request ids forever. Design deduplication with a bounded window (for example the last 10,000) and explain the risk.

<details><summary>Hint</summary>

A fast lookup by id and the arrival order are needed, to evict the oldest.

</details>

<details><summary>Solution</summary>

A retry older than the window will be executed again; clients must limit retry duration to less than the window.

</details>

## 2. Hedging

Analyse hedging: if no answer arrived within the p95 threshold, send a second request to another replica. How did the share of slow requests change?

<details><summary>Hint</summary>

Take the minimum of two independent delays.

</details>

<details><summary>Solution</summary>

The share of slow requests falls from about p to p²-order for the hedged part, at the cost of about 5% extra requests.

</details>

## 3. Availability

Compute the availability: a balancer (99.99%) → 3 application replicas (99% each, any one) → a database (99.9%).

<details><summary>Hint</summary>

A series multiplies, a parallel is `1 − ∏(1 − a)`.

</details>

<details><summary>Solution</summary>

0.9999 · 0.999999 · 0.999 ≈ 0.9989 (≈ 99.89%): the database and the balancer are bottlenecks.

</details>

## 4. Choosing a timeout

Given a measured distribution of call latency, how do you choose a timeout by p99.9? What happens when load grows?

<details><summary>Hint</summary>

The tail grows under overload.

</details>

<details><summary>Solution</summary>

Under overload delays grow, timeouts fire more often, retries add load: a metastable failure appears; retry limits and load shedding are needed.

</details>
