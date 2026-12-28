---
title: "Leaderless systems"
lang: en
track: distributed-systems
kind: module
doc: overview
slug: 13-dynamo-and-leaderless
part: 3
levels: [1, 2, 3, 4]
tags: [leaderless, dynamo, quorum, sloppy-quorum, hinted-handoff, read-repair, anti-entropy, merkle-tree, tombstone]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Leaderless systems

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

In leaderless (Dynamo-style) systems a client or a coordinator writes to several replicas at once and reads from several. A sloppy quorum accepts a write even when two of the three home nodes are down, but until the hints are handed off reads from those nodes do not see it. Divergence is healed by read repair and anti-entropy with Merkle trees (21 comparisons instead of 1024). Deletion needs a tombstone, or the deleted data comes back.

## Key ideas

- `W + R > N` makes quorums overlap but does not give linearizability.
- A sloppy quorum writes to stand-in nodes for availability and breaks the overlap.
- Hinted handoff returns writes to their owners.
- Read repair fixes what is read; anti-entropy fixes the rest.
- Merkle trees find differences by comparing a small share of hashes.
- A deletion is a write of a tombstone.

## Minimal example

`N = 3`, `W = 2`, home nodes `B` and `C` are unreachable:

| Mode | Write |
|---|---|
| strict quorum | rejected: only `A` is reachable |
| sloppy quorum | accepted: spare nodes with hints answer instead of `B` and `C` |


## When to use and when not to

- ✅ Write availability and predictable latency matter; conflicts can be merged.
- ✅ Large-scale key-value storage across datacenters.
- ❌ Transactions, uniqueness or reading strictly the latest write are needed.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | sloppy quorum, hinted handoff, read repair |
| [2. Advanced](advanced.en.md) | Merkle trees, tombstones, conflicts, N/W/R |
| [3. Expert](expert.en.md) | internals, mechanisms, gotchas, questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Replication basics (quorums)](../05-replication-basics/overview.en.md)
- [Time and ordering](../02-time-and-ordering/overview.en.md)
- [Failure detection](../04-failure-detection/overview.en.md)
- [CAP and PACELC](../07-cap-and-pacelc/overview.en.md)
- [CRDT](../11-crdt/overview.en.md)
- [Partitioning and hashing](../12-partitioning-and-hashing/overview.en.md)
- [Next module: Spanner and NewSQL](../14-spanner-and-newsql/overview.en.md)
- [Track glossary](../../glossary.en.md)
