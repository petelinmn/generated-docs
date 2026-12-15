---
title: "CAP and PACELC: advanced"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 07-cap-and-pacelc
part: 2
tags: [cap-theorem, pacelc, partition-tolerance, availability, linearizability, latency-consistency-tradeoff, network-partition]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# CAP and PACELC: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Typical misconceptions

| Misconception | What is actually true |
|---|---|
| "We pick any two of C, A, P" | P is unavoidable; the C/A choice arises on a partition |
| "CAP is about the whole system" | the theorem is about **a single register** and linearizability, not all database behavior |
| "A means low latency" | A in the theorem: every request to a live node gets a response (even a very slow one) |
| "A system is either CP or AP" | the choice can be **per operation**: reads one way, writes another; it depends on settings |
| "AP means data is lost" | not always: with convergent data types ([CRDTs](../11-crdt/overview.en.md)) there is no loss |
| "CP means the system is unavailable" | the **minority** is unavailable during a partition; the majority works (verified: 50 of 50) |

## An analysis: what exactly is lost in AP

In the AP example the write `x1` was acknowledged to the client, but after restoration `y1` won — a loss without an error. The cause is the "last write wins" merge ([module 02](../02-time-and-ordering/basics.en.md)). Ways not to lose: keep **all** conflicting versions ("siblings") and hand them to the client; use convergent types (CRDTs); limit conflicts (a single "home" write region per key).

## PACELC: four combinations

| Notation | On a partition: A or C | Without a partition: L or C | Example (⚠️ from literature) |
|---|---|---|---|
| PA/EL | availability | latency | Dynamo-like systems with quorum `W=1` |
| PA/EC | availability | consistency | rare |
| PC/EL | consistency | latency | rare |
| PC/EC | consistency | consistency | Spanner-like systems |

The classification of specific products depends on settings and version; ⚠️ it is given from literature and was not verified by running.

## The price of consistency without a partition

The latency model from the example shows it is not only about a partition: acknowledgment by `W` replicas is waiting for the `W`-th fastest answer. If replicas are spread over continents, a consistent write costs tens or hundreds of milliseconds. This is why geo-distributed systems either sacrifice consistency or use special techniques (local reads from replicas, delayed replication, [Spanner](../14-spanner-and-newsql/overview.en.md)).

## Checklist

- Decide for each operation: what matters more on a partition — refusal (C) or possible divergence (A).
- For AP define how conflicts are merged and what is lost.
- Do not call a system "CP" or "AP" without specifying operations and settings.
- Measure the price of consistency in latency for your geography.
- Check the behavior on a partition with a test (partition injection, [module 16](../16-testing-distributed-systems/overview.en.md)).

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- Gilbert, Lynch. Brewer's Conjecture and the Feasibility of Consistent, Available, Partition-Tolerant Web Services, SIGACT News 2002
- Brewer. CAP Twelve Years Later: How the "Rules" Have Changed, IEEE Computer 2012
- Abadi. Consistency Tradeoffs in Modern Distributed Database System Design, IEEE Computer 2012
- Kleppmann. Please stop calling databases CP or AP (martin.kleppmann.com, 2015)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
- Python: sorted
