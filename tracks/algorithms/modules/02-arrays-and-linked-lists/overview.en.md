---
title: "Arrays and linked lists"
lang: en
track: algorithms
kind: module
doc: overview
slug: 02-arrays-and-linked-lists
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, data-structures, array, linked-list, two-pointers]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Arrays and linked lists

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An array stores elements side by side and gives any of them instantly by index, but inserting at the front shifts everything. A linked list stores nodes connected by references: inserting next to a known node costs `O(1)`, but you have to walk to the node. Almost all other structures are built on these two ideas.

## Key ideas

- The address of an array element is computed from its index, so access costs `O(1)`.
- A dynamic array (`list` in Python) grows with headroom: appending is amortized `O(1)`.
- Inserting and deleting in the middle of an array cost `O(n)` because of shifting.
- A linked list changes references instead of shifting, but cannot jump to an index.
- Contiguous memory is friendly to the processor cache, scattered nodes are not.
- The two-pointer technique solves many problems in one pass with no extra memory.

## Minimal example

```python
class Node:
    def __init__(self, value, next=None):
        self.value, self.next = value, next

head = Node(1, Node(2, Node(3)))
head = Node(0, head)            # insert at the front: O(1)

node = head
while node:
    print(node.value, end=" ")
    node = node.next
```

```text
0 1 2 3
```

## When to use and when not

- ✅ An array is the default: index access, traversal, appending.
- ✅ A linked list when you hold a node reference and often cut out and move nodes (LRU cache).
- ❌ A linked list for frequent insertion "by position": finding the place is still `O(n)`.
- ❌ `list.pop(0)` for a queue: use `collections.deque`.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | how arrays and lists work, cost of operations |
| [2. Advanced](advanced.en.md) | two pointers, dummy node, reversal, cycle detection, locality |
| [3. Expert](expert.en.md) | internals of `list` and `array`, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 02-arrays-and-linked-lists level 5` |
| 6. Tests | not generated yet — `/learn algorithms 02-arrays-and-linked-lists level 6` |

## Related materials

- [Two pointers and sliding window](../04a-two-pointers/overview.en.md)
- Prerequisites: [01 · Complexity analysis](../01-complexity-analysis/overview.en.md)
- Next: [03 · Stacks, queues and hash tables](../03-stacks-queues-hash-tables/overview.en.md)
- The same idea in other tracks: [C# collections](../../../csharp/modules/06-collections-and-generics/overview.en.md), [Rust collections](../../../rust/modules/04-collections-and-strings/overview.en.md), [Go slices](../../../golang/modules/02-slices-maps-strings/overview.en.md)
- why arrays beat linked lists: caches: [Memory hierarchy and caches](../../../computer-architecture/modules/05-memory-hierarchy/overview.en.md)
