---
title: "Search trees: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 06-trees
part: 2
tags: [computer-science, data-structures, binary-search-tree, avl-tree, red-black-tree, b-tree, tree-traversal]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Search trees: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

### Red-black tree

Rules:

1. Every node is red or black.
2. The root is black.
3. Empty references count as black leaves.
4. A red node has no red children.
5. All paths from a node to empty leaves contain the same number of black nodes.

Rules 4 and 5 imply that the longest path is at most twice the shortest and the height does not exceed `2·log₂(n + 1)`.

### B-tree

A node holds many sorted keys and references. All leaves are at the same depth. An overflowing node splits and the middle key moves up: the tree grows at the root.

A node is made the size of a disk page: one read gives hundreds of keys, so even millions of records are found in a few accesses. In a B+ tree values live only in the leaves, and the leaves are linked for range scans.

```python
import math

for fanout in (2, 100, 500):
    print(fanout, math.ceil(math.log(10**9, fanout)))
```

```text
2 30
100 5
500 4
```

## Reference

| Structure | Search | Insert | Feature |
|---|---|---|---|
| BST without balancing | `O(h)`, up to `O(n)` | `O(h)` | simple |
| AVL | `O(log n)` | `O(log n)` | height about `1.44·log₂ n` in the worst case |
| red-black | `O(log n)` | `O(log n)` | at most 2 rotations per insertion |
| B-tree, B+ tree | `O(log n)` | `O(log n)` | few disk accesses |
| treap | `O(log n)` on average | same | balance through random priorities |
| splay tree | `O(log n)` amortized | same | recent keys near the root |
| skip list | `O(log n)` on average | same | not a tree, but the same operations |

| Traversal | Order | Use |
|---|---|---|
| pre-order | node, left, right | copying, serialization |
| in-order | left, node, right | keys in increasing order |
| post-order | left, right, node | deletion, computing sizes |
| level-order | layer by layer | shortest depth |

## Gotchas

### A local check is not enough

```python
class Node:
    def __init__(self, key, left=None, right=None):
        self.key, self.left, self.right = key, left, right

def local_check(n):
    if n is None:
        return True
    return ((not n.left or n.left.key < n.key) and (not n.right or n.right.key > n.key)
            and local_check(n.left) and local_check(n.right))

def full_check(n, lo=float("-inf"), hi=float("inf")):
    if n is None:
        return True
    return lo < n.key < hi and full_check(n.left, lo, n.key) and full_check(n.right, n.key, hi)

bad = Node(10, Node(5, None, Node(15)), Node(20))
print(local_check(bad), full_check(bad))
```

```text
True False
```

15 lies in the left subtree of node 10.

### Recursion on a degenerate tree

```python
class Node:
    def __init__(self, left=None):
        self.left = left

def size(node):
    return 1 + size(node.left) if node else 0

root = None
for _ in range(10_000):
    root = Node(root)
try:
    size(root)
except RecursionError:
    print("RecursionError")
```

```text
RecursionError
```

### A traversal does not define a tree

```python
class Node:
    def __init__(self, key, left=None, right=None):
        self.key, self.left, self.right = key, left, right

def pre(n):
    return [n.key] + pre(n.left) + pre(n.right) if n else []

print(pre(Node(1, left=Node(2))) == pre(Node(1, right=Node(2))))
```

```text
True
```

Reconstruction needs two traversals (for example pre-order and in-order with unique keys) or markers for empty references.

## Trade-offs and alternatives

- **AVL or red-black:** the first is lower and searches faster, the second modifies cheaper.
- **Tree or hash table:** order against average `O(1)`.
- **B-tree or LSM tree:** reads against write speed, see [data storage](../../../system-design/modules/04-data-storage/overview.en.md).
- **Tree or sorted array:** the array is compact and cache friendly, but insertion is `O(n)`.

## Interview questions

**1. Which BST traversal gives a sorted sequence?**

<details><summary>Answer</summary>

In-order.

</details>

**2. When does a BST degenerate?**

<details><summary>Answer</summary>

When already ordered keys are inserted without balancing.

</details>

**3. How do you check that a tree is a BST?**

<details><summary>Answer</summary>

Pass the allowed key interval down, or check that the in-order sequence is strictly increasing.

</details>

**4. How do you find the lowest common ancestor in a BST?**

<details><summary>Answer</summary>

Descend from the root while both keys are on one side; the first node where they diverge is the answer.

</details>

**5. What does a rotation do?**

<details><summary>Answer</summary>

It swaps parent and child, rehanging one subtree; the key order is preserved.

</details>

**6. Why do databases use B-trees rather than binary ones?**

<details><summary>Answer</summary>

A whole page is read; a wide node sharply reduces the number of disk accesses.

</details>

**7. How do you get the `k`-th key in order in `O(h)`?**

<details><summary>Answer</summary>

Store the subtree size in each node and descend, comparing `k` with the size of the left part.

</details>

**8. What is the best-case height of a tree with a million nodes?**

<details><summary>Answer</summary>

19: `⌊log₂ 10⁶⌋`.

</details>

**9. Can you reconstruct a binary tree from its in-order traversal?**

<details><summary>Answer</summary>

No: different shapes give the same traversal.

</details>

**10. Why is a B+ tree more convenient for ranges?**

<details><summary>Answer</summary>

All values are in the leaves and the leaves are linked: after the first search you follow the links.

</details>

## Cheat sheet

| You need | Technique |
|---|---|
| keys in order | in-order |
| depth, nearest leaf | level-order |
| check a BST | interval passed down |
| subtree aggregates | post-order |

## Related materials

- [PostgreSQL indexes](../../../postgresql/modules/05-indexes/overview.en.md)
- [Graph theory](../../../theory-of-computation/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [PostgreSQL: B-Tree Indexes](https://www.postgresql.org/docs/current/btree.html)
- [MIT 6.006: Introduction to Algorithms](https://ocw.mit.edu/courses/6-006-introduction-to-algorithms-spring-2020/)
- [.NET: `SortedDictionary<TKey, TValue>`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.sorteddictionary-2)
