---
title: "Paxos and relatives: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 09-paxos-and-relatives
part: 2
tags: [paxos, multi-paxos, viewstamped-replication, zab, consensus, proposer, acceptor, ballot, flexible-paxos, livelock]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Paxos and relatives: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Consensus and Raft](../08-consensus-and-raft/basics.en.md) · **Time:** ~3 h

**Paxos** (Lamport) is the first practical consensus algorithm and the basis of many systems (Chubby, Spanner, Cassandra for lightweight transactions — ⚠️ from literature). It is famous for being hard to understand, although the core is two simple phases. The module covers **single-decree Paxos** (choose **one** value) and shows how its safety is checked with random schedules with message loss.

## What this module is about

Two administrators want to choose the color of the shop banner at once: one proposes blue, the other green. The storing nodes must choose exactly one value and a value chosen once must never change even if the proposers fail or are late. This is the single-decree consensus problem and the Paxos algorithm solves it in two phases. The module shows the roles, the rule "adopt the already accepted value" as the core of safety and three scenarios: without competition, with a late proposal and with two proposers competing. The running example is choosing a value for a shared parameter. It builds on [module 08](../08-consensus-and-raft/basics.en.md) (consensus, majority, epochs): Raft can be seen as Paxos with a ready scheme for a log.

By the end of the module the reader can:

- name the Paxos roles and describe the two phases;
- explain the rule of choosing a value in the second phase and why it ensures safety;
- trace the competition of proposers and explain why a retry with a larger number is needed;
- relate Paxos to Raft and to the multi- variant.

## Roles and two phases

- A **proposer** wants its value to be chosen.
- **Acceptors** keep state; a value is **chosen** when a majority of acceptors have accepted it.
- Learners learn the result.

Each proposal has a **unique number** `n` (a larger number wins).

**Phase 1 (prepare).** The proposer sends `prepare(n)`. An acceptor, if `n` is larger than everything it has promised before, **promises** not to accept proposals with smaller numbers and returns **what it has already accepted** (number and value).

**Phase 2 (accept).** If a majority answered, the proposer picks a value: **if the answers contain an already accepted value, it takes the one with the highest number**, otherwise its own. It sends `accept(n, v)`; an acceptor accepts if it has not promised a larger number. The value is chosen when a majority accepts it.

```mermaid
flowchart TD
    P["prepare(n)"] --> Q{promises from<br/>a majority?}
    Q -->|no| R[take a larger number] --> P
    Q -->|yes| V{has anyone<br/>accepted a value?}
    V -->|yes| V1[v = the accepted one with the highest number]
    V -->|no| V2[v = own]
    V1 & V2 --> A["accept(n, v)"] --> M{accepted by<br/>a majority?}
    M -->|yes| D[the value is chosen]
    M -->|no| R
```

The rule "take the already accepted value" is the essence of Paxos safety: **a chosen value never changes**.

A trace with five acceptors:

| Step | What happens | Acceptor state |
|---|---|---|
| proposer 1 wants `A` | phase 1 with number 1: nothing accepted yet; phase 2: `accept(1, A)` | all five hold `(1, A)` |
| proposer 2 wants `B` | phase 1 with number 2 returns `(1, A)`: it must take `A` | all five hold `(2, A)` |

The first proposer chose `A`. The second wanted `B`, but in phase 1 learned that `A` had already been accepted and **adopted it**. The result: a single value `A` is chosen.


## How many acceptors are needed

Five acceptors, some do not answer:

| Alive of 5 | Promises to `prepare` | Decision |
|---|---|---|
| 5 | 5 | made |
| 4 | 4 | made |
| 3 | 3 | made |
| 2 | 2 | **not made** |

With 2 alive a majority (3 of 5) is unreachable: the proposer may retry with larger numbers forever. Paxos survives the failure of a **minority**, like Raft.


## Key points

- Paxos: two phases, unique proposal numbers, a majority of acceptors.
- Safety: in phase 2 the value with the highest number from the phase 1 replies must be taken.
- The choice of the value does not depend on who proposed it and when.
- A majority of live acceptors is needed.

## An analogy: voting with application numbers

An organizer collects applications; each has a unique number, the larger the fresher. Before proposing their own they ask the keepers: "do you promise not to accept applications with a number smaller than mine? And what have you already accepted?" If anyone has already accepted a value the organizer must propose exactly it, the freshest of those accepted: possibly it has already gathered a majority and cannot be changed. If nobody accepted anything they propose their own. This way any two attempts lead to one value.

```mermaid
sequenceDiagram
    participant P as Proposer
    participant A as Acceptors (3)
    P->>A: prepare(n)
    A-->>P: promise + already accepted (n, v)
    Note over P: pick v of the highest accepted n, else own
    P->>A: accept(n, v)
    A-->>P: accepted (majority = chosen)
```

## A scenario: four scenarios of choosing a value

Three acceptors `X`, `Y`, `Z`; each remembers the promised number and the accepted pair (number, value). A value is chosen when two of three have accepted it.

**Scenario 1: one proposer.** `prepare(1)` gets three promises, nothing is accepted; `accept(1, blue)` is accepted by three. `blue` is chosen.

**Scenario 2: the second arrives after the choice.** `B` wanted `green`, but on `prepare(2)` learned about the accepted `blue` and proposes `blue`. `blue` stays chosen.

**Scenario 3: a duel.** `B`'s `prepare` lands between `A`'s phases.

```mermaid
sequenceDiagram
    participant A
    participant H as X, Y, Z
    participant B
    A->>H: prepare(1)
    H-->>A: promises
    B->>H: prepare(2)
    H-->>B: promises
    A->>H: accept(1, blue)
    H-->>A: all refuse: number 2 is promised
    B->>H: accept(2, green)
    H-->>B: accepted by three
```

**Scenario 4: `accept` reached only `X` and `A` crashed.** `B` talks only to `Y` and `Z`.

| Step | X | Y | Z | Chosen |
|---|---|---|---|---|
| `accept(1, blue)` reached only X | (1, blue) | — | — | no |
| `B`: `prepare(2)` to Y and Z finds nothing accepted | (1, blue) | — | — | no |
| `B`: `accept(2, green)` to Y and Z | (1, blue) | (2, green) | (2, green) | `green` |
| `C`: `prepare(3)` to X and Y sees (1, blue) and (2, green) | | | | `C` must take `green` |


### Walkthrough

- Scenario 1: one proposer, three promises, three acceptances, `blue` chosen. This is the happy path with two message exchanges.
- Scenario 2: `B` came later and wanted `green`, but in the answer to `prepare(2)` the acceptors reported they had accepted `blue`. By the rule `B` must propose `blue` and itself helps to finish it: a chosen value does not change however many proposers come. That is safety.
- Scenario 3: `B`'s `prepare(2)` slipped between `A`'s phases and the acceptors promised number 2. When `A` sent `accept(1, blue)` all refused: `A` must retry with a larger number. `B` got `green` accepted. If `A` and `B` kept interrupting each other no value would be chosen: a livelock. So practical implementations elect one leading proposer, which leads to Multi-Paxos and Raft.
- Scenario 4 is the subtlest: `blue` was accepted by only one acceptor and so is not chosen. `B`, reaching the other two, saw nothing, proposed `green` and got a majority — `green` is chosen. Acceptor `X` still holds `(1, blue)`, but the next proposer, asking `X` and `Y`, sees `(1, blue)` and `(2, green)` and takes the value with the highest number — `green`. A value accepted by a minority may vanish, one chosen by a majority may not.


## When to use what

| Algorithm | Feature | When |
|---|---|---|
| Paxos (single-decree) | choosing one value | explanation, a building block |
| Multi-Paxos | a sequence of values with a leader | a log, a database |
| Raft | the same but with a clear scheme of leader and log | implementations, learning |
| Zab (ZooKeeper) | order of broadcast messages | coordination |
| EPaxos | leaderless, fast paths | many regions, rare conflicts |

Comparison: Paxos is a proof that choosing a value is possible and Raft is an engineering recipe for a log. When consensus is needed a ready implementation is taken (etcd, Consul, ZooKeeper) and Paxos is not written from scratch: errors in corners (membership change, restarts) make homemade versions dangerous.

## Try it yourself

1. In scenario 3 repeat `A` with number 3. Which value is chosen?
2. What happens if two proposers use the same number 2?
3. Why must proposal numbers be unique?

<details>
<summary>Answers</summary>

1. `green`: phase 1 with number 3 shows the accepted `(2, green)` and `A` must adopt it and not `blue`. The result is the same as `B`'s.
2. The second `prepare(2)` gets zero promises: the condition `n > promised` is false. An equal number does not let two proposers go in parallel so the number is built from `(counter, proposer id)`.
3. Otherwise two different values with one number could get majorities on different sets of keepers and the rule "take the value with the highest number" would stop determining the choice unambiguously.

</details>

## Summary

- Paxos chooses one value in two phases: preparation (a promise and information about what is accepted) and acceptance.
- A value is chosen when a majority accepted it; a chosen one does not change.
- A proposer must take the accepted value with the highest number: this is safety.
- Competing proposers may block each other; a single leader helps (Multi-Paxos, Raft).

**Next:** consensus is also needed when an operation touches the data of several nodes at once: how to commit a change atomically in several stores is in the module [Distributed transactions](../10-distributed-transactions/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Lamport. Paxos Made Simple, ACM SIGACT News 2001
- Lamport. The Part-Time Parliament, TOCS 1998
- Oki, Liskov. Viewstamped Replication: A New Primary Copy Method to Support Highly-Available Distributed Systems, PODC 1988
- Liskov, Cowling. Viewstamped Replication Revisited, MIT-CSAIL-TR-2012-021
- Junqueira, Reed, Serafini. Zab: High-performance broadcast for primary-backup systems, DSN 2011
- Van Renesse, Altinbuken. Paxos Made Moderately Complex, ACM Computing Surveys 2015
- Howard, Malkhi, Spiegelman. Flexible Paxos: Quorum intersection revisited, 2016
