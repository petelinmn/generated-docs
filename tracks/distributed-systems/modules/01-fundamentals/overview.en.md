---
title: "Distributed systems fundamentals"
lang: en
track: distributed-systems
kind: module
doc: overview
slug: 01-fundamentals
part: 1
levels: [1, 2, 3, 4]
tags: [distributed-systems, failure-models, partial-failure, idempotency, tail-latency, availability, timeout, fallacies-of-distributed-computing]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Distributed systems fundamentals

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A distributed system is machines talking over an unreliable network. Partial failures and lost messages make a timeout ambiguous: the work may have been done. The cures: idempotent requests, accounting for tail latency, an explicit failure model and a deliberate choice of timeouts.

## Key ideas

- Partial failure: part of the system works, part does not, nondeterministically.
- A timeout cannot tell a lost request from a lost response (with 10% loss the work was done in nearly half of the timeouts).
- A retry without idempotency duplicates work (about 1111 withdrawals instead of 1000).
- Tail latency: at a fan-out of 100, 63% of requests are slow.
- The availability of a chain is lower than any link; replicas raise it.
- A timeout is a trade-off between false alarms and detection speed.
- Correctness is defined by a model: network, failures, time.

## Minimal example

Two cases the client cannot tell apart.

```mermaid
sequenceDiagram
    participant C as Client
    participant S as Server
    C--xS: withdraw (request lost)
    Note over C: timeout, not done
    C->>S: withdraw
    Note over S: withdrawn
    S--xC: response lost
    Note over C: timeout, done
```

With 10% loss in each direction 1000 calls give about 190 timeouts, and in about 90 of them the money has already been taken.


## When to use and when not to

- ✅ As an introduction before consensus, replication and distributed transactions.
- ✅ To set timeouts, retries and idempotency in your services deliberately.
- ❌ As a reference for specific products: they are mentioned from literature.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | partial failure, timeout ambiguity, idempotency, tail latency, availability |
| [2. Advanced](advanced.en.md) | the timeout trade-off, system models, the eight fallacies, the price of being distributed |
| [3. Expert](expert.en.md) | a taxonomy of failures, the two generals problem, indistinguishability, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: time and ordering](../02-time-and-ordering/overview.en.md)
- [Communication and idempotency](../03-communication/overview.en.md)
- [Failure detection](../04-failure-detection/overview.en.md)
- [Database internals: distributed transactions](../../../databases-internals/modules/13-distributed-transactions/overview.en.md)
- [Networks](../../../networks/overview.en.md)
- [System design](../../../system-design/overview.en.md)
- [Track glossary](../../glossary.en.md)
