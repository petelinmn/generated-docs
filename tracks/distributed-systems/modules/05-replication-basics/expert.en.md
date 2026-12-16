---
title: "Replication basics: expert"
lang: en
track: distributed-systems
kind: module
doc: expert
slug: 05-replication-basics
part: 1
tags: [replication, primary-backup, chain-replication, quorum, split-brain, fencing-token, state-machine-replication, read-quorum, write-quorum]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Replication basics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Quorums and linearizability.** The condition `W + R > N` guarantees that a read sees the **last acknowledged** write, but by itself does **not** give linearizability: with concurrent operations, partial writes (a write reached only some replicas and was not acknowledged) and different clocks anomalies are possible; read repair and/or consensus is needed ([module 06](../06-consistency-models/expert.en.md), [module 13](../13-dynamo-and-leaderless/expert.en.md)). ⚠️ From literature (Kleppmann).

**Sloppy quorum.** When the "home" replicas are unavailable, neighbors accept the write with a later handoff (hinted handoff): availability grows, but the intersection guarantee is lost. ⚠️ From literature (DeCandia et al., 2007).

**Leader selection.** A leader must be chosen so that there is exactly one with the newest epoch; in practice through consensus or a coordinator (ZooKeeper, etcd) ([module 08](../08-consensus-and-raft/expert.en.md)). Verified on the model: an epoch rejects the old leader's write.

**The chain.** The advantage: write throughput is not limited by one leader's network card. Disadvantages: write latency grows with the chain length; one slow node slows everyone. Variants (CRAQ) allow reading from any node, marking "dirty" versions. ⚠️ From literature.

**Acknowledging a write.** What "acknowledged" means is defined by the scheme: for primary-backup it is application by backups (sync) or only locally (async); for a quorum — `W` replicas; for a chain — the tail. An acknowledged write must not be lost under permitted failures.

**Cluster size.** `N = 2f + 1` replicas survive `f` failures with a majority quorum (verified for N = 5, f = 2: 1000 reads of 1000 with two unavailable replicas).

**Reading your own write.** A client that wrote to the leader and read from a lagging replica will not see its own write (read-your-writes); solutions are to read from the leader after a write or pass a version stamp ([module 06](../06-consistency-models/overview.en.md)). ⚠️ From literature.

> ⚠️ Verify: linearizability and quorums, sloppy quorum, CRAQ, leader selection and read-your-writes are described from literature; the shares of stale reads under different W/R, the brute-force intersection check, reads under failures, the chain and fencing tokens were verified on models by running.

## Reference

| N | W | R | Intersection guaranteed | Write failures survived | Read failures survived |
|---|---|---|---|---|---|
| 5 | 1 | 5 | yes | 4 | 0 |
| 5 | 2 | 4 | yes | 3 | 1 |
| 5 | 3 | 3 | yes | 2 | 2 |
| 5 | 4 | 2 | yes | 1 | 3 |
| 5 | 5 | 1 | yes | 0 | 4 |
| 5 | 2 | 2 | no | 3 | 3 |
| 5 | 3 | 2 | no | 2 | 3 |

| Indicator | Value (verified) |
|---|---|
| stale reads `N=3, W=R=1` | 67% |
| stale reads `N=3, W=R=2` | 0 |
| stale reads `N=5, W=R=2` | 29% |
| reads with 2 of 5 unavailable, `W=R=3` | 1000 of 1000 fresh |
| a write with 3 of 5 unavailable, `W=3` | rejected |

## Gotchas

### Gotcha 1. `W + R = N` is not enough

There is no intersection: 33% stale reads (verified).

### Gotcha 2. A quorum is not linearizability

`W + R > N` guarantees visibility of the last acknowledged write but does not rule out anomalies with concurrent operations. ⚠️ From literature.

### Gotcha 3. Without fencing an old leader corrupts data

A write of epoch 1 was accepted after epoch 2 (verified).

### Gotcha 4. A write is rejected when there are too few live

With `W = 3` and 2 live a write is not accepted (verified).

### Gotcha 5. Asynchronous replication loses data

2 of 10 acknowledged writes (module 11 of "Database internals").

### Gotcha 6. Reading from a lagging replica

Does not see its own write; read-your-writes is needed. ⚠️ From literature.

## Code review checklist

- [ ] The write acknowledgment mode is chosen (synchronous, semi-synchronous, asynchronous) and the acceptable data loss is agreed.
- [ ] For quorums `W + R > N` is verified and `N` is odd.
- [ ] Every leader is protected by an epoch, storage rejects old ones.
- [ ] Replica lag is monitored, reads of one's own writes are designed.
- [ ] The leader failover plan is verified by drills.
- [ ] It is known what happens when a majority is lost.

## Interview questions

**1. Why replicate data?**

<details><summary>Answer</summary>

For availability under failures and read scaling; the price is keeping copies in sync.

</details>

**2. How does synchronous replication differ from asynchronous?**

<details><summary>Answer</summary>

Synchronous acknowledges after backups applied (no loss, slower); asynchronous at once (faster, loss possible).

</details>

**3. (Trick) (Trick) Does `W + R = N` guarantee a fresh read?**

<details><summary>Answer</summary>

No: there is no intersection (33% stale); `W + R > N` is needed.

</details>

**4. Why does `W + R > N` give an intersection?**

<details><summary>Answer</summary>

Two subsets of sizes W and R of N elements with W + R > N share an element (the pigeonhole principle).

</details>

**5. Which configuration is standard for N = 5?**

<details><summary>Answer</summary>

`W = R = 3` (a majority): survives 2 failures for writes and reads.

</details>

**6. (Trick) (Trick) What happens on a write with W = 3 if 2 replicas are live?**

<details><summary>Answer</summary>

The write will be rejected (too few live).

</details>

**7. How does chain replication work?**

<details><summary>Answer</summary>

A write goes from head to tail, the tail acknowledges and serves reads; strong consistency.

</details>

**8. What is split brain?**

<details><summary>Answer</summary>

Two nodes simultaneously consider themselves leaders and accept writes.

</details>

**9. (Trick) (Trick) Why is a failure detector not enough to protect against two leaders?**

<details><summary>Answer</summary>

It gives suspicions and errs; an "awakened" old leader does not know about the change. An epoch and a storage check are needed.

</details>

**10. What is a fencing token?**

<details><summary>Answer</summary>

A monotonic epoch number; storage rejects writes with a smaller number (verified).

</details>

**11. What is state machine replication?**

<details><summary>Answer</summary>

The same sequence of commands on deterministic machines; reduces to consensus on the order.

</details>

**12. What does a sloppy quorum lose?**

<details><summary>Answer</summary>

The intersection guarantee (a read may not see a write accepted by "foreign" nodes); the gain is availability. ⚠️ From literature.

</details>

## Cheat sheet

```text
primary-backup: sync (no loss, slow) / async (fast, loss possible)
quorum: W + R > N ⇒ intersection; majority W = R = ⌊N/2⌋ + 1; N = 2f + 1 survives f failures
chain: head → tail, reads from the tail; split brain is cured by an epoch/fencing token
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- van Renesse, Schneider. Chain Replication for Supporting High Throughput and Availability, OSDI 2004
- Gifford. Weighted Voting for Replicated Data, SOSP 1979
- Schneider. Implementing Fault-Tolerant Services Using the State Machine Approach, ACM Computing Surveys 1990
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Martin Kleppmann. Designing Data-Intensive Applications, chapters 5 and 8 (O'Reilly)
- Python: itertools.combinations
