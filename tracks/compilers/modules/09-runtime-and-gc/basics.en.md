---
title: "Runtime and Garbage Collection: Basics"
lang: en
track: compilers
kind: module
doc: basics
slug: 09-runtime-and-gc
part: 3
tags: [runtime, garbage-collection, reference-counting, mark-and-sweep, copying-gc, generational-gc, write-barrier, tri-color-marking, weak-reference]
versions: "Python 3.12+ (examples run on CPython 3.14.11)"
status: draft
updated: 2026-12-24
---

# Runtime and Garbage Collection: Basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [code generation](../08-code-generation/basics.en.md), [OS: memory management](../../../operating-systems/modules/06-memory-management/overview.en.md) · **Time:** ~1.5 h

## What this module is about

[Module 08](../08-code-generation/basics.en.md) brought the program to machine instructions. But it runs together with the runtime, which is responsible for memory. The prerequisites are code generation and [memory management in the OS](../../../operating-systems/modules/06-memory-management/overview.en.md). By the end of the module the reader can:

- explain what the runtime includes and how the stack differs from the heap;
- describe reference counting and why cycles break it;
- explain reachability and the mark-and-sweep algorithm;
- tell a leak in a garbage-collected language from a lost object.

## The model: cleaning a shared office

The **runtime** is a library that the compiler calls implicitly: it allocates memory for objects, frees it, stores type information and handles exceptions and threads. The analogy is cleaning a shared office: each employee (function) takes resources (memory) but forgets to return them. There are two solutions: everyone cleans up after themselves (in C — `free`; mistakes lead to leaks and use of freed memory) or a cleaner (the **garbage collector**, GC) itself decides what is no longer needed. **Reference counting** stores for each object the number of references to it and frees it when it falls to zero; a cycle of two objects holds each other and such a counter never reaches zero. **Reachability**: an object is needed as long as it can be reached from the **roots** (variables on the stack, globals). **Mark-and-sweep** marks all reachable objects and frees the rest.

```mermaid
flowchart LR
  R["roots<br/>(stack, globals)"] --> A["object A"] --> B["object B"]
  X["object X"] <--> Y["object Y"]
  R -.-x X
```

## What the runtime does

A compiler emits code, and that code runs together with a **runtime**: a library the compiler calls implicitly:

| Task | Example |
|---|---|
| Allocating memory for objects | `new Foo()` in C# becomes a call into the allocator |
| Freeing memory | a garbage collector, reference counting |
| Type information | virtual calls, `isinstance`, reflection |
| Exceptions | finding a handler and unwinding the stack |
| Threads and synchronization | scheduling goroutines in Go, monitors in the JVM |
| Compilation at run time | the [JIT](../10-jit/overview.en.md) in .NET, the JVM, V8 |

C has a tiny runtime (`crt`), while Python, Java, C# and Go have large ones: that is the "virtual machine" together with an [interpreter or a JIT](../06-bytecode-and-vm/overview.en.md).

## Stack and heap

- The **stack** holds call frames: local variables, arguments, the return address. A frame's memory is released by itself when the function returns, see [the stack frame](../08-code-generation/advanced.en.md#calling-conventions-and-the-stack-frame).
- The **heap** holds objects that outlive the function that created them: they are returned, stored in fields and collections. When such an object can be freed is not known in advance, and that is exactly what the garbage collector decides.

A compiler sometimes proves that an object does not "escape" a function and places it on the stack. That is **escape analysis**; Go, HotSpot and .NET have it.

## What an object looks like in memory

A heap object is a **header** plus fields. In the header the runtime keeps what it needs itself: a pointer to the type (for virtual calls and the GC), a reference count or GC bits, sometimes a hash and a lock. In CPython the header of any object is a reference count and a type pointer, 8 bytes each on a 64-bit platform:

```python
import sys

print(sys.getsizeof(object()), sys.getsizeof(1), sys.getsizeof(2**100), sys.getsizeof([]), sys.getsizeof([1, 2, 3]))
```

```text
16 28 40 56 88
```

An empty `object()` is just a header, 16 bytes. The number `1` takes 28 bytes: the header, a field with the size and sign, and one 30-bit "digit". A list stores only pointers inside itself, and the elements live separately. That is why a million numbers in a Python list take far more than 8 MB.

## Reference counting

**Reference counting** (RC) keeps in every object the number of references to it. An assignment increments the count, and a variable leaving scope decrements it. As soon as the count hits zero, the object is freed, and the counts of everything it referenced are decremented. CPython uses exactly this mechanism:

```python
import sys

data = [1, 2, 3]
print(sys.getrefcount(data))        # +1 for the function argument itself
alias = data
print(sys.getrefcount(data))
del alias
print(sys.getrefcount(data))
```

```text
2
3
2
```

`getrefcount` reports one more than you might expect: the call's argument is a reference too. Freeing under reference counting is **immediate and deterministic**:

```python
class Resource:
    def __init__(self, name):
        self.name = name

    def __del__(self):
        print(f"freed {self.name}")

r = Resource("a")
print("before del")
del r
print("after del")
```

```text
before del
freed a
after del
```

The `__del__` finalizer ran exactly at the moment of `del`. That is why in CPython a file opened without `with` is usually closed right away. Do not rely on it: PyPy, Jython and cycles behave differently.

The price of reference counting is updating the count on **every** assignment. In a multithreaded program these updates must be atomic, which is expensive. That is one of the reasons CPython had the GIL for so long.

## Cycles

Reference counting does not free **cycles**: objects in a cycle keep each other's counts above zero even when the program cannot reach them.

```python
import gc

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

That is why CPython has a second mechanism: the **cycle collector** (the `gc` module). It periodically looks for groups of objects referenced only from inside the group. Swift and Objective-C (ARC) have no cycle collector: there cycles are broken by hand with weak references (`weak`, `unowned`).

## Reachability and mark-and-sweep

A **tracing** collector answers the question differently: an object is alive if it can be reached by following references from the **roots**. The roots are local variables in all stack frames, global variables and registers. The classic **mark-and-sweep** algorithm (McCarthy, 1960, for Lisp) works in two phases:

1. **mark**: walk the object graph from the roots and mark everything reachable;
2. **sweep**: go through the whole heap and free whatever is unmarked.

Let's model the heap as a dictionary "object → list of references":

```python
class Heap:
    """A toy heap: object id -> list of referenced ids; roots are ids held by the program."""
    def __init__(self):
        self.objects, self.roots, self.next_id = {}, set(), 0

    def new(self, *refs):
        self.next_id += 1
        self.objects[self.next_id] = list(refs)
        return self.next_id

def mark_sweep(heap):
    marked, stack = set(), list(heap.roots)
    while stack:                                   # mark: everything reachable from roots
        obj = stack.pop()
        if obj not in marked:
            marked.add(obj)
            stack.extend(heap.objects[obj])
    garbage = sorted(set(heap.objects) - marked)
    for obj in garbage:                            # sweep: the rest is unreachable
        del heap.objects[obj]
    return garbage

heap = Heap()
leaf = heap.new()
node = heap.new(leaf)
x = heap.new()
y = heap.new(x)
heap.objects[x].append(y)                          # x <-> y cycle
lonely = heap.new()
heap.roots = {node}
print("objects:", sorted(heap.objects))
print("garbage:", mark_sweep(heap))
print("left:", sorted(heap.objects))
```

```text
objects: [1, 2, 3, 4, 5]
garbage: [3, 4, 5]
left: [1, 2]
```

The cycle `3 ↔ 4` was collected together with the lonely object `5`: cycles are no obstacle for tracing. The cost is different: in the simplest variant the program **stops** for the duration of marking (stop-the-world), and collection time depends on the amount of live data. How pauses are reduced is covered in [advanced](advanced.en.md) and [expert](expert.en.md) theory.

## Comparing the approaches

| | Reference counting | Tracing collection |
|---|---|---|
| When memory is freed | immediately, when the count hits zero | at the next collection |
| Cycles | not collected | collected |
| Overhead | on every assignment | per collection, proportional to live data |
| Pauses | short, but freeing a long chain can take a while | stop-the-world pauses unless the collector is concurrent |
| Where | CPython (with the cycle collector), Swift, `shared_ptr` and `Rc`/`Arc` | .NET, JVM, Go, V8 |

## Common beginner mistakes

- ❌ Thinking an object lives while at least one reference to it exists → ✅ what is reachable from the roots lives. References from garbage do not count.
- ❌ Thinking GC rules out leaks → ✅ an object in a global dictionary or cache is reachable and will never be collected.
- ❌ Closing resources in `__del__` or a finalizer → ✅ use `with`, `using`, `try/finally`: the timing of finalization is not guaranteed.
- ❌ Confusing the stack and the heap with the data structures of the same names → ✅ these are memory areas: the stack of call frames and the area for objects with arbitrary lifetimes.

## Preparation for the scenario

CPython 3.13 is needed (the thresholds and behaviour of the collector depend on the version); the example runs with `python app.py` and needs no libraries.

## A scenario: reference counting, a cycle and a leak in real CPython

Four observations on the live CPython 3.13 runtime. An object's reference count grows with each name and falls on `del`; a weak reference (`weakref`) lets one check whether an object is alive without keeping it. Two objects referring to each other survive the deletion of their names until the cycle collector (`gc.collect`) finds them. The threshold of the collector for the young generation shows how often it fires. Finally, a cache that is only added to stays full after collection: reachable objects are not touched by the collector.

`app.py`:

```python
import gc
import sys
import weakref

class Node:
    def __init__(self, name):
        self.name = name
        self.other = None

# 1. Reference counting: an object dies the moment the last reference disappears
a = Node("a")
probe = weakref.ref(a)                 # a weak reference does not keep the object alive
print("refs to a (one name + the argument of getrefcount):", sys.getrefcount(a))
b = a
print("after b = a:", sys.getrefcount(a))
del a, b
print("alive after deleting both names:", probe() is not None)

# 2. A cycle keeps counts above zero although nobody can reach the objects
gc.disable()                           # make the demonstration deterministic
x, y = Node("x"), Node("y")
x.other, y.other = y, x
px, py = weakref.ref(x), weakref.ref(y)
del x, y
print("cycle alive after del:", px() is not None and py() is not None)
unreachable = gc.collect()
print("collector found:", unreachable > 0, "| cycle alive after collect:", px() is not None)
gc.enable()

# 3. Generations: young objects are collected most often
print("thresholds (gen0, gen1, gen2):", gc.get_threshold())

# 4. A real leak is a reachable object nobody needs: a cache that only grows
cache = {}
def handle(request_id):
    cache[request_id] = bytearray(1000)   # never removed
for i in range(1000):
    handle(i)
gc.collect()
print("items still in the cache after gc.collect():", len(cache))
```

```text
refs to a (one name + the argument of getrefcount): 2
after b = a: 3
alive after deleting both names: False
cycle alive after del: True
collector found: True | cycle alive after collect: False
thresholds (gen0, gen1, gen2): (2000, 10, 10)
items still in the cache after gc.collect(): 1000
```

### Walkthrough

- The counter shows 2 for one name: one reference is the name `a`, the other is the argument of the `getrefcount` call itself. After `b = a` — 3. When both names are deleted (`del a, b`) the counter falls to zero and the object is freed immediately: the weak reference already returns `None`.
- Two nodes `x` and `y` refer to each other. After `del x, y` they cannot be reached from outside, but each has a counter of 1 (a reference from the other), so reference counting does not free them: `cycle alive after del: True`. The cycle collector finds objects unreachable from the roots (the idea of [mark-and-sweep](#reachability-and-mark-and-sweep)) and frees them: after `gc.collect()` the weak references are empty. The collector is disabled during the experiment so that it does not fire by itself at an inconvenient moment.
- The threshold `(2000, 10, 10)` means: a collection of the young generation starts when the number of created minus freed objects exceeds 2000; older generations are collected less often, each 10 times. The idea of generations: most objects die young, so they are checked more often. The threshold values depend on the CPython version (in 3.12 the young-generation threshold was 700).
- The cache of 1000 buffers stayed full after `gc.collect()`: the objects are reachable from the dictionary and the collector frees only unreachable ones. This is a real memory leak in managed languages — a forgotten reference, not a lost object. It is cured by limiting the cache size or by weak references.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| application programs, fast development | a garbage collector | manual memory management |
| strict latency requirements, an OS kernel, embedded systems | manual management or ownership (Rust) | a collector with pauses |
| a limited set of objects, predictable freeing | reference counting | a tracing collector |
| an object graph with cycles | a tracing collector (mark-and-sweep) | reference counting without cycle detection |
| a cache that must not hold objects | weak references | an ordinary dictionary |
| very many short-lived objects | a generational collector | collecting the whole heap every time |

Comparison with analogues: [C#](../../../csharp/overview.en.md), Java and [Go](../../../golang/overview.en.md) use a tracing generational collector; [Python](../../../python/overview.en.md) combines reference counting with a cycle collector; [Rust](../../../rust/overview.en.md) gets by without a collector thanks to the ownership system, determining lifetimes at compile time. Compared by criteria: predictability of freeing (reference counting and Rust are better), pauses (reference counting and Rust have none, tracing has pauses), overhead (tracing is cheaper on graphs with cycles). Virtual memory and the pages on which the heap is built are described in [operating systems](../../../operating-systems/modules/07-virtual-memory/overview.en.md), and the influence of object layout on the cache in the [memory hierarchy](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md).

## Try it yourself

1. Add a third reference: `c = a` before `del a, b`. What does `getrefcount(a)` show and when does the object die?
2. Break the cycle by hand (`x.other = None`) before `del x, y` and repeat the experiment. Does the pair survive?
3. Replace the dictionary `cache` with `weakref.WeakValueDictionary` and store `Node` instances in it. What remains after the external references are deleted?

<details>
<summary>Answers</summary>

1. `getrefcount` shows one more (4 instead of 3) with three names plus the argument, and the object dies when the last name disappears (`del c`). Reference counting frees the object at once, without waiting for the collector.
2. The pair dies right after `del x, y` without `gc.collect()`: the cycle is broken, the counters fell to zero. With no cycle reference counting copes by itself. The cycle collector is needed precisely for closed chains.
3. After the external references are deleted the dictionary becomes empty: it does not hold the values and the instances are freed by reference counting. For a cache this is convenient: it does not bloat memory. One must take into account that entries disappear at any moment.

</details>

## Summary

- The runtime allocates and frees memory, stores types and handles exceptions; the stack holds call frames, the heap long-lived objects.
- Reference counting frees an object at once but cannot cope with cycles; they need a tracing collector.
- An object is needed while it is reachable from the roots; mark-and-sweep marks the reachable and frees the rest.
- Generations speed up collection: most objects die young and are checked more often.
- A leak in a managed language is a reachable but unneeded object (a growing cache, a forgotten handler), not a lost one.

**Next:** how the runtime speeds up a program by compiling hot places while it runs is in [module 10](../10-jit/basics.en.md).

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [Python: data model internals](../../../python/modules/17-data-model-internals/overview.en.md) — reference counting and `gc` from Python's point of view
- [C#: memory and GC](../../../csharp/modules/12-memory-and-gc/overview.en.md)
- [OS: memory management](../../../operating-systems/modules/06-memory-management/overview.en.md) — where the runtime gets its memory from

## Sources

- [Python: gc — Garbage Collector interface](https://docs.python.org/3/library/gc.html)
- [Python: sys.getrefcount](https://docs.python.org/3/library/sys.html#sys.getrefcount)
- [CPython: Garbage collector design (InternalDocs)](https://github.com/python/cpython/blob/main/InternalDocs/garbage_collector.md)
- [Wikipedia: Tracing garbage collection](https://en.wikipedia.org/wiki/Tracing_garbage_collection)
