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
updated: 2026-12-08
---

# Multicore and memory models: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Coherence: MESI

Each copy of a line is Modified, Exclusive, Shared or Invalid. A write invalidates other copies.

```python
class Line:
    def __init__(self, cores):
        self.state = ["I"] * cores

    def read(self, core):
        if self.state[core] == "I":
            others = [i for i, s in enumerate(self.state) if s != "I"]
            for i in others:
                self.state[i] = "S"                      # a modified copy is written back
            self.state[core] = "S" if others else "E"
        return self.state[:]

    def write(self, core):
        self.state = ["I"] * len(self.state)             # invalidate all other copies
        self.state[core] = "M"
        return self.state[:]

line = Line(3)
print(line.read(0))
print(line.read(1))
print(line.write(1))
print(line.read(2))
```

```text
['E', 'I', 'I']
['S', 'S', 'I']
['I', 'M', 'I']
['I', 'S', 'S']
```

## Reordering

The classic test: each thread writes its variable and reads the other's. Under sequential consistency two zeros are impossible; on real hardware, where a load may pass a store, they are possible.

```python
from itertools import permutations

T1 = [("store", "x"), ("load", "y", "r1")]
T2 = [("store", "y"), ("load", "x", "r2")]

def run(order):
    memory, regs = {"x": 0, "y": 0}, {}
    for op in order:
        if op[0] == "store":
            memory[op[1]] = 1
        else:
            regs[op[2]] = memory[op[1]]
    return regs["r1"], regs["r2"]

def outcomes(t1_orders, t2_orders):
    seen = set()
    for a in t1_orders:
        for b in t2_orders:
            for mix in set(permutations([0, 0, 1, 1])):
                queues = [list(a), list(b)]
                seen.add(run([queues[i].pop(0) for i in mix]))
    return sorted(seen)

print(outcomes([T1], [T2]))                                  # sequential consistency
print(outcomes([T1, T1[::-1]], [T2, T2[::-1]]))              # a load may pass an earlier store
```

```text
[(0, 1), (1, 0), (1, 1)]
[(0, 0), (0, 1), (1, 0), (1, 1)]
```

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
