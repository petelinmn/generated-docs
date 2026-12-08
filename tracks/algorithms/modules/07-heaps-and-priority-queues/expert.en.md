---
title: "Heaps and priority queues: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 07-heaps-and-priority-queues
part: 2
tags: [computer-science, data-structures, heap, priority-queue]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Heaps and priority queues: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Insertion puts the element at the end and **sifts it up** to the root; removing the minimum moves the last element to the root and **sifts it down**. Both walk at most the height of the tree, `log n`.

```python
def sift_down(a, i):
    while (child := 2 * i + 1) < len(a):
        if child + 1 < len(a) and a[child + 1] < a[child]:
            child += 1
        if a[i] <= a[child]:
            return
        a[i], a[child] = a[child], a[i]
        i = child

def build(a):
    for i in reversed(range(len(a) // 2)):
        sift_down(a, i)
    return a

print(build([9, 4, 7, 1, 8, 2]))
```

```text
[1, 4, 2, 9, 8, 7]
```

Why `heapify` is linear: sifting down starts at the lower levels, where there are many nodes with almost nowhere to go. The total work tends to `n`:

```python
def build_cost(height):
    # nodes at depth d can move down at most (height - d) levels
    return sum(2**d * (height - d) for d in range(height + 1))

for h in (10, 20):
    n = 2 ** (h + 1) - 1
    print(n, build_cost(h), round(build_cost(h) / n, 3))
```

```text
2047 2036 0.995
2097151 2097130 1.0
```

## Reference

| Operation | `heapq` | Complexity |
|---|---|---|
| minimum | `heap[0]` | `O(1)` |
| insert | `heappush` | `O(log n)` |
| extract | `heappop` | `O(log n)` |
| push then pop | `heappushpop` | `O(log n)` |
| replace the top | `heapreplace` | `O(log n)` |
| build | `heapify` | `O(n)` |
| merge streams | `merge` | `O(n log k)` |
| find arbitrary | — | `O(n)` |

`heappushpop` adds first and then extracts; `heapreplace` does the reverse and so may return an element larger than the one added. `_max` variants exist for `heapify`, `heappush`, `heappop`, `heappushpop`, `heapreplace`.

## Gotchas

### A heap may look sorted

```python
import heapq

heap = []
for x in [3, 1, 2, 0]:
    heapq.heappush(heap, x)
print(heap, heap == sorted(heap))
```

```text
[0, 1, 2, 3] True
```

On a small example this is a coincidence. In general:

```python
import heapq

data = [1, 5, 2, 9, 6, 3]
heapq.heapify(data)
print(data == sorted(data), data[0] == min(data))
```

```text
False True
```

### Equal priorities compare the values

```python
import heapq

class Job:
    pass

heap = []
heapq.heappush(heap, (1, Job()))
try:
    heapq.heappush(heap, (1, Job()))
except TypeError:
    print("TypeError: jobs are not comparable")
```

```text
TypeError: jobs are not comparable
```

### A counter makes the order stable

```python
import heapq
from itertools import count

order, heap = count(), []
for name in ("first", "second", "third"):
    heapq.heappush(heap, (1, next(order), {"name": name}))
print([heapq.heappop(heap)[2]["name"] for _ in range(3)])
```

```text
['first', 'second', 'third']
```

### Mutating an element in place

```python
import heapq

heap = [[1, "a"], [5, "b"], [9, "c"]]
heap[2][0] = 0                            # changing a priority in place breaks the invariant
print(heapq.heappop(heap))
heap_fixed = [[1, "a"], [5, "b"], [9, "c"]]
heap_fixed[2][0] = 0
heapq.heapify(heap_fixed)
print(heapq.heappop(heap_fixed))
```

```text
[1, 'a']
[0, 'c']
```

## Trade-offs and alternatives

- **Heap or a sorted structure:** a heap is simpler and more compact, a search tree also gives lookup and ranges.
- **d-ary heap:** lower height and better locality, but choosing the smallest child costs more.
- **Fibonacci heap:** amortized `O(1)` decrease-key, but loses in practice because of constants.

## Interview questions

**1. How does a heap differ from a search tree?**

<details><summary>Answer</summary>

Order exists only between parent and children; the left and right child are not ordered relative to each other.

</details>

**2. Why is `heapify` `O(n)` while `n` pushes are `O(n log n)`?**

<details><summary>Answer</summary>

Sifting down is cheap for the numerous lower nodes; sifting up is expensive for them.

</details>

**3. How do you find the k largest of a billion numbers?**

<details><summary>Answer</summary>

A min-heap of size `k`: `O(n log k)` time and `O(k)` memory.

</details>

**4. Where is the second smallest element in a min-heap?**

<details><summary>Answer</summary>

Among the root's children: `heap[1]` or `heap[2]`.

</details>

**5. How much does finding the maximum in a min-heap cost?**

<details><summary>Answer</summary>

`O(n)`: it is somewhere among the leaves.

</details>

**6. Is heapsort stable?**

<details><summary>Answer</summary>

No.

</details>

**7. How do you implement changing a priority?**

<details><summary>Answer</summary>

With lazy deletion, or by tracking element positions and sifting.

</details>

**8. How do you merge k sorted files?**

<details><summary>Answer</summary>

A heap of the first element of each; extract the minimum and take the next from the same file.

</details>

**9. What does `heappop` of an empty list return?**

<details><summary>Answer</summary>

Nothing: it raises `IndexError`.

</details>

**10. Why is a heap faster than a tree in practice?**

<details><summary>Answer</summary>

A contiguous array: no nodes and pointers, better caching.

</details>

## Cheat sheet

| Task | Technique |
|---|---|
| priority queue | `(priority, counter, item)` |
| top-k largest | min-heap of size `k` |
| median | two heaps |
| merge | `heapq.merge` |
| change priority | new entry + skip the old |

## Related materials

- [Sorting](../05-sorting/overview.en.md)
- [Complexity analysis](../01-complexity-analysis/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Python: heapq](https://docs.python.org/3/library/heapq.html)
- [cp-algorithms: Heap-based Dijkstra](https://cp-algorithms.com/graph/dijkstra_sparse.html)
