---
title: "Distributed transactions: advanced"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 10-distributed-transactions
part: 2
tags: [distributed-transactions, two-phase-commit, three-phase-commit, saga, outbox, idempotency, blocking, compensation, atomic-commit]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Distributed transactions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## 3PC and why it does not save us

**Three-phase commit** adds a pre-commit phase so that participants can decide on their own when the coordinator crashes: if someone saw pre-commit, commit; otherwise abort.

The coordinator managed to send pre-commit only to participant P0, after which the network split into `{P0}` and `{P1, P2}`:

```mermaid
flowchart LR
    subgraph L["group P0"]
      P0["P0: saw pre-commit"] --> C[commit]
    end
    subgraph R["group P1, P2"]
      P1["P1, P2: did not see it"] --> A[abort]
    end
    L -. partition .- R
```

| Situation | What a group sees | Decision | Agreement |
|---|---|---|---|
| only the coordinator crashes | all participants' states | commit everywhere | kept |
| a network partition | `{P0}`: pre-commit; `{P1, P2}`: none | commit and abort | **broken** |

With a clean crash the rule works. But under a **network partition** the groups reach different decisions: **inconsistency**. 3PC does not block at the price of losing safety under partitions, so it is hardly used in practice. The real solution is **consensus on the commit decision** (Paxos Commit, Spanner transactions over Paxos/Raft; ⚠️ from literature, [module 14](../14-spanner-and-newsql/overview.en.md)): the coordinator stops being a single point of failure.


## Compensations: what counts as a rollback

- A compensation must be **idempotent** (it may be repeated) and, as far as possible, **commutative**.
- Not everything is compensable: a sent email cannot be taken back — such steps are placed **last** (a "pivot" and retriable steps after it) ⚠️ from literature.
- The visibility of intermediate states calls for **semantic locks** (an "in progress" flag) and handling of anomalies (a dirty read between steps).

## Orchestration and choreography

| Approach | How | Pros | Cons |
|---|---|---|---|
| Orchestration | a central service drives the saga | all the logic is visible, easier to debug | a single point of complexity |
| Choreography | services react to each other's events | loose coupling | the logic is scattered, the end-to-end flow is hard to grasp |

## Idempotency and deduplication

Outbox gives "at least once", so the consumer needs an idempotency key (in the model — the order `id`) and **storage of processed keys in the same transaction** as the effect. The link to retries and timeouts — [module 01](../01-fundamentals/advanced.en.md) and [module 03](../03-communication/advanced.en.md).

## An alternative to outbox: change capture

Instead of the relay polling an outbox table, it can read the DB log (change data capture, CDC) ⚠️ from literature. The guarantee is the same: "at least once", order within a key.

## Checklist

- Is a cross-service transaction needed at all? Often service boundaries were drawn badly.
- If 2PC is needed — why, with what lock timeout; who recovers "hung" prepared transactions.
- Compensations are idempotent; irreversible steps go last.
- Events are published through outbox, consumers are idempotent.
- Sagas and outbox are tested by injecting failures between steps ([module 16](../16-testing-distributed-systems/overview.en.md)).

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- Gray, Lamport. Consensus on Transaction Commit, TODS 2006
- Skeen. Nonblocking Commit Protocols, SIGMOD 1981
- Garcia-Molina, Salem. Sagas, SIGMOD 1987
- Richardson. Pattern: Transactional outbox, microservices.io
- Kleppmann. Designing Data-Intensive Applications, глава 9 / chapter 9
