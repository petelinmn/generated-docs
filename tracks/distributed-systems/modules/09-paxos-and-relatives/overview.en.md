---
title: "Paxos and relatives"
lang: en
track: distributed-systems
kind: module
doc: overview
slug: 09-paxos-and-relatives
part: 2
levels: [1, 2, 3, 4]
tags: [paxos, multi-paxos, viewstamped-replication, zab, consensus, proposer, acceptor, ballot, flexible-paxos, livelock]
versions: "Python 3.14"
status: draft
updated: 2026-12-15
---

# Paxos and relatives

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Paxos chooses a value in two phases: prepare (a promise and the return of what was already accepted) and accept; the key safety rule is to take the accepted value with the highest number. Verified: 0 violations in 3000 schedules, 3000 of 3000 without the rule; liveness is not guaranteed (dueling proposers). Multi-Paxos, VR, Zab and Raft are equivalent in safety.

## Key ideas

- Two phases: prepare (a promise) and accept; a value is chosen when accepted by a majority.
- Safety: in phase 2 take the accepted value with the highest number.
- Without this rule 3000 of 3000 schedules choose two values.
- Liveness is not guaranteed: dueling proposers; the cure — random delays and a single leader.
- A majority of acceptors is needed: 2 of 5 — no decision.
- Multi-Paxos: phase 1 once for the leader, then only phase 2.
- VR, Zab, Raft are relatives with the same level of safety.

## Minimal example

```python
rng = random.Random(0)
acc = [Acceptor() for _ in range(5)]
p1 = Proposer(1, "A", 2)
while not p1.decided: p1.step(acc, rng)
p2 = Proposer(2, "B", 2)
while not p2.decided: p2.step(acc, rng)
print(p1.decided, p2.decided)
```

```text
(1, 'A') (2, 'A')
```

## When to use and when not to

- ✅ To understand consensus deeper than Raft and to read papers on Paxos, VR, Zab.
- ✅ As a model of checking safety by random schedules.
- ❌ As a ready implementation: the model has no disk, leader change or log.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the roles and two phases of Paxos, single-decree Paxos, the required number of acceptors |
| [2. Advanced](advanced.en.md) | a safety check on schedules, broken Paxos, dueling proposers, Multi-Paxos and relatives |
| [3. Expert](expert.en.md) | the invariant P2c, Flexible Paxos, Fast Paxos and EPaxos, loss of an acceptor's state, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: consensus and Raft](../08-consensus-and-raft/overview.en.md)
- [Next module: distributed transactions](../10-distributed-transactions/overview.en.md)
- [Replication basics](../05-replication-basics/overview.en.md)
- [Spanner and NewSQL](../14-spanner-and-newsql/overview.en.md)
- [Testing distributed systems](../16-testing-distributed-systems/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [Track glossary](../../glossary.en.md)
