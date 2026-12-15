---
title: "Distributed transactions: expert"
lang: en
track: distributed-systems
kind: module
doc: expert
slug: 10-distributed-transactions
part: 2
tags: [distributed-transactions, two-phase-commit, three-phase-commit, saga, outbox, idempotency, blocking, compensation, atomic-commit]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Distributed transactions: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Impossibility of non-blocking commit.** In an asynchronous network with failures one cannot guarantee both safety and termination of atomic commit (a corollary of FLP, ⚠️ from literature). 2PC picks safety and blocks (verified on the model), 3PC picks termination and loses safety under a partition (verified).

**Paxos Commit.** The commit decision of each participant is recorded through consensus (Paxos/Raft) on 2F+1 acceptors: a coordinator failure does not block, because the decision is kept replicated (Gray and Lamport). ⚠️ From the paper.

**Persisting state.** A participant must persist the fact `prepared` and the accumulated changes to disk before the "yes" vote; the coordinator — the decision before broadcasting. Otherwise after a restart the promise is lost. The model keeps everything in memory (⚠️ a simplification).

**Sagas and anomalies.** Without isolation, lost updates, dirty reads of intermediate steps and non-repeatable reads are possible; protection — semantic locks, commutative updates, versions. ⚠️ From literature.

**TCC (Try-Confirm/Cancel).** The "Try" step reserves a resource, "Confirm" commits, "Cancel" releases: the intermediate state is explicit (a reservation), not already applied. ⚠️ From literature.

**Outbox and order.** Event order is preserved within a key/partition; global order is not guaranteed. Duplicates are inevitable on a crash between publishing and marking (verified: 19). ⚠️ From literature on "exactly-once" in brokers: it is a combination of "at least once" and deduplication.

**Inbox.** The symmetric pattern on the consumer side: a table of processed identifiers in the same transaction as the effect. ⚠️ From literature.

**Timeouts and hung transactions.** Prepared transactions need a resolution mechanism ("in-doubt"): manual, by timeout, or by polling the coordinator; see ["Database internals"](../../../databases-internals/modules/13-distributed-transactions/expert.en.md).

> ⚠️ Verify: Paxos Commit, TCC, saga anomalies and "exactly-once" are described from literature; 2PC (commit, abort, blocking), 3PC under a partition, a saga with compensations and outbox with deduplication were verified by running.

## Reference

| Approach | Atomicity | Locks | Isolation | Coordinator failure |
|---|---|---|---|---|
| 2PC | yes | yes, until the decision | yes | participants block (verified) |
| 3PC | without partitions | no | yes | under a partition agreement is lost (verified) |
| Paxos Commit | yes | yes | yes | does not block ⚠️ |
| Saga | no: eventual consistency | no | no | continue/compensate from the log |
| Outbox | the write and the event are atomic | no | local | the event is not lost, duplicates possible |

| Indicator | Value (verified) |
|---|---|
| all "yes" | commit everywhere |
| one "no" | abort everywhere |
| a coordinator crash | 3 participants in `prepared` |
| 3PC under a partition | `{P0}` commit, `{P1,P2}` abort |
| a saga failing at `ship` | the state restored |
| outbox | 19 duplicates, 0 lost, 200 processed |

## Gotchas

### Gotcha 1. A participant in `prepared` cannot decide alone

If all peers are also `prepared`, the answer is `BLOCKED` (verified).

### Gotcha 2. If someone has not voted, abort is possible

P2 did not vote → P0 decides `abort` (verified).

### Gotcha 3. 3PC breaks on a partition

`{P0}` commit versus `{P1,P2}` abort (verified).

### Gotcha 4. A compensation is not a rollback

Money is returned by a new operation; the intermediate state is visible (verified in the log).

### Gotcha 5. Outbox gives duplicates

19 repeats on the bus over 20 relay runs (verified).

### Gotcha 6. "Exactly once" is deduplication

200 processed, 0 lost — thanks to an idempotent consumer (verified).

## Code review checklist

- [ ] Is a distributed transaction needed, or can the boundary be moved?
- [ ] The `prepared` state and the decision are persisted before replying/broadcasting.
- [ ] There is a procedure to resolve hung (in-doubt) transactions.
- [ ] Compensations are idempotent; irreversible steps are at the end of the saga.
- [ ] Events are published through outbox/CDC, not "after commit" in code.
- [ ] The consumer stores processed keys in the same transaction as the effect.

## Interview questions

**1. What is atomic commit?**

<details><summary>Answer</summary>

A distributed operation that all participants apply or none does.

</details>

**2. Describe 2PC.**

<details><summary>Answer</summary>

Phase 1: voting; phase 2: the coordinator's decision (commit only if all say yes).

</details>

**3. Why is 2PC blocking?**

<details><summary>Answer</summary>

After "yes" a participant cannot decide alone; if the coordinator crashed, participants in `prepared` wait (verified).

</details>

**4. (Trick) (Trick) Can a participant abort after voting "yes"?**

<details><summary>Answer</summary>

No: the vote is a promise; otherwise atomicity breaks.

</details>

**5. What does 3PC add?**

<details><summary>Answer</summary>

A pre-commit phase for deciding independently when the coordinator crashes.

</details>

**6. (Trick) (Trick) Why isn't 3PC used?**

<details><summary>Answer</summary>

Under a network partition groups reach different decisions (verified).

</details>

**7. How does a saga work?**

<details><summary>Answer</summary>

Local transactions; on failure — compensations of completed steps in reverse order.

</details>

**8. What is isolation in a saga?**

<details><summary>Answer</summary>

There is none: intermediate states are visible to others; semantic locks are needed.

</details>

**9. Why is outbox needed?**

<details><summary>Answer</summary>

So the DB write and the event are atomic without a shared transaction with the broker.

</details>

**10. (Trick) (Trick) Does outbox give "exactly once"?**

<details><summary>Answer</summary>

No: "at least once" (19 duplicates), "exactly once" is reached by an idempotent consumer.

</details>

**11. Orchestration versus choreography?**

<details><summary>Answer</summary>

A central driving service or services reacting to each other's events.

</details>

**12. How does Paxos Commit avoid blocking?**

<details><summary>Answer</summary>

The decision is kept via consensus on 2F+1 acceptors, so a coordinator failure does not block. ⚠️ From the paper.

</details>

## Cheat sheet

```text
2PC: voting → decision; blocks on a coordinator crash; 3PC diverges under a partition
saga: local steps + compensations backward, no isolation; outbox: the event in the same transaction
delivery "at least once" + an idempotent consumer
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- Gray, Lamport. Consensus on Transaction Commit, TODS 2006
- Skeen. Nonblocking Commit Protocols, SIGMOD 1981
- Garcia-Molina, Salem. Sagas, SIGMOD 1987
- Richardson. Pattern: Transactional outbox, microservices.io
- Kleppmann. Designing Data-Intensive Applications, глава 9 / chapter 9
