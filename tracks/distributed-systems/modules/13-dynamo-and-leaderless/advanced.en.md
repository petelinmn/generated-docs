---
title: "Leaderless systems: advanced theory"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 13-dynamo-and-leaderless
part: 3
tags: [leaderless, dynamo, quorum, sloppy-quorum, hinted-handoff, read-repair, anti-entropy, merkle-tree, tombstone]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Leaderless systems: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Anti-entropy and Merkle trees

Keys that nobody reads are not repaired by read repair. A background process compares the replicas; so as not to send all the data, **Merkle trees** are compared: a leaf is the hash of a record, a node is the hash of its children. If the roots are equal the replicas match; otherwise the descent goes only into the differing branches.

```mermaid
flowchart TD
    R["root ≠"] --> L["branch k1–k4 ="]
    R --> P["branch k5–k8 ≠"]
    P --> P1["k5–k6 ="]
    P --> P2["k7–k8 ≠"]
    P2 --> K7["k7 ≠"]
    P2 --> K8["k8 ="]
```

The root and two hashes at every level are compared, that is `1 + 2·log₂(n)` with one difference:

| Keys | Hashes compared with one difference |
|---|---|
| 8 | 7 |
| 1024 | 21 |
| 1,048,576 | 41 |


## Deletion and tombstones

Three scenarios for a key with value `v` of version 1 on two replicas:

```mermaid
sequenceDiagram
    participant A
    participant B
    participant C as C (long absent, holds v)
    A->>A: delete: tombstone of version 2
    A->>B: sync: the tombstone is newer than v
    Note over A,B: both remember "deleted"
    Note over A,B: the tombstone is garbage-collected
    C->>A: sync: here is a key with value v
    Note over A,C: v is resurrected
```

| Way of deleting | After a sync |
|---|---|
| the key is simply erased on one replica | the value comes back from the other |
| a tombstone | "deleted" wins: it is a newer version |
| the tombstone is already collected and an old replica returns | the value is resurrected |

So a replica absent for longer than the tombstone retention period is not brought back but rebuilt (in Cassandra the period is set by `gc_grace_seconds` ⚠️).


## Concurrent writes

A single version number is a simplification. Concurrent writes are resolved by [LWW on a timestamp](../11-crdt/basics.en.md) (loses data), [vector clocks](../02-time-and-ordering/basics.en.md) returning all concurrent versions (siblings), or [CRDTs](../11-crdt/overview.en.md).

## Tuning N, W, R

| N=3 | Property |
|---|---|
| W=3, R=1 | fast reads; a write does not survive a replica failure |
| W=2, R=2 | quorum overlap, survives one failure |
| W=1, R=1 | minimal latency, stale reads are normal |

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Merkle. A Digital Signature Based on a Conventional Encryption Function, CRYPTO 1987
- Apache Cassandra documentation: Dynamo architecture (cassandra.apache.org/doc/latest/cassandra/architecture/dynamo.html)
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
