---
title: "Byzantine faults: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 15-byzantine-faults
part: 3
tags: [byzantine-faults, bft, pbft, quorum, consensus, blockchain, proof-of-work, message-authentication]
versions: "Python 3.14"
status: draft
updated: 2026-12-24
---

# Byzantine faults: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Consensus and Raft](../08-consensus-and-raft/basics.en.md), [Fundamentals](../01-fundamentals/basics.en.md) · **Time:** ~3 h

Raft and Paxos assume a node either follows the protocol or stays silent. A **Byzantine fault** is arbitrary behaviour: a bug, memory corruption, a compromise. **BFT** (Byzantine fault tolerance) protocols stay correct while there are at most `f` such nodes. The output is copied from a run on Python 3.14. The code blocks run in order in one file: each one uses the definitions of the previous ones.

## What this module is about

So far nodes either followed the protocol or stayed silent. A Byzantine fault is arbitrary behavior: a bug in code, memory corruption, a compromise. Such a node can tell different nodes different things and give a plausible wrong value. BFT (Byzantine fault tolerance) protocols remain correct while there are no more than `f` such nodes. The module shows why a plain majority is not enough for this, where the requirement of `3f + 1` nodes comes from and the rule "accept a value reported by `f + 1` nodes". The running example is a client asking replicas for an account balance with one of them lying. It builds on [module 08](../08-consensus-and-raft/basics.en.md) (Raft assumes honest nodes and a majority) and [module 01](../01-fundamentals/basics.en.md) (failure models); cryptographic signatures are in the [cryptography track](../../../cryptography/overview.en.md).

By the end of the module the reader can:

- name the difference between a crash fault and a Byzantine fault;
- show why with `n = 3`, `f = 1` honest nodes can disagree;
- derive `n ≥ 3f + 1` and the quorum size `2f + 1` through quorum intersection;
- explain the rule of `f + 1` matching answers for a client and the price of BFT.

## Why a majority is not enough

Three nodes, node `C` is a traitor. The honest `A` and `B` want to reach a common decision by majority.

```python
from collections import Counter

def majority(votes):
    value, n = Counter(votes).most_common(1)[0]
    return value if n > len(votes) // 2 else None

# 3 nodes, node C is a traitor: it tells A "attack" and tells B "retreat"
a_view = ["attack", "retreat", "attack"]     # own vote of A, vote of B, what C told A
b_view = ["attack", "retreat", "retreat"]    # vote of A, own vote of B, what C told B
print("A decides:", majority(a_view))
print("B decides:", majority(b_view))
```

```text
A decides: attack
B decides: retreat
```

`C` told each what tipped it to its own side, and the honest ones diverged. A simple majority of `2f+1` nodes, enough for crashes, does not work here.

## Why 3f+1

A node cannot wait for everyone: `f` of them may stay silent. So it acts on `n - f` replies. Two such sets must intersect so that the intersection holds an **honest** node, which will not confirm both contradictory decisions.

```python
from itertools import combinations

def min_honest_overlap(n, f, q):
    """Worst case over all pairs of quorums of size q: honest nodes in the intersection."""
    return min(len(set(x) & set(y)) for x in combinations(range(n), q) for y in combinations(range(n), q)) - f

for n, f, q in ((3, 1, 2), (4, 1, 3), (6, 1, 4), (7, 2, 5)):
    print(f"n={n} f={f} q={q}: honest overlap >= {max(min_honest_overlap(n, f, q), 0)}, "
          f"progress with {f} silent: {n - f >= q}")
```

```text
n=3 f=1 q=2: honest overlap >= 0, progress with 1 silent: True
n=4 f=1 q=3: honest overlap >= 1, progress with 1 silent: True
n=6 f=1 q=4: honest overlap >= 1, progress with 1 silent: True
n=7 f=2 q=5: honest overlap >= 1, progress with 2 silent: True
```

With `n=3` there is no honest intersection. With `n=4` and a quorum of 3 there is, and progress is possible with one silent node.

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

The function `replies` forms the replicas' answers: a "liar" gives a plausible wrong value `9999`, silent replicas do not answer. `accept` accepts a value only if at least `need` different replicas named it. Four blocks: a plain majority of three nodes; four nodes with the rule `f + 1`; a check of quorum intersection; the cost in messages. The script `bft.py` uses only the standard library (Python 3.13):

```python
from collections import Counter
from itertools import combinations

TRUE_BALANCE = 100

def replies(n, liars, silent):
    """Answers a client receives to 'what is the balance?'. A liar sends a plausible wrong value."""
    out = {}
    for i in range(n):
        if i in silent:
            continue
        out[i] = 9999 if i in liars else TRUE_BALANCE
    return out

def accept(answers, need):
    """The client accepts a value only if at least `need` different replicas report it."""
    value, count = Counter(answers.values()).most_common(1)[0] if answers else (None, 0)
    return value if count >= need else None

print("1. crash-fault thinking: majority of 3, one liar (f=1)")
for silent in (set(), {0}, {1}):
    a = replies(3, liars={2}, silent=silent)
    print(f"  silent={sorted(silent)} answers={a} -> accepted: {accept(a, need=2)}")

print("2. Byzantine thinking: n=4 (3f+1), accept after f+1 = 2 equal answers, wait for n-f = 3 replies")
for silent in (set(), {0}, {1}):
    a = replies(4, liars={3}, silent=silent)
    got = dict(list(a.items())[:3])               # the client stops after n - f replies
    print(f"  silent={sorted(silent)} first 3 answers={got} -> accepted: {accept(got, need=2)}")

print("3. quorum intersections: do two quorums always share an honest node?")
def honest_overlap(n, f, q):
    return min(len(set(a) & set(b)) for a in combinations(range(n), q) for b in combinations(range(n), q)) - f
for n, f, q in ((3, 1, 2), (4, 1, 3), (7, 2, 5), (6, 2, 4)):
    print(f"  n={n} f={f} quorum={q}: honest in the overlap >= {honest_overlap(n, f, q)}")

print("4. cost: messages of one all-to-all round")
for n in (4, 7, 10, 31):
    print(f"  n={n:2}: {n * (n - 1)} messages, tolerates f={(n - 1) // 3} traitors")
```

```text
1. crash-fault thinking: majority of 3, one liar (f=1)
  silent=[] answers={0: 100, 1: 100, 2: 9999} -> accepted: 100
  silent=[0] answers={1: 100, 2: 9999} -> accepted: None
  silent=[1] answers={0: 100, 2: 9999} -> accepted: None
2. Byzantine thinking: n=4 (3f+1), accept after f+1 = 2 equal answers, wait for n-f = 3 replies
  silent=[] first 3 answers={0: 100, 1: 100, 2: 100} -> accepted: 100
  silent=[0] first 3 answers={1: 100, 2: 100, 3: 9999} -> accepted: 100
  silent=[1] first 3 answers={0: 100, 2: 100, 3: 9999} -> accepted: 100
3. quorum intersections: do two quorums always share an honest node?
  n=3 f=1 quorum=2: honest in the overlap >= 0
  n=4 f=1 quorum=3: honest in the overlap >= 1
  n=7 f=2 quorum=5: honest in the overlap >= 1
  n=6 f=2 quorum=4: honest in the overlap >= 0
4. cost: messages of one all-to-all round
  n= 4: 12 messages, tolerates f=1 traitors
  n= 7: 42 messages, tolerates f=2 traitors
  n=10: 90 messages, tolerates f=3 traitors
  n=31: 930 messages, tolerates f=10 traitors
```

### Walkthrough

- Block 1: with three replicas and one liar the client accepts a value if two answers matched. While all three answer this is `100`. If one honest replica is silent (`silent=[0]`) two answers remain and they differ: `accepted: None`. The client cannot tell honest truth from a lie and the system does not progress. Either wait for everyone (stopping at every failure) or accept without sufficient protection.
- Block 2: with four replicas the client waits for `n − f = 3` answers and accepts a value with `f + 1 = 2` matches. In each of three cases `100` was accepted: even if the liar got among the three two honest ones matched. A liar can prevent an answer only as a majority of liars and that goes beyond the assumption "no more than `f`".
- Block 3: the intersection of two quorums must contain an honest node. With `n = 3` and a quorum of 2 the intersection may consist of one liar (`>= 0` honest); with `n = 4` and a quorum of 3 there is always at least one honest; with `n = 7`, `f = 2` the quorum of 5 gives one honest. The quorum `2f + 1` and the total `3f + 1` follow from the condition: a quorum must be collectable when `f` nodes are silent (`n − f` nodes) and the intersection must contain an honest one (`2q − n > f`).
- Block 4: the price of BFT is that the number of messages grows quadratically: an "everyone to everyone" round for 4 nodes is 12 messages, for 31 — 930. So BFT is used where nodes cannot be trusted (blockchains, inter-organization ledgers) and inside one company Raft is more often taken.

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

1. Make two of four replicas liars (`liars={2,3}`) with `0` silent. What does the client accept?
2. For `n = 7`, `f = 2` accept a value after `n − f = 5` answers with the threshold `f + 1 = 3`. Is everything fine with two liars and two silent?
3. What happens with the threshold `need=1`?

<details>
<summary>Answers</summary>

1. `9999`: the assumption `f = 1` is violated, two liars matched and the client accepted a lie. BFT works only if the bound `f` holds.
2. Yes: `accepted: 100` (three honest answers of five). There are two liars and they cannot reach the threshold of 3.
3. The first answer that comes is accepted including the liar's lie: `accept({3: 9999}, 1)` returns `9999`. A threshold below `f + 1` does not protect.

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
