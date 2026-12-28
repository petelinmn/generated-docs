---
title: "Spanner and NewSQL: advanced theory"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 14-spanner-and-newsql
part: 3
tags: [spanner, newsql, truetime, commit-wait, external-consistency, distributed-sql, snapshot-isolation, two-phase-commit]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Spanner and NewSQL: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Snapshot reads

All changes of a transaction get **one** timestamp and the old versions are kept ([MVCC](../../../databases-internals/modules/07-mvcc/basics.en.md)). A read "as of `t`" sees a consistent state without locks. A transfer of 30 with timestamp 20:

| Versions | alice | bob |
|---|---|---|
| ts 10 | 100 | 0 |
| ts 20 | 70 | 30 |

| Snapshot at | alice | bob | sum |
|---|---|---|---|
| 15 | 100 | 0 | 100 |
| 20 | 70 | 30 | 100 |
| 25 | 70 | 30 | 100 |

The sum holds at any timestamp: the transfer is visible as a whole or not at all. Such reads can run on the nearest replica if it has already caught up to `t` (Spanner calls this safe time ⚠️).


## The price of commit across geography

Latency is defined by the distance to a majority of replicas: the group leader waits for the fastest followers that together with it make a majority. Illustrative RTTs: eu–us 90 ms, eu–asia 160, us–asia 110, eu–eu2 10.

```mermaid
flowchart LR
    subgraph far["3 regions"]
        L1["eu (leader)"] -->|90| U1[us]
        L1 -.->|160| A1[asia]
    end
    subgraph near["2 close + 1 far"]
        L2["eu (leader)"] -->|10| E2[eu2]
        L2 -.->|90| U2[us]
    end
```

| Replica placement | Commit in one group | 2PC over two groups (prepare + commit record) |
|---|---|---|
| eu, us, asia | ~90 ms | ~180 ms |
| eu, eu2, us | ~10 ms | ~20 ms |

Two close replicas and one far one give a fast commit, but losing the region with two replicas deprives the group of a majority. 2PC adds one more round of replication. Real systems combine and parallelize the rounds (for example parallel commits in CockroachDB ⚠️). The way to choose is [PACELC](../07-cap-and-pacelc/basics.en.md).


## Retrying transactions

Under serializable isolation the system is entitled to abort a transaction because of a conflict. The application must retry the **whole** transaction, reads included.

```mermaid
sequenceDiagram
    participant A as Transaction A (+10)
    participant S as Store
    participant B as Transaction B (+1)
    A->>S: read: value 0, version 0
    B->>S: commit: value 1, version 1
    A->>S: commit "10", had read version 0
    S-->>A: conflict
    A->>S: retry — read: value 1, version 1
    A->>S: commit "11", had read version 1
    S-->>A: success on the second attempt
```

The competitor changed the value during the first attempt; the second read it anew and did not lose its change. Retrying only the write of "10" would overwrite the change of `B`. External effects (emails, payments) inside such a loop are repeated — they are moved out through an [outbox](../10-distributed-transactions/basics.en.md).


## Without atomic clocks

CockroachDB and YugabyteDB use [hybrid logical clocks](../02-time-and-ordering/basics.en.md) and a configured skew bound: on ambiguity a transaction restarts or waits. TiDB gets timestamps from a central service (the timestamp oracle in PD). These are different trade-offs with different guarantees. ⚠️ From papers and documentation.

## Choosing a key

A monotonic primary key (auto-increment, time) sends all inserts to one range — the same problem as in [partitioning](../12-partitioning-and-hashing/basics.en.md). Use UUIDv4, a hash prefix or a compound key.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- Corbett et al. Spanner: Google's Globally-Distributed Database, OSDI 2012
- Brewer. Spanner, TrueTime and the CAP Theorem, Google, 2017
- Taft et al. CockroachDB: The Resilient Geo-Distributed SQL Database, SIGMOD 2020
- Huang et al. TiDB: A Raft-based HTAP Database, VLDB 2020
