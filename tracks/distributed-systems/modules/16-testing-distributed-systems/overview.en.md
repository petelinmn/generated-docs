---
title: "Testing distributed systems"
lang: en
track: distributed-systems
kind: module
doc: overview
slug: 16-testing-distributed-systems
part: 3
levels: [1, 2, 3, 4]
tags: [testing, linearizability, jepsen, deterministic-simulation, fault-injection, model-checking, tla-plus, idempotency]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Testing distributed systems

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Bugs of distributed systems show up under rare combinations of failures, so you cause them on purpose and check properties rather than examples. In this module: a linearizability check of a history, deterministic simulation (531 of 1000 seeds break the invariant, each reproducible), shrinking a fault schedule to a single event, and an exhaustive state search that finds a mutual exclusion violation in 4 steps.

## Key ideas

- Check properties: safety (nothing bad happens) and liveness (something good eventually happens).
- A history of operations with intervals lets you check linearizability.
- One seed controls all randomness, so a failure reproduces.
- A failing schedule is shrunk to a minimal one.
- Model checking explores all interleavings of a small model.
- Testing shows the presence of bugs, not their absence.

## Minimal example

| Operation | Interval | Result |
|---|---|---|
| write 1 | 0–2 | ok |
| read | 3–4 | 1 |
| read | 5–6 | empty |

The history is not linearizable: the old value was read after the new one had already been visible.


## When to use and when not to

- ✅ Retries, replication, locks, transactions — anything that depends on ordering and failures.
- ✅ Designing a new protocol: model it first.
- ❌ Full formal verification of trivial CRUD without concurrency does not pay off.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | history checking, deterministic simulation |
| [2. Advanced](advanced.en.md) | shrinking, state search, fault injection |
| [3. Expert](expert.en.md) | internals, methods, review, gotchas, questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Communication](../03-communication/overview.en.md)
- [Consistency models](../06-consistency-models/overview.en.md)
- [CAP and PACELC](../07-cap-and-pacelc/overview.en.md)
- [Paxos and relatives](../09-paxos-and-relatives/overview.en.md)
- [Distributed transactions](../10-distributed-transactions/overview.en.md)
- [Byzantine faults](../15-byzantine-faults/overview.en.md)
- [Testing (track)](../../../testing/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [Property-based testing](../../../testing/modules/08-property-based-testing/overview.en.md)
- [Flaky and deterministic tests](../../../testing/modules/10-flaky-and-deterministic-tests/overview.en.md)
