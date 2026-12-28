---
title: "Leaderless systems: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 13-dynamo-and-leaderless
part: 3
tags: [leaderless, dynamo, quorum, sloppy-quorum, hinted-handoff, read-repair, anti-entropy, merkle-tree, tombstone]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Leaderless systems: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Replication basics](../05-replication-basics/basics.en.md), [Partitioning and hashing](../12-partitioning-and-hashing/basics.en.md) · **Time:** ~3 h

**Leaderless replication** chooses no primary replica: a write goes to `N` nodes and succeeds after `W` acknowledgements, a read asks `R`. There is no leader failover — no downtime when one fails — but conflicts and divergence are yours to heal. "Dynamo style" comes from the Amazon paper; the DynamoDB service is built differently.

## What this module is about

For a shop cart downtime while a new leader is chosen is unacceptable: a customer must always be able to add an item. Leaderless replication (the Dynamo style) does not choose a leader: a write goes to several nodes and is successful after `W` acknowledgements, a read asks `R` nodes. The section below shows a sloppy quorum and hinted handoff when a node is unavailable. This module adds the second half of the picture: how concurrent versions (siblings) are stored, how vector clocks detect them, how an application merges them and how copies find divergence with a background exchange. The running example is the cart `cart:7`. It builds on [module 05](../05-replication-basics/basics.en.md) (quorums), [module 02](../02-time-and-ordering/basics.en.md) (vector clocks), [module 11](../11-crdt/basics.en.md) (merge without coordination) and [module 12](../12-partitioning-and-hashing/basics.en.md) (which nodes are responsible for a key).

By the end of the module the reader can:

- explain how a leaderless system stays available during failures;
- describe storing concurrent versions and the role of vector clocks;
- merge versions in the application and write the result with a dominating clock;
- explain how background reconciliation (anti-entropy) finds divergence of copies.

## Sloppy quorum and hints

A key has a list of its "own" nodes (the preference list), here `A`, `B`, `C`. A **strict quorum** accepts a write only on them. A **sloppy quorum** writes to a spare in place of an unreachable node and leaves it a **hint**: whom this write is for.

Nodes `B` and `C` are unreachable, `N = 3`, `W = 2`:

```mermaid
sequenceDiagram
    participant Cl as Client
    participant A
    participant B as B (down)
    participant C as C (down)
    participant D as D (spare)
    participant E as E (spare)
    Cl->>A: strict quorum: v1
    Note over Cl,A: one ACK out of two — failure
    Cl->>A: sloppy quorum: v2
    Cl->>D: v2, hint "for B"
    Cl->>E: v2, hint "for C"
    Note over Cl,E: enough ACKs — success
```

| Step | A | B | C | D | E | Answer to the client |
|---|---|---|---|---|---|---|
| strict write of v1 | v1 | — | — | — | — | error |
| sloppy write of v2 | v2 | — | — | hint for B | hint for C | success |
| `B`, `C` are back, `A` failed; a read with `R=2` from `B` and `C` | ⛔ | empty | empty | hint for B | hint for C | no value |

The write was accepted but a read from the home nodes sees nothing: the `W=2` acknowledgements came partly from nodes outside the list. The condition `W + R > N` guarantees nothing here.


## Hinted handoff

When the owners return, the spare nodes hand the writes over to them.

```mermaid
sequenceDiagram
    participant D
    participant E
    participant B
    participant C
    D->>B: v2 from the hint
    E->>C: v2 from the hint
    B-->>D: accepted, the hint can be dropped
    C-->>E: accepted, the hint can be dropped
    Note over B,C: a read with R=2 now sees v2
```

Hints are an optimization, not a guarantee: if a spare node loses its disk before the handoff, the write may remain on a minority of copies or be lost.


## Read repair

Reading from several replicas, the coordinator notices the laggards and writes the new version to them.

```mermaid
sequenceDiagram
    participant Co as Coordinator
    participant B
    participant C as C (missed v3)
    Co->>B: read
    Co->>C: read
    B-->>Co: v3
    C-->>Co: v2
    Co->>C: read repair: v3
    Note over B,C: a second read finds no divergence
```

The read itself found the lagging replica and repaired it. Keys that nobody reads are not restored this way — they need a background reconciliation.


## What to remember

- `W + R > N` makes quorums overlap but does not give linearizability.
- A sloppy quorum writes to stand-in nodes for availability and breaks the overlap.
- Hinted handoff returns writes to their owners.
- Read repair fixes what is read; anti-entropy fixes the rest.
- Merkle trees find differences by comparing a small share of hashes.
- A deletion is a write of a tombstone.

## An analogy: several secretaries without a boss

In a company three secretaries keep one client folder and there is no boss: a client may come to any of them. If two recorded different edits at once, on reconciliation both versions will be in the folder and the one who sees them decides how to combine and signs the result so that it "covers" both. And to avoid checking the whole card file the secretaries compare checksums of drawers and sort out only those where the sums differ.

```mermaid
flowchart LR
    C1[client 1] -->|write| R0[replica 0]
    C2[client 2] -->|write| R1[replica 1]
    R0 <-->|anti-entropy: compare bucket hashes| R1
    R0 --> S["siblings: book | pen"]
    S -->|application merges| M["[book, pen] with dominating clock"]
```

## A scenario: concurrent cart edits and background reconciliation

A replica keeps for a key a list of "vector clock — value" versions: a new version replaces those it dominates, an outdated write is ignored, and concurrent ones are both kept (siblings).

| The stored clock compared with the clock of the write | What the replica does |
|---|---|
| stored is earlier or equal | replaces the version |
| stored is later | ignores the write |
| incomparable (concurrent) | keeps both versions |

The background reconciliation (anti-entropy) does not resend everything: keys are divided into buckets, the replicas compare one hash per bucket (a simplified Merkle tree) and exchange only the keys of the buckets that differ.

Two clients change the cart `cart:7` concurrently through different replicas:

```mermaid
sequenceDiagram
    participant C1 as Client 1
    participant R0 as Replica 0
    participant R1 as Replica 1
    participant C2 as Client 2
    C1->>R0: [book], clock (1,0,0)
    C2->>R1: [pen], clock (0,1,0)
    R0->>R1: sync: bucket hashes
    R1-->>R0: one bucket differs
    R0->>R1: exchange the versions of this bucket
    Note over R0,R1: both have two versions — siblings
    C1->>R0: merge [book, pen], clock (2,1,0)
    R0->>R1: sync
    Note over R0,R1: one version, hashes equal
```

| Step | Replica 0 | Replica 1 |
|---|---|---|
| 1. concurrent writes | `[book]` (1,0,0) | `[pen]` (0,1,0) |
| 2. after the sync | `[book]` (1,0,0) and `[pen]` (0,1,0) | the same |
| 3. after the merge and a sync | `[book, pen]` (2,1,0) | the same |


### Walkthrough

- Step 1: two clients wrote the cart through different replicas without seeing each other. Each replica knows only its own version: `(1,0,0)` with a book and `(0,1,0)` with a pen. Without a leader nobody chose a winner and the system stayed available for writes.
- Step 2: the reconciliation found that one bucket of hashes differs and exchanged keys only from it. After the exchange both replicas hold two incomparable versions. A read returns both and the client sees that there is a conflict. Comparing all the content would be expensive; a hash tree saves transfer when there are few divergences.
- Step 3: the application merges the versions (the union of items `[book, pen]`) and writes the result with the clock `(2,1,0)` which is larger than both and therefore displaces them. After the exchange the second replica also has one version and the hashes are equal. The merge is the application's responsibility (or a CRDT, [module 11](../11-crdt/basics.en.md)): the store only keeps the conflict and does not resolve it.
- The last price of leaderlessness: weak guarantees. A sloppy quorum (the section below) does not guarantee that a read sees the last write even with `W + R > N` and a deleted value can return if the "tombstone" was cleaned before reconciliation reached a lagging copy.

## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| leaderless (Dynamo, Cassandra, Riak) | always available writes, many regions | strong consistency, transactions |
| with a leader | a simple model, transactions | long downtime when the leader fails |
| merge in the application | your own rules, siblings | hard: easy to make a mistake |
| a CRDT | automatic merge | operations with invariants |
| "last write wins" | loss is acceptable | carts, documents |

Comparison: the model is close to a distributed version control system: branches diverge without locks and the merge is done by a person or a rule. The historical example is the Amazon cart from the Dynamo paper; modern descendants: Cassandra (with a choice of consistency level), DynamoDB, Riak.

## Try it yourself

1. Write the versions `(1,0,0)` then `(2,0,0)` to one replica. How many versions remain?
2. Then write the stale version `(0,0,0)`. What happens?
3. Do the bucket hashes of an empty replica and of a replica with one key match?

<details>
<summary>Answers</summary>

1. One: `(2,0,0)` covers `(1,0,0)` and the old version is displaced.
2. Nothing: the write is ignored because the stored version is newer. Old updates arriving late do not roll data back.
3. No: the hash of the bucket with a key differs and reconciliation will transfer this key.

</details>

## Summary

- Without a leader a write is always accepted but concurrent versions coexist (siblings).
- Vector clocks tell "newer" from "concurrent"; the merge is done by the application or a CRDT.
- Background reconciliation by hash trees finds divergence without a full comparison.
- The price is weak guarantees: a read need not see the latest write.

**Next:** if weak guarantees do not suit and both scale and transactions are needed, systems like Spanner are used which combine consensus and precise clocks. This is the topic of the module [Spanner and NewSQL](../14-spanner-and-newsql/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Merkle. A Digital Signature Based on a Conventional Encryption Function, CRYPTO 1987
- Apache Cassandra documentation: Dynamo architecture (cassandra.apache.org/doc/latest/cassandra/architecture/dynamo.html)
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
