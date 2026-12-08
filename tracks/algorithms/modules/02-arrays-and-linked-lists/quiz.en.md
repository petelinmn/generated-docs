---
title: "Quiz: arrays and linked lists"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 02-arrays-and-linked-lists
part: 1
tags: [computer-science, data-structures, array, linked-list, two-pointers]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: arrays and linked lists

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What costs `O(1)` for an array but `O(n)` for a linked list?

- A) searching for a value
- B) access by index
- C) inserting at the front
- D) traversal

<details><summary>Answer</summary>

**B.** An array address is computed, a list must be walked. A and D are linear for both, C is the other way round.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the code print?

```python
a = [1, 2, 3]
a.insert(1, 9)
print(a.pop(), a)
```

<details><summary>Answer</summary>

```text
3 [1, 9, 2]
```

`insert` puts 9 before index 1, `pop` without an argument takes the last one.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the second reference in a doubly linked list give?

- A) index access in `O(1)`
- B) removal of a known node in `O(1)`
- C) lower memory use
- D) binary search

<details><summary>Answer</summary>

**B.** The previous node is known at once. There are still no index jumps, and it needs more memory.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Find the bug

```python
class Node:
    def __init__(self, value, next=None):
        self.value, self.next = value, next

def insert_after(node, value):
    node.next = Node(value)

head = Node(1, Node(3))
insert_after(head, 2)
print(head.next.value, head.next.next)
```

<details><summary>Answer</summary>

The tail is lost: the new node does not refer to the old `node.next`. It should be `node.next = Node(value, node.next)`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What is a dummy node for?

- A) speeds up traversal
- B) removes the special case of changing the head
- C) protects against cycles
- D) saves memory

<details><summary>Answer</summary>

**B.** The head becomes an ordinary "next" node. It does nothing else.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all problems solvable with two pointers in `O(n)` time and `O(1)` memory

- [ ] A) a pair with a given sum in a sorted array
- [ ] B) a pair with a given sum in an unsorted array without sorting
- [ ] C) cycle detection in a list
- [ ] D) removing duplicates from a sorted array

<details><summary>Answer</summary>

**A, C, D.** In B the order gives no hint which pointer to move: extra memory is needed.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why is traversing an array usually faster than traversing a list?

<details><summary>Answer</summary>

Elements are adjacent and are loaded by cache lines; list nodes may be scattered, and every step misses the cache.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does the code print?

```python
a = [1, 2, 3, 4]
i, j = 0, len(a) - 1
while i < j:
    a[i], a[j] = a[j], a[i]
    i, j = i + 1, j - 1
print(a)
```

<details><summary>Answer</summary>

```text
[4, 3, 2, 1]
```

Pointers moving towards each other swap pairs: in-place reversal.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does the code print?

```python
grid = [[]] * 3
grid[1].append("x")
print(grid)
```

<details><summary>Answer</summary>

```text
[['x'], ['x'], ['x']]
```

Three references to one list.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you build an LRU cache with `get` and `put` in `O(1)`?

<details><summary>Key points of a good answer</summary>

- A hash table: key → node.
- A doubly linked list in usage order: an access moves the node to the front.
- Overflow: remove the tail and its key from the table.
- In Python: `OrderedDict.move_to_end` and `popitem(last=False)`.

</details>
