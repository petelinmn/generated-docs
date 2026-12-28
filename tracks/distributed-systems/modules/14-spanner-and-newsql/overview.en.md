---
title: "Spanner and NewSQL"
lang: en
track: distributed-systems
kind: module
doc: overview
slug: 14-spanner-and-newsql
part: 3
levels: [1, 2, 3, 4]
tags: [spanner, newsql, truetime, commit-wait, external-consistency, distributed-sql, snapshot-isolation, two-phase-commit]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Spanner and NewSQL

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

NewSQL (distributed SQL) combines SQL and transactions with horizontal scaling: data is split into ranges, each replicated by consensus, with 2PC across groups. Spanner adds TrueTime — clocks with a known error bound — and commit wait: in the model timestamp order was violated in thousands of pairs out of 10,000 without waiting and never with it, at the price of `2ε` of latency.

## Key ideas

- Data is split into ranges, each a separate consensus group.
- A transaction within a group is cheaper than one across groups.
- 2PC over replicated participants does not hang on the failure of one machine.
- Timestamps from different clocks without a correction break ordering.
- Commit wait: do not report a commit until its timestamp is certainly in the past.
- MVCC gives consistent snapshot reads without locks.

## Minimal example

Two commits with a clock 5 ms fast and a clock 4 ms slow:

| Transaction | True time | Timestamp | Order by timestamps |
|---|---|---|---|
| `T1` | 1000 | 1005 | second |
| `T2` (after `T1`) | 1002 | 998 | first |


## When to use and when not to

- ✅ Transactions and SQL are needed at a volume beyond one server, or across regions.
- ✅ Automatic fault tolerance without manual sharding is needed.
- ❌ The data fits one PostgreSQL with a replica: it is simpler and faster to write.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | architecture, timestamps, TrueTime and commit wait |
| [2. Advanced](advanced.en.md) | snapshot reads, latency, transaction retry, keys |
| [3. Expert](expert.en.md) | internals, system comparison, gotchas, questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Time and ordering](../02-time-and-ordering/overview.en.md)
- [Consistency models](../06-consistency-models/overview.en.md)
- [CAP and PACELC](../07-cap-and-pacelc/overview.en.md)
- [Paxos and relatives](../09-paxos-and-relatives/overview.en.md)
- [Distributed transactions](../10-distributed-transactions/overview.en.md)
- [Next module: Byzantine faults](../15-byzantine-faults/overview.en.md)
- [Database internals: distributed transactions](../../../databases-internals/modules/13-distributed-transactions/overview.en.md)
- [Database internals: MVCC](../../../databases-internals/modules/07-mvcc/overview.en.md)
- [Track glossary](../../glossary.en.md)
