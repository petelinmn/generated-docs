---
title: "Testing distributed systems: advanced theory"
lang: en
track: distributed-systems
kind: module
doc: advanced
slug: 16-testing-distributed-systems
part: 3
tags: [testing, linearizability, jepsen, deterministic-simulation, fault-injection, model-checking, tla-plus, idempotency]
versions: "Python 3.14"
status: draft
updated: 2026-12-16
---

# Testing distributed systems: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Shrinking a schedule

A long trace is hard to debug. **Shrinking** removes events without which the bug remains.

```python
def apply(events):
    """Replays a schedule of faults against the buggy (non-deduplicating) server."""
    return sum({"ok": 1, "lost_request": 0, "lost_reply": 1, "duplicate": 2}[f] for _, f in events)

def violates(events):
    return apply(events) != len({r for r, f in events if f in ("ok", "duplicate")})

def shrink(events):
    i = 0
    while i < len(events):
        smaller = events[:i] + events[i + 1:]
        if violates(smaller):
            events = smaller                           # the event was not needed to fail
        else:
            i += 1
    return events

long_run = [(0, "ok"), (1, "lost_request"), (1, "lost_reply"), (1, "ok"), (2, "ok"), (3, "duplicate")]
print(shrink(long_run))
```

```text
[(3, 'duplicate')]
```

Of six events one remained — the duplicate. Property-based testing libraries (Hypothesis, FsCheck) work this way.

## Model checking

Instead of random runs you can explore **all** reachable states of a small model. Two processes take a lock by "check, then set".

```python
def explore(check_then_set_atomic):
    """Exhaustive search over all interleavings of two processes taking a lock."""
    start = (False, "idle", "idle")                    # (lock, pc of P0, pc of P1)
    seen, frontier = {start}, [(start, [])]
    while frontier:
        (lock, *pcs), path = frontier.pop(0)           # breadth first: the shortest counterexample
        if pcs == ["critical", "critical"]:
            return len(seen), path
        for i in (0, 1):
            new_lock, new_pcs, pc = lock, list(pcs), pcs[i]
            if pc == "idle" and not lock:
                new_pcs[i] = "critical" if check_then_set_atomic else "saw_free"
                new_lock = check_then_set_atomic or lock
            elif pc == "saw_free":
                new_pcs[i], new_lock = "critical", True
            elif pc == "critical":
                new_pcs[i], new_lock = "idle", False
            else:
                continue
            state = (new_lock, *new_pcs)
            if state not in seen:
                seen.add(state); frontier.append((state, path + [f"P{i}:{pc}->{new_pcs[i]}"]))
    return len(seen), None

print("check-then-set:", explore(False))
print("atomic:        ", explore(True))
```

```text
check-then-set: (9, ['P0:idle->saw_free', 'P1:idle->saw_free', 'P0:saw_free->critical', 'P1:saw_free->critical'])
atomic:         (3, None)
```

Breadth-first search found the shortest counterexample: both saw a free lock and entered. The atomic version has no such state. **TLA+** with its TLC checker works the same way: you describe states, transitions and invariants. ⚠️ TLA+ was not run here.

## Why random runs are not enough

```python
def found_within(p, runs):
    return 1 - (1 - p) ** runs

for p in (0.1, 0.001, 0.00001):
    print(f"bug probability per run {p}: found in 1000 runs with chance {found_within(p, 1000):.3f}")
```

```text
bug probability per run 0.1: found in 1000 runs with chance 1.000
bug probability per run 0.001: found in 1000 runs with chance 0.632
bug probability per run 1e-05: found in 1000 runs with chance 0.010
```

A thousand runs will almost certainly miss a bug with probability `10⁻⁵`. So the probability of rare events is raised: frequent losses and restarts, short timeouts, partitions at awkward moments.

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
