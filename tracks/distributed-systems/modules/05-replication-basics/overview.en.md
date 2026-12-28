---
title: "Replication basics"
lang: en
track: distributed-systems
kind: module
doc: overview
slug: 05-replication-basics
part: 1
levels: [1, 2, 3, 4]
tags: [replication, primary-backup, chain-replication, quorum, split-brain, fencing-token, state-machine-replication, read-quorum, write-quorum]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Replication basics

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Replication gives availability and read scale at the price of keeping copies in sync. Primary-backup is synchronous (no loss, slower) or asynchronous; a chain reads from the tail; quorums with `W + R > N` guarantee that a read sees the last write (a consequence of set intersection). Split brain is cured by epochs and fencing tokens.

## Key ideas

- Replication: availability and read scale against the complexity of synchronization.
- Synchronous replication loses no acknowledged writes; asynchronous does.
- Quorum: `W + R > N` ⇒ the write and read sets intersect.
- A majority `W = R = ⌊N/2⌋ + 1` survives a minority failure.
- A chain: writes through the head, reads from the tail, strong consistency.
- Split brain: two leaders; the protection is an epoch and a fencing token.
- State machine replication reduces to agreeing on the command order.

## Minimal example

Three replicas, a read right after a write:

| Setting | `W + R > N` | Share of stale reads |
|---|---|---|
| W = 2, R = 2 | yes | 0 |
| W = 1, R = 1 | no | 67% |

```mermaid
flowchart LR
    W[write] --> A[(r1)] & B[(r2)]
    R[read] --> B & C[(r3)]
```


## When to use and when not to

- ✅ To choose a replication scheme and quorum parameters for availability and consistency requirements.
- ✅ As a basis for consensus, consistency models and leaderless systems.
- ❌ As a configuration guide for a specific DBMS: PostgreSQL is covered in the "Database internals" module.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | primary-backup, synchrony, W/R/N quorums |
| [2. Advanced](advanced.en.md) | chain replication, split brain and fencing tokens, a comparison of schemes, state machine replication |
| [3. Expert](expert.en.md) | quorums and linearizability, sloppy quorums, chain reconfiguration, leader handover, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: failure detection](../04-failure-detection/overview.en.md)
- [Next module: consistency models](../06-consistency-models/overview.en.md)
- [Consensus and Raft](../08-consensus-and-raft/overview.en.md)
- [Leaderless systems](../13-dynamo-and-leaderless/overview.en.md)
- [Database internals: replication](../../../databases-internals/modules/11-replication/overview.en.md)
- [Kafka](../../../kafka/overview.en.md)
- [Redis](../../../redis/overview.en.md)
- [Track glossary](../../glossary.en.md)
