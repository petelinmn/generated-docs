---
title: "Byzantine faults: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 15-byzantine-faults
part: 3
tags: [byzantine-faults, bft, pbft, quorum, consensus, blockchain, proof-of-work, message-authentication]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Byzantine faults: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Consensus and Raft](../08-consensus-and-raft/basics.en.md), [Fundamentals](../01-fundamentals/basics.en.md) · **Time:** ~3 h

Raft and Paxos assume a node either follows the protocol or stays silent. A **Byzantine fault** is arbitrary behaviour: a bug, memory corruption, a compromise. **BFT** (Byzantine fault tolerance) protocols stay correct while there are at most `f` such nodes.

## What this module is about

So far nodes either followed the protocol or stayed silent. A Byzantine fault is arbitrary behavior: a bug in code, memory corruption, a compromise. Such a node can tell different nodes different things and give a plausible wrong value. BFT (Byzantine fault tolerance) protocols remain correct while there are no more than `f` such nodes. The module shows why a plain majority is not enough for this, where the requirement of `3f + 1` nodes comes from and the rule "accept a value reported by `f + 1` nodes". The running example is a client asking replicas for an account balance with one of them lying. It builds on [module 08](../08-consensus-and-raft/basics.en.md) (Raft assumes honest nodes and a majority) and [module 01](../01-fundamentals/basics.en.md) (failure models); cryptographic signatures are in the [cryptography track](../../../cryptography/overview.en.md).

By the end of the module the reader can:

- name the difference between a crash fault and a Byzantine fault;
- show why with `n = 3`, `f = 1` honest nodes can disagree;
- derive `n ≥ 3f + 1` and the quorum size `2f + 1` through quorum intersection;
- explain the rule of `f + 1` matching answers for a client and the price of BFT.

## Why a majority is not enough

Three nodes, node `C` is a traitor. The honest `A` and `B` want to reach a common decision by majority.

```mermaid
sequenceDiagram
    participant A as A (honest, for "attack")
    participant C as C (traitor)
    participant B as B (honest, for "retreat")
    A->>B: attack
    B->>A: retreat
    C->>A: attack
    C->>B: retreat
    Note over A: attack, retreat, attack — decision "attack"
    Note over B: attack, retreat, retreat — decision "retreat"
```

`C` told each of them what tips it to its own side, and the honest ones diverged. A simple majority of `2f+1` nodes, enough for crashes, does not work here.


## Why 3f+1

A node cannot wait for everyone to answer: `f` of them may stay silent. So it acts on `n - f` answers. Two such sets must intersect so that the intersection holds an **honest** node, which will not confirm both contradicting decisions.

Two quorums of size `q` out of `n` nodes intersect in at least `2q − n` nodes, and up to `f` of them may be traitors. The honest ones in the intersection are at least `2q − n − f`:

| `n` | `f` | `q` | Honest in the intersection, at least | A quorum forms with `f` silent |
|---|---|---|---|---|
| 3 | 1 | 2 | 0 | yes |
| 4 | 1 | 3 | 1 | yes |
| 6 | 1 | 4 | 1 | yes |
| 7 | 2 | 5 | 1 | yes |

```mermaid
flowchart LR
    subgraph q1["quorum 1: n0 n1 n2"]
        N0[n0]
    end
    subgraph both["intersection"]
        N1[n1]
        N2["n2 (traitor)"]
    end
    subgraph q2["quorum 2: n1 n2 n3"]
        N3[n3]
    end
    N0 --- N1
    N2 --- N3
```

With `n = 3` there is no honest intersection. With `n = 4` and a quorum of 3 the intersection has two nodes, at least one of them honest, and progress is possible with one silent node.


## What to remember

- A Byzantine node can tell different nodes different things (equivocation).
- `f` such nodes need at least `3f+1`.
- A quorum of `2f+1`: two quorums share at least one honest node.
- Signatures prevent forging others' messages but not lying in your own name.
- PBFT: pre-prepare, prepare, commit; the leader is changed when faulty.
- Open membership needs protection from Sybil attacks: work or stake.

## An analogy: witnesses among whom there are liars

An investigator questions witnesses and some may be bribed. If there are three witnesses and one lies and one is silent then there are two answers and they differ: one cannot say who is right. With four witnesses the investigator waits for three answers: even if one lies at least two honest ones will say the same and a version confirmed by two independent witnesses is reliable. And so that two investigators with different selections of witnesses do not come to opposite conclusions the selections must intersect in at least one honest witness.

```mermaid
flowchart TD
    C[client] -->|balance?| R1[replica 0: 100]
    C --> R2[replica 1: 100]
    C --> R3[replica 2: 100]
    C --> R4[replica 3: liar: 9999]
    R1 --> A{at least f+1 = 2 equal?}
    R2 --> A
    R3 --> A
    R4 --> A
    A -->|yes| V[accept 100]
```

## A scenario: an account balance from four replicas

A client asks for the balance; the right answer is 100, a "liar" returns a plausible wrong value 9999, a silent replica does not answer. The client accepts a value only if at least a given number of different replicas report it.

```mermaid
sequenceDiagram
    participant Cl as Client
    participant R0 as Replica 0
    participant R1 as Replica 1
    participant R2 as Replica 2
    participant R3 as Replica 3 (liar)
    Cl->>R0: balance?
    Cl->>R1: balance?
    Cl->>R2: balance?
    Cl->>R3: balance?
    R1-->>Cl: 100
    R3-->>Cl: 9999
    R2-->>Cl: 100
    Note over Cl: n − f = 3 answers, f + 1 = 2 match — 100 accepted
```

**1. Three replicas, replica 2 lies, two matches are needed:**

| Silent | Answers | Accepted |
|---|---|---|
| none | 100, 100, 9999 | 100 |
| replica 0 | 100, 9999 | nothing |
| replica 1 | 100, 9999 | nothing |

**2. Four replicas, replica 3 lies, the client waits for 3 answers, two matches are needed:**

| Silent | The first three answers (replicas 0–3 in order) | Accepted |
|---|---|---|
| none | 100, 100, 100 | 100 |
| replica 0 | 100, 100, 9999 | 100 |
| replica 1 | 100, 100, 9999 | 100 |

**3. The intersection of two quorums:**

| `n` | `f` | quorum | Honest in the intersection, at least |
|---|---|---|---|
| 3 | 1 | 2 | 0 |
| 4 | 1 | 3 | 1 |
| 7 | 2 | 5 | 1 |
| 6 | 2 | 4 | 0 |

**4. The price of one all-to-all round (`n(n−1)` messages):**

| `n` | Messages | Traitors tolerated `f` |
|---|---|---|
| 4 | 12 | 1 |
| 7 | 42 | 2 |
| 10 | 90 | 3 |
| 31 | 930 | 10 |


### Walkthrough

- Table 1: with three replicas and one liar the client accepts a value if two answers matched. While all three answer this is `100`. If one honest replica is silent (replica 0, for instance) two answers remain and they differ: `accepted: None`. The client cannot tell honest truth from a lie and the system does not progress. Either wait for everyone (stopping at every failure) or accept without sufficient protection.
- Table 2: with four replicas the client waits for `n − f = 3` answers and accepts a value with `f + 1 = 2` matches. In each of three cases `100` was accepted: even if the liar got among the three two honest ones matched. A liar can prevent an answer only as a majority of liars and that goes beyond the assumption "no more than `f`".
- Table 3: the intersection of two quorums must contain an honest node. With `n = 3` and a quorum of 2 the intersection may consist of one liar (`>= 0` honest); with `n = 4` and a quorum of 3 there is always at least one honest; with `n = 7`, `f = 2` the quorum of 5 gives one honest. The quorum `2f + 1` and the total `3f + 1` follow from the condition: a quorum must be collectable when `f` nodes are silent (`n − f` nodes) and the intersection must contain an honest one (`2q − n > f`).
- Table 4: the price of BFT is that the number of messages grows quadratically: an "everyone to everyone" round for 4 nodes is 12 messages, for 31 — 930. So BFT is used where nodes cannot be trusted (blockchains, inter-organization ledgers) and inside one company Raft is more often taken.

## When to use what

| Failure model | Nodes for `f` failures | When |
|---|---|---|
| crash: Raft, Paxos | `2f + 1` | your own servers under your control |
| Byzantine: PBFT, HotStuff | `3f + 1` | nodes of different organizations, a compromise is possible |
| open participation (blockchain) | Sybil protection: work, stake | unknown participants |
| one trusted party | 1 | the operator can be trusted |
| message signatures | do not reduce `3f + 1` but forbid forging others' | almost everywhere in BFT |

Comparison: a crash fault is like a power outage at one of the colleagues, a Byzantine fault is like an employee who deliberately forges a report. In practice inside a data center Byzantine faults are rarely feared but in systems without a common owner (payment networks, blockchains) BFT cannot be avoided. About application protection and signatures — in [application-security](../../../application-security/overview.en.md) and [cryptography](../../../cryptography/overview.en.md).

## Try it yourself

1. Two of the four replicas (2 and 3) lie and replica 0 is silent. What does the client accept?
2. For `n = 7`, `f = 2` accept a value after `n − f = 5` answers with the threshold `f + 1 = 3`. Is everything fine with two liars and two silent?
3. What happens if a value is accepted after a single answer?

<details>
<summary>Answers</summary>

1. `9999`: the assumption `f = 1` is violated, two liars matched and the client accepted a lie. BFT works only if the bound `f` holds.
2. Yes: 100 is accepted (three honest answers out of five). There are two liars and they cannot reach the threshold of 3.
3. The first answer that comes is accepted including a lie: if the liar answers first, the client gets 9999. A threshold below `f + 1` does not protect.

</details>

## Summary

- A Byzantine node can lie and tell different nodes different things; a plain majority of `2f + 1` does not protect.
- `n ≥ 3f + 1` nodes and a quorum of `2f + 1` are needed: two quorums intersect in an honest node.
- A client accepts a value named by `f + 1` nodes; a lower threshold does not protect.
- The price is a quadratic number of messages; BFT is needed where nodes cannot be trusted.

**Next:** how to check that such systems really work under failures and not only in theory is the last module of the track: [Testing distributed systems](../16-testing-distributed-systems/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- Lamport, Shostak, Pease. The Byzantine Generals Problem, ACM TOPLAS 1982
- Castro, Liskov. Practical Byzantine Fault Tolerance, OSDI 1999
- Yin et al. HotStuff: BFT Consensus with Linearity and Responsiveness, PODC 2019
- Nakamoto. Bitcoin: A Peer-to-Peer Electronic Cash System, 2008
