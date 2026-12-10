---
title: "Runtime and Garbage Collection: Advanced"
lang: en
track: compilers
kind: module
doc: advanced
slug: 09-runtime-and-gc
part: 3
tags: [runtime, garbage-collection, reference-counting, mark-and-sweep, copying-gc, generational-gc, write-barrier, tri-color-marking, weak-reference]
versions: "Python 3.12+ (examples run on CPython 3.14.11)"
status: draft
updated: 2026-12-10
---

# Runtime and Garbage Collection: Advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Fragmentation and compaction

Mark-and-sweep from the [basics](basics.en.md#reachability-and-mark-and-sweep) leaves live objects in place, and holes appear between them. After a while there is plenty of free memory, but it is broken into pieces, and a large object does not fit: that is **fragmentation**. The allocator has to search free lists for a suitable piece, which is slower than allocating contiguously.

There are two ways to compact memory:

- **mark-compact**: after marking, slide the live objects to the start of the heap and fix every pointer to them;
- **copying collection**: move the live objects to a different area entirely.

After compaction, free memory is one contiguous region, and allocation boils down to bumping a pointer (**bump allocation**): faster than `malloc`.

## Copying collector

The heap is split into two halves (semispaces). The program allocates in one of them. During a collection, the live objects are copied into the other half, and the halves swap roles. Cheney's algorithm (1970) copies objects in breadth-first order, and the new area itself serves as the queue:

```python
def copying_collect(from_space, roots):
    """Cheney's algorithm. Objects are (name, [field addresses]); addresses are list indices."""
    to_space, forward = [], {}

    def copy(addr):
        if addr not in forward:                       # first visit: move it, leave a forwarding address
            forward[addr] = len(to_space)
            to_space.append(from_space[addr])
        return forward[addr]

    new_roots = [copy(r) for r in roots]
    scan = 0
    while scan < len(to_space):                       # to-space doubles as the BFS queue
        name, fields = to_space[scan]
        to_space[scan] = (name, [copy(f) for f in fields])
        scan += 1
    return to_space, new_roots


heap = [("A", [3]), ("dead1", []), ("B", []), ("C", [2, 0]), ("dead2", [1])]
to_space, roots = copying_collect(heap, roots=[0])
print("roots:", roots)
for addr, obj in enumerate(to_space):
    print(addr, obj)
```

```text
roots: [0]
0 ('A', [1])
1 ('C', [2, 0])
2 ('B', [])
```

- The dead objects `dead1` and `dead2` were not even looked at: the cost of a copying collection is proportional to **live** data, not to the whole heap.
- The live objects are now contiguous: `A`, `C`, `B`. The references were rewritten to the new addresses: `C` points to `2` (`B`) and `0` (`A`).
- The **forwarding address** (the `forward` dictionary) prevents copying an object twice and preserves shared references and cycles: `C → A` points to the same copy of `A`.
- The price: half the memory sits idle, and long-lived large objects are copied again and again.

Moving objects has a consequence: an object's address changes. That is why in .NET an object must be **pinned** before its address is handed to unmanaged code. Go's collector does not move objects, so pointers stay stable.

## Generations

The **generational hypothesis**: most objects die young. Temporary strings, iterators and request objects live for milliseconds, while caches and configuration live as long as the process. Hence the **generational GC**:

- new objects go into the **young generation** (nursery), which is small and collected often;
- a **minor GC** looks only at the young generation. Survivors are **promoted** to the old generation;
- a **major** (full) GC looks at everything, but rarely.

There is a problem: a minor GC does not scan the old generation, yet an old object may reference a young one. If such a reference is ignored, a live young object gets collected. The fix is a **write barrier**: a small piece of code the compiler inserts into every pointer store into a field. When an old object starts pointing to a young one, the barrier records it in a **remembered set** or a **card table**. The minor GC adds these references to its roots.

```python
class GenHeap:
    """Two generations; a minor GC scans only the young one, starting from roots + remembered set."""
    def __init__(self, barrier=True):
        self.young, self.old = {}, {}
        self.remembered = set()                       # old objects that point into the young generation
        self.roots, self.barrier, self.next_id = set(), barrier, 0

    def new(self, *refs):
        self.next_id += 1
        self.young[self.next_id] = list(refs)
        return self.next_id

    def write(self, obj, target):
        """obj.field = target"""
        (self.young.get(obj) if obj in self.young else self.old[obj]).append(target)
        if self.barrier and obj in self.old and target in self.young:
            self.remembered.add(obj)                  # the write barrier

    def minor_gc(self):
        start = set(self.roots)
        for old_obj in self.remembered:
            start |= set(self.old[old_obj])
        live, stack = set(), [o for o in start if o in self.young]
        while stack:
            obj = stack.pop()
            if obj not in live:
                live.add(obj)
                stack.extend(r for r in self.young[obj] if r in self.young)
        freed = sorted(set(self.young) - live)
        for obj in live:                              # survivors are promoted
            self.old[obj] = self.young[obj]
        self.young, self.remembered = {}, set()
        return freed


for barrier in (True, False):
    h = GenHeap(barrier)
    cache = h.new()
    h.roots = {cache}
    h.minor_gc()                                      # cache survives and becomes old
    item = h.new()
    h.write(cache, item)                              # old -> young pointer
    print(f"barrier={barrier}: freed {h.minor_gc()}, cache still points to {h.old[cache]}")
```

```text
barrier=True: freed [], cache still points to [2]
barrier=False: freed [2], cache still points to [2]
```

Without the barrier object `2` is collected even though the old `cache` still points to it: in a real runtime that is a dangling pointer and memory corruption. The barrier costs a few instructions per pointer store. It is the tax the program pays for short minor collections.

## CPython's cycle collector

CPython combines reference counting with a cycle collector. The collector looks only at **containers** (lists, dictionaries, class instances): numbers and strings cannot form a cycle. Objects are split into three generations:

```python
import gc

print(gc.get_threshold())
print(gc.isenabled(), len(gc.get_stats()))
```

```text
(2000, 10, 10)
True 3
```

- A collection of generation 0 starts when the number of allocated containers minus the deallocated ones exceeds the first threshold (2000 in CPython 3.14). Generation 1 is collected after 10 collections of generation 0, and so on. `gc.get_count()` shows the current counters.
- To find a cycle, the collector subtracts from each container's count the references coming from inside the set being examined. If the remainder is zero, there are no external references, and the object is unreachable unless objects with external references lead to it.
- CPython 3.14 shipped with an **incremental** collector, but because of increased memory use in production it was replaced back with the generational collector from 3.13 in 3.14 bugfix releases. In 3.14.11, which the examples ran on, there are three generations again.

`gc.freeze()` moves all current objects into a "permanent" generation that the collector does not scan:

```python
import gc

gc.collect()
gc.freeze()                                           # move everything into a permanent generation
print("frozen:", gc.get_freeze_count() > 0)
gc.unfreeze()
```

```text
frozen: True
```

Why it matters: after `fork()` the child process shares memory pages with the parent until it modifies them (copy-on-write). The cycle collector writes to object headers, and pages are copied even if the program never touched them. `gc.freeze()` before `fork()` in pre-forking servers prevents that.

## Weak references

A **weak reference** points to an object but does not keep it alive: it does not increment the count and is ignored by tracing. Once the object is collected, the weak reference returns `None`. It is the natural tool for caches and child → parent back references:

```python
import weakref


class Image:
    def __init__(self, name):
        self.name = name


cache = weakref.WeakValueDictionary()
img = Image("logo.png")
cache["logo"] = img
print("logo" in cache)
del img                                               # the only strong reference
print("logo" in cache)

r = weakref.ref(Image("tmp"), lambda ref: print("callback: referent is gone"))
print(r())
```

```text
True
False
callback: referent is gone
None
```

`WeakValueDictionary` removes entries whose objects have been collected by itself. The temporary `Image("tmp")` died right after the weak reference was created, so the callback fired before `print(r())`. Counterparts: `WeakReference<T>` and `ConditionalWeakTable` in .NET, `WeakRef` and `FinalizationRegistry` in JavaScript, `weak` in Swift, `Weak` in Rust.

## Pauses, throughput and memory

| Goal | What it means | How it is achieved |
|---|---|---|
| Short pauses (latency) | the program never stops for long | incremental and concurrent collection, barriers |
| Throughput | the share of time spent on useful work | stop-the-world parallel collection without read barriers |
| Small footprint | the heap is not much larger than the live data | frequent collections, compaction |

You can improve one only at the expense of another. That is why the JVM has several collectors (Parallel, G1, ZGC), and .NET and Go have knobs: server and workstation modes, `GOGC`, `GOMEMLIMIT`. Specifics are in [expert theory](expert.en.md#reference-collectors-in-runtimes).

## Best practices

- Fewer allocations mean fewer collections: reuse buffers, avoid extra temporary objects in hot loops.
- Bound long-lived caches by size or build them on weak references.
- Release external resources explicitly (`with`, `using`), not through finalizers.
- Measure: `gc.get_stats()` and `gc.callbacks` in Python, `dotnet-counters` in .NET, `GODEBUG=gctrace=1` in Go, the GC log in the JVM.
- Do not disable the collector "for speed" without understanding where cycles come from: memory will grow.

## Common mistakes

- ❌ Writing your own barrier "where needed" → ✅ a barrier is needed on **every** pointer store; missing a single place breaks collection.
- ❌ Assuming a generational collector is always faster → ✅ if objects live long (large caches), minor collections copy and promote them in vain.
- ❌ Keeping the address of a movable object in unmanaged code → ✅ pin the object (`fixed`, `GCHandle`) or copy the data.
- ❌ Expecting a weak reference to keep an object until the end of a function → ✅ without a strong reference the object may be collected immediately.

## Related materials

- [Module overview](overview.en.md), [basics](basics.en.md), [expert theory](expert.en.md)
- [C#: memory and GC](../../../csharp/modules/12-memory-and-gc/overview.en.md) — generations, the LOH, pinning in .NET
- [Go: memory and GC](../../../golang/modules/15-memory-and-gc/overview.en.md) — `GOGC` and escape analysis
- [JavaScript: performance and memory](../../../javascript/modules/19-performance-and-memory/overview.en.md) — `WeakRef` and leaks in V8
- [OS: processes and threads](../../../operating-systems/modules/02-processes-and-threads/overview.en.md) — `fork` and copy-on-write

## Sources

- [Python: gc — Garbage Collector interface](https://docs.python.org/3/library/gc.html)
- [Python: weakref — Weak references](https://docs.python.org/3/library/weakref.html)
- [CPython: Garbage collector design (InternalDocs)](https://github.com/python/cpython/blob/main/InternalDocs/garbage_collector.md)
- [Python discussion: Reverting the incremental GC in Python 3.14 and 3.15](https://discuss.python.org/t/reverting-the-incremental-gc-in-python-3-14-and-3-15/107014)
- [Cheney. A nonrecursive list compacting algorithm (CACM, 1970)](https://dl.acm.org/doi/10.1145/362790.362798)
- [Jones, Hosking, Moss. The Garbage Collection Handbook](https://gchandbook.org/)
