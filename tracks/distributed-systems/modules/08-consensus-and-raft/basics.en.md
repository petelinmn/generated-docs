---
title: "Consensus and Raft: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 08-consensus-and-raft
part: 2
tags: [consensus, raft, leader-election, log-replication, flp-impossibility, quorum, term, replicated-state-machine, split-vote]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Consensus and Raft: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Replication basics](../05-replication-basics/basics.en.md), [Failure detection](../04-failure-detection/basics.en.md), [CAP](../07-cap-and-pacelc/basics.en.md) · **Time:** ~3 h

**Consensus** is a problem in which several nodes must **agree on one value**, even if some nodes fail and messages are lost. It is the basis of leader election, a consistent order of log entries, distributed locks and configuration (etcd, ZooKeeper, Consul use consensus). The module covers the **Raft** algorithm (Ongaro, Ousterhout) — an understandable variant of consensus — and works through it on traces of a small cluster.

## What this module is about

A cluster stores the shop configuration: who is the leader now, which features are on. The nodes must agree on one value even if some of them are down and messages were lost. This is consensus, the basis of leader election, a consistent log, distributed locks and stores like etcd and ZooKeeper. The module states the requirements for consensus, the FLP limit and shows how Raft obtains a decision through a majority: leader election and log replication. The running example is a log of configuration changes on five nodes. It builds on [module 05](../05-replication-basics/basics.en.md) (quorums and intersection), [module 04](../04-failure-detection/basics.en.md) (a leader failure is noticed with errors so epochs and tokens are needed) and [module 07](../07-cap-and-pacelc/basics.en.md) (consensus chooses C under a partition).

By the end of the module the reader can:

- name the three properties of consensus and explain the meaning of the FLP theorem;
- compute the majority and the number of survivable failures for a cluster of any size;
- explain when a log entry is considered committed;
- explain why a new leader must have all committed entries.

## What consensus requires

- **Agreement**: no two nodes decide differently.
- **Validity**: the decided value was proposed by someone.
- **Termination**: a decision is eventually made (provided a majority of nodes work and the network is "good").

The **FLP** theorem (Fischer, Lynch, Paterson) states: in an **asynchronous** network even with one possible failure there is no deterministic algorithm that always guarantees termination. Practical algorithms (Raft, Paxos) are always **safe** (agreement is never violated) and ensure **liveness** (termination) under partial synchrony: timeouts and randomness ([module 01](../01-fundamentals/advanced.en.md)).

## Raft on one page

A node is a **follower**, a **candidate** or a **leader**. Time is divided into **terms** — monotonically growing numbers. A term has at most one leader. The leader accepts client commands, appends them to its **log** and replicates them to the others; an entry is **committed** when stored on a **majority** of nodes. Each node applies committed entries to its state machine ([state machine replication](../05-replication-basics/advanced.en.md)).

Two subproblems: **leader election** and **log replication**.

## Leader election

A follower that has heard nothing from a leader for longer than a **random** timeout becomes a candidate: it increments the term, votes for itself and asks the others for votes (`RequestVote`). Having received the votes of a **majority**, it becomes the leader and sends heartbeats (`AppendEntries`). Each node votes **once per term**.

```mermaid
stateDiagram-v2
    [*] --> follower
    follower --> candidate: timeout with no word from a leader
    candidate --> leader: votes of a majority
    candidate --> candidate: timeout, new term
    candidate --> follower: saw a leader or a larger term
    leader --> follower: saw a larger term
```

| Voting rule | Why |
|---|---|
| one vote per term | a term cannot have two leaders |
| only for a candidate whose log is at least as up to date: the term of the last entry is compared, then the length | the leader holds every committed entry |
| a request with an old term is rejected | a lagging node will not bring back the past |

A trace on five nodes:

| Tick | Event | Term |
|---|---|---|
| 13 | node 2's timeout expired first, it got a majority and became the leader | 1 |
| 60 | the leader crashed, heartbeats stopped | 1 |
| 74 | node 1's timeout expired, it won the election | 2 |

All live nodes move to term 2.

**Why random timeouts?** If all nodes have the same timeout they all become candidates **at once**, each votes for itself, and there is no majority — again and again:

```mermaid
sequenceDiagram
    participant A
    participant B
    participant C
    Note over A,C: the timeout expired on all at once
    A->>B: vote for me
    B->>C: vote for me
    C->>A: vote for me
    Note over A,C: each has already voted for itself: no majority, a new term
```

A model of five nodes, 200 runs of 400 ticks with different random numbers:

| Timeout range, ticks | Runs with a leader | Average term when elected | Worst |
|---|---|---|---|
| (15, 15), identical | 0 of 200 | — | — |
| (10, 11) | 200 of 200 | 1.24 | 4 |
| (10, 12) | 200 of 200 | 1.06 | 2 |
| (10, 20) | 200 of 200 | 1.00 | 1 |

With a narrow range **split votes** sometimes happen and the election repeats in the next term; with a wide one a leader is chosen at the first attempt.


## Log replication

The leader appends a command to its log and sends it in `AppendEntries`; followers check that their log matches **at the previous entry** (index and term) and append. When an entry is stored on a majority, the leader advances `commit` and reports it in the following messages.

```mermaid
sequenceDiagram
    participant L as Leader
    participant F as Followers
    L->>F: AppendEntries(prev_index, prev_term, entries, leader_commit)
    alt the follower's log matches at prev
        F-->>L: success, match index
    else it does not match
        F-->>L: failure
        Note over L: step back one entry and retry
    end
    Note over L: a majority matched: advance commit
```

Example: the leader accepted three commands `set x=1`, `set y=2`, `set x=3`. After a few exchanges all five nodes have the same log of three entries and `commit = 3`.


## Key points

- Consensus: agreement, validity, termination; FLP — under asynchrony termination is not guaranteed.
- Raft: a term, one vote per term, a leader by majority, random timeouts.
- An entry is committed when it lies on a majority of nodes.
- A follower's log is checked at the previous entry (`prev_index`, `prev_term`).

## An analogy: a meeting where a majority decides

There are five people at a meeting. The chair proposes an entry for the minutes and it is considered accepted when at least three have recorded it: any two of the rest cannot accept the opposite decision because any two triples intersect in at least one person. If the chair disappears the new chair becomes the one whose minutes are not shorter than those of a majority: otherwise accepted decisions would vanish. The convocation number (term) does not let the old chair come back and command as if nothing had happened.

```mermaid
sequenceDiagram
    participant L as Leader A
    participant F as Followers B..E
    L->>L: append entry to own log
    L->>F: AppendEntries(entry)
    F-->>L: ack (from a majority)
    L->>L: commit: majority stores the entry
    L->>F: commit index advances
```

## A scenario: an entry is committed by a majority

**Part 1: the majority for clusters of different sizes.**

| Nodes | Majority | Failures survived |
|---|---|---|
| 1 | 1 | 0 |
| 2 | 2 | 0 |
| 3 | 2 | 1 |
| 4 | 3 | 1 |
| 5 | 3 | 2 |
| 7 | 4 | 3 |

**Part 2: replication as connectivity worsens.** Leader `A` appends an entry locally, sends it to the reachable followers and considers it committed once a majority (3 of 5) stores it.

| Entry | Who is reachable | Stored on | Outcome |
|---|---|---|---|
| `set x=1` | B, C, D, E | 5 of 5 | committed |
| `set x=2` | B, C | 3 of 5 | committed |
| `set x=3` | B | 2 of 5 | **not** committed |

**Part 3: the leader crashed.** The new leader must be among those that have every committed entry.

```mermaid
flowchart TD
    A["A, the crashed leader: x=1, x=2, x=3"]
    B["B: x=1, x=2, x=3"] --> Y[may become the leader]
    C["C: x=1, x=2"] --> Y
    D["D: x=1"] --> N[may not: no x=2]
    E["E: x=1"] --> N
```

This is a simplified model of one Raft mechanism: elections, terms and log rollback are covered in the sections above and below.


### Walkthrough

- Part 1: the majority is `n // 2 + 1`. A cluster of 3 nodes survives one failure, of 5 — two, of 7 — three. Four nodes survive as many as three (one) so even sizes make no sense: an extra node increases costs but not resilience. Two nodes are enough for a majority only if both work, that is there is no fault tolerance.
- Part 2: the entry `x=1` is stored on all five and committed; `x=2` on three of five and also committed; `x=3` on two of five and is **not** committed. The client is told "success" only for committed entries because only they will survive a leader failure: any majority intersects any other majority.
- Part 3: the leader is down. The nodes `D` and `E` know only `x=1`; if either became the leader the committed entry `x=2` would vanish. So in Raft a candidate gets votes only from nodes whose log is not newer than its own and nodes with a lagging log cannot be elected. The candidates `B` and `C` are admissible: `B` also has the uncommitted `x=3` and a new leader may bring it to commit but may also overwrite it — a client without a success answer must not consider it executed.
- FLP does not hinder practice: Raft guarantees safety (agreement) always and liveness (a decision will be made) when the network and nodes work normally for long enough. Random election timeouts lower the chance of two candidates competing endlessly.

## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| consensus (Raft, Paxos) | configuration, leader election, locks, metadata | a large data stream: consensus slows it down |
| a single machine | small systems | fault tolerance is needed |
| replication without consensus (Dynamo) | high availability, merge is acceptable | a single order is needed |
| databases with built-in Raft (etcd, CockroachDB) | a ready solution | there is no need to write your own algorithm |
| 5 nodes | surviving two failures | 3 nodes suffice and are cheaper |

Comparison: consensus is a "distributed lock with a majority check", the same principle as quorums from [module 05](../05-replication-basics/basics.en.md) but with order and epochs. Real implementations are etcd (Raft) for Kubernetes ([control plane](../../../kubernetes/overview.en.md)), ZooKeeper (Zab) and the general Paxos is analyzed in [module 09](../09-paxos-and-relatives/basics.en.md).

## Try it yourself

1. How many failures does a cluster of 6 nodes survive?
2. Entry `x=2` was sent only to `B` and `C`, and `x=3` only to `B`. Is `x=2` committed?
3. Why can one not answer "success" to the client right after writing on the leader?

<details>
<summary>Answers</summary>

1. Two: the majority is 4, as for a cluster of 5 — the sixth node adds no resilience.
2. Yes, `x=2` is on three nodes (`A`, `B`, `C`) — a majority; `x=3` is on two — no.
3. The entry is only on the leader: if it crashes, the new leader does not know it, and an entry acknowledged to the client is gone. "Success" is given after a majority commits it.

</details>


## Summary

- Consensus: agreement, validity and termination; FLP does not allow guaranteeing termination in an asynchronous network.
- A majority decides; `2f + 1` nodes survive `f` failures.
- An entry is committed when stored on a majority; only such entries are reported to the client as executed.
- A new leader must know all committed entries; epochs do not let an old leader return.

**Next:** Raft is not the only way to reach consensus. Historically the first and most general was Paxos; its structure and relatives are analyzed in the module [Paxos and relatives](../09-paxos-and-relatives/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Ongaro, Ousterhout. In Search of an Understandable Consensus Algorithm (Extended Version), USENIX ATC 2014 (raft.github.io/raft.pdf)
- Ongaro. Consensus: Bridging Theory and Practice (PhD thesis, Stanford 2014)
- Fischer, Lynch, Paterson. Impossibility of Distributed Consensus with One Faulty Process, JACM 1985
- Lamport. Paxos Made Simple, 2001
- Raft visualization and TLA+ specification (raft.github.io)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
