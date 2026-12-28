---
title: "Time and ordering of events: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 02-time-and-ordering
part: 1
tags: [logical-clocks, lamport-clock, vector-clock, hybrid-logical-clock, happens-before, clock-skew, last-write-wins, causality, ntp]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Time and ordering of events: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Distributed systems fundamentals](../01-fundamentals/basics.en.md) · **Time:** ~2 h

On one machine a single time counter defines "earlier" and "later". In a distributed system each machine has its own clock, and the clocks diverge. How then do we know what happened first? The module shows why physical clocks cannot be trusted for event order and introduces logical clocks.

## What this module is about

A customer added a book to the cart on a phone and a pen on a laptop, both devices being offline. When the connection appears the system must decide what is in the cart. If the "last write by time" is chosen one of the edits is lost because the device clocks diverge. The module shows why physical clocks cannot be trusted for event order and introduces ordering by causality: the "happened-before" relation, Lamport clocks and vector clocks that can detect concurrent edits. The running example is an order cart on two devices. It builds on [module 01](../01-fundamentals/basics.en.md): nodes work independently and messages are lost and delayed so there is no common "now".

By the end of the module the reader can:

- explain why "last write by time" loses data when clocks are skewed;
- define the "happened-before" relation and concurrency of events;
- compare vector clocks and tell "before", "after" and "concurrent";
- merge concurrent edits instead of silently losing one.

## Physical clocks and their offset

The clocks of different machines differ (skew) and "run away" (drift); synchronization with the [NTP](https://www.rfc-editor.org/rfc/rfc5905) protocol gives a precision on the order of milliseconds, but not zero, and may step time back. If we pick the "last write" by timestamps (last-write-wins, LWW), data is lost. Let node A's clock run 50 ms ahead:

```mermaid
sequenceDiagram
    participant A as Node A, clock +50 ms
    participant S as Store (LWW)
    participant B as Node B, exact clock
    A->>S: true time 1000, stamp 1050
    B->>S: true time 1020, stamp 1020
    Note over S: 1020 is less than 1050: B's write is dropped
```

| Write | True time | Node's clock stamp | Fate |
|---|---|---|---|
| from A | 1000 | 1050 | kept |
| from B (later) | 1020 | 1020 | lost |

Node B wrote its value **later**, but A's stamp is larger, and the store kept the **earlier** write: the later one is lost. Physical clocks give no reliable order of events across machines.


## The "happened-before" relation

Lamport proposed to give up physical time and define the order by causality. Event *a* **happened before** *b* (`a → b`) if:

1. *a* and *b* are on one process and *a* is earlier;
2. *a* is a send of a message and *b* is its receipt;
3. transitivity: `a → c` and `c → b` ⇒ `a → b`.

If neither `a → b` nor `b → a`, the events are **concurrent**: they could not have affected each other. Concurrent does not mean "at the same time" but "without a causal link".

## Lamport clocks

Each process keeps a counter: it increments it on every event, sends it with a message, and on receipt takes `max(own, received) + 1`.

```mermaid
sequenceDiagram
    participant P
    participant Q
    participant R
    Note over P: a, stamp 1
    P->>Q: message, stamp 2
    Note over Q: b = max(0, 2) + 1 = 3
    Note over R: c1…c4, stamps 1, 2, 3, 4
```

| Pair of events | Causal link | Stamps |
|---|---|---|
| `a` (P) and `b` (Q) | `a → b` | 1 < 3 |
| `c4` (R) and `b` (Q) | concurrent | 4 > 3 |

Event `a` on P got 1, the send 2, the receipt on Q 3: `a → b` and `L(a) < L(b)`. But the converse is false: event `c4` on R has stamp 4, larger than that of `b` (3), although they are **concurrent**. The rule: `a → b` implies `L(a) < L(b)`, but `L(a) < L(b)` does **not** imply `a → b`.

To get a **total order**, ties are broken by the process id: events stamped (3, P), (3, Q), (1, R), (2, P), (2, Q) are ordered as (1, R), (2, P), (2, Q), (3, P), (3, Q).

Such an order is consistent with causality but orders concurrent events arbitrarily (more in [module 08](../08-consensus-and-raft/overview.en.md)).


## Vector clocks

To **detect** concurrency each process keeps a vector of counters — one per process. The rules:

1. a local event increments the process's own element;
2. a message carries the sender's vector;
3. the receiver takes the element-wise maximum of its own and the received vector and increments its own element.

```mermaid
sequenceDiagram
    participant P
    participant Q
    participant R
    Note over P: a = (1,0,0)
    P->>Q: message (2,0,0)
    Note over Q: b = (2,1,0)
    Note over R: c = (0,0,1)
```

Comparing two vectors:

| Condition over all elements | Verdict |
|---|---|
| equal | the same event |
| `x ≤ y` and they differ | `x` happened **before** `y` |
| `x ≥ y` and they differ | `x` happened **after** `y` |
| `x` is larger somewhere, `y` elsewhere | **concurrent** |

| Pair | Vectors | Verdict |
|---|---|---|
| `a`, `b` | (1,0,0) and (2,1,0) | `a` before `b` |
| `b`, `c` | (2,1,0) and (0,0,1) | concurrent |
| `c`, `a` | (0,0,1) and (1,0,0) | concurrent |

`a = (1,0,0)` and `b = (2,1,0)`: `a ≤ b` component-wise, so `a` is **before** `b`. But `b = (2,1,0)` and `c = (0,0,1)` are incomparable — the events are **concurrent**. A vector lets you detect a conflict (two concurrent writes of one key) instead of silently picking one.


## Key points

- Physical clocks diverge; LWW by timestamps may lose a later write.
- `a → b` is the causal order; concurrent events are not causally related.
- Lamport clocks: `a → b ⇒ L(a) < L(b)`, but not conversely.
- Vector clocks distinguish "before", "after" and "concurrent".

## An analogy: letters without dates

Two people edit a shared document and send each other copies by mail. If edits are reconciled by the stamps on envelopes we will be wrong: one person's clock runs fast. It is more reliable to keep a counter "my edit number and how many of my neighbor's edits I have seen". If you have seen all of the neighbor's edits your copy is newer. If neither has — the edits went in parallel and the copies must be merged and not one chosen. Such a counter is a vector clock.

```mermaid
flowchart TD
    A["phone: book, clock (1,0)"] --> C{compare clocks}
    B["laptop: pen, clock (0,1)"] --> C
    C -->|"before / after"| N[take the newer cart]
    C -->|concurrent| M[merge: book + pen]
    C -->|"LWW by wall clock"| L[keeps one cart: pen is lost]
```

## A scenario: a cart on two devices

Each cart replica holds a set of items and a vector clock: one counter per replica which grows on every local edit. The phone and the laptop edit the cart while offline; the laptop's clock is two seconds behind, so its later edit gets a smaller stamp.

```mermaid
sequenceDiagram
    participant T as Phone
    participant L as Laptop
    Note over T: +book, vector (1,0), stamp 1002.0
    Note over L: +pen, vector (0,1), stamp 1000.5
    T->>L: synchronisation
    Note over T,L: by vectors: concurrent, merge<br/>both: book + pen, vector (1,1)
    Note over L: +ink, vector (1,2)
    L->>T: synchronisation
    Note over T: (1,1) before (1,2): take whole book, pen, ink
```

Two ways to choose the cart at the first synchronisation:

| Way | What it compares | Resulting cart |
|---|---|---|
| by stamp (LWW) | 1002.0 > 1000.5 | book: the pen is lost |
| by vectors | (1,0) and (0,1) are incomparable | book, pen |


### Walkthrough

- Before synchronisation the phone's state is `({book}, (1, 0))`, the laptop's `({pen}, (0, 1))`. Each replica incremented only its own counter: they had not seen each other's edits.
- LWW: the laptop edited later in real time, but its clock lags, the stamp 1000.5 is less than 1002.0, and the whole cart is replaced by the phone's. The pen is lost without an error and without a trace. This is not a rare case: clock offsets of milliseconds and seconds are usual, and any "the larger stamp wins" policy loses data.
- The vectors `(1, 0)` and `(0, 1)` are incomparable: neither is component-wise smaller than the other. This is not a "tie in time" but an established fact: the edits did not know about each other. The system knows there is a conflict and merges the sets: book and pen.
- After the merge both replicas get copies of the merged state and the merged vector. The `ink` edit on the laptop puts the phone in the "before" position: the phone is simply behind, and the laptop's state is taken whole.
- Lamport clocks give less: `a → b` implies `L(a) < L(b)`, but not the converse, so they cannot tell concurrent events from ordered ones. Vector clocks can, but cost one counter per participant. The choice between them is a trade-off between stamp size and precision.


## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| time by a stamp (LWW) | caches, metrics where loss is acceptable | carts, documents, payments |
| Lamport clocks | a single order of events, a journal | it must be known whether edits were concurrent |
| vector clocks | detecting edit conflicts | thousands of participants: the vector is too large |
| a single server (one ordering) | a single write point is acceptable | offline edits and several regions |
| CRDT ([module 11](../11-crdt/basics.en.md)) | automatic conflict-free merge | operations that cannot be made commutative |

Comparison: vector clocks are the same as branches in Git. If one history contains the other a fast-forward is done; if branches diverged a merge is needed. Clocks by a stamp are "take the file with the last modification date", which nobody does in Git precisely because of lost edits. Implementation in databases: [Dynamo and leaderless replication](../13-dynamo-and-leaderless/basics.en.md).

## Try it yourself

1. Two fresh replicas with no edits synchronise. What does comparing their vectors show?
2. Add an item to the first replica only and compare the vectors in the order "first, second" and "second, first".
3. Delete "book" on the phone (remove it from the set and increment the counter), add "pen" on the laptop, and synchronise. What is in the cart?

<details>
<summary>Answers</summary>

1. The vectors are equal, `(0,0)`: no differences, the cart is empty.
2. "After" and "before": the verdict depends on the order of comparison, and in both cases the edit with the larger vector is taken.
3. `{book, pen}`, because the edits are concurrent: the union brings the deleted item back (given that the laptop already had "book"). Deletions need tombstones or a CRDT ([module 11](../11-crdt/basics.en.md)).

</details>


## Summary

- Physical clocks diverge; choosing by a stamp loses a later edit.
- Order is defined by causality: `a → b`; events without a causal link are concurrent.
- Lamport clocks give a consistent order but do not distinguish concurrency.
- Vector clocks detect a conflict; a conflict must be merged and not a winner chosen.

**Next:** a vector lets you know that a node lags behind but how to know that a node does not work at all? This is the topic of the module [Failure detection](../04-failure-detection/basics.en.md). How nodes exchange messages is in the module [Communication](../03-communication/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Lamport. Time, Clocks, and the Ordering of Events in a Distributed System, CACM 1978
- Fidge. Timestamps in Message-Passing Systems That Preserve the Partial Ordering, 1988
- Mattern. Virtual Time and Global States of Distributed Systems, 1989
- Kulkarni et al. Logical Physical Clocks and Consistent Snapshots in Globally Distributed Databases, 2014
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
- RFC 5905: Network Time Protocol Version 4
