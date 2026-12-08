---
title: "Heaps and priority queues: advanced"
lang: en
track: algorithms
kind: module
doc: advanced
slug: 07-heaps-and-priority-queues
part: 2
tags: [computer-science, data-structures, heap, priority-queue]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Heaps and priority queues: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Top-k in O(n log k)

Keep a heap of the `k` best; the worst of them is on top and gets evicted. Only `O(k)` memory is needed.

```python
import heapq

def largest(stream, k):
    heap = []                            # min-heap of the k best seen so far
    for x in stream:
        if len(heap) < k:
            heapq.heappush(heap, x)
        elif x > heap[0]:
            heapq.heapreplace(heap, x)
    return sorted(heap, reverse=True)

print(largest(iter([12, 5, 40, 7, 33, 2, 19]), 3))
print(heapq.nlargest(3, [12, 5, 40, 7, 33, 2, 19]))
```

```text
[40, 33, 19]
[40, 33, 19]
```

## Merging sorted streams

`heapq.merge` is lazy: the heap holds one element per source, complexity `O(n log k)`.

```python
import heapq

logs = [[1, 4, 9], [2, 3, 10], [5, 6]]
print(list(heapq.merge(*logs)))
```

```text
[1, 2, 3, 4, 5, 6, 9, 10]
```

## Stream median

The lower half is in a max-heap, the upper in a min-heap; sizes differ by at most one.

```python
import heapq

class Median:
    def __init__(self):
        self.low, self.high = [], []     # max-heap of the lower half, min-heap of the upper

    def add(self, x):
        heapq.heappush_max(self.low, x)
        heapq.heappush(self.high, heapq.heappop_max(self.low))
        if len(self.high) > len(self.low):
            heapq.heappush_max(self.low, heapq.heappop(self.high))

    def value(self):
        if len(self.low) > len(self.high):
            return self.low[0]
        return (self.low[0] + self.high[0]) / 2

m = Median()
out = []
for x in [5, 2, 8, 1, 9]:
    m.add(x)
    out.append(m.value())
print(out)
```

```text
[5, 3.5, 5, 3.5, 5]
```

## Changing a priority

`heapq` cannot find an element. The usual technique is lazy deletion.

```python
import heapq

heap, current = [], {}

def schedule(job, time):
    current[job] = time
    heapq.heappush(heap, (time, job))     # the old entry stays in the heap

def pop():
    while heap:
        time, job = heapq.heappop(heap)
        if current.get(job) == time:      # skip stale entries
            del current[job]
            return job, time

schedule("a", 10)
schedule("b", 20)
schedule("a", 30)
print(pop(), pop(), pop())
```

```text
('b', 20) ('a', 30) None
```

## Best practices

- For `k` close to `n`, `sorted` is simpler; for `k = 1` use `min` and `max`.
- Turn an existing dataset into a heap with `heapify`, not by pushing one by one.
- Between threads use `queue.PriorityQueue`, inside asyncio `asyncio.PriorityQueue`.

## Common mistakes

- ❌ With lazy deletion the heap grows without bound → ✅ rebuild when more than half is stale.
- ❌ A heap of all elements for a top-10 → ✅ a heap of size 10.

## Comparison with other tracks

.NET has `PriorityQueue<TElement, TPriority>`: a min-heap in which the order of equal priorities is not guaranteed.

## Related materials

- Next: [expert theory](expert.en.md)
- [Shortest paths](../09-shortest-paths-and-mst/overview.en.md)

## Sources

- [Python: heapq](https://docs.python.org/3/library/heapq.html)
- [Python: queue.PriorityQueue](https://docs.python.org/3/library/queue.html#queue.PriorityQueue)
- [.NET: `PriorityQueue<TElement,TPriority>`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.priorityqueue-2)
