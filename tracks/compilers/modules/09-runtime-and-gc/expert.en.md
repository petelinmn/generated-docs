---
title: "Runtime and Garbage Collection: Expert"
lang: en
track: compilers
kind: module
doc: expert
slug: 09-runtime-and-gc
part: 3
tags: [runtime, garbage-collection, reference-counting, mark-and-sweep, copying-gc, generational-gc, write-barrier, tri-color-marking, weak-reference]
versions: "Python 3.12+ (examples run on CPython 3.14.11)"
status: draft
updated: 2026-12-10
---

# Runtime and Garbage Collection: Expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Reference: collection algorithms

| Algorithm | Frees | Moves objects | Collection cost proportional to | Main drawback |
|---|---|---|---|---|
| Reference counting | immediately when the count hits zero | no | number of reference changes | does not collect cycles, expensive atomic counts |
| Mark-sweep | at collection | no | live data (mark) + whole heap (sweep) | fragmentation |
| Mark-compact | at collection | yes, slides to the start | live data, several passes | long pauses |
| Copying (Cheney) | at collection | yes, to the other half | live data only | half the memory sits idle |
| Generational | minor collections often, full ones rarely | the young generation is usually copied | live data in the collected generation | a write barrier on every pointer store |
| Incremental | in pieces between program steps | depends on the implementation | — | barriers, complexity |
| Concurrent | in parallel with the program | depends (ZGC and Shenandoah move objects) | — | barriers, CPU spent on background threads |
| Region-based (G1) | regions with the most garbage first | yes, region evacuation | live data in the chosen regions | complex tuning |

## Reference: collectors in runtimes

| Runtime | Default collector | Specifics |
|---|---|---|
| CPython 3.14 | reference counting + generational cycle collector (3 generations) | deterministic freeing; `gc.freeze()`; the incremental collector of 3.14.0 was reverted in bugfix releases |
| .NET 10 | generational (0, 1, 2), mark-compact, background gen-2 collection | the large object heap (LOH) for objects of 85,000 bytes or more, collected with generation 2 and not compacted by default; the pinned object heap (POH) since .NET 5; Workstation and Server modes |
| JVM (HotSpot, JDK 25) | G1 (the default since JDK 9) | Parallel for throughput; ZGC (generational by default since JDK 23, the non-generational mode removed in JDK 24) and Shenandoah for millisecond pauses |
| Go | concurrent tri-color mark-sweep, non-moving, no generations | `GOGC=100`: the next collection starts when the heap grows by 100% of live data; `GOMEMLIMIT` (since Go 1.19) is a soft memory limit |
| V8 (Node.js, Chrome) | generational Orinoco | the young generation uses a parallel copying scavenger; the old one uses concurrent marking and mark-compact |
| Swift, Objective-C | ARC: compiler-inserted reference counting | no cycle collector: cycles are broken with `weak` and `unowned` |
| Rust | no collector | ownership is checked at compile time; `Rc`/`Arc` are opt-in reference counting, cycles via `Weak` |

## Internals

### Tri-color marking

Incremental and concurrent collectors describe the state of marking with three colors (Dijkstra et al., 1978):

- **white**: not found yet. At the end of marking, white objects are garbage;
- **gray**: found, but its references have not been scanned yet;
- **black**: found, and all its references have been scanned.

Marking takes a gray object, colors its children gray and the object itself black. When no gray objects are left, marking is done. Correctness rests on an **invariant**: a black object never points directly to a white one. If the program (the mutator) runs between marking steps, it can break the invariant: store a reference to a white object into an already black one and delete the last path to it through gray objects.

```python
class IncrementalMarker:
    """Tri-color marking that the mutator can interrupt between steps."""
    def __init__(self, objects, roots, barrier):
        self.objects, self.barrier = objects, barrier
        self.color = {name: "white" for name in objects}
        self.gray = []
        for root in roots:
            self.shade(root)

    def shade(self, obj):
        if self.color[obj] == "white":
            self.color[obj] = "gray"
            self.gray.append(obj)

    def step(self):
        obj = self.gray.pop(0)
        for ref in self.objects[obj]:
            self.shade(ref)
        self.color[obj] = "black"                     # scanned: the marker will not look at it again

    def write(self, obj, target):
        self.objects[obj].append(target)
        if self.barrier:
            self.shade(target)                        # Dijkstra insertion barrier

    def finish(self):
        while self.gray:
            self.step()
        return sorted(o for o, c in self.color.items() if c == "white")


for barrier in (False, True):
    objects = {"A": ["B"], "B": ["C"], "C": []}
    gc_run = IncrementalMarker(objects, roots=["A"], barrier=barrier)
    gc_run.step()                                     # A is black, B is gray, C is white
    gc_run.write("A", "C")                            # mutator: A.f = C ...
    objects["B"].remove("C")                          # ... and B.g = None
    print(f"barrier={barrier}: freed {gc_run.finish()} while A -> {objects['A']}")
```

```text
barrier=False: freed ['C'] while A -> ['B', 'C']
barrier=True: freed [] while A -> ['B', 'C']
```

Without a barrier `C` is collected even though `A` points to it. Two classic barriers:

| Barrier | What it does | Property |
|---|---|---|
| Insertion (Dijkstra) | on a reference store, colors the **new** target gray | strong invariant: black never points to white |
| Deletion (Yuasa, snapshot-at-the-beginning) | on a reference overwrite, colors the **old** target gray | keeps everything that was alive at the start of marking |
| Hybrid (Go) | a combination of both | stacks do not need rescanning at the end of marking |

### Roots, safepoints and stack maps

To find the roots, the collector has to know which stack slots and registers hold pointers. A **precise** collector gets **stack maps** from the compiler: for every point where a collection may happen, they say where the references are. Such points are called **safepoints**: calls, loop back edges, allocations. A thread that has to be stopped runs to the nearest safepoint. So a long loop without safepoints can delay a pause for all threads.

A **conservative** collector (for example, Boehm GC for C and C++) treats any word that looks like an address inside the heap as a pointer. It needs no help from the compiler, but it cannot move objects and sometimes retains garbage that a random number happens to "resemble".

### Read barriers

Concurrent moving collectors (ZGC, Shenandoah) relocate objects while the program runs. So every pointer load goes through a **load barrier**. It checks whether the object has moved and fixes the reference if needed. ZGC keeps the metadata for this in bits of the pointer itself (colored pointers). Pauses stay short regardless of heap size, but every reference load becomes slightly more expensive.

## Pitfalls

### Resurrection in a finalizer

```python
import gc

saved = []


class Phoenix:
    def __del__(self):
        print("__del__ runs")
        saved.append(self)                            # resurrect: a new strong reference


p = Phoenix()
del p
print("alive again:", len(saved))
saved.clear()                                         # second death: __del__ is not called again
print("cleared")
```

```text
__del__ runs
alive again: 1
cleared
```

A finalizer can store `self` in a global structure, and the object "comes back to life". Per [PEP 442](https://peps.python.org/pep-0442/), CPython calls `__del__` at most once, so on the second death the finalizer stays silent. In .NET, likewise, you have to call `GC.ReRegisterForFinalize`, otherwise there is no second finalization.

### Cycles with finalizers are collected

```python
import gc


class Node:
    def __init__(self, name):
        self.name, self.peer = name, None

    def __del__(self):
        print("finalize", self.name)


a, b = Node("a"), Node("b")
a.peer, b.peer = b, a
del a, b
print("unreachable:", gc.collect())
print("gc.garbage:", gc.garbage)
```

```text
finalize a
finalize b
unreachable: 2
gc.garbage: []
```

Before Python 3.4 such cycles ended up in `gc.garbage` and were never freed: the collector did not know in which order to call the finalizers. With PEP 442 the finalizers are called, and the order within a cycle is **undefined**. A finalizer must not assume that neighboring objects are still in a working state.

### A finalizer may never run

At process exit, neither CPython nor .NET Core and .NET 5+ are obliged to call the finalizers of remaining objects. Data written to a buffer and not flushed explicitly is lost. Resources are released through `with`/`using`/`try-finally`, and a finalizer is only a safety net.

### A leak through reachability

A collector frees what is unreachable, not what is unneeded. Typical leaks in garbage-collected languages:

- a cache or dictionary without a size limit;
- an event subscription: the publisher holds a reference to the subscriber (`event` in C#, `addEventListener` in JavaScript);
- a closure that captured a large object;
- `ThreadLocal`/`contextvars` that nobody clears in a thread pool.

They are found with heap snapshots: `tracemalloc` and `objgraph` in Python, `dotnet-gcdump` in .NET, heap snapshots in Chrome DevTools.

### Large objects in .NET

An object of 85,000 bytes or more (for example, `byte[85000]`) goes to the LOH. The LOH is collected only with generation 2 and is not compacted by default, so frequent large temporary arrays cause full collections and fragmentation. The fix is pools (`ArrayPool<T>`) and buffer reuse. More in the [C# module on memory](../../../csharp/modules/12-memory-and-gc/overview.en.md).

## Trade-offs and alternatives

| Approach | Pros | Cons | Where |
|---|---|---|---|
| Manual management | no pauses or overhead | memory bugs: use-after-free, leaks | C, C++ without smart pointers |
| Ownership and borrowing | safety without a collector | steep learning curve, cycles are awkward | Rust |
| Reference counting | deterministic freeing | cycles, the cost of counts | Swift, CPython, `shared_ptr` |
| Tracing GC | simple for the programmer, cycles are no problem | pauses, more memory | .NET, JVM, Go, V8 |
| Arenas (regions) | freeing a whole arena in one operation | objects live until the arena ends | compilers, whole-request processing |

## Interview questions

1. **How does reference counting differ from tracing collection?** <details><summary>Answer</summary>Reference counting frees an object as soon as its count hits zero, but it cannot see cycles and has to update the count on every assignment. A tracing collector finds what is reachable from the roots and collects cycles, but frees memory only during a collection.</details>
2. **What are garbage-collection roots?** <details><summary>Answer</summary>References available to the program without dereferencing other objects: local variables in stack frames, registers, global and static variables, handles passed to unmanaged code.</details>
3. **Why is a copying collector fast when there is a lot of garbage?** <details><summary>Answer</summary>It touches only live objects and does not even look at dead ones. Its cost is proportional to the amount of live data.</details>
4. **What is a generational collector based on?** <details><summary>Answer</summary>The generational hypothesis: most objects die young. The young generation is small and collected often and cheaply, and survivors are promoted to the old one.</details>
5. **What is a write barrier for?** <details><summary>Answer</summary>In a generational collector it records old → young references so that a minor collection accounts for them. In an incremental or concurrent one it preserves the tri-color invariant when the program changes references during marking.</details>
6. **What is tri-color marking, and what is its invariant?** <details><summary>Answer</summary>White means not found, gray means found but not scanned, black means scanned. The invariant: a black object does not point to a white one. Otherwise a white object may be collected by mistake.</details>
7. **How does CPython find cycles?** <details><summary>Answer</summary>For the containers in the generation being collected, it copies their reference counts and subtracts the references from inside the generation. Objects with a nonzero remainder are reachable from outside. Everything reachable from them is alive; the rest is garbage.</details>
8. **Why is the order of finalizers in a cycle undefined?** <details><summary>Answer</summary>A cycle has no "first" object: each references another. Any order calls some finalizer that sees an already finalized neighbor.</details>
9. **What is a safepoint?** <details><summary>Answer</summary>A place in the code where a thread can stop for a collection and where the compiler knows the location of every reference (a stack map): calls, loop back edges, allocations.</details>
10. **How does a conservative collector differ from a precise one?** <details><summary>Answer</summary>A conservative collector treats any word that looks like a heap address as a pointer. It needs no compiler support, but it cannot move objects and sometimes retains garbage. A precise collector knows slot types from stack maps.</details>
11. **Can a garbage-collected language leak memory?** <details><summary>Answer</summary>Yes: the collector frees what is unreachable, not what is unneeded. Unbounded caches, event handlers never unsubscribed, and objects captured by closures remain reachable.</details>
12. **Why call `gc.freeze()` before `fork()`?** <details><summary>Answer</summary>The collector writes to object headers and thereby breaks copy-on-write page sharing between the parent and the children. The collector does not scan frozen objects, so the pages stay shared.</details>
13. **Trick question: does `del x` in CPython guarantee a call to `__del__`?** <details><summary>Answer</summary>No. `del` removes one name. The finalizer runs only if that was the last reference; if the object is in a cycle, only when cycles are collected; at process exit it may not run at all.</details>
14. **Why do ZGC and Shenandoah achieve short pauses on huge heaps?** <details><summary>Answer</summary>Marking and relocation run concurrently with the program, and load barriers ensure correctness. Only short operations, such as scanning the roots, remain in the pause.</details>

## Cheat sheet

- What is reachable from the roots is alive.
- RC: immediate, but no cycles. Tracing: cycles are no problem, but there are pauses.
- Copying: cost ~ live data, compaction for free, half the memory idle.
- Generations: frequent minor collections, a write barrier for old → young references.
- Tri-color invariant: black never points to white. Dijkstra or Yuasa barriers maintain it.
- CPython 3.14: RC + 3 generations, threshold `(2000, 10, 10)`, `gc.freeze()`, `weakref`.
- .NET: the LOH from 85,000 bytes. JVM: G1 by default. Go: non-moving, `GOGC`, `GOMEMLIMIT`.

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [Code generation](../08-code-generation/expert.en.md) — the back end inserts stack maps and barriers
- [JIT compilation](../10-jit/overview.en.md) — the JIT and the collector live in the same runtime
- [C#: memory and GC](../../../csharp/modules/12-memory-and-gc/overview.en.md), [Go: memory and GC](../../../golang/modules/15-memory-and-gc/overview.en.md), [Rust: smart pointers](../../../rust/modules/11-smart-pointers/overview.en.md)

## Sources

- [CPython: Garbage collector design (InternalDocs)](https://github.com/python/cpython/blob/main/InternalDocs/garbage_collector.md)
- [PEP 442 – Safe object finalization](https://peps.python.org/pep-0442/)
- [Microsoft: Fundamentals of garbage collection](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/fundamentals)
- [Microsoft: The large object heap on Windows systems](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/large-object-heap)
- [Go: A Guide to the Go Garbage Collector](https://go.dev/doc/gc-guide)
- [JEP 474: ZGC: Generational Mode by Default](https://openjdk.org/jeps/474)
- [JEP 490: ZGC: Remove the Non-Generational Mode](https://openjdk.org/jeps/490)
- [V8: Trash talk: the Orinoco garbage collector](https://v8.dev/blog/trash-talk)
- [Dijkstra et al. On-the-fly garbage collection: an exercise in cooperation (CACM, 1978)](https://dl.acm.org/doi/10.1145/359642.359655)
