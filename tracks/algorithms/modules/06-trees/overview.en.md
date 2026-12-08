---
title: "Search trees"
lang: en
track: algorithms
kind: module
doc: overview
slug: 06-trees
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, data-structures, binary-search-tree, avl-tree, red-black-tree, b-tree, tree-traversal]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Search trees

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A binary search tree stores keys so that smaller ones are left of a node and larger ones right. Search, insertion and deletion follow one path from the root and cost `O(h)`, where `h` is the height. Balancing keeps the height at `O(log n)`, so a tree gives what a hash table cannot: order, ranges and neighbouring keys.

## Key ideas

- The BST property concerns the whole subtree, not just the children.
- An in-order traversal of a BST yields keys in increasing order.
- Inserting sorted keys without balancing degenerates the tree into a list.
- Rotations change the shape of a tree while keeping the key order.
- AVL is stricter about balance, a red-black tree restructures less often.
- A B-tree keeps many keys in a node and suits disks and database indexes.
- Python's standard library has no balanced tree.

## Minimal example

```python
class Node:
    def __init__(self, key):
        self.key, self.left, self.right = key, None, None

def insert(root, key):
    if root is None:
        return Node(key)
    if key < root.key:
        root.left = insert(root.left, key)
    elif key > root.key:
        root.right = insert(root.right, key)
    return root

def in_order(node):
    if node:
        yield from in_order(node.left)
        yield node.key
        yield from in_order(node.right)

root = None
for key in [50, 30, 70, 20, 40]:
    root = insert(root, key)
print(list(in_order(root)))
```

```text
[20, 30, 40, 50, 70]
```

## When to use and when not

- ✅ You need order, ranges, "next greater" with frequent changes.
- ✅ On-disk indexes — B-trees.
- ❌ Only exact lookup by key: a hash table is simpler and faster.
- ❌ Data does not change: a sorted array with `bisect`.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | terms, traversals, search and insertion in a BST |
| [2. Advanced](advanced.en.md) | deletion, ranges, checking the property, rotations, AVL |
| [3. Expert](expert.en.md) | red-black and B-trees, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn algorithms 06-trees level 5` |
| 6. Tests | not generated yet — `/learn algorithms 06-trees level 6` |

## Related materials

- Prerequisites: [04 · Recursion and binary search](../04-recursion-and-binary-search/overview.en.md)
- Next: [07 · Heaps and priority queues](../07-heaps-and-priority-queues/overview.en.md)
- Applications: [PostgreSQL indexes](../../../postgresql/modules/05-indexes/overview.en.md), [data storage in system design](../../../system-design/modules/04-data-storage/overview.en.md)
