---
title: "Time and ordering of events: advanced"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 02-time-and-ordering
part: 1
tags: [logical-clocks, lamport-clock, vector-clock, hybrid-logical-clock, happens-before, clock-skew, last-write-wins, causality, ntp]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Time and ordering of events: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Hybrid logical clocks

Lamport and vector clocks are not tied to wall-clock time: you cannot ask them "what happened an hour ago". Physical clocks are tied but unreliable. **Hybrid logical clocks** (HLC) keep a pair `(wall, counter)`: `wall` is the maximum of physical time and the stamps seen, `counter` breaks ties. The stamp stays close to physical time and **never goes backwards**.

The update rules (`pt` is the node's physical clock, `(rw, rc)` the stamp from a message):

| Event | New `wall` | New `counter` |
|---|---|---|
| local or send, `pt > wall` | `pt` | 0 |
| local or send, otherwise | the old one | old + 1 |
| receive: the maximum of `wall`, `rw`, `pt` is taken | that maximum | if it equals both the old `wall` and `rw`: max(counter, rc) + 1; only the old one: counter + 1; only `rw`: rc + 1; otherwise 0 |

A trace of one node:

| Step | `pt` | Stamp | Why |
|---|---|---|---|
| event | 1000 | (1000, 0) | physical time moved forward |
| event in the same millisecond | 1000 | (1000, 1) | the counter breaks the tie |
| event | 1005 | (1005, 0) | a new time |
| the clock is stepped back (NTP correction) | 990 | (1005, 1) | the stamp does not decrease |
| (2000, 0) received from a fast node | 990 | (2000, 1) | `wall` caught up with the message |
| event | 1010 | (2000, 2) | the stamp stays ahead of the message |

Two writes in one millisecond are distinguished by the counter. When the physical clock stepped **back**, the stamp did not decrease. On receiving a message from a node whose clock ran ahead, the HLC caught up with it, and the next local stamp stayed larger although the physical time 1010 is smaller. Hybrid clocks are used, for example, by CockroachDB (⚠️ from literature).


## Comparing clocks

| Clock | Timestamp | What it guarantees | What it lacks | Size |
|---|---|---|---|---|
| physical | time | closeness to real time | order across machines | 1 number |
| Lamport | number | `a → b ⇒ L(a) < L(b)` | recognizing concurrency | 1 number |
| vector | a vector per process | `a → b ⇔ V(a) < V(b)` | a link to time | n numbers |
| hybrid (HLC) | `(wall, counter)` | causality + closeness to physical | recognizing concurrency | 2 numbers |

## Where this is used

- **Version conflicts.** Leaderless systems keep vector clocks (or "version vectors") to see concurrent writes ([module 13](../13-dynamo-and-leaderless/overview.en.md), [module 11](../11-crdt/overview.en.md)).
- **LWW.** If conflicts are resolved by a timestamp, you need an HLC or a bounded clock uncertainty (TrueTime in [Spanner](../14-spanner-and-newsql/overview.en.md); see also [commit wait](../../../databases-internals/modules/13-distributed-transactions/advanced.en.md)).
- **Message ordering.** Causal delivery relies on vector clocks ([module 06](../06-consistency-models/overview.en.md)).
- **Logs and tracing.** The order of events across machines is reconstructed from causal links, not from timestamps.

## Checklist

- Do not compare physical-clock timestamps of different machines if correctness depends on order.
- If you need a "last winner", know that it is chosen arbitrarily among concurrent writes.
- Use vector clocks to detect conflicts, an HLC to order by time.
- Clocks can step back: use monotonic time sources to measure intervals.
- The vector size grows with the number of processes; bound or compress it.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- Lamport. Time, Clocks, and the Ordering of Events in a Distributed System, CACM 1978
- Fidge. Timestamps in Message-Passing Systems That Preserve the Partial Ordering, 1988
- Mattern. Virtual Time and Global States of Distributed Systems, 1989
- Kulkarni et al. Logical Physical Clocks and Consistent Snapshots in Globally Distributed Databases, 2014
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
- RFC 5905: Network Time Protocol Version 4
