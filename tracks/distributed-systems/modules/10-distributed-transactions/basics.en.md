---
title: "Distributed transactions: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 10-distributed-transactions
part: 2
tags: [distributed-transactions, two-phase-commit, three-phase-commit, saga, outbox, idempotency, blocking, compensation, atomic-commit]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Distributed transactions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Consensus and Raft](../08-consensus-and-raft/basics.en.md), [Replication basics](../05-replication-basics/basics.en.md) · **Time:** ~3 h

A transaction touching **several nodes** must end identically everywhere: either all applied the changes or none did. This is the **atomic commit** problem. The physical 2PC mechanisms in databases (`PREPARE TRANSACTION`, TrueTime, Calvin) are covered in ["Database internals"](../../../databases-internals/modules/13-distributed-transactions/basics.en.md); here — protocol models and service-level approaches.

## What this module is about

Order checkout touches three services: payment, stock and shipping, each with its own database. If payment went through and shipping failed the money cannot be left charged. In one database a transaction solves this but between services there is no common transaction. The module shows atomic commit on several nodes: two-phase commit (2PC) and its weak spot, a saga as a sequence of local transactions with compensations and the "outbox" scheme for reliable event publishing. The running example is order checkout. It builds on [module 08](../08-consensus-and-raft/basics.en.md) (a coordinator's decision must be stored reliably) and [module 03](../03-communication/basics.en.md) (retries and idempotency); transaction internals in a database are in [Database internals](../../../databases-internals/overview.en.md).

By the end of the module the reader can:

- explain the atomic commit problem and when 2PC blocks;
- build a saga with compensations and explain what it does not guarantee;
- apply the outbox scheme so that a data write and event publishing do not diverge;
- make an event consumer idempotent.

## Two-phase commit (2PC)

A coordinator asks all participants "can you commit?" (phase 1, voting), and only if **all** answered "yes" does it send "commit" (phase 2). A "yes" vote is a **promise**: the participant can no longer abort on its own.

```mermaid
sequenceDiagram
    participant C as Coordinator
    participant P as Participants P0, P1, P2
    C->>P: phase 1: prepare
    P-->>C: "yes" or "no" votes
    alt all "yes"
        C->>P: phase 2: commit
    else at least one "no"
        C->>P: phase 2: abort
    end
```

| Votes | Decision | Participant states |
|---|---|---|
| yes, yes, yes | commit | all `committed` |
| yes, no, yes | abort | all `aborted` |

If everyone votes "yes" the commit happens everywhere; one "no" aborts everywhere. Atomicity is achieved.


## The weak spot: a coordinator crash

The coordinator may crash between voting and the decision. A participant that did not get the decision asks the others (the termination protocol):

```mermaid
flowchart TD
    Q[a prepared participant asks peers] --> A{anyone committed?}
    A -->|yes| C[commit]
    A -->|no| B{anyone aborted<br/>or not voted yet?}
    B -->|yes| R[abort]
    B -->|no, all prepared| X[blocked:<br/>only the coordinator knew the decision]
```

| What P0 sees | P0's conclusion |
|---|---|
| all participants `prepared` | **blocked** |
| P2 had not voted yet | abort: without its vote there could be no commit |

When all three participants are `prepared`, P0 **cannot decide**: only the coordinator knew the decision. The participant is **blocked** — it holds its locks until the coordinator returns. That is why 2PC is called a **blocking** protocol.


## Sagas: transactions without locks

In microservices long locks across services are unacceptable. A **saga** is a chain of local transactions, each with a **compensation** (an undo by meaning). On an error the compensations of the completed steps run **in reverse order**.

```mermaid
flowchart LR
    S1[reserve stock] --> S2[charge card] --> S3[ship]
    S3 -->|failure| C2[refund] --> C1[release stock]
```

| Run | Steps | Stock | Paid | Shipped |
|---|---|---|---|---|
| no failures | reserve, charge, ship | 9 | 50 | 1 |
| failure at shipping | reserve, charge, **failure**, refund, release | 10 | 0 | 0 |

The initial state: 10 in stock, 0 paid. On the failure the saga undid the payment and the reservation: the state returned to the initial one. But **intermediate states are visible** between steps (no isolation), and a compensation is not a rollback: money taken is returned by a new operation.


## Outbox: reliable event publishing

How to write an order **and** send an event atomically? The database and the broker are two systems with no common transaction. The **transactional outbox** pattern: the event is written to a table of the same database in **one local transaction** with the order, and a separate relay publishes it to the broker and marks it as sent.

```mermaid
flowchart LR
    subgraph "one database transaction"
      O[(orders)]
      B[(outbox)]
    end
    S[service] --> O & B
    R[relay] -->|reads unsent| B
    R -->|1. publishes| M[[broker]]
    R -->|2. marks sent| B
    M --> C[deduplicating consumer]
```

If the relay crashes between steps 1 and 2, after a restart it publishes the event again. A model: 200 orders, the relay crashes with a 5% probability after publishing.

| Indicator | Value in the run |
|---|---|
| relay runs | 20 |
| messages on the bus | 219 |
| duplicates among them | 19 |
| orders lost | 0 |
| processed after deduplication | 200 |

**Not a single order is lost**, and after deduplication by the consumer (idempotency) exactly 200 are processed. The guarantee is "at least once" plus an idempotent consumer, not "exactly once".


## Key points

- 2PC: voting and decision; blocks when the coordinator crashes.
- Saga: local transactions + compensations in reverse order; no isolation.
- Outbox: the event in the same transaction, publishing "at least once", an idempotent consumer.
- Choice: strict atomicity needed → 2PC/consensus; availability and service independence needed → sagas.

## An analogy: organizing a trip from several bookings

To travel one must book a ticket, a hotel and a car in three different companies. The two-phase scheme: a travel agent asks all "ready to hold a booking?" and confirms only on three "yes"; while the agent is silent the bookings are frozen. A saga: you book one after another and if there is no car you cancel the hotel and the ticket (a compensation). Between a booking and a cancellation an intermediate state exists in the system which is visible to others. Outbox: you write into your diary the task "notify about the order" together with the order itself and a courier then delivers the tasks; if the courier fell he will deliver them again and the recipient must be able to ignore a repeat.

```mermaid
sequenceDiagram
    participant O as Orchestrator
    participant P as payment
    participant S as stock
    participant H as shipping
    O->>P: charge
    O->>S: reserve
    O->>H: ship
    H--xO: fails
    O->>S: release (compensation)
    O->>P: refund (compensation)
```

## A scenario: a checkout saga and an outbox

**Part 1: a saga.** Three services: payment, stock, shipping. Order `o-1` goes through, for `o-2` shipping fails.

| Service | `o-1` | `o-2` |
|---|---|---|
| payment | done | compensated (second) |
| stock | done | compensated (first) |
| shipping | done | failed, no record |

**Part 2: outbox.** Order `o-3` and the event are written in one local transaction, then the process crashes before publishing.

```mermaid
sequenceDiagram
    participant S as Service
    participant D as Database
    participant R as Relay
    participant B as Broker
    participant C as Consumer
    S->>D: order o-3 and event evt-o-3 (one transaction)
    Note over S: crash before publishing
    R->>D: there is an unsent event
    R->>B: evt-o-3
    Note over R: failure before marking "sent"
    R->>B: evt-o-3 again
    B->>C: evt-o-3, evt-o-3
    Note over C: the second time the id is already known: skip
```


### Walkthrough

- Saga: order `o-1` completed all three steps. For `o-2` shipping failed, and the saga undid stock and payment in reverse order. There is no global lock: while the saga was running another request could see "paid but not shipped". This intermediate result is the price of a saga compared with 2PC, where everything is frozen until the decision.
- A compensation is not a rollback: a refund is a new operation that may itself fail, so it is made idempotent and retried until success. Some actions cannot be compensated (a sent letter), and they are put at the end of the saga.
- Outbox: the order and the event are written in one local transaction, so they cannot diverge. The process crashed before publishing, but the event stayed in the outbox and will be published after a restart. Without this scheme an order could be saved without an event or an event without an order.
- Publishing gives "at least once": the event reached the broker twice. A consumer with a table of processed ids applied it once. This is how the "exactly once" effect is built from retries and idempotency (see [module 03](../03-communication/basics.en.md)).


## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| one transaction in one database | data in a single store | data in different services |
| 2PC | one owner and short transactions, strict atomicity is needed | long operations, an unreliable coordinator |
| a saga | long business processes across services | an intermediate state cannot be tolerated |
| outbox | writing data and publishing an event together | events are not needed |
| one database for services | related data is inseparable | team independence matters more |

Comparison: 2PC is "all or nobody while the coordinator is alive", a saga is "all or a rollback but with intermediate states". In microservices a saga is more often chosen ([the module on sagas](../../../microservices/modules/07-sagas-and-consistency/basics.en.md)) and 2PC remains inside databases and between close systems ([distributed transactions in system design](../../../system-design/modules/10-distributed-transactions/basics.en.md)).

## Try it yourself

1. Payment (the first step of the saga) fails. What is compensated?
2. The consumer does not check the ids of processed events. How many effects appear in part 2?
3. Why can one not simply publish the event inside the handler, after writing to the database?

<details>
<summary>Answers</summary>

1. Nothing: the list of completed steps is empty. A failure of the first step needs no rollback.
2. Two identical effects: a redelivered event is applied twice (for example two letters to the customer).
3. The process may crash between the write and the publication: the order is saved, there is no event, and nobody learns about it. Writing the event in the same transaction removes this gap.

</details>


## Summary

- Atomic commit on several nodes is 2PC: simple but blocks when the coordinator fails.
- A saga is a chain of local transactions with compensations; intermediate states are visible to others.
- Outbox writes the event together with the data and publishes it separately and repeats are possible.
- The consumer is idempotent: it remembers the processed identifiers.

**Next:** transactions work over data located on several nodes. How to divide data between nodes so the load is even is in the module [CRDT](../11-crdt/basics.en.md) about merging without coordination and then in the module [Partitioning and hashing](../12-partitioning-and-hashing/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Gray, Lamport. Consensus on Transaction Commit, TODS 2006
- Skeen. Nonblocking Commit Protocols, SIGMOD 1981
- Garcia-Molina, Salem. Sagas, SIGMOD 1987
- Richardson. Pattern: Transactional outbox, microservices.io
- Kleppmann. Designing Data-Intensive Applications, глава 9 / chapter 9
