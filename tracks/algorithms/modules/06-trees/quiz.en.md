---
title: "Quiz: search trees"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 06-trees
part: 2
tags: [computer-science, data-structures, binary-search-tree, avl-tree, red-black-tree, b-tree, tree-traversal]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: search trees

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where in a BST are the keys smaller than a node's key?

- A) only in the left child
- B) in the whole left subtree
- C) in the right subtree
- D) in the leaves

<details><summary>Answer</summary>

**B.** The property extends to the whole subtree.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which traversal prints keys in increasing order?

- A) pre-order
- B) in-order
- C) post-order
- D) level-order

<details><summary>Answer</summary>

**B.** Smaller ones first, then the node, then larger ones.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the cost of a BST search depend on?

<details><summary>Answer</summary>

On the height `h`: we follow one path from the root. In a balanced tree `h = O(log n)`, in a degenerate one `O(n)`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the code print?

```python
from collections import deque

tree = {1: [2, 3], 2: [4], 3: [], 4: []}
queue = deque([1])
while queue:
    node = queue.popleft()
    print(node, end="")
    queue.extend(tree[node])
```

<details><summary>Answer</summary>

```text
1234
```

A queue gives level-order traversal.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What replaces a deleted node with two children?

- A) any leaf
- B) the in-order successor or predecessor
- C) the left child
- D) the root

<details><summary>Answer</summary>

**B.** Only they keep the BST property in that place.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements about rotations

- [ ] A) they keep the in-order sequence
- [ ] B) they run in `O(1)`
- [ ] C) they always reduce the height of the tree
- [ ] D) they require moving all nodes of the subtree

<details><summary>Answer</summary>

**A, B.** A few references change. An unlucky rotation can increase the height.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the bug

```python
class Node:
    def __init__(self, key):
        self.key, self.left, self.right = key, None, None

def insert(root, key):
    if root is None:
        return Node(key)
    if key < root.key:
        insert(root.left, key)
    else:
        insert(root.right, key)
    return root

root = insert(insert(None, 5), 3)
print(root.left)
```

<details><summary>Answer</summary>

The result of the recursive call is discarded, so the new node is never attached. Use `root.left = insert(root.left, key)` and the same on the right.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does an AVL tree require?

- A) all leaves at the same depth
- B) the heights of every node's subtrees differ by at most 1
- C) several keys in a node
- D) red and black nodes

<details><summary>Answer</summary>

**B.** A and C are signs of a B-tree, D of a red-black tree.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is a B-tree convenient for disk?

<details><summary>Answer</summary>

A page-sized node holds many keys, the height is small, and a search needs only a few reads.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How do you choose between a hash table and a search tree for a key-value store?

<details><summary>Key points of a good answer</summary>

- Whether ranges, order and neighbours are needed.
- Average `O(1)` against guaranteed `O(log n)`.
- Storage on disk: B-tree or LSM.
- Untrusted keys and collisions.

</details>
