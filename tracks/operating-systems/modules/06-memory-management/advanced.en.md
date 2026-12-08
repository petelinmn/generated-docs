---
title: "Memory management: advanced"
lang: en
track: operating-systems
kind: module
doc: advanced
slug: 06-memory-management
part: 2
tags: [computer-science, operating-systems, memory-allocator, fragmentation, segmentation, memory-leak]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Memory management: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Arena

Allocation is a pointer bump, release is all at once. Ideal for per-request or per-frame data.

```python
class Arena:
    def __init__(self, size):
        self.size, self.top = size, 0

    def alloc(self, n, align=8):
        start = (self.top + align - 1) // align * align
        if start + n > self.size:
            raise MemoryError
        self.top = start + n
        return start

    def reset(self):
        self.top = 0                    # free everything at once

a = Arena(64)
print(a.alloc(3), a.alloc(8), a.alloc(1), a.top)
a.reset()
print(a.alloc(8))
```

```text
0 8 16 17
0
```

## Slab

A pool of equal slots: no external fragmentation inside the pool.

```python
class Slab:
    def __init__(self, object_size, count):
        self.free = [i * object_size for i in range(count)]     # fixed-size slots

    def alloc(self):
        return self.free.pop()

    def release(self, address):
        self.free.append(address)

s = Slab(32, 4)
a, b = s.alloc(), s.alloc()
s.release(a)
print(a, b, s.alloc())
```

```text
96 64 96
```

## Buddy system

Blocks are powers of two; the buddy address is an XOR, so merging is fast.

```python
def buddy_size(request, minimum=16):
    size = minimum
    while size < request:
        size *= 2
    return size

def buddy_of(offset, size):
    return offset ^ size

for request in (20, 100, 129):
    print(request, buddy_size(request), buddy_size(request) - request)
print(buddy_of(0, 64), buddy_of(64, 64), buddy_of(128, 64))
```

```text
20 32 12
100 128 28
129 256 127
64 0 192
```

## Segmentation and paging

Segments have variable length and fragment physical memory; pages are fixed and waste only the tail of the last one.

## Best practices

- Reuse objects on hot paths after measuring.
- Bound cache sizes.
- Watch the RSS trend.

## Common mistakes

- ❌ A cache without eviction → ✅ a bounded LRU.
- ❌ Double free or use after free → ✅ ownership and tools such as ASan.

## Comparison with other tracks

[Rust](../../../rust/overview.en.md) checks ownership at compile time, C# and Python rely on garbage collection.

## Related materials

- Next: [expert theory](expert.en.md)
- [Caches and data layout](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md)

## Sources

- [Linux kernel: Memory Allocation Guide](https://docs.kernel.org/core-api/memory-allocation.html)
- [Python: weakref](https://docs.python.org/3/library/weakref.html)
