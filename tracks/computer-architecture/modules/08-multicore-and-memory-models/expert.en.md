---
title: "Multicore and memory models: expert"
lang: en
track: computer-architecture
kind: module
doc: expert
slug: 08-multicore-and-memory-models
part: 3
tags: [computer-science, computer-architecture, multicore, cache-coherence, memory-model, atomics]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Multicore and memory models: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Store buffer.** A core queues a store and moves on; other cores see it later. Hence store→load reordering even on x86.

**Barriers and acquire/release.** A release store publishes everything done before it; an acquire load that sees it also sees those data. This is the happens-before relation.

The **free-threaded CPython build** is officially supported since 3.14; threads in it truly run in parallel.

```python
import sys

print(callable(getattr(sys, "_is_gil_enabled", None)))
```

```text
True
```

## Reference

| Memory order (C++) | Guarantee |
|---|---|
| relaxed | atomicity only |
| acquire | later operations do not move above |
| release | earlier ones do not move below |
| acq_rel | both, for read-modify-write |
| seq_cst | one global order (default) |

| Architecture | Model | What may be reordered |
|---|---|---|
| x86-64 | TSO | a load before an earlier store to another address |
| ARM64 | weak | most independent pairs |
| RISC-V | RVWMO, weak | similar |

## Gotchas

### The ABA problem

```python
stack = ["B", "A"]                     # top is "A"
old_top, old_next = stack[-1], stack[-2]

# another thread: pops A, pops B, pushes A back
stack.pop(); stack.pop(); stack.append("A")

if stack[-1] == old_top:              # CAS on the top value succeeds
    stack[-1] = old_next              # and installs a node that was already removed
print(stack)
```

```text
['B']
```

CAS sees the same value and misses the changes in between. Version counters or garbage collection help.

### A spinlock bounces the line

```python
def bus_traffic(waiters, spins, test_first):
    writes = 0
    for _ in range(spins):
        for _ in range(waiters):
            if not test_first:
                writes += 1            # every attempt is a write: invalidates other copies
    return writes

print(bus_traffic(3, 100, False), bus_traffic(3, 100, True))
```

```text
300 0
```

Read first and attempt acquisition only when the lock looks free (test-and-test-and-set).

### A shared counter kills scaling

```python
import threading

results = [0] * 4

def work(i):
    total = 0                      # private to the thread
    for x in range(100_000):
        total += 1
    results[i] = total             # a single shared write

threads = [threading.Thread(target=work, args=(i,)) for i in range(4)]
for t in threads: t.start()
for t in threads: t.join()
print(sum(results))
```

```text
400000
```

### x86 forgives, ARM does not

Code without barriers that worked on x86 for years may break on ARM because stores get reordered.

## Trade-offs and alternatives

- **Locks or lock-free:** the former are simpler and safer, the latter progress without waiting for an owner but are hard.
- **Coarse or fine locks:** fine ones increase parallelism and deadlock risk.
- **Shared memory or messages:** messages are easier to reason about but copy data.

## Interview questions

**1. What is a data race?**

<details><summary>Answer</summary>

Concurrent access to a location, at least one a write, without synchronization.

</details>

**2. Coherence vs consistency?**

<details><summary>Answer</summary>

The first concerns one location, the second the order across locations.

</details>

**3. What does M mean in MESI?**

<details><summary>Answer</summary>

The line is modified and present only in this cache.

</details>

**4. What does a memory barrier do?**

<details><summary>Answer</summary>

Forbids certain reorderings.

</details>

**5. What is CAS?**

<details><summary>Answer</summary>

An atomic "replace if equal to expected".

</details>

**6. What is deadlock?**

<details><summary>Answer</summary>

Threads wait for each other in a cycle.

</details>

**7. Lock-free vs wait-free?**

<details><summary>Answer</summary>

The first guarantees system-wide progress, the second per-thread progress.

</details>

**8. Is `x += 1` atomic in Python?**

<details><summary>Answer</summary>

Not guaranteed; use a lock.

</details>

**9. What is happens-before?**

<details><summary>Answer</summary>

A relation guaranteeing visibility of effects.

</details>

**10. How do you scale a metrics counter?**

<details><summary>Answer</summary>

Per-thread or per-core counters summed on read.

</details>

## Cheat sheet

| Task | Tool |
|---|---|
| protect an invariant | lock |
| a single counter | atomic |
| hand over a result | queue, future |
| wait for readiness | event |
| read-heavy data | immutable snapshots |

## Related materials

- [Asynchrony in Python](../../../python/modules/14-asyncio/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [cppreference: std::memory_order](https://en.cppreference.com/w/cpp/atomic/memory_order)
- [Python: Free-threading HOWTO](https://docs.python.org/3/howto/free-threading-python.html)
- [.NET: Volatile](https://learn.microsoft.com/en-us/dotnet/api/system.threading.volatile)
