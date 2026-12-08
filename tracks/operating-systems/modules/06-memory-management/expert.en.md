---
title: "Memory management: expert"
lang: en
track: operating-systems
kind: module
doc: expert
slug: 06-memory-management
part: 2
tags: [computer-science, operating-systems, memory-allocator, fragmentation, segmentation, memory-leak]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Memory management: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Two levels.** The kernel hands out pages (Linux uses a buddy system with slab allocators on top for kernel objects). The library `malloc` obtains memory via `brk`/`mmap` and subdivides it.

**CPython** serves small objects (up to 512 bytes) with its own pymalloc allocator of arenas and pools; the free-threaded build uses mimalloc.

```python
import sys

items, sizes = [], set()
for i in range(100):
    items.append(i)
    sizes.add(sys.getsizeof(items))
print(len(sizes) < 20)               # capacity grows in steps, not on every append
```

```text
True
```

## Reference

| Allocator | Allocation | Release | Fragmentation | Use |
|---|---|---|---|---|
| arena | bump | all at once | none inside | requests, compilers |
| slab / pool | `O(1)` | `O(1)` | internal | equal objects |
| buddy | `O(log n)` | merging | internal up to ~50% | kernel pages |
| free list | search | coalescing | external | general purpose |

| Memory error | Meaning | Tool |
|---|---|---|
| leak | never released | heap profiler |
| use-after-free | access after release | AddressSanitizer |
| double free | released twice | AddressSanitizer |
| overflow | out of bounds | ASan, bounds checks |

## Gotchas

### A reference cycle

```python
import gc, weakref

class Node:
    pass

a, b = Node(), Node()
a.other, b.other = b, a              # a reference cycle
probe = weakref.ref(a)
gc.disable()
del a, b
print(probe() is not None)           # reference counting alone cannot free it
gc.collect()
print(probe() is None)
gc.enable()
```

```text
True
True
```

### A logical leak

```python
registry = []

def handle(request):
    registry.append(request * 1000)      # still reachable: no collector will free it
    return len(registry)

for _ in range(100):
    handle("x")
print(len(registry))
```

```text
100
```

### Double free

```python
free_list = [1, 2, 3]

def release(block):
    free_list.append(block)

release(9)
release(9)                                      # double free
print(free_list.pop(), free_list.pop())         # two owners get the same block
```

```text
9 9
```

### Objects larger than data

```python
import sys

print(sys.getsizeof(0) > 8, sys.getsizeof([]) >= 40, sys.getsizeof((1, 2)) < sys.getsizeof([1, 2]))
```

```text
True True True
```

## Trade-offs and alternatives

- **Speed or memory:** pools and arenas spend slack for speed.
- **GC or manual management:** convenience and safety versus pauses and memory use.
- **Custom allocator:** a gain at a bottleneck at the price of complexity and risk.

## Interview questions

**1. External vs internal fragmentation?**

<details><summary>Answer</summary>

External is between blocks, internal inside an allocated one.

</details>

**2. First fit or best fit?**

<details><summary>Answer</summary>

First is faster; best leaves tiny useless remainders.

</details>

**3. Why the buddy system?**

<details><summary>Answer</summary>

Fast splitting and merging.

</details>

**4. What is a slab?**

<details><summary>Answer</summary>

A cache of objects of one size.

</details>

**5. Why does process memory not shrink after deleting objects?**

<details><summary>Answer</summary>

The allocator keeps arenas, and live objects prevent returning pages.

</details>

**6. How does CPython free memory?**

<details><summary>Answer</summary>

By reference counting plus a cycle collector.

</details>

**7. What is a weak reference?**

<details><summary>Answer</summary>

A reference that does not keep the object alive.

</details>

**8. Stack vs heap?**

<details><summary>Answer</summary>

The stack holds call frames released automatically, the heap objects of arbitrary lifetime.

</details>

**9. What is segmentation?**

<details><summary>Answer</summary>

Division into variable-length regions with base and limit.

</details>

**10. What is the OOM killer?**

<details><summary>Answer</summary>

A Linux mechanism that kills a process when memory is exhausted.

</details>

## Cheat sheet

| Symptom | Tool |
|---|---|
| Python memory growth | `tracemalloc`, `gc` |
| crashes in C/C++ | ASan |
| unclear who uses memory | `ps`, `smem` |

## Related materials

- [Python structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Python: Memory Management](https://docs.python.org/3/c-api/memory.html)
- [Python: gc](https://docs.python.org/3/library/gc.html)
- [Clang: AddressSanitizer](https://clang.llvm.org/docs/AddressSanitizer.html)
