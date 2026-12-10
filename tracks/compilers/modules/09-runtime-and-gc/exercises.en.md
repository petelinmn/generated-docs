---
title: "Runtime and Garbage Collection: Exercises"
lang: en
track: compilers
kind: module
doc: exercises
slug: 09-runtime-and-gc
part: 3
tags: [runtime, garbage-collection, reference-counting, mark-and-sweep, copying-gc, generational-gc, write-barrier, tri-color-marking, weak-reference]
versions: "Python 3.12+ (examples run on CPython 3.14.11)"
status: draft
updated: 2026-12-10
---

# Runtime and Garbage Collection: Exercises

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [quiz](quiz.en.md) · **4. Exercises**

Exercises 3 and 5 use `copying_collect` from [advanced theory](advanced.en.md#copying-collector) and `IncrementalMarker` from [expert theory](expert.en.md#tri-color-marking).

## Exercise 1 🟢. Cascading frees

Write a reference-counted heap: `new(name, *children)`, `incref`, `decref`. When a count drops to zero, the object is freed and its children's counts are decremented. Build the chain `a → b → c`, hold `a` in a local variable and release it. In which order are the objects freed?

<details>
<summary>Hint</summary>

`decref` recursively calls `decref` for the children of a freed object.

</details>

<details>
<summary>Solution</summary>

```python
class RcHeap:
    """Reference counting with cascading frees."""
    def __init__(self):
        self.refs, self.count, self.freed = {}, {}, []

    def new(self, name, *children):
        self.refs[name], self.count[name] = list(children), 0
        for child in children:
            self.count[child] += 1
        return name

    def incref(self, name):
        self.count[name] += 1

    def decref(self, name):
        self.count[name] -= 1
        if self.count[name] == 0:
            self.freed.append(name)
            for child in self.refs.pop(name):         # freeing an object releases what it held
                self.decref(child)


h = RcHeap()
h.new("c")
h.new("b", "c")
h.new("a", "b")
h.incref("a")                                         # a local variable holds a
h.decref("a")                                         # the variable goes out of scope
print(h.freed)
```

```text
['a', 'b', 'c']
```

Freeing one object freed the whole chain. On a long linked list the recursion would overflow the stack and the pause would get long. That is why reference-counting implementations defer freeing (CPython uses a "trashcan" for deep structures).

</details>

## Exercise 2 🟢. Retained memory

Write `retained(objects, roots, removed)`: which objects become garbage if the root `removed` stops being a root. Test it on a graph where `session` and `config` both reference a shared `user`.

<details>
<summary>Hint</summary>

The difference of two reachability sets: from all roots and from the roots without `removed`.

</details>

<details>
<summary>Solution</summary>

```python
def retained(objects, roots, removed):
    """Names that become garbage if `removed` is dropped from the roots."""
    def reachable(start):
        seen, stack = set(), list(start)
        while stack:
            obj = stack.pop()
            if obj not in seen:
                seen.add(obj)
                stack.extend(objects[obj])
        return seen
    return sorted(reachable(roots) - reachable(set(roots) - {removed}))


objects = {"session": ["user", "cart"], "user": ["avatar"], "cart": ["item1", "item2"],
           "config": ["user"], "avatar": [], "item1": [], "item2": []}
print(retained(objects, {"session", "config"}, "session"))
print(retained(objects, {"session", "config"}, "config"))
```

```text
['cart', 'item1', 'item2', 'session']
['config']
```

`user` and `avatar` are freed in neither case: the other root holds them. Memory profilers call this the **retained size**: how much memory comes back if the object is removed. It is often much smaller than everything the object can reach.

</details>

## Exercise 3 🟡. Copy order and locality

Write `copying_collect_dfs`: a copying collector that places children right after their parent (depth-first). Compare the layout of a tree with Cheney's BFS version.

<details>
<summary>Hint</summary>

First reserve a slot for the object in the new area, then copy its fields recursively.

</details>

<details>
<summary>Solution</summary>

```python
def copying_collect_dfs(from_space, roots):
    to_space, forward = [], {}

    def copy(addr):
        if addr in forward:
            return forward[addr]
        forward[addr] = len(to_space)
        to_space.append(None)
        name, fields = from_space[addr]
        new_fields = []
        to_space[forward[addr]] = (name, new_fields)
        for field in fields:                          # children right after the parent: depth-first
            new_fields.append(copy(field))
        return forward[addr]

    return to_space, [copy(r) for r in roots]


tree = [("root", [1, 2]), ("left", [3]), ("right", [4]), ("left.child", []), ("right.child", [])]
print([name for name, _ in copying_collect(tree, [0])[0]])
print([name for name, _ in copying_collect_dfs(tree, [0])[0]])
```

```text
['root', 'left', 'right', 'left.child', 'right.child']
['root', 'left', 'left.child', 'right', 'right.child']
```

With depth-first order `left.child` sits next to `left`: a program that descends the tree hits the same cache line more often. The price is recursion or an explicit stack, while Cheney needs no extra memory. Real collectors use hybrids, such as hierarchical copy order.

</details>

## Exercise 4 🟡. A cache that does not keep objects alive

Compare a plain dictionary and `weakref.WeakValueDictionary` as a cache for objects that nobody else owns. How many entries remain in each?

<details>
<summary>Solution</summary>

```python
import weakref


class Report:
    def __init__(self, name):
        self.name = name


strong_cache, weak_cache = {}, weakref.WeakValueDictionary()
for i in range(3):
    strong_cache[f"s{i}"] = Report(f"s{i}")          # the dict is the only owner
    weak_cache[f"w{i}"] = Report(f"w{i}")            # nobody owns these
print(len(strong_cache), len(weak_cache))
```

```text
3 0
```

A plain dictionary keeps the objects alive itself: without a size limit, that is a leak. A weak cache keeps nothing alive: an entry lives while someone else uses the object. So a weak cache suits "canonical" objects that are used somewhere anyway, but not a cache of computed results: that needs a bounded LRU (`functools.lru_cache(maxsize=...)`).

</details>

## Exercise 5 🔴. A deletion barrier

Add a Yuasa barrier to `IncrementalMarker`: when a reference `obj → target` is deleted, the old target is colored gray. Repeat the scenario from [expert theory](expert.en.md#tri-color-marking) where the store `A.f = C` goes **without** an insertion barrier. Does `C` survive?

<details>
<summary>Solution</summary>

```python
class SnapshotMarker(IncrementalMarker):
    """Yuasa deletion barrier: shade the old target when a pointer is overwritten."""
    def delete(self, obj, target):
        self.objects[obj].remove(target)
        self.shade(target)


objects = {"A": ["B"], "B": ["C"], "C": []}
gc_run = SnapshotMarker(objects, roots=["A"], barrier=False)
gc_run.step()
gc_run.objects["A"].append("C")                       # the store itself has no barrier
gc_run.delete("B", "C")                               # the deletion barrier keeps C alive
print(gc_run.finish(), gc_run.color)
```

```text
[] {'A': 'black', 'B': 'black', 'C': 'black'}
```

`C` survived: the deletion barrier keeps everything that was reachable at the start of marking (snapshot-at-the-beginning). The flip side: an object that became garbage during marking survives until the next cycle ("floating garbage").

</details>
