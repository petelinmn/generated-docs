---
title: "Paxos and relatives: advanced"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 09-paxos-and-relatives
part: 2
tags: [paxos, multi-paxos, viewstamped-replication, zab, consensus, proposer, acceptor, ballot, flexible-paxos, livelock]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Paxos and relatives: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Safety check

Paxos safety is "two different values are never chosen". It is convenient to check it over random schedules: three proposers with different values (`A`, `B`, `C`), five acceptors, message loss (each exchange reaches 50%, 80% or 100% of the acceptors), 60 steps.

```mermaid
flowchart LR
    S[random schedule<br/>and losses] --> R[run the protocol] --> C{two different<br/>values chosen?}
    C -->|yes| X[violation: a bug found]
    C -->|no| S
```

| Variant | Schedules | With two chosen values |
|---|---|---|
| Paxos | 3000 | 0 |
| broken: phase 2 always proposes its own value | 3000 | 3000 |

In the model with the correct algorithm none of 3000 schedules chose two different values, and in each some proposer made a decision. This is not a proof but a **check on random schedules**: it catches a bug if the bug is frequent. The sensitivity of the check shows on the broken variant: without the rule "take the already accepted value" safety is violated in every schedule. So the rule in phase 2 is not an optimisation but a necessary condition.


## Liveness: dueling proposers

Paxos is always safe but **does not guarantee termination** (FLP, [module 08](../08-consensus-and-raft/advanced.en.md)). Two proposers can hinder each other forever: each new `prepare` devalues the other's `accept`.

```mermaid
sequenceDiagram
    participant P1
    participant A as Acceptors
    participant P2
    P1->>A: prepare(1)
    P2->>A: prepare(2)
    P1->>A: accept(1): refused
    P1->>A: prepare(3)
    P2->>A: accept(2): refused
    P2->>A: prepare(4)
    Note over P1,P2: and so on without end
```

| Schedule (model) | Decided within 40 steps | Average number of steps |
|---|---|---|
| "evil": the proposers strictly interrupt each other | no | — |
| random order, 500 runs | in 500 of 500 | 3 |

In practice the duel is broken by **random delays** before a retry and by **electing a single leading proposer**.


## From single-decree Paxos to a log: Multi-Paxos

Single-decree Paxos chooses one value. A replicated log is a sequence of values: **Multi-Paxos** runs a separate instance for each log index. To avoid paying two phases per entry, a stable **leader** executes phase 1 **once** for all future indices and then sends only phase 2 (⚠️ from literature). Then normal operation resembles Raft: a leader, one round trip and a majority acknowledgment.

## Related protocols

| Protocol | Idea | Difference |
|---|---|---|
| Multi-Paxos | a separate Paxos per log index, a stable leader | allows "holes" in the log; details are not fixed |
| Viewstamped Replication (VR) | a primary copy, **views**, view change | close to Raft; appeared earlier than Lamport's Paxos in practical form |
| Zab (ZooKeeper) | primary-to-backups broadcast order, epochs | focus on ordered delivery and recovery |
| Raft | a strong leader, a log without holes, terms | easier to understand; a rigid structure |

All are **equivalent in safety** and differ in structure, log constraints and the way the leader changes. ⚠️ The table is from literature, not run.

## Checklist

- Do not implement Paxos "from memory": use a proven implementation (etcd/Raft, ZooKeeper) or check against a formal specification (TLA+).
- Checks on random schedules and fault injection are mandatory ([module 16](../16-testing-distributed-systems/overview.en.md)).
- Unique proposal numbers (an identifier + a counter).
- Persist the acceptor's state (`promised`, `accepted`) to disk before replying.
- Limit duels: a random delay and a single proposer.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- Lamport. Paxos Made Simple, ACM SIGACT News 2001
- Lamport. The Part-Time Parliament, TOCS 1998
- Oki, Liskov. Viewstamped Replication: A New Primary Copy Method to Support Highly-Available Distributed Systems, PODC 1988
- Liskov, Cowling. Viewstamped Replication Revisited, MIT-CSAIL-TR-2012-021
- Junqueira, Reed, Serafini. Zab: High-performance broadcast for primary-backup systems, DSN 2011
- Van Renesse, Altinbuken. Paxos Made Moderately Complex, ACM Computing Surveys 2015
- Howard, Malkhi, Spiegelman. Flexible Paxos: Quorum intersection revisited, 2016
