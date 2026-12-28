---
title: "Multicore and memory models: advanced"
lang: en
track: computer-architecture
kind: module
doc: advanced
slug: 08-multicore-and-memory-models
part: 3
tags: [computer-science, computer-architecture, multicore, cache-coherence, memory-model, atomics]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# Multicore and memory models: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Coherence: MESI

Each copy of a line is Modified, Exclusive, Shared or Invalid. A write invalidates other copies.

One line and three cores:

| Action | Core 0 | Core 1 | Core 2 |
|---|---|---|---|
| core 0 reads | E | I | I |
| core 1 reads | S | S | I |
| core 1 writes | I | M | I |
| core 2 reads | I | S | S |

## Reordering

The classic test: each thread writes its variable and reads the other's. Under sequential consistency two zeros are impossible; on real hardware, where a load may pass a store, they are possible.

Initially `x = 0` and `y = 0`.

| Thread 1 | Thread 2 |
|---|---|
| `x = 1` | `y = 1` |
| `r1 = y` | `r2 = x` |

| Model | Possible pairs `(r1, r2)` |
|---|---|
| sequential consistency | (0, 1), (1, 0), (1, 1) |
| a load may pass an earlier store | (0, 0), (0, 1), (1, 0), (1, 1) |

## Compare and swap

The atomic CAS instruction writes a new value only if the old one is unchanged. Lock-free algorithms are built on it.

```python
import threading

class Atomic:
    def __init__(self, value=0):
        self.value, self._guard = value, threading.Lock()   # stands in for one hardware instruction

    def compare_and_swap(self, expected, new):
        with self._guard:
            if self.value != expected:
                return False
            self.value = new
            return True

def increment(atom):
    while True:
        old = atom.value
        if atom.compare_and_swap(old, old + 1):             # retry if someone was faster
            return

a = Atomic()
threads = [threading.Thread(target=lambda: [increment(a) for _ in range(5000)]) for _ in range(4)]
for t in threads: t.start()
for t in threads: t.join()
print(a.value)
```

```text
20000
```

## Best practices

- Share less: local accumulators and message passing.
- Use ready primitives and concurrent collections.
- Always take multiple locks in one order.

## Common mistakes

- ❌ Treating `volatile` as a lock → ✅ it does not make `x++` atomic.
- ❌ Hand-rolled double-checked locking without memory guarantees → ✅ `Lazy<T>` or a lock.

## Comparison with other tracks

C# offers the `Interlocked` class for atomics, C++ `std::atomic` with explicit memory order.

## Related materials

- Next: [expert theory](expert.en.md)
- [Virtual memory and TLB](../07-virtual-memory/overview.en.md)

## Sources

- [.NET: Interlocked](https://learn.microsoft.com/en-us/dotnet/api/system.threading.interlocked)
- [Linux kernel: Memory barriers](https://www.kernel.org/doc/Documentation/memory-barriers.txt)
