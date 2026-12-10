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
updated: 2026-12-10
---

# Runtime and Garbage Collection: Basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [code generation](../08-code-generation/basics.en.md), [OS: memory management](../../../operating-systems/modules/06-memory-management/overview.en.md) · **Time:** ~1.5 h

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
