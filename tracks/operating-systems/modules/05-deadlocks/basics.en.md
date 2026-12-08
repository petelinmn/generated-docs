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
updated: 2026-12-08
---

# Deadlocks: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [synchronization](../04-synchronization/basics.en.md) · **Time:** ~1 h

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

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Memory models and locks](../../../computer-architecture/modules/08-multicore-and-memory-models/overview.en.md)

## Sources

- [OSTEP: Common Concurrency Problems](https://pages.cs.wisc.edu/~remzi/OSTEP/threads-bugs.pdf)
- [Python: threading — Lock.acquire](https://docs.python.org/3/library/threading.html#threading.Lock.acquire)
