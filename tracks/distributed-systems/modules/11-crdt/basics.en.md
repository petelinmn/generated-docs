---
title: "CRDT and conflict resolution: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 11-crdt
part: 2
tags: [crdt, conflict-resolution, last-write-wins, or-set, g-counter, operational-transformation, eventual-consistency, replication]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# CRDT and conflict resolution: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Consistency models](../06-consistency-models/basics.en.md), [Time and ordering](../02-time-and-ordering/basics.en.md) · **Time:** ~3 h

If replicas accept writes **independently** (leaderless or multi-datacenter), they are bound to get **concurrent** changes. Those must be merged so that all replicas reach one state. A **CRDT** (conflict-free replicated data type) is a data structure with that merge built in.

## What this module is about

In [module 02](../02-time-and-ordering/basics.en.md) a cart on two devices would lose an item under the "last write wins" policy and vector clocks only detected the conflict leaving the merge to the program. A CRDT (conflict-free replicated data type) is a data structure whose merge is designed so that any copies converge to one state regardless of the order and number of exchanges, without coordination. The module shows such a merge on a cart (a set with removal) and on a likes counter, explains the three properties of a merge and the price: service marks that accumulate. The running example is a cart on three devices without a connection. It builds on [module 02](../02-time-and-ordering/basics.en.md) (concurrent edits) and [module 06](../06-consistency-models/basics.en.md) (eventual consistency).

By the end of the module the reader can:

- name the three properties of a merge: commutativity, associativity and idempotency;
- assemble a counter (G-Counter, PN-Counter) and a set with removal (OR-Set);
- explain the "add wins" semantics and its consequences;
- name the price of a CRDT: metadata and limits on operations.

## A counter that does not lose increments

A plain number cannot be merged: if both replicas added to it, `max` loses an increment and addition counts the shared past twice. A **G-Counter** (grow-only counter) keeps a separate slot for each replica.

| Rule | What it does |
|---|---|
| increment | a replica grows only its own slot |
| merge | the maximum is taken per slot |
| value | the sum of the slots |

```mermaid
sequenceDiagram
    participant A as Replica a
    participant B as Replica b
    Note over A: +1, +1: {a: 2}
    Note over B: +1: {b: 1}
    A->>B: {a: 2}
    B->>A: {a: 2, b: 1}
    A->>B: {a: 2, b: 1} again
    Note over A,B: both have {a: 2, b: 1}, the value is 3
```

Both replicas see 3 although the merge was repeated: the per-slot maximum does not change on repetition.


## Last-writer-wins and its price

An **LWW register** (last-writer-wins) keeps a value with a timestamp and on merge keeps the value with the larger stamp. The replica id breaks ties so that everyone chooses the same one: triples (stamp, replica, value) are compared.

| Write | Stamp | When it was really made |
|---|---|---|
| a: "cart: book" | 105 (the clock runs fast) | earlier |
| b: "cart: book, pen" | 101 | **later** |

```mermaid
flowchart LR
    A["(105, a, book)"] --> M{larger stamp}
    B["(101, b, book, pen)"] --> M
    M --> R["book: on both replicas, in any merge order"]
```

The replicas converged — but on the **old** value: replica `a`'s clock runs fast, and `b`'s later write vanished without an error. On clocks see [time and ordering](../02-time-and-ordering/basics.en.md).


## A set with removal: OR-Set

A set is harder: which wins, a concurrent "add" or "remove"? An **OR-Set** (observed-remove set) answers: a removal affects only the additions the replica has **seen**. Each addition gets a unique tag.

| Operation | What changes in the state |
|---|---|
| add `x` | a pair (x, new tag) appears in `adds` |
| remove `x` | all **visible** tags of `x` go into `removed` |
| merge | the union of `adds` and the union of `removed` |
| value | the elements that have at least one tag not removed |

```mermaid
sequenceDiagram
    participant A as Replica a
    participant B as Replica b
    Note over A: add milk, tag a1
    A->>B: merge
    Note over A: remove milk: a1 removed
    Note over B: add milk, tag b1
    B->>A: merge
    A->>B: merge
    Note over A,B: milk is present: the removal did not see tag b1
```

| Step | Value | What is stored |
|---|---|---|
| concurrent remove and add | milk | tags a1, b1; a1 removed |
| remove after the replica saw both tags | empty | 2 addition tags and 2 tombstones |

The concurrent addition survived the removal (add-wins semantics). Note the last row: the value is empty, but the tags and tombstones remain.


## What to remember

- A conflict means concurrent writes: neither has seen the other.
- Convergence comes from the merge: commutative, associative, idempotent.
- A G-Counter keeps a slot per replica and takes the maximum; a PN-Counter is two of them.
- LWW is simple but drops writes and depends on clocks.
- An OR-Set removes only the additions it has seen: a concurrent add wins.
- Convergence does not protect invariants such as "stock is not below zero".

## An analogy: a shared notebook where entries are only appended

Three people keep a shopping list in notebooks and sometimes compare them. If each only appends lines "added: milk (my mark 7)" and "crossed out: mark 7", then merging notebooks is just merging lines: the order of comparison does not matter, repeating a comparison changes nothing and one can cross out only what one has seen. If someone crossed out milk and another at the same time recorded a new pack with a new mark, in the end milk remains: the crossing out did not see this mark.

```mermaid
flowchart LR
    P[phone] -->|merge| S[server]
    L[laptop] -->|merge| S
    T[tablet] -->|merge| S
    S -->|same state in any order| R[book, ink]
```

## A scenario: a cart on three devices

Three devices edit one cart while offline: the phone adds a book and a pen, the laptop a book and ink, the tablet receives the phone's data and removes the pen.

```mermaid
flowchart TD
    P["phone: book p1, pen p2"] --> S[merge]
    L["laptop: book l1, ink l2"] --> S
    T["tablet: saw p1, p2; removed p2"] --> S
    S --> R["book (p1, l1), ink (l2); pen removed"]
```

| Check | Result |
|---|---|
| all six merge orders of the three replicas | one result: book, ink |
| merging the same replicas again | nothing changes |
| `a` removed the pen while `b` added it again | the pen is on both |

A counter with decrements (a **PN-Counter**, likes) is two grow-only counters: increments and decrements.

| Replica | Added | Subtracted |
|---|---|---|
| x | 5 | 2 |
| y | 3 | 1 |
| after merging, on both | 8 | 3 → value 5 |


### Walkthrough

- Merge orders: six orders gave one result — book, ink. The book is there because the devices added it independently (two tags: `p1` and `l1`), and there is no pen: the tablet saw tag `p2` and removed it. The result does not depend on the order (commutativity, associativity), so the server need not order incoming updates.
- Merging the same replicas again changes nothing (idempotency): a union of sets does not grow from repeats. This matters because the network may deliver an update twice, and no "already processed" bookkeeping is needed.
- An add/remove conflict: `a` removed the pen it had seen while `b` added a new one (with another tag). After merging the pen stayed on both replicas: "add wins". This is a deliberate choice of semantics: a user who added an item does not want the edit erased by someone else's removal. Other tasks choose the opposite.
- A counter with decrements is built from two grow-only ones (increments in one map, decrements in another) and takes the maximum per replica: the total is `5 + 3 − 1 − 2 = 5` on both copies. A plain number cannot be merged: a maximum would lose increments and a sum would count the shared past twice.
- The price: tags and tombstones (removed tags) pile up even after an item is deleted, so production CRDTs periodically clean them once all replicas have confirmed receipt. Also not every operation can be made a CRDT: "the balance is not below zero" needs coordination.


## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| a CRDT | offline edits, many regions, collaborative editing | invariants ("stock ≥ 0"): coordination is needed |
| last write wins | caches, metrics where loss is acceptable | carts, documents |
| vector clocks + application merge | your own merge rules | hard to write correctly |
| a single leader | a simple model | no offline, latency to the leader region |
| operational transformation (OT) | text editors with a server | without a central server |

Comparison: a CRDT is Git where a merge always succeeds and needs no manual resolution. The price is a limit on operations and memory for marks. In industrial form CRDTs exist in Redis Enterprise, Riak, Automerge and Yjs (collaborative editing); about leaderless stores — in [module 13](../13-dynamo-and-leaderless/basics.en.md).

## Try it yourself

1. The tablet, not having received the phone's data, removes "book". Does the book disappear after merging?
2. A pen was removed on one replica and added again there. What is in the cart?
3. What is the value of a new PN-Counter after one decrement?

<details>
<summary>Answers</summary>

1. No: the tablet has no tags for the book, its removal is empty, and the value still contains book. One cannot remove what one has not seen.
2. The pen is there: the new addition gets a new tag, and only the old ones are removed.
3. `-1`: the counter allows negative values; a "not below zero" limit cannot be built into it without coordination.

</details>


## Summary

- CRDTs converge without coordination because the merge is commutative, associative and idempotent.
- A counter keeps a slot per replica and takes the maximum; a PN-Counter is two of them.
- An OR-Set removes only seen additions: a concurrent add wins.
- The price is metadata and the impossibility of expressing invariants that need coordination.

**Next:** when there is more data than fits on one node it must be divided between nodes. How this is done without mass movement when a node is added is in the module [Partitioning and hashing](../12-partitioning-and-hashing/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- Shapiro, Preguiça, Baquero, Zawirski. Conflict-free Replicated Data Types, SSS 2011
- Shapiro et al. A comprehensive study of Convergent and Commutative Replicated Data Types, INRIA RR-7506, 2011
- Ellis, Gibbs. Concurrency control in groupware systems, SIGMOD 1989
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
