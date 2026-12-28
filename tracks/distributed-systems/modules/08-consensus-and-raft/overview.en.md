---
title: "Consensus and Raft"
lang: en
track: distributed-systems
kind: module
doc: overview
slug: 08-consensus-and-raft
part: 2
levels: [1, 2, 3, 4]
tags: [consensus, raft, leader-election, log-replication, flp-impossibility, quorum, term, replicated-state-machine, split-vote]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Consensus and Raft

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Consensus is several nodes agreeing on one value despite failures. FLP: in an asynchronous network termination is not guaranteed, so Raft is always safe and gets liveness from random timeouts. Raft: a term, one vote per term, a leader by majority, an entry committed on a majority; traces on five nodes show leader election, replication, and the loss of an uncommitted entry on a partition.

## Key ideas

- Consensus: agreement, validity, termination; FLP limits termination under asynchrony.
- Raft: a term, one vote per term, a leader by majority.
- Random timeouts are needed: with identical ones no leader in any of 200 runs.
- An entry is committed when on a majority; only such are acknowledged to clients.
- A leader in the minority loses uncommitted entries after a partition.
- A candidate with a lagging log cannot become a leader.
- State (`term`, `voted_for`, log) must be persisted before replying.

## Minimal example

Leader election in a cluster of five nodes:

```mermaid
sequenceDiagram
    participant N2 as Node 2
    participant O as The other four
    Note over N2: the timeout expired first: term 1
    N2->>O: RequestVote
    O-->>N2: votes
    Note over N2: a majority: the leader
    N2->>O: AppendEntries (heartbeats)
```


## When to use and when not to

- ✅ To understand how etcd, Consul, Kafka KRaft and other consensus-based systems work.
- ✅ As a basis for state machine replication and distributed transactions.
- ❌ As a ready implementation: the model has no disk, snapshots or membership changes.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the consensus problem, FLP, Raft roles and terms, leader election, log replication |
| [2. Advanced](advanced.en.md) | quorum and commit, a leader in the minority, Raft invariants, the model's limitations |
| [3. Expert](expert.en.md) | the rule for committing entries of earlier terms, membership changes, snapshots, reads, Raft versus Paxos, code review, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: CAP and PACELC](../07-cap-and-pacelc/overview.en.md)
- [Next module: Paxos and relatives](../09-paxos-and-relatives/overview.en.md)
- [Replication basics](../05-replication-basics/overview.en.md)
- [Failure detection](../04-failure-detection/overview.en.md)
- [Distributed transactions](../10-distributed-transactions/overview.en.md)
- [Kafka](../../../kafka/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [Database internals: WAL and recovery](../../../databases-internals/modules/04-wal-and-recovery/overview.en.md)
- [Track glossary](../../glossary.en.md)
