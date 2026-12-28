---
title: "Byzantine faults: advanced theory"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 15-byzantine-faults
part: 3
tags: [byzantine-faults, bft, pbft, quorum, consensus, blockchain, proof-of-work, message-authentication]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Byzantine faults: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## PBFT

**Practical Byzantine Fault Tolerance** (Castro and Liskov) works with a leader (primary) and `3f+1` replicas:

| Phase | What happens | Why |
|---|---|---|
| pre-prepare | the leader assigns a number to the request and sends it out | ordering |
| prepare | replicas confirm to each other that they saw it | at most one value per number |
| commit | replicas confirm that they collected a prepare quorum | the decision survives a change of leader |

```mermaid
sequenceDiagram
    participant Cl as Client
    participant P as Leader (R0)
    participant R1
    participant R2
    participant R3 as R3 (faulty)
    Cl->>P: request x
    P->>R1: pre-prepare x
    P->>R2: pre-prepare x
    P->>R3: pre-prepare x
    Note over P,R3: prepare — all to all, a quorum of 2f+1 is needed
    Note over P,R3: commit — all to all, a quorum of 2f+1 is needed
    R1-->>Cl: reply
    R2-->>Cl: reply
```

What three honest replicas decide with `n = 4`, `f = 1`, a quorum of 3, when the faulty one votes for everything:

| The leader sent | Replica 1 | Replica 2 | Replica 3 |
|---|---|---|---|
| `x`, `x`, `x` (honest) | `x` | `x` | `x` |
| `x`, `x`, `y` | `x` | `x` | no decision |
| `x`, `y`, `z` | no decision | no decision | no decision |

With an honest leader everyone decides `x`. With a lying leader those who got the majority decide `x`, the third replica decides nothing (it catches up later). If the leader split everyone, nobody decides: safety is preserved and a **view change** picks a new leader. The walkthrough is simplified: no view change, numbers or delays.

With a quorum of `f + 1 = 2` the same thing falls apart. The leader sent `x`, `x`, `y`: replicas 1 and 2 collect three votes each for `x`, while replica 3 has two votes for `y` (its own and the faulty node's) and decides too. Honest replicas accepted different values.


## What signatures and MACs give

Real BFT uses public-key signatures or a MAC per pair of nodes. The signed data includes the view number, the request number, the value and the phase type.

| What arrived with the tag of node `A` for `view=1 seq=7 value=x` | Check |
|---|---|
| the same message | passes |
| the value altered: `value=y` | fails |
| replayed in another view: `view=2` | fails |
| `A` itself signed both `value=x` and `value=y` | both pass |

An altered message or one replayed in another view fails the check because the view number is part of the signed data. But a traitor can still sign two different messages — that is a provable lie, noticed by comparing messages. More on [MACs](../../../cryptography/modules/02-hashes-and-mac/basics.en.md) and [signatures](../../../cryptography/modules/06-digital-signatures/basics.en.md).


## The price

The prepare and commit phases are all-to-all, `O(n²)` messages, so classic PBFT is meant for tens of nodes. **HotStuff** makes communication linear by collecting votes at the leader. ⚠️ From the paper.

## Blockchains: an overview

In an open network nobody registers participants and one adversary can create thousands of identities (**Sybil attack**). A vote is therefore tied to a resource: **proof of work** (computation) or **proof of stake** (a deposit).

Every block holds the hash of the previous one; in proof of work a miner searches for a `nonce` such that the block hash starts with a given number of zeros.

```mermaid
flowchart LR
    B0["block 0: a→b 5, nonce, hash0"] --> B1["block 1: prev = hash0, hash1"] --> B2["block 2: prev = hash1, hash2"]
    X["edit of block 0: a→b 500"] -.->|hash0 changes| B1
```

The chain of hashes makes a change of the past visible: to hide an edit one has to redo the work of this and all following blocks. Finality in proof of work is **probabilistic** — a block is the safer the deeper it is; in BFT protocols with a quorum it is deterministic. ⚠️ From literature.


## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- Lamport, Shostak, Pease. The Byzantine Generals Problem, ACM TOPLAS 1982
- Castro, Liskov. Practical Byzantine Fault Tolerance, OSDI 1999
- Yin et al. HotStuff: BFT Consensus with Linearity and Responsiveness, PODC 2019
- Nakamoto. Bitcoin: A Peer-to-Peer Electronic Cash System, 2008
