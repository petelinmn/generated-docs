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
updated: 2026-12-08
---

# Arrays and linked lists: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [complexity analysis](../01-complexity-analysis/basics.en.md), Python classes · **Time:** ~1 h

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

## Beginner mistakes

- ❌ Using `list.insert(0, x)` in a loop → ✅ append and reverse, or use a `deque`.
- ❌ Losing the rest of the list by overwriting `node.next` before saving it → ✅ save the reference first.
- ❌ Forgetting the empty list and head removal → ✅ check them separately or use a dummy node.

## Related materials

- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [Python: More on Lists](https://docs.python.org/3/tutorial/datastructures.html#more-on-lists)
- [Python: Time complexity](https://docs.python.org/3/builtins/time-complexity.html)
