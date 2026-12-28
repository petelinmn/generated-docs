---
title: "Exercises: Resilience"
lang: en
track: microservices
kind: module
doc: exercises
slug: 06-resilience
part: 2
tags: [resilience, timeout, retry, circuit-breaker, bulkhead, fallback, backoff]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Exercises: Resilience

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A retry with backoff

**Task:** draw a call with three retries and delays of 0.1, 0.2, 0.4 s for a dependency that fails the first two attempts. How many attempts are there and how long is spent in pauses?

<details><summary>Hint</summary>

A pause happens only after a failed attempt.

</details>

<details><summary>Solution</summary>

```mermaid
sequenceDiagram
    participant C as Client
    participant S as Dependency
    C->>S: attempt 1
    S--xC: failure
    Note over C: pause 0.1 s
    C->>S: attempt 2
    S--xC: failure
    Note over C: pause 0.2 s
    C->>S: attempt 3
    S-->>C: ok
```

Three attempts, 0.3 s of pauses; the fourth is not needed. A real system adds random spread (jitter) to the pauses.

</details>


## 2. 🟡 A threshold by failure share

**Task:** design a breaker that opens not after N failures in a row but when at least half of the last 10 calls failed. What happens if the results strictly alternate: success, failure, success, failure…?

<details><summary>Hint</summary>

You need a window of the latest results and two conditions: the window is full and the failure share reached the threshold.

</details>

<details><summary>Solution</summary>

| Condition | Action |
|---|---|
| fewer than 10 calls in the window | do not open: the sample is small |
| fewer than 5 failures of 10 | stay closed |
| 5 or more failures of 10 | open |

With alternation, after the tenth call the window holds 5 failures of 10 and the breaker opens. A "consecutive failures" counter would never fire here: every success resets it. A share over a window is more robust, especially under heavy traffic.

</details>


## 3. 🔴 A timeout budget

**Task:** A user request must complete within 2 seconds. It calls service A, which calls B, which calls C. Assign timeouts to each call and explain.

<details><summary>Hint</summary>

Each next timeout must be smaller than the previous with a margin for its own work.

</details>

<details><summary>Solution</summary>

An example: user → gateway 2.0 s; gateway → A 1.8 s; A → B 1.2 s; B → C 0.6 s.

- Each level leaves a margin for its own processing and the answer, so timeouts decrease toward the dependency.
- If C is slow, B gives up after 0.6 s and has time to return a fallback or an error, A has time to react, and the gateway answers the user within their 2 seconds.
- Retries are acceptable at one level (for example B → C one retry within the budget), otherwise the budget is overspent.

</details>
