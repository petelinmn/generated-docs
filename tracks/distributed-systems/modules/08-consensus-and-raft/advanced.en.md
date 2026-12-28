---
title: "Consensus and Raft: advanced"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 08-consensus-and-raft
part: 2
tags: [consensus, raft, leader-election, log-replication, flp-impossibility, quorum, term, replicated-state-machine, split-vote]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Consensus and Raft: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## No majority — no commit

A leader can accept a command into its log but can **commit** it only with a majority. A cluster of five nodes, followers fail in turn:

| Step | Live nodes | Command | Leader's log length | Leader's `commit` |
|---|---|---|---|---|
| two followers are down | 3 of 5 | `A` | 1 | 1 |
| two more are down | only the leader | `B` | 2 | 1 |
| everyone is back | 5 of 5 | — | 2 on all | 2 on all |

```mermaid
flowchart LR
    B["B in the leader's log"] --> M{is it on 3 of 5?}
    M -->|no| W[wait: not committed]
    M -->|yes, after the nodes return| C[commit = 2]
```

When only the leader remained, entry `B` went into its log but was not committed: **one node is not a majority**. After the nodes returned the leader replicated `B` and the logs matched. Only committed entries may be acknowledged to a client.


## A partition: a leader in the minority

The most instructive scenario: the old leader ended up in the minority and accepts writes, not knowing that the majority has chosen a new one.

```mermaid
sequenceDiagram
    participant O as Old leader 2, term 1
    participant F as Follower in the minority
    participant N as Node 1
    participant M as Two other nodes
    Note over O,M: partition: O and F are cut off from the rest
    O->>F: lost-write (2 of 5: cannot commit)
    Note over N,M: timeout: N is elected leader, term 2
    N->>M: kept-write (3 of 5: committed)
    Note over O,M: the network healed
    N->>O: AppendEntries, term 2
    Note over O: larger term: become a follower, replace lost-write
```

| Node | During the partition | After healing |
|---|---|---|
| the old leader and the follower with it | `lost-write`, `commit = 0` | `kept-write`, `commit = 1` |
| the majority | `kept-write`, `commit = 1` | `kept-write`, `commit = 1` |

- The old leader accepted `lost-write` but could not commit it: it cannot reach a majority.
- The majority chose a new leader in a **higher term** 2 and committed `kept-write`.
- After the network healed the old leader saw a larger term, **turned into a follower**, and its **uncommitted entry `lost-write` was overwritten**.

This is acceptable because `lost-write` **was not acknowledged to the client** (not committed). This is Raft's main guarantee: **committed entries are not lost**, uncommitted ones may be discarded.


## Why it is safe

Raft maintains invariants (⚠️ wording after the paper by Ongaro and Ousterhout):

| Property | Meaning |
|---|---|
| Election Safety | at most one leader per term |
| Leader Append-Only | a leader only appends to its log |
| Log Matching | if two logs have an entry with the same index and term, the logs are identical up to it |
| Leader Completeness | the leader of term T contains all entries committed in terms before T |
| State Machine Safety | different commands are never applied at the same index |

A key detail of voting: a candidate gets a vote **only if its log is at least as up to date** (the term of the last entry is compared, then the length). So a node with a lagging log cannot become a leader, and committed entries are not lost.

## What the model does not show

- **Persisting** `term`, `voted_for` and the log to disk before answering (in the traces above nodes do not restart with memory loss) — otherwise a node could vote twice in a term.
- **The commit rule**: a leader commits only entries of **its own term**; entries of earlier terms are committed indirectly. ⚠️ From the paper (figure 8).
- **Cluster membership changes**, log **snapshots**, compaction, client idempotency, reads that stay linearizable.


## Checklist

- An odd cluster size: 3 (survives 1 failure), 5 (2 failures).
- Acknowledge to a client only committed entries.
- Choose election timeouts larger than the typical delay and with random spread.
- Persist `term`, `voted_for` and the log to disk (`fsync`, [module 15 of "Database internals"](../../../databases-internals/modules/15-toy-database/basics.en.md)) before replying.
- Do not place a majority of nodes in one failure zone.
- Monitor leader changes: frequent elections signal network problems or overload.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- Ongaro, Ousterhout. In Search of an Understandable Consensus Algorithm (Extended Version), USENIX ATC 2014 (raft.github.io/raft.pdf)
- Ongaro. Consensus: Bridging Theory and Practice (PhD thesis, Stanford 2014)
- Fischer, Lynch, Paterson. Impossibility of Distributed Consensus with One Faulty Process, JACM 1985
- Lamport. Paxos Made Simple, 2001
- Raft visualization and TLA+ specification (raft.github.io)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
