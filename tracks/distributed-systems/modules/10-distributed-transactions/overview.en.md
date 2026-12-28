---
title: "Distributed transactions"
lang: en
track: distributed-systems
kind: module
doc: overview
slug: 10-distributed-transactions
part: 2
levels: [1, 2, 3, 4]
tags: [distributed-transactions, two-phase-commit, three-phase-commit, saga, outbox, idempotency, blocking, compensation, atomic-commit]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Distributed transactions

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

2PC gives atomic commit but blocks when the coordinator crashes (example: three participants stuck in prepared); 3PC diverges under a partition (commit versus abort). A saga replaces locks with compensations in reverse order, but without isolation. Outbox + an idempotent consumer: 19 duplicates on the bus, 0 lost, 200 of 200 processed.

## Key ideas

- Atomic commit: either all applied or none.
- 2PC: voting and a decision; a "yes" vote is a promise.
- A coordinator crash leaves participants in prepared — blocking.
- 3PC does not block but loses agreement under a partition.
- Saga: local transactions and compensations in reverse order; no isolation.
- Outbox: the event in the same transaction, delivery "at least once".
- The consumer is idempotent: deduplication by key.

## Minimal example

One "no" vote aborts everyone:

```mermaid
sequenceDiagram
    participant C as Coordinator
    participant P0
    participant P1
    participant P2
    C->>P0: prepare
    P0-->>C: yes
    C->>P1: prepare
    P1-->>C: no
    C->>P2: prepare
    P2-->>C: yes
    C->>P0: abort
    C->>P2: abort
```


## When to use and when not to

- ✅ When a consistent change across several stores or services is needed.
- ✅ Sagas and outbox — for microservices without a shared DB.
- ❌ When the boundary can be drawn so the transaction stays local.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | 2PC, blocking on a coordinator crash, a saga, outbox |
| [2. Advanced](advanced.en.md) | 3PC and a partition, compensations, orchestration and choreography, idempotency, CDC |
| [3. Expert](expert.en.md) | Paxos Commit, limits of sagas, TCC, cross-system delivery, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: Paxos and relatives](../09-paxos-and-relatives/overview.en.md)
- [Next module: CRDT](../11-crdt/overview.en.md)
- [Consensus and Raft](../08-consensus-and-raft/overview.en.md)
- [Communication, retries and idempotency](../03-communication/overview.en.md)
- [Spanner and NewSQL](../14-spanner-and-newsql/overview.en.md)
- [Distributed transactions in databases (PREPARE TRANSACTION, Calvin)](../../../databases-internals/modules/13-distributed-transactions/overview.en.md)
- [Kafka](../../../kafka/overview.en.md)
- [Track glossary](../../glossary.en.md)
