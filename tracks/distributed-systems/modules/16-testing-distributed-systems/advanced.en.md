---
title: "Testing distributed systems: advanced theory"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 16-testing-distributed-systems
part: 3
tags: [testing, linearizability, jepsen, deterministic-simulation, fault-injection, model-checking, tla-plus, idempotency]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Testing distributed systems: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Shrinking a schedule

A long trace is hard to debug. **Shrinking** removes the events without which the bug persists. The server of the basics without deduplication got a schedule of six events "(request, message fate)":

| Shrinking step | Schedule | The bug remains |
|---|---|---|
| original | (0, ok), (1, request lost), (1, reply lost), (1, ok), (2, ok), (3, duplicate) | yes |
| the events of requests 0, 1 and 2 removed one by one | (3, duplicate) | yes |

```mermaid
flowchart LR
    A["6 events"] --> B["remove an event"]
    B --> C{"does the bug remain?"}
    C -->|yes| D["keep it removed"]
    C -->|no| E["put it back"]
    D --> B
    E --> B
    B --> F["1 event: a duplicate"]
```

One event out of six remains — the duplicate. Property-based testing libraries (Hypothesis, FsCheck) work this way.


## Model checking

Instead of random runs one can enumerate **all** reachable states of a small model. Two processes take a lock as "check, then set". The state is whether the lock is taken and at which step each process is.

```mermaid
stateDiagram-v2
    [*] --> idle
    idle --> saw_free: sees it is free
    saw_free --> critical: sets the lock and enters
    critical --> idle: releases
```

The shortest counterexample:

| Step | P0 | P1 | Lock |
|---|---|---|---|
| start | idle | idle | free |
| P0 checks | saw_free | idle | free |
| P1 checks | saw_free | saw_free | free |
| P0 enters | critical | saw_free | taken |
| P1 enters | critical | critical | taken — violation |

| Variant | States visited | Violation |
|---|---|---|
| check and set separately | 9 before the first violation | yes, in 4 steps |
| one atomic action | 3 (all reachable) | no |

Breadth-first search finds the shortest counterexample: both saw a free lock and entered. The atomic version has no such state. **TLA+** with its TLC checker works the same way: you describe states, transitions and invariants. ⚠️ From documentation.


## Why random runs are not enough

If a bug shows in one run with probability `p`, then over `n` independent runs it is found with probability `1 − (1 − p)ⁿ`:

| `p` | Chance to find it in 1000 runs |
|---|---|
| 0.1 | ≈ 1.000 |
| 0.001 | 0.632 |
| 0.00001 | 0.010 |

A bug with probability `10⁻⁵` will almost surely be missed by a thousand runs. So the probability of rare events is raised: frequent losses and restarts, short timeouts, partitions at awkward moments.


## Fault injection

| What to break | With what |
|---|---|
| Network: partition, delay, loss | `tc netem`, `iptables`, Toxiproxy ⚠️ |
| Process: crash, pause | `kill -9`, `SIGSTOP` |
| Disk: errors, full, loss of unsynced data | a substituted file system ⚠️ |
| Clocks | skew and jumps |

Pausing a process is often more useful than killing it: the node returns unaware that time has passed and acts on a stale lease.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- Herlihy, Wing. Linearizability: A Correctness Condition for Concurrent Objects, ACM TOPLAS 1990
- Jepsen: consistency models and analyses (jepsen.io/consistency)
- Zhou et al. FoundationDB: A Distributed Unbundled Transactional Key Value Store, SIGMOD 2021
- Newcombe et al. How Amazon Web Services Uses Formal Methods, CACM 2015
- Yuan et al. Simple Testing Can Prevent Most Critical Failures, OSDI 2014
