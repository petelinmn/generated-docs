---
title: "Leaderless systems: expert theory"
lang: en
track: distributed-systems
kind: module
doc: expert
slug: 13-dynamo-and-leaderless
part: 3
tags: [leaderless, dynamo, quorum, sloppy-quorum, hinted-handoff, read-repair, anti-entropy, merkle-tree, tombstone]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Leaderless systems: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Why a quorum does not give linearizability.** A write that reached only some replicas and failed is not rolled back: some readers will see it, others not. A read concurrent with a write may see the new value and the next one the old. Synchronous read repair or [consensus](../08-consensus-and-raft/basics.en.md) is needed. See [consistency models](../06-consistency-models/expert.en.md).

**Coordinator.** Any node takes a request and drives it over the preference list; a smart client does this itself and saves a network hop. A slow replica is bypassed by a second request to another one (speculative retry). ⚠️ From literature.

**Membership.** Nodes learn about each other and about failures by [gossip](../04-failure-detection/basics.en.md); a temporary failure (hints) is told apart from a permanent one (data redistribution).

**Cost of Merkle trees.** Building them needs reading data from disk, so they are built per key range and periodically, or maintained incrementally. A leaf is usually a sub-range rather than one key.

**Lightweight transactions.** Where a condition must be checked (compare-and-set), such systems run consensus per key (Paxos in Cassandra). ⚠️ From literature.

> ⚠️ Verify: Cassandra behaviour, speculative retry and lightweight transactions are described from documentation and literature; sloppy quorum, handoff, read repair, Merkle trees and tombstones are explained on a simplified model.

## Reference

| Mechanism | When it works | What it fixes | What it does not guarantee |
|---|---|---|---|
| W/R quorum | on every request | reads fresh data when overlapping | linearizability |
| Sloppy quorum | when nodes are unreachable | write availability | quorum overlap |
| Hinted handoff | after a node returns | delivery of missed writes | delivery if the stand-in is lost |
| Read repair | on reads | keys being read | cold keys |
| Anti-entropy | in the background | everything | deadlines |

## Gotchas

### Gotcha 1. W+R>N means nothing with a sloppy quorum

The write was accepted and the read from `B` and `C` returned nothing.

### Gotcha 2. A failed write is not rolled back

With fewer than `W` acknowledgements the client gets an error, but some replicas already hold the value. In the scenario of the basics the strict write of `v1` failed, yet node `A` stores it.

### Gotcha 3. Deletion without a tombstone does not work

Synchronization brought the value back.

### Gotcha 4. An old replica resurrects data

After the tombstones were removed, the value `(1, 'v')` came back.

### Gotcha 5. Read repair does not touch what is not read

Cold data needs anti-entropy.

## Code review checklist

- [ ] N, W, R are chosen for the particular operation, not left at defaults.
- [ ] The code does not treat a write error as proof that the value is nowhere; writes are idempotent.
- [ ] There is a conflict resolution strategy and LWW loss is a conscious choice.
- [ ] Deletions go through tombstones; anti-entropy runs more often than their retention.
- [ ] A replica that was away long is rebuilt.
- [ ] Where compare-and-set is needed, a mechanism with consensus is used.

## Interview questions

**1. What is leaderless replication?**

<details><summary>Answer</summary>

Writes and reads go to several replicas at once with no designated primary.

</details>

**2. What does `W + R > N` give?**

<details><summary>Answer</summary>

Every read quorum intersects every write quorum.

</details>

**3. (Trick) Does it guarantee linearizability?**

<details><summary>Answer</summary>

No: partial and concurrent writes, sloppy quorum and LWW cause anomalies.

</details>

**4. What is a sloppy quorum?**

<details><summary>Answer</summary>

Writing to stand-in nodes instead of unreachable home ones, with a hint for later delivery.

</details>

**5. Why hinted handoff?**

<details><summary>Answer</summary>

To return writes to their owners after recovery.

</details>

**6. Read repair versus anti-entropy?**

<details><summary>Answer</summary>

The former fixes on reads, the latter in the background, including what is never read.

</details>

**7. How does a Merkle tree save traffic?**

<details><summary>Answer</summary>

Hashes are compared; the descent goes only into differing branches (21 comparisons for 1024 keys).

</details>

**8. (Trick) Why not just delete a key?**

<details><summary>Answer</summary>

A replica with an old copy brings it back on synchronization.

</details>

**9. When can a tombstone be removed?**

<details><summary>Answer</summary>

When all replicas have received it; otherwise lagging ones must be rebuilt.

</details>

**10. (Trick) The client got a write error — was the value not written?**

<details><summary>Answer</summary>

Unknown: some replicas may have stored it.

</details>

## Cheat sheet

```text
N/W/R: W+R>N means overlap, not linearizability
sloppy quorum + hints: availability; read repair + anti-entropy: convergence
deletion = tombstone
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Merkle. A Digital Signature Based on a Conventional Encryption Function, CRYPTO 1987
- Apache Cassandra documentation: Dynamo architecture (cassandra.apache.org/doc/latest/cassandra/architecture/dynamo.html)
- Kleppmann. Designing Data-Intensive Applications, глава 5 / chapter 5
