---
title: "Exercises: communication"
lang: en
track: distributed-systems
kind: module
doc: exercises
slug: 03-communication
part: 1
tags: [rpc, timeout, retry, exponential-backoff, jitter, circuit-breaker, load-shedding, retry-storm, delivery-semantics, idempotency, deadline]
status: draft
updated: 2026-12-15
---

# Exercises: communication

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. A retry budget

Add a token bucket to the client: retries are allowed while their share is ≤ 10% of requests. Check on the simulation with a burst.

<details><summary>Hint</summary>

A token is granted for each successful request.

</details>

<details><summary>Solution</summary>

1 token per 10 successes; in a mass failure tokens run out and retries stop, the load does not double.

</details>

## 2. Shedding by a deadline

Pass a deadline in the request and skip stale ones on the server. Compare the number of wasted slots.

<details><summary>Hint</summary>

Compare `now` with `deadline` on dequeue.

</details>

<details><summary>Solution</summary>

`if now > deadline: skip` without spending a slot: wasted work falls from 18,400 to hundreds.

</details>

## 3. A breaker with a window

Change the breaker: open at an error share ≥ 50% over the last 20 calls instead of 3 in a row.

<details><summary>Hint</summary>

`collections.deque(maxlen=20)`.

</details>

<details><summary>Solution</summary>

Keep results in a `deque(maxlen=20)`; compute the share after each call; false triggers are rarer than with "3 in a row".

</details>

## 4. A hedged request

Simulate two replicas with a long latency tail and hedging at p95: how did p99 change?

<details><summary>Hint</summary>

The result is the minimum of two delays.

</details>

<details><summary>Solution</summary>

p99 drops noticeably, load grows by about 5%.

</details>
