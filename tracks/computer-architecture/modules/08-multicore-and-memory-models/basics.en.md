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
updated: 2026-12-24
---

# Multicore and memory models: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [memory hierarchy](../05-memory-hierarchy/basics.en.md) · **Time:** ~1 h

## What this module is about

[Module 07](../07-virtual-memory/basics.en.md) explained how each process gets its own address space. Here the opposite case is studied: several cores and threads work with the same data. By the end of the module the reader can:

- explain why an update of a shared counter without protection is lost;
- describe how the cores' caches stay consistent;
- choose between a lock and safe data passing;
- notice false sharing of a cache line.

## The model: a shared board and personal notebooks

Processor clock frequency has almost stopped growing, and performance grows with the number of **cores** — independent instruction executors on one chip. The analogy: in a room there is a shared board (main memory) and each employee has a personal notebook with copies of board entries (the core's cache). If one corrected an entry in a notebook, the others must learn that their copy is stale. The rules of this exchange are a **cache coherence protocol**; the best known is **MESI** (line states: Modified, Exclusive, Shared, Invalid). Coherence guarantees that all cores eventually see one order of writes to one cell, but does not define when a write of one core becomes visible to another across different cells: this is the job of the **memory model** of the language and the processor. A **data race** is when two threads access one cell without synchronisation and at least one writes: the result depends on the interleaving. Incrementing a counter is three steps (read, add, write), so two threads can lose an update. A **lock** lets threads into a critical section one at a time.

```mermaid
flowchart TB
  C0["core 0<br/>L1 cache"] --- B["shared bus / L3"]
  C1["core 1<br/>L1 cache"] --- B
  B --- M["main memory"]
```

## Preparation

Python 3.12 or newer is needed; the example runs with `python app.py` and needs no libraries. This is a simplified protocol model, not a description of a particular processor. The thread examples of this module run in ordinary Python on any OS.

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

## A scenario: cache coherence of two cores

A model of two cores with their own caches and a shared bus uses a write-invalidate protocol (a simplified MESI without the E state): a cache line is `M` (modified, the only copy), `S` (shared) or `I` (invalid). Two cores alternately increment each its own counter 1000 times. In the first experiment the counters lie in one 64-byte line, in the second in different lines.

`app.py`:

```python
LINE = 64

class Core:
    def __init__(self, name):
        self.name, self.lines = name, {}      # line number -> "M" | "S" | "I"

class Bus:
    """Write-invalidate coherence (simplified MESI without the E state)."""
    def __init__(self, n):
        self.cores = [Core(i) for i in range(n)]
        self.invalidations = self.transfers = 0

    def read(self, core, address):
        line = address // LINE
        if self.cores[core].lines.get(line, "I") != "I":
            return                                      # hit
        for other in self.cores:
            if other is not self.cores[core] and other.lines.get(line) == "M":
                other.lines[line] = "S"                 # owner writes back, shares
                self.transfers += 1
        self.cores[core].lines[line] = "S"

    def write(self, core, address):
        line = address // LINE
        if self.cores[core].lines.get(line) == "M":
            return                                      # already exclusive owner
        for other in self.cores:
            if other is not self.cores[core] and other.lines.get(line, "I") != "I":
                other.lines[line] = "I"                 # invalidate copies
                self.invalidations += 1
        self.cores[core].lines[line] = "M"

def ping_pong(addr_a, addr_b, rounds=1000):
    bus = Bus(2)
    for _ in range(rounds):
        bus.write(0, addr_a)        # core 0 updates its counter
        bus.write(1, addr_b)        # core 1 updates its counter
    return bus.invalidations

print("counters 8 bytes apart (same line): ", ping_pong(0, 8))
print("counters 64 bytes apart (own lines):", ping_pong(0, 64))

bus = Bus(2)
bus.write(0, 0); bus.read(1, 0)
print("after write on core 0 and read on core 1:", [c.lines for c in bus.cores], "transfers:", bus.transfers)
```

```text
counters 8 bytes apart (same line):  1999
counters 64 bytes apart (own lines): 0
after write on core 0 and read on core 1: [{0: 'S'}, {0: 'S'}] transfers: 1
```

### Walkthrough

- Counters 8 bytes apart landed in one line: 1999 invalidations for 2000 writes. Each core's write takes the line from the other and it “moves” between caches every time. The threads do not share data but share a line — this is false sharing.
- Counters 64 bytes apart lie in different lines: 0 invalidations. Each core stays the owner (`M`) of its own line and writes run at local cache speed. The program logic is the same, the price is different.
- The last line shows a read: after a write on core 0 and a read on core 1 both cores hold the line in state `S`, one data exchange between caches. While a line is only read there can be any number of copies; a write requires sole ownership.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a counter shared by threads | a lock or an atomic operation | a bare `counter += 1` |
| passing a result to another thread | `Event`, a queue | waiting for a flag in an empty loop |
| independent per-thread counters | separate cache lines, sum at the end | neighbouring fields of one structure |
| many readers, few writes | immutable data, copy on write | a lock on every read |
| computation on all cores | processes or threads without shared state | tightly coupled threads with shared data |

Comparison with analogues: OS-level synchronisation mechanisms — locks, semaphores, monitors — are covered in detail in the [synchronisation module](../../../operating-systems/modules/04-synchronization/basics.en.md); here it is shown what they stand on in hardware. The thread models of [C#](../../../csharp/overview.en.md) and [Go](../../../golang/overview.en.md) set their own visibility guarantees (`volatile`, channels): “written — read” is guaranteed only through synchronisation. The alternative to shared state is message passing (Go channels, queues in [RabbitMQ](../../../rabbitmq/overview.en.md)) and the actor model; at the level of machines the same consistency problem appears in [distributed systems](../../../distributed-systems/overview.en.md), only the price of exchange is orders of magnitude higher.

## Try it yourself

1. Put the counters 56 bytes apart (addresses 0 and 56). How many invalidations result?
2. Add a third core to `ping_pong` with the same counter in the same line. How does the number of invalidations per round change?
3. Remove `with lock:` from the lock example and run it several times. Why can the result still be correct?

<details>
<summary>Answers</summary>

1. Addresses 0 and 56 lie in one line (line 0 covers bytes 0–63), so again about 1999 invalidations. What matters is not the distance itself but whether the variables fall into one line.
2. The result is 2999 invalidations for 3000 writes: about one per write, as with two cores, because the single owner of the line in state `M` hands it to the next one. The total number of writes changes, not the price of one; but if several cores read the line before the write (state `S`), the write invalidates all the copies at once.
3. Without a lock the compound operation is not atomic; in ordinary Python builds the global interpreter lock (GIL) switches threads rarely, so lost updates are not always visible. A correct result in one run does not prove the absence of a race.

</details>

## Summary

- Performance grows with the number of cores, so data has to be shared between threads.
- Core caches are kept consistent by a protocol (MESI): a write requires sole ownership of the line and invalidates other copies.
- A data race is a non-atomic update of shared data without synchronisation; a passing test does not rule it out.
- A lock protects a critical section; `Event` and queues pass data between threads safely.
- False sharing: independent variables in one cache line slow each other down; they are spread across lines.

**Next:** how to apply one instruction to many data items at once and why a graphics card is built differently is in [module 09](../09-simd-and-gpu/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- [Synchronization in the OS](../../../operating-systems/overview.en.md)

## Sources

- [Python: threading](https://docs.python.org/3/library/threading.html)
- [Python: Free-threading HOWTO](https://docs.python.org/3/howto/free-threading-python.html)
