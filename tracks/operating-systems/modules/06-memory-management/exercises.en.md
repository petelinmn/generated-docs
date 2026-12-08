---
title: "Exercises: memory management"
lang: en
track: operating-systems
kind: module
doc: exercises
slug: 06-memory-management
part: 2
tags: [computer-science, operating-systems, memory-allocator, fragmentation, segmentation, memory-leak]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: memory management

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Segment translation

**Task:** translate (segment, offset) with a limit check.

**Expected result:**

```text
1010 segmentation fault
```

<details><summary>Hint</summary>

The offset must be below the limit.

</details>

<details><summary>Solution</summary>

```python
def segment_translate(table, segment, offset):
    base, limit = table[segment]
    if offset >= limit:
        return "segmentation fault"
    return base + offset

table = {0: (1000, 400), 1: (5000, 100)}
print(segment_translate(table, 0, 10), segment_translate(table, 1, 100))
```

```text
1010 segmentation fault
```

Hence the name segmentation fault.

</details>

## 2. 🟡 Page waste

**Task:** compute internal fragmentation for two page sizes.

**Expected result:**

```text
7287 6282359
```

<details><summary>Hint</summary>

`-size % page` is the gap to a full page.

</details>

<details><summary>Solution</summary>

```python
def waste(sizes, page=4096):
    return sum(-size % page for size in sizes)

print(waste([1, 4096, 5000]), waste([1, 4096, 5000], page=2 * 1024 * 1024))
```

```text
7287 6282359
```

Huge pages are wasteful for small regions.

</details>

## 3. 🔴 Free list

**Task:** implement allocation and release with coalescing on both sides.

**Expected result:**

```text
{0: 100}
```

<details><summary>Hint</summary>

Check the block to the right and to the left.

</details>

<details><summary>Solution</summary>

```python
class FreeList:
    def __init__(self, size):
        self.holes, self.used = {0: size}, {}

    def alloc(self, n):
        for start, length in sorted(self.holes.items()):
            if length >= n:
                del self.holes[start]
                if length > n:
                    self.holes[start + n] = length - n
                self.used[start] = n
                return start

    def free(self, start):
        size = self.used.pop(start)
        if start + size in self.holes:
            size += self.holes.pop(start + size)
        for s, length in list(self.holes.items()):
            if s + length == start:
                start, size = s, size + length
                del self.holes[s]
        self.holes[start] = size

f = FreeList(100)
a, b, c = f.alloc(30), f.alloc(30), f.alloc(40)
f.free(a); f.free(c); f.free(b)
print(f.holes)
```

```text
{0: 100}
```

After releasing everything one large block remains.

</details>
