---
title: "Byzantine faults: expert theory"
lang: en
track: distributed-systems
kind: module
doc: expert
slug: 15-byzantine-faults
part: 3
tags: [byzantine-faults, bft, pbft, quorum, consensus, blockchain, proof-of-work, message-authentication]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Byzantine faults: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Lower bound.** `n ≥ 3f+1` is a result for partial synchrony. With signatures and a synchronous network the Byzantine generals problem is solvable with more traitors (Lamport, Shostak, Pease), but synchrony is a strong assumption. ⚠️ From the paper.

**Why the commit phase.** A prepare quorum guarantees a unique value within a view. Commit is needed so that on a leader change enough honest nodes remember the prepared value and the new leader cannot propose another one.

**The client.** A PBFT client waits for `f+1` identical replies: at least one comes from an honest replica.

**Independent failures.** `3f+1` replicas with the same code and one administrator fail together. BFT protects only against independent faults.

**Where BFT is not needed.** Inside one organization's datacenter people usually choose crash-fault consensus and guard against data corruption with checksums and against compromise with access control.

> ⚠️ Verify: HotStuff, proof of stake and lower bounds are described from papers; equivocation, quorum intersection, PBFT, signatures and the hash chain are explained in a simplified form.

## Reference

| | Crash fault (Raft, Paxos) | Byzantine (PBFT) |
|---|---|---|
| Nodes for `f` failures | `2f+1` | `3f+1` |
| Quorum | `f+1` | `2f+1` |
| Phases in normal operation | 1–2 | 3 |
| Messages | `O(n)` | `O(n²)` |
| Authentication | desirable | mandatory |

## Gotchas

### Gotcha 1. 2f+1 nodes are not enough

Three with one traitor diverged: `attack` and `retreat`.

### Gotcha 2. A signature does not make anyone truthful

It prevents forging others' messages, but a node can sign anything of its own.

### Gotcha 3. A small quorum breaks safety

With a quorum of `f+1` replica 3 decided `y` and the others `x`.

### Gotcha 4. Safety is not progress

With a leader splitting everyone all three replicas returned `None`.

### Gotcha 5. The view number must be signed

Otherwise an old message is replayed in a new view.

## Code review checklist

- [ ] The threat model is stated: crashes or arbitrary behaviour.
- [ ] For BFT there are at least `3f+1` replicas with independent failures.
- [ ] Signed data includes the view number, the request number and the phase type.
- [ ] Duplicates and replays are rejected.
- [ ] The client does not trust a single reply.
- [ ] Stored data integrity is checked even without BFT.

## Interview questions

**1. What is a Byzantine fault?**

<details><summary>Answer</summary>

Arbitrary, including malicious and contradictory, behaviour of a node.

</details>

**2. How many nodes for `f`?**

<details><summary>Answer</summary>

`3f+1`.

</details>

**3. Why not `2f+1`?**

<details><summary>Answer</summary>

Quorums do not intersect in an honest node (for n=3).

</details>

**4. Quorum size?**

<details><summary>Answer</summary>

`2f+1` out of `3f+1`.

</details>

**5. PBFT phases?**

<details><summary>Answer</summary>

pre-prepare, prepare, commit.

</details>

**6. (Trick) Do signatures solve Byzantine faults?**

<details><summary>Answer</summary>

No: they remove forging of others' messages, not double-dealing.

</details>

**7. Why a view change?**

<details><summary>Answer</summary>

To replace a faulty or lying leader while keeping prepared values.

</details>

**8. (Trick) Does Raft tolerate one lying node?**

<details><summary>Answer</summary>

No: a node can for example vote twice in one term, producing two leaders.

</details>

**9. What is a Sybil attack?**

<details><summary>Answer</summary>

Creating many identities to take over voting.

</details>

**10. (Trick) Is a proof-of-work block final?**

<details><summary>Answer</summary>

Probabilistically: the chance of reversal falls with depth but never reaches zero.

</details>

## Cheat sheet

```text
BFT: n >= 3f+1, quorum 2f+1, client waits f+1
PBFT: pre-prepare → prepare → commit; view change
signatures ≠ honesty; open membership → PoW/PoS
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- Lamport, Shostak, Pease. The Byzantine Generals Problem, ACM TOPLAS 1982
- Castro, Liskov. Practical Byzantine Fault Tolerance, OSDI 1999
- Yin et al. HotStuff: BFT Consensus with Linearity and Responsiveness, PODC 2019
- Nakamoto. Bitcoin: A Peer-to-Peer Electronic Cash System, 2008
