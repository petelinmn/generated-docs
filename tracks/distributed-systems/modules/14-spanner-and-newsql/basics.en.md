---
title: "Spanner and NewSQL: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 14-spanner-and-newsql
part: 3
tags: [spanner, newsql, truetime, commit-wait, external-consistency, distributed-sql, snapshot-isolation, two-phase-commit]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Spanner and NewSQL: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Distributed transactions](../10-distributed-transactions/basics.en.md), [Consensus and Raft](../08-consensus-and-raft/basics.en.md), [Time and ordering](../02-time-and-ordering/basics.en.md) · **Time:** ~3 h

Manual sharding takes transactions and cross-shard JOINs away from a database. **NewSQL**, or distributed SQL, systems (Spanner, CockroachDB, YugabyteDB, TiDB) keep SQL and transactions and handle distribution themselves. You have seen their building blocks: [partitioning](../12-partitioning-and-hashing/basics.en.md), [consensus](../08-consensus-and-raft/basics.en.md) and [2PC](../10-distributed-transactions/basics.en.md).

## What this module is about

Manual splitting of data into shards takes transactions and cross-shard joins away from a database. Distributed SQL systems (NewSQL: Spanner, CockroachDB, YugabyteDB, TiDB) keep SQL and transactions and take distribution upon themselves: tables are cut into ranges, each range is replicated by a consensus group and transactions across ranges go through two-phase commit. The module shows three ideas: versioning (MVCC) and reading a snapshot by a timestamp, the problem of timestamps from different clocks and commit wait in Spanner. The running example is a money transfer between two accounts in different ranges. It builds on [module 08](../08-consensus-and-raft/basics.en.md) (consensus groups), [module 10](../10-distributed-transactions/basics.en.md) (2PC), [module 02](../02-time-and-ordering/basics.en.md) (clocks diverge) and [module 12](../12-partitioning-and-hashing/basics.en.md) (key ranges); row versions in an ordinary DBMS are in [Database internals](../../../databases-internals/overview.en.md).

By the end of the module the reader can:

- explain how a distributed SQL system is built: ranges, consensus groups, 2PC;
- read a consistent snapshot of data by a timestamp without locks;
- show how timestamps from different clocks break the order of transactions;
- explain commit wait and its price `2ε`.

## The architecture in a minute

A table is split into key ranges (splits in Spanner, ranges in CockroachDB, regions in TiKV). Every range is replicated by a Paxos or Raft group with a leader. A transaction touching several ranges goes through 2PC where **a participant is a group, not a machine**: a node failure is survived by electing a new leader, and the decision is not lost.

## The timestamp problem

MVCC and the ordering of transactions need a timestamp for every commit. It cannot be taken from local clocks.

```mermaid
sequenceDiagram
    participant A as Node A (clock 5 ms fast)
    participant B as Node B (clock 4 ms slow)
    Note over A: true time 1000 — commit of T1, timestamp 1005
    A-->>B: the client got the confirmation of T1
    Note over B: true time 1002 — commit of T2, timestamp 998
    Note over A,B: by timestamps T2 is before T1
```

`T2` started after `T1` was confirmed but got a smaller timestamp: a reader going by timestamps sees `T2` without `T1`. The guarantee that the order of timestamps matches the real order is called **external consistency**, that is [strict serializability](../06-consistency-models/expert.en.md).


## TrueTime and commit wait

**TrueTime** returns not a moment but an interval `[earliest, latest]` containing the true time; `ε` is half its width. A transaction takes the timestamp `s = latest` and **waits** until `earliest > s` before announcing the commit.

```mermaid
sequenceDiagram
    participant Cl as Client
    participant L as Group leader
    participant TT as TrueTime
    L->>TT: now()
    TT-->>L: [t − ε, t + ε]
    Note over L: timestamp s = t + ε
    Note over L: replication and waiting until earliest > s
    L->>TT: now()
    TT-->>L: earliest > s
    L-->>Cl: committed with timestamp s
    Note over Cl: the next transaction gets a timestamp greater than s
```

| `ε` | Without waiting | With waiting | Added latency |
|---|---|---|---|
| 1 ms | the order is broken in 2933 pairs out of 10,000 | 0 | 2 ms |
| 7 ms | the order is broken in 4641 pairs out of 10,000 | 0 | 14 ms |

The numbers are for a model in which the error of every clock is uniformly distributed within `±ε` and `T2` starts within 1 ms after `T1` is confirmed. The added latency equals `2ε`. Hence the interest in precise clocks: the smaller the error, the cheaper the guarantee.


## What to remember

- Data is split into ranges, each a separate consensus group.
- A transaction within a group is cheaper than one across groups.
- 2PC over replicated participants does not hang on the failure of one machine.
- Timestamps from different clocks without a correction break ordering.
- Commit wait: do not report a commit until its timestamp is certainly in the past.
- MVCC gives consistent snapshot reads without locks.

## An analogy: a bank statement as of a date

A statement "as of the 25th" does not depend on what happens today: the bank stores all versions of a balance with dates and on request takes the last version not later than the given date. So the statement always adds up: the sum on two accounts after a transfer equals the sum before it or the transfer is seen entirely or not seen. But if clocks in two branches diverged a transfer could get a later date in one branch than a transaction that started after it and the order would be broken. A bank with precise clocks first waits until the "transfer date" has certainly arrived everywhere and only then answers the client.

```mermaid
flowchart LR
    T[transaction: alice -30, bob +30] --> C{touches how many ranges?}
    C -->|1| G1[one consensus group: cheap]
    C -->|2+| P[2PC across groups]
    P --> W[commit wait: ts is certainly past]
    W --> A[answer client]
    R[read-only query] --> S[snapshot at ts: no locks]
```

## A scenario: a transfer across ranges and snapshots by timestamp

Every range (a consensus group in a real system) keeps for a key "commit timestamp — value" versions. A **snapshot read** at timestamp `ts` takes the latest version not later than `ts` and needs no locks. The accounts of Alice and Bob lie in different ranges, at timestamp 10 each holds 100. Then two transfers happen: 30 at timestamp 20 and 50 at timestamp 30; both writes of each transfer get **one** timestamp and 2PC provides atomicity.

| Range | Key | ts 10 | ts 20 | ts 30 |
|---|---|---|---|---|
| 1 | alice | 100 | 70 | 20 |
| 2 | bob | 100 | 130 | 180 |

```mermaid
sequenceDiagram
    participant Co as Coordinator
    participant R1 as Range 1 (alice)
    participant R2 as Range 2 (bob)
    Co->>R1: prepare: alice = 70
    Co->>R2: prepare: bob = 130
    R1-->>Co: ready
    R2-->>Co: ready
    Note over Co: commit timestamp 20
    Co->>R1: commit, ts = 20
    Co->>R2: commit, ts = 20
```

**1. Snapshots at different timestamps** (the sum must always be 200):

| Read timestamp | alice | bob | sum |
|---|---|---|---|
| 10 | 100 | 100 | 200 |
| 20 and 25 | 70 | 130 | 200 |
| 30 and later | 20 | 180 | 200 |

**2. Reading "the latest" from different ranges.** A third transfer with timestamp 40 is in progress: the new version `alice = 0` is already visible while Bob's paired write is not.

| Way of reading | alice | bob | sum |
|---|---|---|---|
| the latest version in every range | 0 | 180 | 180 — inconsistent |
| a snapshot at timestamp 39 | 20 | 180 | 200 |

**3. Who needs 2PC:**

| Keys of the transaction | Ranges | Commit |
|---|---|---|
| alice | 1 | one consensus group, no 2PC |
| alice, bob | 2 | 2PC across consensus groups |


### Walkthrough

- Table 1: a snapshot read at any timestamp gives the sum 200: at timestamp 20 the first transfer is already visible entirely (70 and 130), at 25 the same, at 30 both. A reader does not block writers and does not see half a transfer. This is how long analytical queries work without stopping writes.
- Table 2: if the "latest" is read from each range at different moments a mix of snapshots can be obtained — here the second half of a transfer is not yet written and the sum is 180 instead of 200. So a reader picks one timestamp and reads all ranges at it: the snapshot at timestamp 39 gives 200.
- Table 3: a transaction in one range goes through one consensus group and is cheap; a transaction touching two ranges requires 2PC between groups. So keys that change together are put into one range (a parent and child rows). Because the groups are replicated 2PC does not hang when one machine fails, unlike the naive variant from [module 10](../10-distributed-transactions/basics.en.md).
- But the commit timestamp must reflect the real order. If taken from local clocks a transaction that started after another was acknowledged may get a smaller timestamp and be ordered earlier — this is shown in the section "The timestamp problem" above. Spanner takes the upper bound of the TrueTime interval and waits until it has certainly passed: ordering violations 0, the price of waiting `2ε` (in the model of the section on commit wait: 2 ms at `ε` = 1 ms and 14 ms at `ε` = 7 ms). The more precise the clocks the cheaper the guarantee.

## When to use what

| Solution | Suits | Does not suit, better |
|---|---|---|
| distributed SQL (Spanner, CockroachDB) | transactions and scale at once | small data: a single DBMS is simpler and faster |
| one DBMS with replicas | data fits, simplicity is needed | writes do not scale beyond one node |
| manual sharding | full control | no transactions across shards |
| leaderless stores ([module 13](../13-dynamo-and-leaderless/basics.en.md)) | always available writes | transactions are needed |
| NoSQL with local transactions | access by key | joins and integrity constraints |

Comparison: distributed SQL takes write latency (consensus in several zones plus commit wait) in exchange for consistency at scale. For many systems PostgreSQL with a replica is enough ([PostgreSQL](../../../postgresql/overview.en.md)) and a move to NewSQL is justified when a single write node cannot cope or geo-distribution is needed.

## Try it yourself

1. Read a snapshot at timestamp 19. What do you see?
2. Suppose a transfer of 10 at timestamp 40 wrote only Alice's side. What is the sum at timestamp 40 and what does it show?
3. Why does a reading transaction not block writers?

<details>
<summary>Answers</summary>

1. `100` and `100`: the state before the first transfer. A snapshot "in the past" does not change until versions are removed by garbage collection.
2. The sum is 190: half the writes without the other side. Atomicity is not provided by MVCC itself — it is provided by commit (2PC or consensus) which writes either both sides with one timestamp or neither.
3. It reads versions committed not later than its timestamp and writers create new versions with a larger timestamp: reads and writes work with different versions of the same data.

</details>

## Summary

- Distributed SQL cuts tables into ranges, replicates each by a consensus group and joins transactions across ranges via 2PC.
- MVCC stores versions: a snapshot read at a timestamp is consistent and does not block writes.
- Timestamps from different clocks break the order; Spanner bounds the clock error and waits `2ε` before answering.
- The price of distributed SQL is write latency; it is not needed for small data.

**Next:** so far nodes were assumed honest and simply failing. What if a node deliberately lies or acts maliciously is in the module [Byzantine faults](../15-byzantine-faults/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- Corbett et al. Spanner: Google's Globally-Distributed Database, OSDI 2012
- Brewer. Spanner, TrueTime and the CAP Theorem, Google, 2017
- Taft et al. CockroachDB: The Resilient Geo-Distributed SQL Database, SIGMOD 2020
- Huang et al. TiDB: A Raft-based HTAP Database, VLDB 2020
