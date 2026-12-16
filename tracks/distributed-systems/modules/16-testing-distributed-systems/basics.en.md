---
title: "Testing distributed systems: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 16-testing-distributed-systems
part: 3
tags: [testing, linearizability, jepsen, deterministic-simulation, fault-injection, model-checking, tla-plus, idempotency]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Testing distributed systems: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Consistency models](../06-consistency-models/basics.en.md), [Communication](../03-communication/basics.en.md) · **Time:** ~3 h

A happy-path unit test will not see a lost reply, a duplicate or an unlucky interleaving. For a distributed system you check **invariants** under **controlled faults** and compare the history of operations with the promised [consistency model](../06-consistency-models/basics.en.md). The output is copied from a run on Python 3.14. The code blocks run in order in one file: each one uses the definitions of the previous ones.

## Checking a history

Clients record the start, end and result of every operation. A history is **linearizable** if the operations can be put into one order that violates neither real time nor register semantics.

```python
from itertools import permutations

def linearizable(history, initial=None):
    """history: (start, end, op, value) on one register. Brute force: fine for a handful of operations."""
    for order in permutations(history):
        if any(b[1] < a[0] for i, a in enumerate(order) for b in order[i + 1:]):
            continue                                   # breaks real-time order
        state = initial
        for _, _, op, value in order:
            if op == "w":
                state = value
            elif value != state:
                break
        else:
            return True
    return False

ok = [(0, 10, "w", 1), (2, 4, "r", None), (5, 7, "r", 1)]
stale = [(0, 2, "w", 1), (3, 4, "r", 1), (5, 6, "r", None)]
print("concurrent read during a write:", linearizable(ok))
print("old value after a new one:     ", linearizable(stale))
```

```text
concurrent read during a write: True
old value after a new one:      False
```

The first history is legal: a read during a write may see the old value. In the second the old value appeared **after** another read had already seen the new one. Jepsen checks work this way (the Knossos analyzer and its successors ⚠️).

## Deterministic simulation

A client retries an increment until it gets a reply, while the network drops and duplicates. All randomness comes from one seeded generator.

```python
import random

def simulate(seed, fixed=False, verbose=False):
    """A client retries an increment until it gets a reply. The network may drop or duplicate."""
    rng = random.Random(seed)                          # the ONLY source of randomness
    counter, seen, trace = 0, set(), []
    for request in range(3):
        while True:
            fate = rng.choices(["ok", "lost_request", "lost_reply", "duplicate"], [7, 1, 1, 1])[0]
            trace.append((request, fate))
            copies = {"ok": 1, "lost_request": 0, "lost_reply": 1, "duplicate": 2}[fate]
            for _ in range(copies):
                if fixed and request in seen:
                    continue
                seen.add(request); counter += 1
            if fate in ("ok", "duplicate"):
                break
    if verbose:
        print("seed", seed, "counter", counter, trace)
    return counter

failing = [s for s in range(1000) if simulate(s) != 3]
print("seeds that break the invariant:", len(failing), "of 1000, first:", failing[:3])
simulate(failing[0], verbose=True)
simulate(failing[0], verbose=True)
print("with deduplication:", sum(simulate(s, fixed=True) != 3 for s in range(1000)), "failures")
```

```text
seeds that break the invariant: 531 of 1000, first: [0, 1, 2]
seed 0 counter 4 [(0, 'lost_reply'), (0, 'lost_request'), (0, 'ok'), (1, 'ok'), (2, 'ok')]
seed 0 counter 4 [(0, 'lost_reply'), (0, 'lost_request'), (0, 'ok'), (1, 'ok'), (2, 'ok')]
with deduplication: 0 failures
```

The invariant "three requests — counter 3" breaks, and every failing seed reproduces exactly: two calls gave the same trace. With deduplication there are no violations — see [idempotency](../03-communication/basics.en.md).

## What to remember

- Check properties: safety (nothing bad happens) and liveness (something good eventually happens).
- A history of operations with intervals lets you check linearizability.
- One seed controls all randomness, so a failure reproduces.
- A failing schedule is shrunk to a minimal one.
- Model checking explores all interleavings of a small model.
- Testing shows the presence of bugs, not their absence.

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- Herlihy, Wing. Linearizability: A Correctness Condition for Concurrent Objects, ACM TOPLAS 1990
- Jepsen: consistency models and analyses (jepsen.io/consistency)
- Zhou et al. FoundationDB: A Distributed Unbundled Transactional Key Value Store, SIGMOD 2021
- Newcombe et al. How Amazon Web Services Uses Formal Methods, CACM 2015
- Yuan et al. Simple Testing Can Prevent Most Critical Failures, OSDI 2014
