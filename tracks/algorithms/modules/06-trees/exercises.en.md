---
title: "Exercises: search trees"
lang: en
track: algorithms
kind: module
doc: exercises
slug: 06-trees
part: 2
tags: [computer-science, data-structures, binary-search-tree, avl-tree, red-black-tree, b-tree, tree-traversal]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: search trees

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Height of a tree

**Task:** return the height of a tree in edges; an empty tree has height `-1`.

**Expected result:**

```text
(1, (2, (4, None, None), None), (3, None, None)) -> 2
```

<details><summary>Hint</summary>

The height of a node is one plus the larger of the children's heights.

</details>

<details><summary>Solution</summary>

```python
def height(node):            # node = (key, left, right) or None
    if node is None:
        return -1
    return 1 + max(height(node[1]), height(node[2]))

print(height((1, (2, (4, None, None), None), (3, None, None))))
```

```text
2
```

A post-order traversal: every node is visited once.

</details>

## 2. 🟡 K-th smallest key

**Task:** return the `k`-th key of a BST in increasing order without traversing the whole tree.

**Expected result:**

```text
keys 20 30 40 50 70, k=3 -> 40
```

<details><summary>Hint</summary>

A lazy in-order generator and `itertools.islice`.

</details>

<details><summary>Solution</summary>

```python
from itertools import islice

def in_order(node):          # node = (key, left, right) or None
    if node:
        yield from in_order(node[1])
        yield node[0]
        yield from in_order(node[2])

leaf = lambda k: (k, None, None)
tree = (50, (30, leaf(20), leaf(40)), leaf(70))
print(next(islice(in_order(tree), 2, None)))
```

```text
40
```

The generator stops after the needed key: `O(h + k)` visited nodes.

</details>

## 3. 🔴 A tree from a sorted array

**Task:** build a minimum-height BST from a sorted list and print the height for 1000 elements.

**Expected result:**

```text
1000 keys -> 9
```

<details><summary>Hint</summary>

Make the middle the root.

</details>

<details><summary>Solution</summary>

```python
def build(a, lo, hi):
    if lo >= hi:
        return None
    mid = (lo + hi) // 2
    return (a[mid], build(a, lo, mid), build(a, mid + 1, hi))

def height(node):
    return -1 if node is None else 1 + max(height(node[1]), height(node[2]))

a = list(range(1000))
print(height(build(a, 0, len(a))))
```

```text
9
```

The sizes of the halves differ by at most one. Indexes instead of slices give `O(n)`.

</details>
