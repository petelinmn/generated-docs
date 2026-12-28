---
title: "CRDT and conflict resolution: expert theory"
lang: en
track: distributed-systems
kind: module
doc: expert
slug: 11-crdt
part: 2
tags: [crdt, conflict-resolution, last-write-wins, or-set, g-counter, operational-transformation, eventual-consistency, replication]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# CRDT and conflict resolution: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Causality.** The OR-Set above keeps tombstones forever. The optimized variant (ORSWOT) replaces them with a **version vector**: if a tag is covered by the replica's vector but absent from the set, it was removed. ⚠️ From literature.

**Garbage collection.** A tombstone can be dropped only when all replicas have seen it, and that is a coordination problem (causal stability). Otherwise a replica returning after a long absence resurrects the deleted element — the same effect as with [tombstones in leaderless systems](../13-dynamo-and-leaderless/basics.en.md).

**Strong eventual consistency.** Replicas that have received the same **set** of updates are in the same state — without rounds of agreement. It is stronger than plain [eventual consistency](../06-consistency-models/basics.en.md) but says nothing about when the updates arrive.

**Metadata growth.** The size of a G-Counter is proportional to the number of replicas that ever wrote to it. If a replica id is created anew on every client restart, the vector grows without bound.

> ⚠️ Verify: ORSWOT, delta-state, OT and sequence CRDTs are described from literature; G-Counter, PN-Counter, LWW, OR-Set and the merge laws are worked through in the examples above.

## Reference

| Type | State | Merge | Conflict semantics |
|---|---|---|---|
| G-Counter | a slot per replica | per-slot maximum | grows only |
| PN-Counter | two G-Counters | each separately | up and down, no lower bound |
| G-Set | a set | union | additions only |
| 2P-Set | added and removed | union of both | a removed element cannot return |
| OR-Set | add tags and removed tags | union of both | add-wins |
| LWW-Register | timestamp and value | maximum timestamp | the latest timestamp wins |
| MV-Register | values with version vectors | drop dominated ones | all concurrent values |

## Gotchas

### Gotcha 1. Idempotency is forgotten first

An addition merge passes commutativity and associativity but fails 1000 of 1000 idempotency checks.

### Gotcha 2. LWW loses the later write

Disagreeing clocks are enough: timestamp 105 beat timestamp 101 although the second write was made later.

### Gotcha 3. An empty set takes space

After removing everything, 2 tags and 2 tombstones remain.

### Gotcha 4. Convergence is not correctness

The PN-Counter gave a stock of `-1` on both replicas.

### Gotcha 5. A replica id must be unique

Two replicas with one id write into one slot, and `max` drops the increments of one of them. The same goes for OR-Set tags after a restart that resets the counter.

## Code review checklist

- [ ] Which writes can be concurrent and what semantics do they need?
- [ ] The merge is commutative, associative and idempotent — checked as properties, not examples.
- [ ] Replica ids and tags survive a restart and never repeat.
- [ ] LWW is used only where losing a write is acceptable.
- [ ] Invariants (stock, uniqueness) are not entrusted to a CRDT.
- [ ] There is a rule for dropping tombstones and a period after which a lagging replica resynchronizes from scratch.

## Interview questions

**1. What is a CRDT?**

<details><summary>Answer</summary>

A replicated data type whose concurrent changes merge deterministically without coordination.

</details>

**2. What properties must the merge function have?**

<details><summary>Answer</summary>

Commutativity, associativity, idempotency.

</details>

**3. Why can two counters not be merged by addition?**

<details><summary>Answer</summary>

The shared history is counted twice and a redelivery changes the result (10 different states in the model).

</details>

**4. How is a G-Counter built?**

<details><summary>Answer</summary>

A slot per replica; a replica grows only its own; the merge takes the maximum; the value is the sum of the slots.

</details>

**5. (Trick) Does LWW give convergence?**

<details><summary>Answer</summary>

Yes. But it converges by discarding writes, and "last" is decided by clocks, not by reality.

</details>

**6. Why is an OR-Set better than a 2P-Set?**

<details><summary>Answer</summary>

An element can be removed and added again: the new addition has a new tag.

</details>

**7. (Trick) What happens with a concurrent add and remove in an OR-Set?**

<details><summary>Answer</summary>

The element stays: the removal did not see the new tag.

</details>

**8. State-based versus operation-based?**

<details><summary>Answer</summary>

The former send state and tolerate any delivery; the latter send operations and need reliable causal broadcast with a single effect.

</details>

**9. (Trick) Can a CRDT enforce a unique user name?**

<details><summary>Answer</summary>

No: two replicas can accept one name at once. Coordination is needed.

</details>

**10. Why are tombstones needed and when are they removed?**

<details><summary>Answer</summary>

So that a removal does not lose to an old copy; remove them after all replicas have seen it.

</details>

## Cheat sheet

```text
CRDT = merge is commutative + associative + idempotent
G-Counter: max per slot; PN = P - N; OR-Set: add-wins by tags
LWW loses writes; invariants need coordination
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- Shapiro, Preguiça, Baquero, Zawirski. Conflict-free Replicated Data Types, SSS 2011
- Shapiro et al. A comprehensive study of Convergent and Commutative Replicated Data Types, INRIA RR-7506, 2011
- Ellis, Gibbs. Concurrency control in groupware systems, SIGMOD 1989
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
