---
title: "Runtime and Garbage Collection"
lang: en
track: compilers
kind: module
doc: overview
slug: 09-runtime-and-gc
part: 3
levels: [1, 2, 3, 4]
tags: [runtime, garbage-collection, reference-counting, mark-and-sweep, copying-gc, generational-gc, write-barrier, tri-color-marking, weak-reference]
versions: "Python 3.12+ (examples run on CPython 3.14.11)"
status: draft
updated: 2026-12-10
---

# Runtime and Garbage Collection

🌐 [Русский](overview.ru.md) · **English**

## In short

A compiled program almost never runs "bare". Next to it is a **runtime**: code that allocates memory for objects, keeps type information, unwinds exceptions and, above all, frees memory. Freeing it by hand (`free` in C) is fast but dangerous: dangling pointers, double frees, leaks. A **garbage collector** (GC) does it automatically. It either counts references to an object or finds everything **reachable** from the roots: variables on the stack and globals. This module walks through the main algorithms with models in Python and checks them against the real behavior of CPython.

## Key ideas

- An object is alive while it is **reachable** from the roots. Everything else is garbage, even if other garbage references it.
- **Reference counting** frees an object as soon as its count hits zero but cannot see cycles.
- **Tracing** collectors walk the graph from the roots. Mark-and-sweep marks the live objects and sweeps the rest, while a copying collector moves the live objects to a new area and compacts memory along the way.
- The **generational hypothesis**: most objects die young. So the young generation is collected often and cheaply.
- A collector that runs alongside the program needs **write barriers**: otherwise it can lose a live object.
- A collector trades off pauses, throughput and memory footprint. You cannot improve all three at once.

## Minimal example

```python
import gc


class Resource:
    def __init__(self, name):
        self.name = name

    def __del__(self):
        print(f"freed {self.name}")


gc.disable()                         # only reference counting from here on
a, b = Resource("left"), Resource("right")
a.other, b.other = b, a              # a cycle: each keeps the other's count above zero
del a, b
print("after del: nothing freed")
print("collected:", gc.collect())
gc.enable()
```

```text
after del: nothing freed
freed left
freed right
collected: 2
```

After `del` the objects are unreachable, but their reference counts did not reach zero: the objects hold each other. Only CPython's cycle collector could free them. Details are in the [basics](basics.en.md).

## When to use and when not

- ✅ Languages with automatic memory (Python, C#, Java, Go, JavaScript): understanding GC explains pauses, leaks and memory growth.
- ✅ Your own language or VM: without a collector, users would have to manage memory by hand.
- ❌ Hard real-time systems and OS kernels: collection pauses and unpredictability are unacceptable there; manual management, arenas or reference counting are used instead.
- ❌ When ownership can be expressed statically: Rust checks lifetimes at compile time and needs no collector.

## Material levels

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | runtime tasks, stack and heap, object header, reference counting, cycles, mark-and-sweep |
| [2. Advanced](advanced.en.md) | copying collector, generations and write barriers, CPython's collector, weak references |
| [3. Expert](expert.en.md) | reference of algorithms and runtime collectors, tri-color marking, pitfalls, interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn compilers 09-runtime-and-gc level 5` |
| 6. Tests | not generated yet — `/learn compilers 09-runtime-and-gc level 6` |

## Related materials

- Prerequisites: [code generation](../08-code-generation/overview.en.md), [tree-walking interpreter](../04-tree-walking-interpreter/overview.en.md)
- Next: [JIT compilation](../10-jit/overview.en.md)
- In other tracks: [C#: memory and GC](../../../csharp/modules/12-memory-and-gc/overview.en.md), [Go: memory and GC](../../../golang/modules/15-memory-and-gc/overview.en.md), [Python: data model internals](../../../python/modules/17-data-model-internals/overview.en.md), [JavaScript: performance and memory](../../../javascript/modules/19-performance-and-memory/overview.en.md), [Rust: smart pointers](../../../rust/modules/11-smart-pointers/overview.en.md), [OS: memory management](../../../operating-systems/modules/06-memory-management/overview.en.md)
