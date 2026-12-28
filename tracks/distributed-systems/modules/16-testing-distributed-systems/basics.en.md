---
title: "Testing distributed systems: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 16-testing-distributed-systems
part: 3
tags: [testing, linearizability, jepsen, deterministic-simulation, fault-injection, model-checking, tla-plus, idempotency]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Testing distributed systems: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Consistency models](../06-consistency-models/basics.en.md), [Communication](../03-communication/basics.en.md) · **Time:** ~3 h

A happy-path unit test will not see a lost reply, a duplicate or an unlucky interleaving. For a distributed system you check **invariants** under **controlled faults** and compare the history of operations with the promised [consistency model](../06-consistency-models/basics.en.md).

## What this module is about

A "wrote — read" test on a healthy network will not notice a lost reply, a duplicate or an unlucky order of messages. Errors in distributed systems appear in rare combinations of failures and reproduce badly. The module shows an approach where invariants are checked under controlled failures: the history of operations is compared with the promised model (linearizability) and the run itself is made deterministic so that any violation can be repeated and reduced to a short scenario. The running example is leader–follower replication from [module 05](../05-replication-basics/basics.en.md) and the invariant "an acknowledged write is not lost". It builds on [module 05](../05-replication-basics/basics.en.md) (write acknowledgement modes), [module 06](../06-consistency-models/basics.en.md) (linearizability) and [module 03](../03-communication/basics.en.md) (losses and duplicates).

By the end of the module the reader can:

- state an invariant and check it under random failures;
- make a run reproducible: one source of randomness with a fixed `seed`;
- reduce a failing scenario to a minimal one (shrinking);
- explain how deterministic simulation differs from tests on a live cluster.

## Checking a history

Clients record the start, the end and the result of every operation. A history is **linearizable** if the operations can be arranged into one order that breaks neither real time nor the semantics of a register. Two histories of one register that initially holds no value:

| History | Operations (start–end) | A suitable order | Verdict |
|---|---|---|---|
| a read during a write | write 1 (0–10); read "empty" (2–4); read 1 (5–7) | read "empty", write 1, read 1 | linearizable |
| old after new | write 1 (0–2); read 1 (3–4); read "empty" (5–6) | none | not linearizable |

```mermaid
sequenceDiagram
    participant W as Writer
    participant R as Register
    participant Rd as Reader
    W->>R: write 1
    R-->>W: ok
    Rd->>R: read
    R-->>Rd: 1
    Rd->>R: read
    R-->>Rd: empty — violation
```

The first history is allowed: a read during a write may see the old value. In the second the old value appeared **after** another read had already seen the new one. The check in its simplest form tries all orders of the operations, so it suits only short histories; Jepsen checks work this way (the Knossos analyzer and its successors ⚠️).


## Deterministic simulation

A client repeats an increment until it gets a reply, and the network loses and duplicates messages. All randomness comes from one generator with a `seed`. There are three requests, so the invariant is "the counter equals 3".

```mermaid
sequenceDiagram
    participant C as Client
    participant S as Server
    C->>S: request 0: increment
    Note over S: counter 1
    S--xC: the reply is lost
    C--xS: retry: the request is lost
    C->>S: retry
    Note over S: counter 2
    S-->>C: ok
    C->>S: requests 1 and 2
    Note over S: counter 4 instead of 3
```

| Runs with `seed` 0–999 | Break the invariant |
|---|---|
| without deduplication | 531 |
| with deduplication by request number | 0 |

Any failing `seed` is reproduced exactly: a second run gives the same sequence of message fates and the same counter. With deduplication there are no violations — see [idempotency](../03-communication/basics.en.md).


## What to remember

- Check properties: safety (nothing bad happens) and liveness (something good eventually happens).
- A history of operations with intervals lets you check linearizability.
- One seed controls all randomness, so a failure reproduces.
- A failing schedule is shrunk to a minimal one.
- Model checking explores all interleavings of a small model.
- Testing shows the presence of bugs, not their absence.

## An analogy: a car crash test

A car is not tested only on a flat road: it is hit against a wall in different modes and the structure is checked for whether it held. Each test is recorded and repeated from the record. If a car broke in one test of a hundred engineers simplify the scenario until they find the minimal condition under which it breaks. A distributed system needs the same approach: random "blows" (failures, restarts, message losses), a record of the scenario and a comparison with the promise.

```mermaid
flowchart LR
    G[generator with seed] --> S[schedule: writes, replication, failover]
    S --> R[run the system]
    R --> I{invariant holds?}
    I -->|yes| N[next seed]
    I -->|no| SH[shrink the schedule]
    SH --> M[minimal reproducible scenario]
```

## A scenario: finding a lost acknowledged write

The cluster is a leader and two followers: the `async` mode answers the client before replication, `semi` waits for one follower. A schedule is a string of steps: `w` — a write, `r` — background replication (every follower gets one missing record), `f` — the leader fails and the most complete follower is promoted. The invariant: no acknowledged write is lost after a failure.

```mermaid
flowchart LR
    G["500 seed values"] --> S["a random schedule of 8 steps"]
    S --> R["run the cluster"]
    R --> I{"is an acknowledged write lost?"}
    I -->|no| G
    I -->|yes| SH["remove one step at a time while the failure remains"]
    SH --> M["minimal schedule"]
```

| Mode | Schedules with a loss out of 500 |
|---|---|
| `async` | 344 |
| `semi` | 0 |

Shrinking the schedule for `seed` 0 in the `async` mode: the original is `rrwwfrrw`, the minimal one is `wf`, write 1 is lost.

```mermaid
sequenceDiagram
    participant C as Client
    participant P as Leader
    participant B as Followers
    C->>P: w: write 1
    P-->>C: acknowledged (async)
    Note over P,B: no replication happened
    P--xP: f: the leader fails
    Note over B: the new leader lacks write 1
```


### Walkthrough

- The `async` mode: 344 of 500 random schedules lose an acknowledged write. Such probability cannot be obtained by hand: a write and a failure without replication between them must coincide in the needed order. The `semi` mode loses nothing in any of 500 schedules — the invariant holds while there is no more than one failure. A random search does not prove the absence of errors but the more schedules the lower the chance of missing them.
- For `seed 0` the schedule `rrwwfrrw` shrank to `wf`: a write and an immediate failure. The cause of the loss is visible without analyzing eight steps: the answer was given before copying. Shrinking is a simple loop "remove a step, check that the error remains"; real tools (QuickCheck, Hypothesis) do the same with smart strategies.
- A repeated run of the same `seed` gives the same schedule and the same result as the first one. This is the condition of the whole method: a single source of randomness and the absence of clocks and threads inside the simulation. If an error does not reproduce it cannot be fixed and it cannot be checked that the fix helped.
- Two levels of checking complement each other. Deterministic simulation (as here and in industry FoundationDB, TigerBeetle) quickly goes through a huge number of scenarios in one process. A check on a live cluster with injected failures (Jepsen) finds errors of implementation, environment and configuration but reproduces worse. The history of operations from a live run is compared with the model by a linearizability check (the section above).

## When to use what

| Approach | What it finds | Limitation |
|---|---|---|
| unit tests | logic errors | do not see network failures and message orders |
| deterministic simulation | rare races, reproducibly | the model may differ from the real system |
| tests on a live cluster with fault injection (Jepsen) | implementation and configuration errors | slow, reproduce badly |
| property-based tests | invariants on random inputs | a good generator is needed |
| formal verification (TLA+) | errors in the algorithm design | does not check the code |

Comparison: simulation with a fixed `seed` is fuzzing with reproducibility; shrinking a scenario is an analogue of `git bisect` which reduces the search for an error to a minimal change. Checking live systems is covered in the [observability](../../../observability/overview.en.md) track.

## Try it yourself

1. The `async` mode, schedule `wrf`. Is the write lost?
2. The `async` mode, schedules `wwrf` and `wwrrf`. How do the results differ?
3. Why can a simulation not use the system clock and real threads?

<details>
<summary>Answers</summary>

1. No: background replication managed to copy the write before the failure.
2. In the first write 2 is lost, in the second nothing: one replication copies only the first write and the second is lost; another replication catches up the second. The error depends on the exact order of steps so it is searched for by going through schedules.
3. They bring uncontrolled nondeterminism: the same `seed` will stop giving the same result and a found error cannot be repeated. Time and execution order become part of the model and are set by the generator.

</details>

## Summary

- Invariants are checked under controlled failures and not only the happy path.
- A single source of randomness and a `seed` make any run reproducible.
- A failing schedule is shrunk to a minimal one to see the cause.
- Simulation and live cluster tests complement each other; the history of operations is compared with a consistency model.

**Next:** this is the last module of distributed systems basics. Next are the advanced levels of the modules and related tracks: [system design](../../../system-design/overview.en.md), [microservices](../../../microservices/overview.en.md) and [database internals](../../../databases-internals/overview.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- Herlihy, Wing. Linearizability: A Correctness Condition for Concurrent Objects, ACM TOPLAS 1990
- Jepsen: consistency models and analyses (jepsen.io/consistency)
- Zhou et al. FoundationDB: A Distributed Unbundled Transactional Key Value Store, SIGMOD 2021
- Newcombe et al. How Amazon Web Services Uses Formal Methods, CACM 2015
- Yuan et al. Simple Testing Can Prevent Most Critical Failures, OSDI 2014
