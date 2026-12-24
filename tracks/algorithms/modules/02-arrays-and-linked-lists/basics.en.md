---
title: "Arrays and linked lists: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 02-arrays-and-linked-lists
part: 1
tags: [computer-science, data-structures, array, linked-list, two-pointers]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Arrays and linked lists: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [complexity analysis](../01-complexity-analysis/basics.en.md), Python classes · **Time:** ~1 h

## What this module is about

[Module 01](../01-complexity-analysis/basics.en.md) gave the language of estimates. Now it is applied to the simplest data structures: the way a sequence is stored in memory decides which operations are fast and which are not. By the end of the module the reader can:

- explain why index access in an array is `O(1)` and inserting at the front is `O(n)`;
- describe a dynamic array (Python's `list`) and amortized appending;
- build a singly linked list and insert a node in `O(1)`;
- choose a structure by the set of operations.

## The model: a row of cells and a chain of notes

An **array** is a row of equal cells one after another: the address of the `i`-th cell is computed by the formula "start + `i` × size" so reading by index is instant. But inserting an element in the middle shifts everything to its right. A **linked list** is a chain of notes: each holds a value and a reference to the next one. Inserting a new note after a known one is simple: fix two references. But to find the fifth note four must be walked. An analogy: a row of seats in a cinema (an array) and a quest of notes "go to the next one" (a list).

```mermaid
flowchart LR
  subgraph arr["array: contiguous"]
    A0["10"] --- A1["20"] --- A2["30"]
  end
  subgraph ll["linked list: nodes with references"]
    H["head"] --> N1["1"] --> N2["2"] --> N3["3"] --> E["None"]
  end
```

## Why it matters

Any sequential data — messages, pixels, queued jobs — has to be laid out in memory somehow. That layout decides which operations are fast.

## Array

An array is a contiguous block of memory made of cells of equal size. The address of element `i` is "start + `i` × cell size", so reading and writing by index cost `O(1)`.

A Python `list` is a **dynamic array** of references to objects: when it runs out of room, it moves to a larger block.

```python
a = [10, 20, 30]
a.append(40)          # end: O(1) amortized
a.insert(0, 5)        # front: everything shifts, O(n)
print(a, a[2])
```

```text
[5, 10, 20, 30, 40] 20
```

## Linked list

A list consists of nodes; each holds a value and a reference to the next one.

```mermaid
flowchart LR
    H[head] --> A["1"] --> B["2"] --> C["3"] --> N[None]
```

```python
class Node:
    def __init__(self, value, next=None):
        self.value, self.next = value, next

def to_list(head):
    result = []
    while head:
        result.append(head.value)
        head = head.next
    return result

head = Node(1, Node(2, Node(4)))
second = head.next
second.next = Node(3, second.next)   # insert after a known node: O(1)
print(to_list(head))
```

```text
[1, 2, 3, 4]
```

A **doubly** linked list also stores a reference to the previous node: you can remove a node in `O(1)` holding only a reference to it.

## Cost of operations

| Operation | Dynamic array | Singly linked list |
|---|---|---|
| access by index | `O(1)` | `O(n)` |
| search for a value | `O(n)` | `O(n)` |
| insert at the front | `O(n)` | `O(1)` |
| insert at the end | `O(1)` amortized | `O(1)` with a tail pointer |
| remove the last one | `O(1)` amortized | `O(n)` |
| insert after a known node or position | `O(n)` | `O(1)` |

## A scenario: a queue on a list and on a deque

A job queue is often made of an ordinary list: `append` to the end and `pop(0)` from the front. It looks simple but `pop(0)` shifts all the other elements. Beside it, the growth of the list itself: it allocates memory with a reserve.

```python
import sys
from collections import deque
from timeit import timeit

# 1. A dynamic array over-allocates: capacity jumps, so append is O(1) amortized.
a, sizes = [], []
for i in range(40):
    a.append(i)
    size = sys.getsizeof(a)
    if not sizes or size != sizes[-1][1]:
        sizes.append((len(a), size))
print("len -> bytes when the block was reallocated:", sizes)

# 2. A queue made of a list pays O(n) per pop(0); a deque does not.
n = 100_000
def drain_list():
    q = list(range(n))
    while q:
        q.pop(0)

def drain_deque():
    q = deque(range(n))
    while q:
        q.popleft()

t_list = timeit(drain_list, number=1)
t_deque = timeit(drain_deque, number=1)
print(f"list.pop(0): {t_list:.2f} s, deque.popleft: {t_deque:.3f} s, ratio about {t_list / t_deque:.0f}x")
```

```text
len -> bytes when the block was reallocated: [(1, 88), (5, 120), (9, 184), (17, 248), (25, 312), (33, 376)]
list.pop(0): 16.28 s, deque.popleft: 0.006 s, ratio about 2520x
```

### Walkthrough

- The first line shows that the list's memory grows not by one element but in jumps (here by 4–8 elements at once): between jumps `append` does not allocate memory. That is why appending to the end is `O(1)` **amortized**: rare expensive steps are spread over many cheap ones. The exact numbers depend on the CPython version.
- The second line: processing 100,000 elements through `pop(0)` is thousands of times slower (2520 times in this run) than through `deque.popleft()`. `pop(0)` is `O(n)` (all elements shift) so the whole loop is `O(n²)`; every `deque` operation is `O(1)`. The absolute seconds depend on the machine and the ratio matters.
- The conclusion: the structure is chosen by the operations needed most often ([module 03](../03-stacks-queues-hash-tables/basics.en.md) covers the queue in detail).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| index access, in-order traversal | an array (`list`) | a linked list (`O(n)` to an element) |
| appending to the end | `list.append` (`O(1)` amortized) | inserting at the front of a list |
| a queue: add to the end, take from the front | `collections.deque` | `list.pop(0)` (`O(n)`) |
| frequent inserts and deletes in the middle with a known node | a linked list | an array (shifting) |
| search by value | a set or a dictionary ([module 03](../03-stacks-queues-hash-tables/basics.en.md)) | scanning a list |

Comparison with analogues: An array wins in practice more than the `O` notation suggests: the elements lie side by side and the processor reads them faster thanks to the cache. Singly linked lists are rare in Python because `list` and `deque` cover almost all tasks; their value is in understanding: the same ideas underlie trees and graphs ([module 06](../06-trees/basics.en.md)). In languages without a garbage collector lists are heavier too: each node is a separate allocation. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Which costs more: `a.insert(0, x)` or `a.append(x)` for a list of a million elements and why?
2. How to insert a node after the node `p` in a singly linked list and how much does it cost if `p` is already known?
3. Why is `deque` better than a list for a queue?

<details>
<summary>Answers</summary>

1. `insert(0, x)`: all million elements shift by one position, `O(n)`; `append` is `O(1)` on average.
2. `p.next = Node(value, p.next)`: two references, `O(1)`; but finding `p` by value takes a traversal, `O(n)`.
3. `deque.popleft()` and `append()` are `O(1)`; `list.pop(0)` shifts everything and a loop over the queue turns into `O(n²)`.

</details>

## Beginner mistakes

- ❌ Using `list.insert(0, x)` in a loop → ✅ append and reverse, or use a `deque`.
- ❌ Losing the rest of the list by overwriting `node.next` before saving it → ✅ save the reference first.
- ❌ Forgetting the empty list and head removal → ✅ check them separately or use a dummy node.

## Summary

- An array stores elements in a row: index access is `O(1)`, insertion in the middle and at the front is `O(n)`.
- Python's `list` is a dynamic array: appending to the end is `O(1)` amortized because memory is allocated with a reserve.
- A linked list is nodes with references: insertion after a known node is `O(1)` and index access is `O(n)`.
- For a queue `deque` is used and not `list.pop(0)`.
- A structure is chosen by the operations needed most often.

**Next:** how a stack, a queue and a hash table are built on these foundations — in [module 03](../03-stacks-queues-hash-tables/basics.en.md).

## Related materials

- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [Python: More on Lists](https://docs.python.org/3/tutorial/datastructures.html#more-on-lists)
- [Python: Time complexity](https://docs.python.org/3/builtins/time-complexity.html)
