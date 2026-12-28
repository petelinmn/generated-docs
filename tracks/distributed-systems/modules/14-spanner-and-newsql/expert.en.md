---
title: "Spanner and NewSQL: expert theory"
lang: en
track: distributed-systems
kind: module
doc: expert
slug: 14-spanner-and-newsql
part: 3
tags: [spanner, newsql, truetime, commit-wait, external-consistency, distributed-sql, snapshot-isolation, two-phase-commit]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Spanner and NewSQL: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Groups and leaders.** In Spanner a group leader holds a lease and a lock table; writes use two-phase locking, while read-only transactions read a snapshot without locks. ⚠️ From the paper.

**Where ε comes from.** TrueTime relies on GPS and atomic clocks in datacenters; in the 2012 paper `ε` varied from about 1 to 7 ms. ⚠️ From the paper; today's values differ.

**2PC coordinator.** One of the participant groups becomes the coordinator; its state is replicated, so [2PC blocking](../10-distributed-transactions/basics.en.md) from a single machine failure does not arise.

**CAP.** Spanner chooses consistency: the side without a majority accepts no writes. High availability comes from a reliable network and replication, not from cancelling the theorem. ⚠️ From Brewer's paper.

**Interleaving and locality.** Related rows (an order and its items) can be kept in one range so that the transaction stays in one group.

> ⚠️ Verify: everything about real systems is described from papers and documentation; the figures on order violations and latencies come from a computational model and were not measured in these systems.

## Reference

| System | Replication | Timestamp source | SQL compatibility |
|---|---|---|---|
| Spanner | Paxos | TrueTime | GoogleSQL and a PostgreSQL dialect ⚠️ |
| CockroachDB | Raft | HLC | PostgreSQL protocol ⚠️ |
| YugabyteDB | Raft | HLC | PostgreSQL ⚠️ |
| TiDB | Raft (TiKV) | timestamp oracle | MySQL protocol ⚠️ |

## Gotchas

### Gotcha 1. Uncorrected clocks break order

`T2` got timestamp 998 against 1005 of the earlier committed `T1`.

### Gotcha 2. Commit wait is paid on every write

An extra `2ε`: 2 ms with `ε=1`, 14 ms with `ε=7`.

### Gotcha 3. Distributed SQL does not make queries free

Two groups mean twice the rounds in the model: 180 ms against 90.

### Gotcha 4. A serialization error is a normal outcome

Without retrying the whole transaction the application loses the operation.

### Gotcha 5. Retrying only the commit is wrong

The new value must be computed from a fresh read, or someone else's change is overwritten.

## Code review checklist

- [ ] Transactions that must be fast fit into one range.
- [ ] The primary key is not monotonic.
- [ ] The whole transaction is retried with a bounded number of attempts.
- [ ] There are no external effects inside a retried transaction.
- [ ] Replica placement accounts for latency and region loss.
- [ ] Reads that tolerate lag use snapshot or stale reads.

## Interview questions

**1. What is NewSQL?**

<details><summary>Answer</summary>

Systems with SQL and ACID transactions that scale horizontally.

</details>

**2. What are they made of?**

<details><summary>Answer</summary>

Ranges, consensus per range, 2PC across ranges, MVCC and a timestamp source.

</details>

**3. Why is 2PC less dangerous here?**

<details><summary>Answer</summary>

Participants and the coordinator are replicated by consensus.

</details>

**4. What does TrueTime return?**

<details><summary>Answer</summary>

An interval guaranteed to contain the true time.

</details>

**5. What is commit wait?**

<details><summary>Answer</summary>

Waiting until the transaction timestamp is in the past on all clocks given their error.

</details>

**6. (Trick) Does Spanner beat the CAP theorem?**

<details><summary>Answer</summary>

No: under a partition the minority side cannot accept writes.

</details>

**7. External consistency?**

<details><summary>Answer</summary>

If `T1` commits before `T2` starts, the timestamp of `T1` is smaller.

</details>

**8. (Trick) Can NTP replace TrueTime if you wait "roughly"?**

<details><summary>Answer</summary>

No: the guarantee rests on a reliable error bound; without it the wait proves nothing.

</details>

**9. Why is auto-increment bad?**

<details><summary>Answer</summary>

All inserts go to one range.

</details>

**10. (Trick) A transaction failed with a serialization error — what now?**

<details><summary>Answer</summary>

Retry it entirely, reads included, with a limit and backoff.

</details>

## Cheat sheet

```text
ranges + consensus + 2PC + MVCC
TrueTime: [earliest, latest]; commit wait = 2ε
serializable → retry the whole transaction
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- Corbett et al. Spanner: Google's Globally-Distributed Database, OSDI 2012
- Brewer. Spanner, TrueTime and the CAP Theorem, Google, 2017
- Taft et al. CockroachDB: The Resilient Geo-Distributed SQL Database, SIGMOD 2020
- Huang et al. TiDB: A Raft-based HTAP Database, VLDB 2020
