---
title: "Arrays and linked lists: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 02-arrays-and-linked-lists
part: 1
tags: [computer-science, data-structures, array, linked-list, two-pointers]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Arrays and linked lists: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A CPython `list` object is a header with a length and a pointer to an array of pointers. The values live elsewhere, so a list of numbers takes far more than "element count × 8 bytes". The `array` module stores values of one type side by side.

```python
import sys
from array import array

numbers = list(range(1000))
packed = array("q", numbers)          # signed 64-bit integers
print(packed.itemsize)
print(sys.getsizeof(packed) < sys.getsizeof(numbers) + sum(map(sys.getsizeof, numbers)))
```

```text
8
True
```

`collections.deque` is a doubly linked list of blocks: both ends work in `O(1)`, while index access in the middle costs `O(n)`.

## Reference

### `list` operations

| Operation | Complexity | Note |
|---|---|---|
| `a[i]`, `a[i] = x` | `O(1)` | a negative index counts from the end |
| `a.append(x)`, `a.pop()` | `O(1)` amortized | |
| `a.insert(i, x)`, `a.pop(i)`, `del a[i]` | `O(n − i)` | the tail shifts |
| `a.remove(x)` | `O(n)` | removes the first occurrence |
| `a.extend(b)` | `O(len(b))` amortized | |
| `a[i:j]` | `O(j − i)` | shallow copy |
| `a.reverse()` | `O(n)` | in place |
| `a.sort()` | `O(n log n)` | stable, in place, returns `None` |

### `deque` operations

| Operation | Complexity |
|---|---|
| `append`, `appendleft`, `pop`, `popleft` | `O(1)` |
| `d[i]` in the middle | `O(n)` |
| `rotate(k)` | `O(k)` |
| `deque(maxlen=n)` | on overflow drops from the opposite end |

### List variants

| Variant | Feature |
|---|---|
| singly linked | least memory |
| doubly linked | node removal in `O(1)` |
| circular | the tail refers to the head |
| with sentinel nodes | no `None` checks |
| skip list | search in `O(log n)` on average |

## Gotchas

### Multiplying a nested list

```python
grid = [[0] * 3] * 2
grid[0][0] = 1
print(grid)

grid = [[0] * 3 for _ in range(2)]
grid[0][0] = 1
print(grid)
```

```text
[[1, 0, 0], [1, 0, 0]]
[[1, 0, 0], [0, 0, 0]]
```

`* 2` copies a reference to the same inner list.

### Removing during iteration

```python
a = [1, 2, 2, 3]
for x in a:
    if x == 2:
        a.remove(x)
print(a)
```

```text
[1, 2, 3]
```

After the removal elements shifted and the iterator skipped the second two.

### A slice is a shallow copy

```python
rows = [[1], [2]]
copy = rows[:]
copy[0].append(9)
copy.append([3])
print(rows)
```

```text
[[1, 9], [2]]
```

### `maxlen` loses data silently

```python
from collections import deque

d = deque([1, 2, 3], maxlen=3)
d.append(4)
print(list(d))
d.appendleft(0)
print(list(d))
```

```text
[2, 3, 4]
[0, 2, 3]
```

## Trade-offs and alternatives

| You need | Use |
|---|---|
| index access | `list` |
| both ends | `deque` |
| compact numbers | `array`, NumPy |
| order + fast insertion and search | [a balanced tree](../06-trees/overview.en.md) |
| removal by key from the middle of an order | hash table + doubly linked list (`OrderedDict`) |

## Interview questions

**1. Why does array element access cost `O(1)`?**

<details><summary>Answer</summary>

The address is computed arithmetically: start plus index times cell size.

</details>

**2. When is a linked list better than an array?**

<details><summary>Answer</summary>

When you already hold node references and often insert, cut out or splice pieces.

</details>

**3. How do you reverse a singly linked list without extra memory?**

<details><summary>Answer</summary>

Walk the list and redirect `next` to the previous node, keeping three references.

</details>

**4. How do you find the start of a cycle?**

<details><summary>Answer</summary>

After fast and slow meet, put one pointer at the head and move both one step at a time: they meet at the start of the cycle.

</details>

**5. How do you delete a singly linked list node given only a reference to it?**

<details><summary>Answer</summary>

Copy the next node's value and `next` into it. It does not work for the tail and breaks outside references to the next node.

</details>

**6. How do you find the k-th element from the end in one pass?**

<details><summary>Answer</summary>

Two pointers `k` nodes apart.

</details>

**7. Why not grow an array by a fixed number of cells?**

<details><summary>Answer</summary>

Total copying becomes `O(n²)`; geometric growth is needed.

</details>

**8. What does `a.sort()` return?**

<details><summary>Answer</summary>

`None`: it sorts in place. `sorted(a)` gives a new list.

</details>

**9. How do you rotate an array by `k` positions in `O(n)` time and `O(1)` memory?**

<details><summary>Answer</summary>

Three reversals: the whole array, the first `k` elements, the rest.

</details>

**10. How do you merge two sorted lists?**

<details><summary>Answer</summary>

A dummy node and relinking the smaller of the two current nodes: `O(n + m)` time, `O(1)` memory.

</details>

## Cheat sheet

| Task | Technique |
|---|---|
| pair in a sorted array | pointers towards each other |
| filtering in place | reader and writer |
| middle, cycle | fast and slow |
| operations on the head | dummy node |

## Related materials

- [Computer architecture: caches](../../../computer-architecture/overview.en.md)
- [Span and Memory in C#](../../../csharp/modules/12a-span-and-memory/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Python: array](https://docs.python.org/3/library/array.html)
- [Python: collections.deque](https://docs.python.org/3/library/collections.html#collections.deque)
- [CPython: listobject.c](https://github.com/python/cpython/blob/main/Objects/listobject.c)
