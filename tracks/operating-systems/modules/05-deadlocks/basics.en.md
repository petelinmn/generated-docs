---
title: "Deadlocks: basics"
lang: en
track: operating-systems
kind: module
doc: basics
slug: 05-deadlocks
part: 2
tags: [computer-science, operating-systems, deadlock, livelock, bankers-algorithm, lock-ordering]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Deadlocks: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [synchronization](../04-synchronization/basics.en.md) · **Time:** ~1 h

## What this module is about

The locks from [module 04](../04-synchronization/basics.en.md) solve races but create a new problem: threads may wait for each other forever. By the end of the module the reader can:

- explain a deadlock and the four conditions of its occurrence;
- prevent it with a single lock order and timeouts;
- find a cycle in the wait-for graph and check the safety of a state with the banker's algorithm.

## The model: two people in a narrow corridor

A **deadlock** is a state where each thread of a group holds a resource and waits for another's resource and nobody can continue. The analogy is two people in a narrow corridor each waiting for the other to step back. It is possible only when four conditions hold together: **mutual exclusion** (a resource belongs to one), **hold and wait** (I hold one and wait for another), **no preemption** (a resource cannot be taken away), **circular wait** (A waits for B, B waits for A). To remove a deadlock it is enough to break any condition; most often the last one is broken by introducing a common order of acquisition.

```mermaid
flowchart LR
  T1["thread 1 holds lock A"] -->|"waits for B"| T2["thread 2 holds lock B"]
  T2 -->|"waits for A"| T1
```

## Preparation

Ordinary Python 3.12 or newer is needed; the example runs with `python app.py`.

## Why it matters

A deadlock raises no error: the program just stops responding, often only under load.

## The classic case

Two threads take two locks in opposite order. A timeout keeps this demonstration from hanging forever.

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

## Four conditions

1. Mutual exclusion: one owner per resource.
2. Hold and wait: holding one, waiting for another.
3. No preemption.
4. Circular wait.

## A single order

```python
import threading

def transfer(accounts, source, target, amount):
    first, second = sorted([source, target], key=id)      # one global order for any pair
    with accounts[first]["lock"], accounts[second]["lock"]:
        accounts[source]["money"] -= amount
        accounts[target]["money"] += amount

accounts = {k: {"money": 100, "lock": threading.Lock()} for k in ("ann", "bob")}
threads = [threading.Thread(target=transfer, args=(accounts, *pair, 1))
           for pair in [("ann", "bob"), ("bob", "ann")] * 100]
for t in threads: t.start()
for t in threads: t.join()
print([accounts[k]["money"] for k in accounts])
```

```text
[100, 100]
```

## Beginner mistakes

- ❌ Locking in argument order → ✅ in a fixed order.
- ❌ Calling foreign code under your lock → ✅ it may take another lock.
- ❌ Waiting forever → ✅ a timeout and diagnostics.

## A scenario: detecting and avoiding a deadlock

The first function looks for a cycle in the wait-for graph “thread → the thread it waits for”. The second is the banker's algorithm: before handing out a resource it checks whether the state remains safe, that is whether there is an order in which all processes can finish. The numbers are the classic textbook example with three resource types.

`app.py`:

```python
def find_cycle(waits_for):
    """waits_for: {thread: thread it waits for}. Returns a cycle (deadlock) or None."""
    for start in waits_for:
        seen, node = [], start
        while node in waits_for and node not in seen:
            seen.append(node)
            node = waits_for[node]
        if node in seen:
            return seen[seen.index(node):]
    return None

print(find_cycle({"t1": "t2", "t2": "t3", "t3": "t1"}))   # t1 waits for t2, ... t3 waits for t1
print(find_cycle({"t1": "t2", "t2": "t3"}))               # t3 waits for nobody: no deadlock

def is_safe(available, allocation, maximum):
    """Banker's algorithm: can every process finish in some order?"""
    need = {p: [m - a for m, a in zip(maximum[p], allocation[p])] for p in allocation}
    work, done, order = list(available), set(), []
    while len(done) < len(allocation):
        for p in allocation:
            if p not in done and all(n <= w for n, w in zip(need[p], work)):
                work = [w + a for w, a in zip(work, allocation[p])]   # p finishes and returns resources
                done.add(p); order.append(p)
                break
        else:
            return None                                # nobody can finish: unsafe state
    return order

allocation = {"P0": [0, 1, 0], "P1": [2, 0, 0], "P2": [3, 0, 2], "P3": [2, 1, 1], "P4": [0, 0, 2]}
maximum = {"P0": [7, 5, 3], "P1": [3, 2, 2], "P2": [9, 0, 2], "P3": [2, 2, 2], "P4": [4, 3, 3]}
print("safe order:", is_safe([3, 3, 2], allocation, maximum))

# P1 asks for [1, 0, 2] more: grant it only if the state stays safe
request = [1, 0, 2]
available = [a - r for a, r in zip([3, 3, 2], request)]
allocation["P1"] = [a + r for a, r in zip(allocation["P1"], request)]
print("after granting P1:", is_safe(available, allocation, maximum))

# P0 asks for [0, 2, 0] more: same check
request = [0, 2, 0]
available2 = [a - r for a, r in zip(available, request)]
allocation["P0"] = [a + r for a, r in zip(allocation["P0"], request)]
print("after granting P0 as well:", is_safe(available2, allocation, maximum))
```

```text
['t1', 't2', 't3']
None
safe order: ['P1', 'P3', 'P0', 'P2', 'P4']
after granting P1: ['P1', 'P3', 'P0', 'P2', 'P4']
after granting P0 as well: None
```

### Walkthrough

- The graph `t1 → t2 → t3 → t1` closed: a cycle of three threads was found and this is the deadlock. In the chain `t1 → t2 → t3` the last thread waits for nobody and there is no cycle.
- For the initial state the algorithm found a safe order of finishing `P1, P3, P0, P2, P4`: while it exists every process can be guaranteed its resources.
- The request of `P1` for `[1, 0, 2]` leaves the state safe so granting it is allowed.
- The next request of `P0` for `[0, 2, 0]` leads to an unsafe state (`None`): the deadlock has not occurred yet but there is no finishing order any more. The banker would postpone the request of `P0`.
- An unsafe state is not a deadlock: it means there is no guarantee. The price of avoidance is the maximum needs known in advance so ordinary systems hardly do this.

## When to use what

| Task | Solution | Does not suit, better |
|---|---|---|
| several locks for one operation | a single order of acquisition | the order of function arguments |
| an external call under a lock | call it outside the lock | calling foreign code under your lock |
| diagnostics are needed | a timeout and a log at `acquire` | infinite waiting |
| the system is known in advance | the banker's algorithm | ordinary applications: maximums are unknown |
| rollback is possible | take, on failure release everything and retry | hold and wait |

Comparison with analogues: In databases the DBMS itself detects deadlocks and aborts one of the transactions (see [PostgreSQL](../../../postgresql/overview.en.md), row locks); in applications they are prevented with an acquisition order. The alternative to locks is message passing with no shared state ([Go](../../../golang/overview.en.md), queues): mutual waits are possible there too but through channels. The flip side of avoidance is the loss of parallelism.

## Try it yourself

1. Which of the four conditions does a single order of lock acquisition break?
2. Why is an unsafe state not yet a deadlock?
3. What will `acquire(timeout=...)` show instead of infinite waiting?

<details>
<summary>Answers</summary>

1. Circular wait: with a common order no cycle forms (section “A single order”).
2. An unsafe state means there is no finishing order that guarantees success; the deadlock may not occur (scenario).
3. It returns `False` after the time: a thread can write diagnostics or release the held resources (section “The classic case”).

</details>

## Summary

- A deadlock needs four conditions; breaking one is enough.
- A single order of acquisition removes circular wait.
- A timeout turns eternal waiting into a detectable error.
- A cycle in the wait-for graph is a sign of a deadlock; the banker's algorithm checks the safety of a state.
- Do not call foreign code under your lock.

**Next:** how the OS allocates memory to programs is in [module 06](../06-memory-management/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Memory models and locks](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.en.md)

## Sources

- [OSTEP: Common Concurrency Problems](https://pages.cs.wisc.edu/~remzi/OSTEP/threads-bugs.pdf)
- [Python: threading — Lock.acquire](https://docs.python.org/3/library/threading.html#threading.Lock.acquire)
