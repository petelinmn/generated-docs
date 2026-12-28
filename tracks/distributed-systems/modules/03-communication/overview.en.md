---
title: "Communication"
lang: en
track: distributed-systems
kind: module
doc: overview
slug: 03-communication
part: 1
levels: [1, 2, 3, 4]
tags: [rpc, timeout, retry, exponential-backoff, jitter, circuit-breaker, load-shedding, retry-storm, delivery-semantics, idempotency, deadline]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Communication

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A remote call may end with an unknown outcome. You need timeouts from measurements, idempotent retries, bounded retries with exponential backoff and jitter, shedding of stale requests on the server and a circuit breaker: otherwise retries cause a metastable failure (1400 of 16,800 succeeded versus 16,800 of 16,800).

## Key ideas

- A remote call: returned, an exception, or a timeout with an unknown outcome.
- Exactly-once = at-least-once + idempotency.
- Retries increase load and can cause a self-sustaining overload.
- Backoff with jitter spreads retries over time.
- The server must drop stale requests (load shedding).
- A breaker fails calls to a broken dependency fast.
- The deadline is passed along the call chain.

## Minimal example

A server with spare capacity survives a short burst if clients do not amplify it with retries.

| Client and server policy (model) | Served of 16,800 |
|---|---|
| no retries | 15,600 |
| immediate retries | 1,400 |
| backoff with jitter and shedding stale requests | 16,800 |

```mermaid
flowchart LR
    B[burst] --> O[overload] --> T[timeouts] --> R[retries] --> O
```


## When to use and when not to

- ✅ To configure timeouts, retries and breakers in clients and services.
- ✅ To explain cascading failures and metastability.
- ❌ As a reference for specific RPC frameworks: they are mentioned from documentation.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | RPC versus a local call, delivery semantics, a timeout, retries |
| [2. Advanced](advanced.en.md) | a retry storm, backoff with jitter, a circuit breaker, deadlines |
| [3. Expert](expert.en.md) | metastable failures, a retry budget, hedging, backpressure, idempotency keys, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: time and ordering](../02-time-and-ordering/overview.en.md)
- [Next module: failure detection](../04-failure-detection/overview.en.md)
- [Fundamentals](../01-fundamentals/overview.en.md)
- [Distributed transactions](../10-distributed-transactions/overview.en.md)
- [Kafka](../../../kafka/overview.en.md)
- [Database internals: distributed transactions](../../../databases-internals/modules/13-distributed-transactions/overview.en.md)
- [Track glossary](../../glossary.en.md)
