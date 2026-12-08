---
title: "Stacks, queues and hash tables: advanced"
lang: en
track: algorithms
kind: module
doc: advanced
slug: 03-stacks-queues-hash-tables
part: 1
tags: [computer-science, data-structures, stack, queue, hash-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Stacks, queues and hash tables: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Monotonic stack

A stack whose values only decrease (or increase). It finds the "next greater element" in `O(n)`: every index is pushed and popped at most once.

```python
def next_greater(a):
    result, stack = [None] * len(a), []     # stack holds indexes
    for i, x in enumerate(a):
        while stack and a[stack[-1]] < x:
            result[stack.pop()] = x
        stack.append(i)
    return result

print(next_greater([2, 1, 3, 2, 4]))
```

```text
[3, 3, 4, 4, None]
```

## Sliding window maximum

A monotonic deque: the window maximum is at the front, expired indexes leave on the left, useless smaller ones on the right.

```python
from collections import deque

def window_max(a, k):
    d, result = deque(), []
    for i, x in enumerate(a):
        while d and a[d[-1]] <= x:
            d.pop()
        d.append(i)
        if d[0] <= i - k:
            d.popleft()
        if i >= k - 1:
            result.append(a[d[0]])
    return result

print(window_max([1, 3, -1, -3, 5, 3, 6, 7], 3))
```

```text
[3, 3, 5, 5, 6, 7]
```

## Collisions

| Method | Idea | Features |
|---|---|---|
| chaining | each slot holds a list of pairs | easy deletion, extra references |
| open addressing | look for another free slot | better locality, deletion needs markers |

A minimal table with chaining:

```python
class HashMap:
    def __init__(self):
        self.buckets, self.size = [[] for _ in range(8)], 0

    def _bucket(self, key):
        return self.buckets[hash(key) % len(self.buckets)]

    def put(self, key, value):
        bucket = self._bucket(key)
        for pair in bucket:
            if pair[0] == key:
                pair[1] = value
                return
        bucket.append([key, value])
        self.size += 1
        if self.size > len(self.buckets) * 0.75:
            self._grow()

    def get(self, key, default=None):
        for k, v in self._bucket(key):
            if k == key:
                return v
        return default

    def _grow(self):
        pairs = [p for bucket in self.buckets for p in bucket]
        self.buckets = [[] for _ in range(len(self.buckets) * 2)]
        for key, value in pairs:
            self._bucket(key).append([key, value])

m = HashMap()
for i in range(20):
    m.put(f"k{i}", i)
print(m.get("k7"), m.get("zzz"), m.size, len(m.buckets))
```

```text
7 None 20 32
```

The **load factor** is the number of elements divided by the number of slots. Resizing costs `O(n)` but happens rarely.

## Custom keys

An object works as a key if `a == b` implies `hash(a) == hash(b)` and the hash does not change while the object is in the table.

```python
from dataclasses import dataclass

@dataclass(frozen=True)
class Point:
    x: int
    y: int

visited = {Point(1, 2)}
print(Point(1, 2) in visited)
```

```text
True
```

## Best practices

- `defaultdict` and `Counter` instead of manual initialization.
- Keys are immutable objects.
- For a bounded cache use `functools.lru_cache`.

## Common mistakes

- ❌ Changing a dictionary while iterating over it → ✅ iterate over `list(d)`.
- ❌ Relying on `set` iteration order → ✅ sort when order matters.
- ❌ Overriding `__eq__` and forgetting `__hash__` → ✅ Python makes the object unhashable; define both.

## Comparison with other tracks

In C# these are `Stack<T>`, `Queue<T>`, `Dictionary<TKey, TValue>`, `HashSet<T>`. The requirement is the same: `Equals` and `GetHashCode` must agree.

## Related materials

- Next: [expert theory](expert.en.md)
- [C# collections](../../../csharp/modules/06-collections-and-generics/overview.en.md)

## Sources

- [Python: collections](https://docs.python.org/3/library/collections.html)
- [Python: `object.__hash__`](https://docs.python.org/3/reference/datamodel.html#object.__hash__)
