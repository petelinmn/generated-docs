---
title: "CRDT and conflict resolution"
lang: en
track: distributed-systems
kind: module
doc: overview
slug: 11-crdt
part: 2
levels: [1, 2, 3, 4]
tags: [crdt, conflict-resolution, last-write-wins, or-set, g-counter, operational-transformation, eventual-consistency, replication]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# CRDT and conflict resolution

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A CRDT is a data type whose replicas converge without coordination: its merge function is commutative, associative and idempotent. In the model a `max` merge gave one state over 200 delivery orders, an addition merge gave 10 different ones. LWW converges but silently loses a later write when clocks disagree. Convergence does not keep invariants: two sellers of the last item ended at a stock of `-1`.

## Key ideas

- A conflict means concurrent writes: neither has seen the other.
- Convergence comes from the merge: commutative, associative, idempotent.
- A G-Counter keeps a slot per replica and takes the maximum; a PN-Counter is two of them.
- LWW is simple but drops writes and depends on clocks.
- An OR-Set removes only the additions it has seen: a concurrent add wins.
- Convergence does not protect invariants such as "stock is not below zero".

## Minimal example

Two like counters after exchanging state:

```mermaid
flowchart LR
    A["a: {a: 2}"] --> M["max merge:<br/>{a: 2, b: 1} = 3"]
    B["b: {b: 1}"] --> M
```


## When to use and when not to

- ✅ Writes are accepted independently: offline clients, several datacenters, collaborative editing.
- ✅ Counters, sets, user presence.
- ❌ Uniqueness, money, limited stock — coordination is needed.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | G-Counter, LWW, OR-Set |
| [2. Advanced](advanced.en.md) | merge laws, state/op-based, invariants, OT |
| [3. Expert](expert.en.md) | internals, type reference, gotchas, questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Consistency models](../06-consistency-models/overview.en.md)
- [Time and ordering](../02-time-and-ordering/overview.en.md)
- [CAP and PACELC](../07-cap-and-pacelc/overview.en.md)
- [Next module: partitioning](../12-partitioning-and-hashing/overview.en.md)
- [Leaderless systems](../13-dynamo-and-leaderless/overview.en.md)
- [Redis: replication and Sentinel](../../../redis/modules/09-replication-and-sentinel/overview.en.md)
- [Track glossary](../../glossary.en.md)
