---
title: "Multicore and memory models: basics"
lang: en
track: computer-architecture
kind: module
doc: basics
slug: 08-multicore-and-memory-models
part: 3
tags: [computer-science, computer-architecture, multicore, cache-coherence, memory-model, atomics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Multicore and memory models: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [memory hierarchy](../05-memory-hierarchy/basics.en.md) · **Time:** ~1 h

## Why it matters

Performance now grows mainly with core count, so programs have to share data between threads.

## A data race

Incrementing a counter is a read, an add and a write. Enumerate all interleavings of two threads: in four of six an update is lost.

```python
from itertools import combinations

def run(order):
    shared, local = 0, {}
    steps = {"A": 0, "B": 0}
    for thread in order:
        if steps[thread] == 0:
            local[thread] = shared           # load
        else:
            shared = local[thread] + 1       # add and store
        steps[thread] += 1
    return shared

results = {}
for positions in combinations(range(4), 2):           # which of the 4 steps belong to A
    order = "".join("A" if i in positions else "B" for i in range(4))
    results[order] = run(order)
print(results)
```

```text
{'AABB': 2, 'ABAB': 1, 'ABBA': 1, 'BAAB': 1, 'BABA': 1, 'BBAA': 2}
```

## A lock

Only one thread at a time executes the critical section.

```python
import threading

counter = 0
lock = threading.Lock()

def work():
    global counter
    for _ in range(50_000):
        with lock:
            counter += 1

threads = [threading.Thread(target=work) for _ in range(4)]
for t in threads: t.start()
for t in threads: t.join()
print(counter)
```

```text
200000
```

## Handing data over

```python
import threading

data, ready = [], threading.Event()
out = []

def producer():
    data.append(42)
    ready.set()                 # publishes everything written before it

def consumer():
    ready.wait()
    out.append(data[0])

c, p = threading.Thread(target=consumer), threading.Thread(target=producer)
c.start(); p.start(); p.join(); c.join()
print(out)
```

```text
[42]
```

## Beginner mistakes

- ❌ "Tests passed, so there is no race" → ✅ interleavings depend on chance.
- ❌ Waiting for a flag in a busy loop → ✅ an `Event` or condition variable.
- ❌ Relying on the GIL → ✅ it does not make compound operations atomic and is absent in the free-threaded build.

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Synchronization in the OS](../../../operating-systems/overview.en.md)

## Sources

- [Python: threading](https://docs.python.org/3/library/threading.html)
- [Python: Free-threading HOWTO](https://docs.python.org/3/howto/free-threading-python.html)
