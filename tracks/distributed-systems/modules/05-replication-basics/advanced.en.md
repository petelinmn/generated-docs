---
title: "Replication basics: advanced"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 05-replication-basics
part: 1
tags: [replication, primary-backup, chain-replication, quorum, split-brain, fencing-token, state-machine-replication, read-quorum, write-quorum]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Replication basics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Chain replication

In **chain replication** the replicas form a chain: a write enters the **head**, travels along the chain and is acknowledged by the **tail**; reads go to the tail. The tail sees only writes accepted by everyone, so reading from it is **strongly consistent**; the write load is spread along the chain and the leader does not send data to everyone.

```mermaid
flowchart LR
    C[client] -->|write| H[head] --> M[middle] --> T[tail]
    T -->|acknowledgement| C
    R[reader] -->|read| T
```

| Failure | What the chain does | What is preserved |
|---|---|---|
| middle node | the neighbours connect directly: head → tail | writes `a`, `b` are there, a read returns `b` |
| tail | the previous node becomes the new tail | it has the full log `a`, `b`, `c` |
| head | the next node is declared the head | everything that has passed beyond the head |

In a real chain a write is "in flight" between nodes, and when a link fails the neighbours resend what is missing; a coordinator (a separate service) decides who is in the chain. ⚠️ From literature (van Renesse, Schneider, 2004).


## Split brain and fencing tokens

If the [detector](../04-failure-detection/basics.en.md) was wrong or a node "fell asleep" (a pause), **two leaders** may appear, both accepting writes: **split brain**. The protection is an **epoch** (term, fencing token): each new leader gets a larger number, and the storage rejects writes with an old epoch.

```mermaid
sequenceDiagram
    participant O as Old leader, epoch 1
    participant N as New leader, epoch 2
    participant S as Storage
    O->>S: write (epoch 1): accepted
    Note over O: pause
    N->>S: write (epoch 2): accepted
    Note over O: woke up, thinks it leads
    O->>S: write (epoch 1)
    S-->>O: rejected with fencing: 1 < 2
```

| Fencing | What the storage holds after three writes |
|---|---|
| no | epochs 1, 2, 1: the old leader's write got mixed with the new one's data |
| yes | epochs 1, 2: the late write is rejected |

The epoch is the basis of leader election in [Raft](../08-consensus-and-raft/overview.en.md) (there it is called a term).


## Comparing schemes

| Scheme | Read | Write | Failure | Consistency |
|---|---|---|---|---|
| primary-backup (sync) | primary or backups | through the primary | re-election of the primary | strong when reading from the primary |
| primary-backup (async) | possibly stale | through the primary | writes may be lost | eventual |
| chain | from the tail | through the head | chain reconfiguration | strong |
| quorum W/R | R replicas | W replicas | up to `N − max(W,R)` failures | strong when `W + R > N` (with caveats) |

## State machine replication

The general idea: replicas are deterministic **state machines** fed the **same sequence of commands**; then their states match. The task reduces to agreeing on the **order of commands** — this is consensus ([module 08](../08-consensus-and-raft/overview.en.md)). It is the same principle as in Calvin and [WAL replication](../../../databases-internals/modules/11-replication/advanced.en.md).

## Checklist

- Decide what matters more: not losing a write (synchronous) or latency (asynchronous).
- For quorums `W + R > N`, and `W`, `R` are chosen for fault tolerance; an odd `N`.
- Any leader is protected by an epoch: storage rejects old epochs.
- Do not read your own write from an asynchronous replica without guarantees (read-your-writes).
- Monitor replica lag and the size of the forwarding queue.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- van Renesse, Schneider. Chain Replication for Supporting High Throughput and Availability, OSDI 2004
- Gifford. Weighted Voting for Replicated Data, SOSP 1979
- Schneider. Implementing Fault-Tolerant Services Using the State Machine Approach, ACM Computing Surveys 1990
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Martin Kleppmann. Designing Data-Intensive Applications, chapters 5 and 8 (O'Reilly)
