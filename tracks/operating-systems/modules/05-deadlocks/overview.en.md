---
title: "Deadlocks"
lang: en
track: operating-systems
kind: module
doc: overview
slug: 05-deadlocks
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, deadlock, livelock, bankers-algorithm, lock-ordering]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Deadlocks

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A deadlock is when participants wait for each other's resources in a circle and none can progress. It needs four conditions at once, and breaking one suffices. In practice a global lock order, timeouts and cycle detection help.

## Key ideas

- The four Coffman conditions must hold together.
- A global acquisition order removes circular wait.
- A timeout with rollback provides a way out.
- Detection is cycle search in a wait-for graph.
- The banker's algorithm avoids unsafe states.
- Deadlocks occur beyond mutexes: pools, transactions, queues.

## Minimal example

```python
import threading

a, b = threading.Lock(), threading.Lock()
ready = threading.Barrier(2)
outcome = []

def worker(first, second, name):
    with first:
        ready.wait()                              # both now hold one lock
        if second.acquire(timeout=0.2):
            second.release()
            outcome.append((name, "ok"))
        else:
            outcome.append((name, "stuck"))       # without a timeout this would wait forever
        ready.wait()

t1 = threading.Thread(target=worker, args=(a, b, "t1"))
t2 = threading.Thread(target=worker, args=(b, a, "t2"))
t1.start(); t2.start(); t1.join(); t2.join()
print(sorted(outcome))
```

```text
[('t1', 'stuck'), ('t2', 'stuck')]
```

## When to use and when not

- ✅ Any code holding more than one resource.
- ✅ Investigating hangs in databases and pools.
- ❌ The banker's algorithm is rarely needed in application code.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | what it is and the Coffman conditions |
| [2. Advanced](advanced.en.md) | prevention, detection, banker |
| [3. Expert](expert.en.md) | pools, async, databases, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn operating-systems 05-deadlocks level 5` |
| 6. Tests | not generated yet — `/learn operating-systems 05-deadlocks level 6` |

## Related materials

- Prerequisites: [04 · Synchronization](../04-synchronization/overview.en.md)
- Next: [06 · Memory management](../06-memory-management/overview.en.md)
- Cycle detection: [graphs](../../../algorithms/modules/08-graphs/overview.en.md)
