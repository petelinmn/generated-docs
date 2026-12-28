---
title: "Consistency models: expert"
lang: en
track: distributed-systems
kind: module
doc: expert
slug: 06-consistency-models
part: 2
tags: [consistency-models, linearizability, sequential-consistency, causal-consistency, eventual-consistency, read-your-writes, monotonic-reads, session-guarantees, jepsen]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Consistency models: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Serializability and linearizability.** Serializability is a property of **transactions** over several objects: the result equals some serial order, **without** real-time requirements. Linearizability is a property of operations on a **single object** with real time. **Strict serializability** combines both: the order of transactions is compatible with real time (Spanner promises it, [module 14](../14-spanner-and-newsql/overview.en.md)). Database isolation levels ([module 08 of "Database internals"](../../../databases-internals/modules/08-locking-and-isolation/expert.en.md)) are a separate axis that does not coincide with replication models. ⚠️ From literature.

**Checking linearizability.** The problem of checking a history is NP-complete (⚠️ from literature: Gibbons, Korach); brute force over orders suits only a few operations; real checkers (Knossos, Porcupine) use search with pruning.

**What "sequential" means.** In histories H2/H3 all operations can be assigned a common order that takes only each process's order into account. The property is **not composable**: a set of sequentially consistent objects together may not be; linearizability is composable (local). ⚠️ From literature (Herlihy, Wing, 1990).

**Causal consistency and metadata.** For causal delivery a replica stores (or receives with an update) dependencies; an update is not applied until its dependencies are applied (in the photo example the reply is held back). Metadata grows with the number of clients or replicas; in practice it is bounded (⚠️ from literature).

**Eventual consistency is not a single guarantee.** "They will converge" without a merge rule may mean any value (without a rule replicas may diverge for good, with LWW they converge). Strong eventual consistency requires replicas that received the same set of updates to be in the same state: CRDTs provide this ([module 11](../11-crdt/expert.en.md)). ⚠️ From literature.

**Names in products.** In database settings identical names often mean different things ("strong", "session", "bounded staleness"); check the documentation and verify with histories. ⚠️ Reasoning, products were not run.

> ⚠️ Verify: the NP-completeness of checking, composability, Spanner's strict serializability and the metadata of causal consistency are described from literature; the definitions are worked through on five histories, causal delivery and replica divergence on diagrams.

## Reference

| History | Linearizable | Sequentially consistent |
|---|---|---|
| H1 a read sees a completed write | yes | yes |
| H2 a stale read | no | yes |
| H3 new, then old | no | yes |
| H4 one process's writes in another order | no | no |
| H5 a read during a write | yes | yes |

| Model | Order | Available under a partition |
|---|---|---|
| linearizability | total, with real time | no (for the minority) |
| sequential | total, by process | no |
| causal | causal partial | yes |
| session | for one client | yes |
| eventual | none | yes |


## Gotchas

### Gotcha 1. A stale read is allowed under sequential consistency

H2 is not linearizable but sequentially consistent.

### Gotcha 2. "New, then old" between clients

H3: two readers see values in the reverse order.

### Gotcha 3. A reply without the question

Without causal delivery a reader sees the reply with no photo.

### Gotcha 4. Eventual consistency without a merge rule diverges

Replicas that received updates in different orders diverge for good.

### Gotcha 5. Serializability ≠ linearizability

Different axes: transactions versus single-object operations; strict serializability combines them. ⚠️ From literature.

### Gotcha 6. "Strong" in a product is not always linearizable

History verification is needed. ⚠️ Reasoning.

## Code review checklist

- [ ] For each component the consistency model it promises is written down.
- [ ] Critical invariants (money, uniqueness) are protected by linearizability or serializable transactions.
- [ ] Causal or session guarantees suffice for feeds and comments; they are implemented.
- [ ] For eventual consistency a merge rule is defined and convergence verified.
- [ ] Real histories are verified by an analyzer (Jepsen/Porcupine).
- [ ] The product's level names are mapped to models by documentation.

## Interview questions

**1. What is linearizability?**

<details><summary>Answer</summary>

There is a total order of operations respecting real time (finished before started) in which reads are legal.

</details>

**2. How is sequential consistency weaker?**

<details><summary>Answer</summary>

The order takes into account only each process's operation sequence, real time is ignored.

</details>

**3. (Trick) Can a history be sequentially consistent but not linearizable?**

<details><summary>Answer</summary>

Yes: the stale read H2 (reading 0 after a completed write of 1).

</details>

**4. What is causal consistency?**

<details><summary>Answer</summary>

Causally related operations are seen in one order; concurrent ones in any.

</details>

**5. How does a replica ensure causal delivery?**

<details><summary>Answer</summary>

Holds the update until its dependencies are applied (the reply waits for the photo).

</details>

**6. (Trick) Does eventual consistency guarantee which value replicas converge to?**

<details><summary>Answer</summary>

No; a merge rule is needed: without it replicas may diverge for good.

</details>

**7. Name the session guarantees.**

<details><summary>Answer</summary>

Read-your-writes, monotonic reads, monotonic writes, writes-follow-reads.

</details>

**8. Which model is the strongest of those available under a partition?**

<details><summary>Answer</summary>

Causal. ⚠️ From literature.

</details>

**9. (Trick) Are serializability and linearizability the same?**

<details><summary>Answer</summary>

No: the first is about transactions without real time, the second about operations on an object with real time; strict serializability combines them. ⚠️ From literature.

</details>

**10. Why is checking linearizability expensive?**

<details><summary>Answer</summary>

One must search for an order among permutations (NP-complete); real checkers use pruning. ⚠️ From literature.

</details>

**11. What is strong eventual consistency?**

<details><summary>Answer</summary>

Replicas with the same set of updates come to the same state (CRDTs). ⚠️ From literature.

</details>

**12. What is read-your-writes and how to ensure it?**

<details><summary>Answer</summary>

A client sees its own writes: read from the leader after a write or pass a version stamp.

</details>

## Cheat sheet

```text
linearizability: a total order + real time; sequential: process order
causal: causes before effects; eventual: they will converge (a merge rule is needed)
session: RYW, monotonic reads/writes, WFR; causal is the strongest available under a partition
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- Herlihy, Wing. Linearizability: A Correctness Condition for Concurrent Objects, TOPLAS 1990
- Lamport. How to Make a Multiprocessor Computer That Correctly Executes Multiprocess Programs, 1979
- Terry et al. Session Guarantees for Weakly Consistent Replicated Data, PDIS 1994
- Vogels. Eventually Consistent, CACM 2009
- Jepsen: Consistency Models (jepsen.io/consistency)
- Bailis et al. Highly Available Transactions: Virtues and Limitations, VLDB 2014
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
