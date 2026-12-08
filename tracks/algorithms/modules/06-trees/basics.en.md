---
title: "Search trees: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 06-trees
part: 2
tags: [computer-science, data-structures, binary-search-tree, avl-tree, red-black-tree, b-tree, tree-traversal]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Search trees: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [recursion](../04-recursion-and-binary-search/basics.en.md) · **Time:** ~1.5 h

## Why it matters

A sorted array searches fast but inserts slowly. A search tree does both fast.

## Terms

```mermaid
flowchart TD
    A((50)) --> B((30))
    A --> C((70))
    B --> D((20))
    B --> E((40))
```

- The **root** is the top node, a **leaf** is a node without children.
- The **height** is the number of edges on the longest path from the root to a leaf (2 here).
- **BST property:** all keys of the left subtree are smaller than the node's key, of the right subtree larger.

## Traversals

```python
class Node:
    def __init__(self, key, left=None, right=None):
        self.key, self.left, self.right = key, left, right

def walk(node, order):
    if node is None:
        return []
    left, right, me = walk(node.left, order), walk(node.right, order), [node.key]
    return {"pre": me + left + right,
            "in": left + me + right,
            "post": left + right + me}[order]

tree = Node(50, Node(30, Node(20), Node(40)), Node(70))
for order in ("pre", "in", "post"):
    print(order, walk(tree, order))
```

```text
pre [50, 30, 20, 40, 70]
in [20, 30, 40, 50, 70]
post [20, 40, 30, 70, 50]
```

Level-order traversal uses a [queue](../03-stacks-queues-hash-tables/basics.en.md):

```python
from collections import deque

class Node:
    def __init__(self, key, left=None, right=None):
        self.key, self.left, self.right = key, left, right

queue = deque([Node(50, Node(30, Node(20), Node(40)), Node(70))])
while queue:
    node = queue.popleft()
    print(node.key, end=" ")
    queue.extend(child for child in (node.left, node.right) if child)
```

```text
50 30 70 20 40
```

## Search

```python
class Node:
    def __init__(self, key, left=None, right=None):
        self.key, self.left, self.right = key, left, right

def search(node, key):
    path = []
    while node:
        path.append(node.key)
        if key == node.key:
            return True, path
        node = node.left if key < node.key else node.right
    return False, path

tree = Node(50, Node(30, Node(20), Node(40)), Node(70))
print(search(tree, 40))
print(search(tree, 60))
```

```text
(True, [50, 30, 40])
(False, [50, 70])
```

Insertion follows the same path and adds a leaf where the search ended.

## Beginner mistakes

- ❌ Checking the property only between parent and children → ✅ it concerns the whole subtree.
- ❌ Forgetting to assign the result of `insert` back → ✅ `root = insert(root, key)`.
- ❌ Assuming search is always `O(log n)` → ✅ only in a balanced tree.

## Related materials

- [Python data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [MIT 6.006: Introduction to Algorithms](https://ocw.mit.edu/courses/6-006-introduction-to-algorithms-spring-2020/)
