---
title: "Replication basics: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 05-replication-basics
part: 1
tags: [replication, primary-backup, chain-replication, quorum, split-brain, fencing-token, state-machine-replication, read-quorum, write-quorum]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Replication basics: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Distributed systems fundamentals](../01-fundamentals/basics.en.md), [Failure detection](../04-failure-detection/basics.en.md) · **Time:** ~2 h

**Replication** is keeping copies of data on several nodes. Why: to survive a node failure (**availability**), to read from the nearest or a less loaded copy (**read speed and scale**). The price: the copies must be **kept in sync**, which is the hard part. The module covers three basic schemes — primary-backup, chain replication and quorums — and the danger of "split brain". The analysis uses models and traces. Real experiments with PostgreSQL replication are in [module 11 of "Database internals"](../../../databases-internals/modules/11-replication/basics.en.md).

## What this module is about

Storing orders on a single node is dangerous: its failure would destroy data and stop the shop. Replication keeps copies on several nodes: to survive a failure, to read from the nearest copy and to spread load. The price is that the copies must stay consistent. The module shows the "leader and followers" scheme in three write acknowledgement modes, the loss of acknowledged writes on leader failure and stale reads from a lagging copy; then quorums that do without a dedicated leader. The running example is the shop order log. It builds on [module 01](../01-fundamentals/basics.en.md) (an acknowledgement of a write can be lost) and [module 04](../04-failure-detection/basics.en.md) (a leader failure is noticed late and with errors).

By the end of the module the reader can:

- compare synchronous, semi-synchronous and asynchronous replication by data loss and latency;
- explain stale reads from a copy and a way to avoid them;
- derive the quorum condition `W + R > N` and count how many failures it survives;
- choose a mode for data loss requirements.

## Primary-backup (a leader and followers)

One node — the **primary** (leader) — accepts all writes and forwards them to **backups** (followers, replicas). Reads can go to the primary (always fresh) or to backups (faster and scalable, but possibly stale).

| Mode | When the primary acknowledges a write | If the primary crashes |
|---|---|---|
| synchronous | after backups applied it | no loss, but a write waits for the slowest backup |
| asynchronous | at once, forwarding goes in the background | acknowledged writes may vanish |
| semi-synchronous | after confirmation from some of the backups | no loss with a single failure |

On real PostgreSQL 17.5 asynchronous replication lost 2 of 10 acknowledged writes, synchronous — none ([module 11 of "Database internals"](../../../databases-internals/modules/11-replication/basics.en.md)).

## Quorums

Instead of a leader one can write to **part** of the replicas and read from **part**. Let there be `N` replicas; a write is acknowledged when `W` replicas accepted it; a read asks `R` replicas and takes the **newest** version. If `W + R > N`, any write set and read set **intersect**, and the reader sees the last acknowledged write.

```mermaid
flowchart LR
    subgraph "N = 3, W = 2, R = 2"
      A[(replica 1: v2)]
      B[(replica 2: v2)]
      C[(replica 3: v1)]
    end
    W[write v2] --> A & B
    R[read] --> B & C
    R --> M["takes the maximum: v2"]
```

If the replicas for writing and reading are chosen at random, a read is stale when all `R` asked replicas fall among the `N − W` not updated: the share of such reads is `C(N−W, R) / C(N, R)`.

| N | W | R | `W + R > N` | Share of stale reads right after a write |
|---|---|---|---|---|
| 3 | 1 | 1 | no | 67% |
| 3 | 2 | 1 | no | 33% |
| 3 | 1 | 2 | no | 33% |
| 3 | 2 | 2 | yes | 0 |
| 5 | 3 | 3 | yes | 0 |
| 5 | 2 | 2 | no | 30% |

The condition `W + R > N` is not a probabilistic estimate but a guarantee of intersection: `N` replicas are not enough for two sets of sizes `W` and `R` to be disjoint. The price is visible in a cluster of five replicas:

| W | R | Intersection guaranteed | Writes survive failures of | Reads survive failures of |
|---|---|---|---|---|
| 1 | 5 | yes | 4 | 0 |
| 2 | 4 | yes | 3 | 1 |
| 3 | 3 | yes | 2 | 2 |
| 4 | 2 | yes | 1 | 3 |
| 5 | 1 | yes | 0 | 4 |
| 2 | 2 | no | 3 | 3 |
| 3 | 2 | no | 2 | 3 |

The larger `W`, the fewer failures a **write** survives (`N − W`); the larger `R`, the fewer a **read** survives. The popular configuration is `W = R = ⌊N/2⌋ + 1` (a majority), which survives `⌊(N−1)/2⌋` failures for both writes and reads. With `N=5, W=R=3` any two replicas may be unavailable and a read still returns the last write; when three are unavailable a write is **rejected**: fewer than `W` are alive.


## Key points

- Replication gives availability and read scale at the price of keeping copies in sync.
- Synchronous replication does not lose data but is slower; asynchronous is faster but may lose.
- Quorums: `W + R > N` guarantees the write and read sets intersect.
- A majority `W = R = ⌊N/2⌋ + 1` survives the failure of a minority.

## An analogy: a journal copied into several notebooks

A secretary writes orders into a main notebook and copies them into two spare ones. They can tell the client "accepted" right after writing into the main one (fast but if the main one is stolen the last entries vanish), after the first spare (almost safe) or after both (safe but the client waits for the slowest copier). And someone reading a spare notebook may not see what the secretary has just written into the main one.

```mermaid
flowchart LR
    C[client] -->|write| P[primary]
    P -->|replicate| B1[backup 1]
    P -->|replicate| B2[backup 2]
    P -.->|ack after: 0 = async, 1 = semi, 2 = sync| C
    R[reader] -->|may be stale| B2
```

## A scenario: a leader failure under three acknowledgement modes

There is a primary `P` and two backups `B1`, `B2`; a write is appended to the primary's log and its delivery to the backups is queued. The mode decides how many deliveries the client waits for before "ok": `sync` two, `semi` one, `async` none. Background replication is slower than the writes: one queued delivery happens per write. A client makes five writes, then the primary dies and the backup with the longest log becomes the new primary.

```mermaid
sequenceDiagram
    participant C as Client
    participant P as Primary P
    participant B1 as Backup B1
    C->>P: order-4
    P-->>C: ok (async: without waiting for a copy)
    C->>P: order-5
    P-->>C: ok
    Note over P: P crashed, deliveries of order-4 and order-5 are gone
    Note over B1: the new primary: order-1…order-3
```

| Mode | Acknowledged to the client | Present on the new primary | Lost |
|---|---|---|---|
| async | 5 | 3 | order-4, order-5 |
| semi | 5 | 5 | nothing |
| sync | 5 | 5 | nothing |

The same delivery queue explains reads from a backup: until a delivery happens the backup does not know about the write.

| Moment | What a read from a backup returns |
|---|---|
| right after writing "cart: book" (async) | nothing |
| after the background delivery | cart: book |


### Walkthrough

- `async`: the client was told "accepted" five times, but the new primary knows only three writes: `order-4` and `order-5` are lost although they were acknowledged. This is the price of speed: the answer is given before the write has been copied even once. For an order log such a loss is unacceptable, for a news feed it is acceptable.
- `semi`: waiting for one backup is enough for no loss under one failure: some backup has all acknowledged writes, and it will be chosen as the new primary (provided the fullest log is chosen). `sync` loses nothing, but a write waits for the slowest backup, and one unavailable backup stops writes altogether. So in practice the semi-synchronous mode is often taken.
- Reading from a backup: right after a write the backup is still empty, after replication it sees the write. A user who has just put an item in the cart and reloaded the page may "lose" it if the read went to a lagging copy. This violates "read your writes"; it is cured by reading from the primary for recent writes or by tying the client to a version mark.
- Quorums (the section above) do without a leader: with `N` replicas a write goes to `W`, a read asks `R`, and with `W + R > N` any two sets intersect, so a read sees the last write. The larger `W`, the fewer failures a write survives (`N − W`); the larger `R`, the fewer a read survives.


## When to use what

| Mode | Loss on leader failure | Write latency | When |
|---|---|---|---|
| asynchronous | possible | minimal | feeds, metrics, replicas for analytics |
| semi-synchronous | none with a single failure | medium | the main option for orders |
| synchronous | none | maximal, depends on the slowest | strict requirements, close replicas |
| a quorum `W+R>N` | none with the right `W`, `R` | depends on `W` | no single leader, many regions |
| a single copy | complete on failure | minimal | a cache, data can be restored |

Comparison: in relational databases these modes are enabled by a setting (for example synchronous replication in PostgreSQL: [replication in "Database internals"](../../../databases-internals/modules/11-replication/basics.en.md)) and leaderless stores like Dynamo use quorums ([module 13](../13-dynamo-and-leaderless/basics.en.md)). The choice is determined by the price of losing the last second of data.

## Try it yourself

1. Three writes in `async` mode without a single background delivery, then the primary crashes. What does the new primary get?
2. Eight writes in `async` mode with background delivery. How many writes are lost?
3. How many deliveries does the client wait for in `sync`, `semi` and `async` modes?

<details>
<summary>Answers</summary>

1. An empty log: not a single write was copied. Speed without replication means one copy.
2. Four: the backup received four of the eight writes. The lag grows while background replication is slower than the writes.
3. Two, one and none: the number of awaited deliveries determines both the reliability and the latency of a write.

</details>


## Summary

- Replication gives availability and read scale at the price of copy consistency.
- The asynchronous mode can lose acknowledged writes; the synchronous one does not but is slower.
- A read from a lagging copy may not see one's own write.
- A quorum `W + R > N` guarantees the intersection of a write and a read; a majority survives the failure of a minority.

**Next:** copies can diverge and the "latest value" depends on whom you ask. What guarantees can be given to a reader at all and what they cost is in the module [Consistency models](../06-consistency-models/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- van Renesse, Schneider. Chain Replication for Supporting High Throughput and Availability, OSDI 2004
- Gifford. Weighted Voting for Replicated Data, SOSP 1979
- Schneider. Implementing Fault-Tolerant Services Using the State Machine Approach, ACM Computing Surveys 1990
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Martin Kleppmann. Designing Data-Intensive Applications, chapters 5 and 8 (O'Reilly)
