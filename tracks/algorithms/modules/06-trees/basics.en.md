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
updated: 2026-12-24
---

# Search trees: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [recursion](../04-recursion-and-binary-search/basics.en.md) · **Time:** ~1.5 h

## What this module is about

A sorted array ([module 05](../05-sorting/basics.en.md)) searches fast but inserts slowly: elements shift. A linked list inserts fast but searches slowly. A search tree tries to make both operations fast. The recursion from [module 04](../04-recursion-and-binary-search/basics.en.md) is the main tool here. By the end of the module the reader can:

- name the parts of a tree: root, leaf, height, subtree;
- traverse a tree in pre-order, in-order, post-order and by levels;
- search in a binary search tree (BST) and explain the BST property;
- explain why the height of a tree decides the speed and why balancing is needed.

## The model: binary yes/no questions

A **tree** is a set of nodes where each node (except the **root**) has one parent; a binary tree has at most two children. A node without children is a **leaf**; the **height** is the length of the longest path from the root to a leaf. A **search tree (BST)** stores keys so that in the left subtree all keys are smaller and in the right one larger. So at every step a whole half of the tree is discarded, like in the game "guess the number". A search costs as much as the height: `O(log n)` for a balanced tree and `O(n)` for a degenerate one. Three ways to traverse a tree recursively differ by the position of the root: before the children (pre-order), between (in-order) and after (post-order).

```mermaid
flowchart TD
  A((50)) --> B((30))
  A --> C((70))
  B --> D((20))
  B --> E((40))
```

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

## A scenario: insertion order decides the tree's shape

A search tree does not guarantee speed by itself: a search costs `O(height)`. One and the same set of 1000 keys is inserted in two orders: random and already sorted.

```python
import random

class Node:
    def __init__(self, key):
        self.key, self.left, self.right = key, None, None

def insert(root, key):
    """Iterative BST insertion; returns the root and the number of nodes visited."""
    if root is None:
        return Node(key), 1
    node, steps = root, 1
    while True:
        steps += 1
        side = "left" if key < node.key else "right"
        child = getattr(node, side)
        if child is None:
            setattr(node, side, Node(key))
            return root, steps
        node = child

def height(root):
    best, stack = 0, [(root, 1)] if root else []
    while stack:
        node, level = stack.pop()
        best = max(best, level)
        stack.extend((c, level + 1) for c in (node.left, node.right) if c)
    return best

def build(keys):
    root, total = None, 0
    for key in keys:
        root, steps = insert(root, key)
        total += steps
    return root, total

n = 1000
random.seed(7)
shuffled = random.sample(range(n), n)
for name, keys in (("shuffled", shuffled), ("already sorted", sorted(shuffled))):
    root, total = build(keys)
    print(f"{name:>15}: height {height(root):>4}, total steps to insert {n} keys: {total:,}")
```

```text
       shuffled: height   20, total steps to insert 1000 keys: 11,419
 already sorted: height 1000, total steps to insert 1000 keys: 500,500
```

### Walkthrough

- With a random order the height is small (about `2·log₂ n`): keys split roughly in half at each level and in total inserting 1000 keys takes about ten thousand steps.
- A sorted input turns the tree into a "linked list": each new key is larger than all and goes right, the height equals `n` and the total number of steps is `n(n+1)/2 = 500,500`. A search in such a tree is `O(n)`.
- That is why **self-balancing** trees (AVL, red-black, B-trees in databases) are used in practice: they rearrange on insertion keeping the height `O(log n)` for any order.
- The "left — root — right" (`in`) traversal of a search tree yields keys in ascending order: this gives sorted output without a separate sort.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| store data, search fast, insert and keep order | a balanced search tree (`sortedcontainers`, DB trees) | a sorted array with frequent inserts |
| only exact key lookup | `dict` ([module 03](../03-stacks-queues-hash-tables/basics.en.md)) | a tree (slower on average) |
| range queries, neighbors, order by key | a search tree | a hash table |
| hierarchical data (folders, org chart, expression parsing) | a tree and a recursive traversal | a flat list |
| data arrives already sorted | a self-balancing tree or an array with binary search | a simple BST (degenerates) |

Comparison with analogues: A hash table searches faster by exact key but keeps no order; a search tree keeps order and supports ranges and nearest values in `O(log n)`. Relational database indexes are B-trees: they are wide (hundreds of children per node) so the height is small and the number of disk reads is low ([indexes in PostgreSQL](../../../postgresql/modules/05-indexes/overview.en.md)). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Which BST traversal order gives keys in ascending order?
2. What is the height of the tree if the keys 1, 2, 3, 4, 5 are inserted into an empty BST in that order?
3. Why does a search in a balanced tree of a million keys take about 20 steps?

<details>
<summary>Answers</summary>

1. In-order: the left subtree, the root, the right subtree.
2. 5: each new key is larger than the previous ones and goes right so the tree turns into a chain.
3. The height of a balanced tree is about `log₂ 1,000,000 ≈ 20`: at each step half of the remaining keys is discarded.

</details>

## Beginner mistakes

- ❌ Checking the property only between parent and children → ✅ it concerns the whole subtree.
- ❌ Forgetting to assign the result of `insert` back → ✅ `root = insert(root, key)`.
- ❌ Assuming search is always `O(log n)` → ✅ only in a balanced tree.

## Summary

- A tree is nodes with parents; a binary one has up to two children; root, leaf and height are the main notions.
- A BST keeps smaller keys on the left and larger on the right; a search goes down one branch in `O(height)`.
- Traversals: pre-order, in-order (gives sorted order), post-order and by levels (a queue).
- The height depends on insertion order: random gives `O(log n)` and sorted gives `O(n)`.
- Self-balancing trees (AVL, red-black, B-trees) keep the height `O(log n)`.

**Next:** how to get the smallest (or largest) element fast without sorting everything — a heap — in [module 07](../07-heaps-and-priority-queues/basics.en.md).

## Related materials

- [Python data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [MIT 6.006: Introduction to Algorithms](https://ocw.mit.edu/courses/6-006-introduction-to-algorithms-spring-2020/)
