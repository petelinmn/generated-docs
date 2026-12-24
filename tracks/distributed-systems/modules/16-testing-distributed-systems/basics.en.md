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
updated: 2026-12-24
---

# Testing distributed systems: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Consistency models](../06-consistency-models/basics.en.md), [Communication](../03-communication/basics.en.md) · **Time:** ~3 h

A happy-path unit test will not see a lost reply, a duplicate or an unlucky interleaving. For a distributed system you check **invariants** under **controlled faults** and compare the history of operations with the promised [consistency model](../06-consistency-models/basics.en.md). The output is copied from a run on Python 3.14. The code blocks run in order in one file: each one uses the definitions of the previous ones.

## What this module is about

A "wrote — read" test on a healthy network will not notice a lost reply, a duplicate or an unlucky order of messages. Errors in distributed systems appear in rare combinations of failures and reproduce badly. The module shows an approach where invariants are checked under controlled failures: the history of operations is compared with the promised model (linearizability) and the run itself is made deterministic so that any violation can be repeated and reduced to a short scenario. The running example is leader–follower replication from [module 05](../05-replication-basics/basics.en.md) and the invariant "an acknowledged write is not lost". It builds on [module 05](../05-replication-basics/basics.en.md) (write acknowledgement modes), [module 06](../06-consistency-models/basics.en.md) (linearizability) and [module 03](../03-communication/basics.en.md) (losses and duplicates); ordinary tests are from the [Python track](../../../python/modules/12-testing-pytest/basics.en.md).

By the end of the module the reader can:

- state an invariant and check it under random failures;
- make a run reproducible: one source of randomness with a fixed `seed`;
- reduce a failing scenario to a minimal one (shrinking);
- explain how deterministic simulation differs from tests on a live cluster.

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

`Cluster` is a leader and two followers: the mode `async` answers the client before replication, `semi` waits for one follower. A schedule is a string of steps: `w` is a write, `r` background replication, `f` a leader failure with promotion of the fullest follower. The invariant: no acknowledged write vanished after a failure. For 500 values of `seed` a random schedule is generated; the found failing schedule is reduced by the function `shrink`. The script `nemesis.py` uses only the standard library (Python 3.13):

```python
import random

class Cluster:
    """A primary with two backups; 'async' acknowledges before replicating, 'semi' waits for one backup."""
    def __init__(self, mode):
        self.mode, self.primary, self.b1, self.b2, self.acked = mode, [], [], [], []
    def write(self, v):
        self.primary.append(v)
        if self.mode == "semi":
            self.b1.append(v)                        # wait for one backup before acknowledging
        self.acked.append(v)
    def replicate(self):
        for b in (self.b1, self.b2):                 # background catch-up
            if len(b) < len(self.primary):
                b.append(self.primary[len(b)])
    def failover(self):
        self.primary = max((self.b1, self.b2), key=len)   # the most complete backup is promoted
        self.b1, self.b2 = list(self.primary), list(self.primary)

def run(mode, schedule):
    c = Cluster(mode)
    n = 0
    for step in schedule:
        if step == "w":
            n += 1; c.write(n)
        elif step == "r":
            c.replicate()
        elif step == "f":
            c.failover()
    lost = [v for v in c.acked if v not in c.primary]
    return lost

def random_schedule(rng, length=8):
    return [rng.choice("wwwrf") for _ in range(length)]

def shrink(mode, schedule):
    """Remove steps while the failure persists."""
    changed = True
    while changed:
        changed = False
        for i in range(len(schedule)):
            shorter = schedule[:i] + schedule[i + 1:]
            if run(mode, shorter):
                schedule, changed = shorter, True
                break
    return schedule

for mode in ("async", "semi"):
    failing = []
    for seed in range(500):
        sched = random_schedule(random.Random(seed))
        if run(mode, sched):
            failing.append(seed)
    print(f"{mode:5}: {len(failing)} of 500 random schedules lose an acknowledged write")
    if failing:
        seed = failing[0]
        original = random_schedule(random.Random(seed))
        small = shrink(mode, original)
        print(f"  seed {seed}: schedule {''.join(original)} -> shrunk to {''.join(small)}  lost={run(mode, small)}")
        print("  replay gives the same result:", run(mode, original) == run(mode, random_schedule(random.Random(seed))))
```

```text
async: 344 of 500 random schedules lose an acknowledged write
  seed 0: schedule rrwwfrrw -> shrunk to wf  lost=[1]
  replay gives the same result: True
semi : 0 of 500 random schedules lose an acknowledged write
```

### Walkthrough

- The `async` mode: 344 of 500 random schedules lose an acknowledged write. Such probability cannot be obtained by hand: a write and a failure without replication between them must coincide in the needed order. The `semi` mode loses nothing in any of 500 schedules — the invariant holds while there is no more than one failure. A random search does not prove the absence of errors but the more schedules the lower the chance of missing them.
- For `seed 0` the schedule `rrwwfrrw` shrank to `wf`: a write and an immediate failure. The cause of the loss is visible without analyzing eight steps: the answer was given before copying. Shrinking is a simple loop "remove a step, check that the error remains"; real tools (QuickCheck, Hypothesis) do the same with smart strategies.
- A repeated run of the same `seed` gives the same schedule and the same result (`replay gives the same result: True`). This is the condition of the whole method: a single source of randomness and the absence of clocks and threads inside the simulation. If an error does not reproduce it cannot be fixed and it cannot be checked that the fix helped.
- Two levels of checking complement each other. Deterministic simulation (as here and in industry FoundationDB, TigerBeetle) quickly goes through a huge number of scenarios in one process. A check on a live cluster with injected failures (Jepsen) finds errors of implementation, environment and configuration but reproduces worse. The history of operations from a live run is compared with the model by a linearizability check (the section below).

## When to use what

| Approach | What it finds | Limitation |
|---|---|---|
| unit tests | logic errors | do not see network failures and message orders |
| deterministic simulation | rare races, reproducibly | the model may differ from the real system |
| tests on a live cluster with fault injection (Jepsen) | implementation and configuration errors | slow, reproduce badly |
| property-based tests | invariants on random inputs | a good generator is needed |
| formal verification (TLA+) | errors in the algorithm design | does not check the code |

Comparison: simulation with a fixed `seed` is fuzzing with reproducibility; shrinking a scenario is an analogue of `git bisect` which reduces the search for an error to a minimal change. General testing practice is in the [Python track](../../../python/modules/12-testing-pytest/basics.en.md) (pytest) and [observability](../../../observability/overview.en.md) for checking live systems.

## Try it yourself

1. Call `run("async", "wrf")`. Is the write lost?
2. Call `run("async", "wwrf")` and `run("async", "wwrrf")`. How do the results differ?
3. Why can one not take time from `time.time()` and use threads in a simulation?

<details>
<summary>Answers</summary>

1. No, `[]`: background replication managed to copy the write before the failure.
2. `[2]` and `[]`: one replication copies only the first write and the second is lost; another replication catches up the second. The error depends on the exact order of steps so it is searched for by going through schedules.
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
