---
title: "Consistency models: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 06-consistency-models
part: 2
tags: [consistency-models, linearizability, sequential-consistency, causal-consistency, eventual-consistency, read-your-writes, monotonic-reads, session-guarantees, jepsen]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Consistency models: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Replication basics](../05-replication-basics/basics.en.md), [Time and ordering](../02-time-and-ordering/basics.en.md) · **Time:** ~2 h

When data is replicated and clients work in parallel we must agree on **what exactly a reader may see**. These agreements are **consistency models**. They form a hierarchy: the stronger the model, the easier it is for a programmer to reason, but the more expensive (latency, unavailability under failures). The module gives definitions and works through them on short operation histories.

## What this module is about

A user changed an avatar in a profile and on refreshing the page sees the old one. The data did not vanish: the read went to a lagging copy. What guarantees can be given to a reader at all and what do they cost? These are consistency models: from the strongest (linearizability, "as if there were one copy") to weak ones (eventual consistency). The module shows the hierarchy of models, checking histories of operations for admissibility and "session" guarantees — reading your own writes and monotonic reads — which suffice for most applications. The running example is the profile of a shop user with an avatar. It builds on [module 05](../05-replication-basics/basics.en.md) (lagging copies and a read from a follower) and [module 02](../02-time-and-ordering/basics.en.md) (order by causality).

By the end of the module the reader can:

- name the main consistency models and tell strong from weak;
- check a short history of operations for linearizability and sequential consistency;
- describe session guarantees and ways to provide them without linearizability;
- explain why strong models are more expensive in latency and availability.

## Linearizability

**Linearizability** is the strongest common model for a single object: the system behaves as if there is **one copy** and each operation happens instantaneously at some moment between its start and end. Formally: there is a total order of all operations that

1. **respects real time**: if operation *a* finished before *b* started, then *a* is before *b*;
2. **is legal**: a read returns the value of the last write (for a register).

## Sequential consistency

**Sequential consistency** is weaker: a common order is needed that keeps only **each process's own order of operations**; real time is not taken into account. Everyone sees the same order, but it may lag behind real time.

```mermaid
flowchart TD
    H[history of operations] --> P{is there a common order<br/>where every read returns<br/>the last write?}
    P -->|no| N[not consistent]
    P -->|yes, keeping each process's order| S[sequentially consistent]
    S --> R{does that order never reorder<br/>non-overlapping operations?}
    R -->|yes| L[linearizable]
    R -->|no| S2[sequential only]
```

Five small histories. `w(1)` is a write of a value, `r→1` a read that returned it; the brackets give the operation's time interval; the register starts at 0.

| History | Operations | Linearizable | Sequentially consistent |
|---|---|---|---|
| H1: a read sees a completed write | P1: `w(1)` [0,2]; P2: `r→1` [3,4] | yes | yes |
| H2: a stale read after a write | P1: `w(1)` [0,2]; P2: `r→0` [3,4] | no | yes |
| H3: new, then old | P1: `w(1)` [0,1]; P2: `r→1` [2,3]; P3: `r→0` [4,5] | no | yes |
| H4: writes seen out of order | P1: `w(1)` [0,1], `w(2)` [2,3]; P2: `r→2` [4,5], `r→1` [6,7] | no | no |
| H5: reads during a long write | P1: `w(1)` [0,5]; P2: `r→0` [1,2]; P3: `r→1` [3,4] | yes | yes |

- **H1**: a read that started after the write completed sees it — allowed everywhere.
- **H2** is a **stale read**: the write of `1` completed at time 2, and a read started at 3 returned 0. Not linearizable (real time is violated) but sequentially consistent: one may consider that the read "happened before" the write.
- **H3** is "new, then old": P2 saw `1`, and P3 saw `0` **after that**. Not linearizable but sequentially consistent.
- **H4**: P1 wrote `1` then `2`, and P2 read `2` then `1`. The order of one process's writes is broken: **not** sequentially consistent either.
- **H5**: reading `0` and reading `1` during a long write is allowed: the operation "happens" somewhere inside its interval.


## Causal consistency

**Causal consistency** only requires that **causally related** operations (["happened before"](../02-time-and-ordering/basics.en.md)) are seen in one order; concurrent ones may be seen in different orders. The classic example: a reply to a photo must not be visible before the photo itself.

```mermaid
sequenceDiagram
    participant A as Photo author
    participant B as Commenter
    participant R as Reader's replica
    A->>B: photo (x)
    B--)R: reply "nice photo!" (depends on the photo)
    Note over R: no photo yet
    A--)R: photo
    Note over R: now apply the photo, then the reply
```

The network delivered the reply to the replica before the photo. What a reader sees between the two deliveries:

| Replica | Reply | Photo |
|---|---|---|
| applies everything at once | visible | missing |
| causal delivery | held back, not visible | missing |

Without causal delivery the reader sees a reply with no photo. With it the replica **holds back** an update until everything it depends on has arrived. In the end both replicas reach the same state.


## Eventual consistency

**Eventual consistency**: if new writes stop, all replicas will **eventually** reach the same value. It is a very weak guarantee: it says nothing about what is visible in the meantime or about **which** value they converge to. Convergence needs a conflict resolution rule.

```mermaid
sequenceDiagram
    participant R1 as Replica 1
    participant R2 as Replica 2
    Note over R1: receives x=A, then x=B
    Note over R2: receives x=B, then x=A
    Note over R1,R2: "apply the last to arrive": B and A, diverged for good
    Note over R1,R2: "the larger stamp wins" (B's is larger): B and B
```

| Rule | Does the result depend on delivery order | Do the replicas converge |
|---|---|---|
| apply the last to arrive | yes | not necessarily |
| last by timestamp wins (LWW) | no | yes |

If replicas simply apply the last write to arrive, then with different delivery orders they **diverge** for good. The LWW rule makes the result independent of the order. But LWW may [lose a write](../02-time-and-ordering/basics.en.md); convergence without loss is given by [CRDTs](../11-crdt/overview.en.md).


## Key points

- Linearizability: "one copy" with real time; sequential — only per-process order.
- Causal: causally related operations are seen in one order.
- Eventual: they will converge, but when and to what is determined by the merge rule.
- The weaker the model, the higher the availability and speed, but the harder the application logic.

## An analogy: several newspaper kiosks

A newspaper comes out at the main printing house and kiosks get it with different delays. A strict model is a ban on selling yesterday's issue until the printing house has confirmed there is no new one: reliable but a kiosk is sometimes closed. A weak model is to sell what is there: fast but a reader who bought a fresh issue in the morning may see yesterday's at another kiosk in the evening. A session guarantee is that the reader carries the number of the last issue bought and a kiosk must sell no older.

```mermaid
flowchart TD
    L[linearizability] --> SC[sequential consistency]
    SC --> CC[causal consistency]
    CC --> SG[session guarantees: read-your-writes, monotonic reads]
    SG --> EV[eventual consistency]
```

## A scenario: an avatar and a lagging copy

There is a leader and a follower lagging one write behind. The same session — write an avatar, read, write again, read, synchronise, read — is run under three policies: read from any copy, always from the leader, or "by a version token" (the session remembers the highest version it wrote or read and goes to the leader if the follower is behind it).

```mermaid
flowchart TD
    R[a session's read] --> K{is the follower no older<br/>than the session token?}
    K -->|yes| F[read from the follower]
    K -->|no| L[read from the leader]
    F & L --> T[token = max of the token and the version read]
```

| Step | from any copy (follower) | by version token | always the leader |
|---|---|---|---|
| after writing `avatar=1` | v0, empty | leader: v1 | leader: v1 |
| after writing `avatar=2` | v1, `avatar=1` | leader: v2 | leader: v2 |
| after synchronisation | v2 | follower: v2 | leader: v2 |

The second scenario is two reads in a row after writing `a` and `b`: the first went to the leader and returned `b`, the second to the lagging follower and returned `a`.


### Walkthrough

- From any copy: right after writing the user does not see their own avatar. After the second write they see the first, not the second. Only after synchronisation does `v2` appear. The system lost no data but broke the "read your writes" guarantee.
- By version token: the session remembers the version it wrote and, if the follower is behind, reads from the leader: both writes are visible at once, and after synchronisation reads return to the follower. The leader's load grows only in short windows after a write. This is a session guarantee: it concerns one user and does without expensive linearizability for everyone.
- Always the leader: the same result at the price of all reads going to the leader: followers do not offload it. Choosing between the policies is choosing between simplicity and leader load.
- The two reads `b`, then `a`, violate monotonic reads: the user sees time go backwards. It is cured by tying the session to one copy or by the same version token. The formal models in the sections above (linearizability, sequential consistency, causal) define which histories are allowed; session guarantees are a practical minimum on top of a weak model.


## When to use what

| Model | Guarantee | Price | When |
|---|---|---|---|
| linearizability | one copy in real time | latency, unavailability on a partition | locks, uniqueness, balances |
| sequential | a total order without real time | high | rarely needed on its own |
| causal | causes are visible before effects | dependency marks | comments, feeds |
| session guarantees | own writes, monotonicity | a version token | profiles, carts |
| eventual consistency | copies will converge sometime | minimal | view counters, caches |

Comparison: a strong model is like a transaction with a lock, a weak one is like a cache with a time to live. The price of a strong one is described by the CAP theorem ([module 07](../07-cap-and-pacelc/basics.en.md)): under a network partition one cannot keep both linearizability and availability. Session guarantees are a convenient compromise: the user does not notice the weakness of the model.

## Try it yourself

1. The follower's lag is zero. What does a read from the follower return right after a write?
2. Three writes are made with a lag of two. Which version does the follower see?
3. Does the "always the leader" policy violate monotonic reads?

<details>
<summary>Answers</summary>

1. Version 1: zero lag means synchronous replication, and all session guarantees hold by themselves, but writes become slower.
2. Version 1 (`a`): the follower is two writes behind, so the staleness window grows with the lag.
3. No: the single copy answers sequentially and versions never decrease; the price is all the load on the leader and no reads if it fails.

</details>


## Summary

- A consistency model defines which values a reader is entitled to see.
- Linearizability is "as if one copy" in real time; weaker are sequential, causal, eventual.
- Session guarantees (read-your-writes, monotonic reads) are cheap and cover most application needs.
- The stronger the model, the higher the latency and the lower the availability under network failures.

**Next:** why one cannot have strong consistency and availability at once under a network partition — the exact statement is in the module [CAP and PACELC](../07-cap-and-pacelc/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Herlihy, Wing. Linearizability: A Correctness Condition for Concurrent Objects, TOPLAS 1990
- Lamport. How to Make a Multiprocessor Computer That Correctly Executes Multiprocess Programs, 1979
- Terry et al. Session Guarantees for Weakly Consistent Replicated Data, PDIS 1994
- Vogels. Eventually Consistent, CACM 2009
- Jepsen: Consistency Models (jepsen.io/consistency)
- Bailis et al. Highly Available Transactions: Virtues and Limitations, VLDB 2014
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
