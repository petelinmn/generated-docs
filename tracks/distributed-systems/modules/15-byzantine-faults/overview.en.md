---
title: "Byzantine faults"
lang: en
track: distributed-systems
kind: module
doc: overview
slug: 15-byzantine-faults
part: 3
levels: [1, 2, 3, 4]
tags: [byzantine-faults, bft, pbft, quorum, consensus, blockchain, proof-of-work, message-authentication]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Byzantine faults

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A Byzantine node does not just crash, it lies: it sends different things to different receivers. With three nodes and one traitor the honest ones reach opposite decisions. You need `n ≥ 3f+1` and quorums of `2f+1` that intersect in at least one honest node. PBFT does this in three phases; blockchains solve the same problem with open membership, replacing voting by proof of work or stake.

## Key ideas

- A Byzantine node can tell different nodes different things (equivocation).
- `f` such nodes need at least `3f+1`.
- A quorum of `2f+1`: two quorums share at least one honest node.
- Signatures prevent forging others' messages but not lying in your own name.
- PBFT: pre-prepare, prepare, commit; the leader is changed when faulty.
- Open membership needs protection from Sybil attacks: work or stake.

## Minimal example

Three nodes, `C` tells `A` "attack" and `B` "retreat":

| Node | Votes it sees | Decision |
|---|---|---|
| `A` | attack, retreat, attack | attack |
| `B` | attack, retreat, retreat | retreat |


## When to use and when not to

- ✅ Participants do not trust each other: cross-organization ledgers, blockchains.
- ✅ Systems where an arbitrary fault of one node is catastrophic and replicas are independent.
- ❌ Ordinary services in your own datacenter: crash-fault consensus is cheaper.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | equivocation, why 3f+1 |
| [2. Advanced](advanced.en.md) | PBFT, signatures, the price, blockchains |
| [3. Expert](expert.en.md) | internals, comparison with Raft, gotchas, questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Fundamentals (failure models)](../01-fundamentals/overview.en.md)
- [Consensus and Raft](../08-consensus-and-raft/overview.en.md)
- [Paxos and relatives](../09-paxos-and-relatives/overview.en.md)
- [Next module: testing](../16-testing-distributed-systems/overview.en.md)
- [Cryptography: hashes and MAC](../../../cryptography/modules/02-hashes-and-mac/overview.en.md)
- [Cryptography: digital signatures](../../../cryptography/modules/06-digital-signatures/overview.en.md)
- [Track glossary](../../glossary.en.md)
