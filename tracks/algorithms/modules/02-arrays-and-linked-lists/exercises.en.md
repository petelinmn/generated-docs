---
title: "Exercises: arrays and linked lists"
lang: en
track: algorithms
kind: module
doc: exercises
slug: 02-arrays-and-linked-lists
part: 1
tags: [computer-science, data-structures, array, linked-list, two-pointers]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: arrays and linked lists

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Zeros to the end

**Task:** move all zeros to the end of the list in place, keeping the order of the rest.

**Expected result:**

```text
[0, 1, 0, 3, 12] -> [1, 3, 12, 0, 0]
```

<details><summary>Hint</summary>

Reader and writer pointers.

</details>

<details><summary>Solution</summary>

```python
def move_zeros(a):
    write = 0
    for read in range(len(a)):
        if a[read] != 0:
            a[write], a[read] = a[read], a[write]
            write += 1
    return a

print(move_zeros([0, 1, 0, 3, 12]))
```

```text
[1, 3, 12, 0, 0]
```

Everything left of `write` is the non-zero elements in their original order. `O(n)` time, `O(1)` memory.

</details>

## 2. 🟡 Merging sorted lists

**Task:** merge two sorted linked lists into one without creating new data nodes.

**Expected result:**

```text
1->4->6 and 2->3->7 -> 1 2 3 4 6 7
```

<details><summary>Hint</summary>

A dummy node and a pointer to the tail of the result.

</details>

<details><summary>Solution</summary>

```python
class Node:
    def __init__(self, value, next=None):
        self.value, self.next = value, next

def merge(a, b):
    dummy = tail = Node(None)
    while a and b:
        if a.value <= b.value:
            tail.next, a = a, a.next
        else:
            tail.next, b = b, b.next
        tail = tail.next
    tail.next = a or b
    return dummy.next

node = merge(Node(1, Node(4, Node(6))), Node(2, Node(3, Node(7))))
while node:
    print(node.value, end=" ")
    node = node.next
```

```text
1 2 3 4 6 7
```

Each step relinks one node: `O(n + m)`. The remainder is attached as a whole.

</details>

## 3. 🔴 Start of a cycle

**Task:** return the value of the node where the cycle starts, or `None`.

**Expected result:**

```text
1->2->3->4->(back to 2) -> 2
```

<details><summary>Hint</summary>

After fast and slow meet, start one more pointer from the head.

</details>

<details><summary>Solution</summary>

```python
class Node:
    def __init__(self, value):
        self.value, self.next = value, None

def cycle_start(head):
    slow = fast = head
    while fast and fast.next:
        slow, fast = slow.next, fast.next.next
        if slow is fast:
            while head is not slow:
                head, slow = head.next, slow.next
            return head.value
    return None

nodes = [Node(i) for i in (1, 2, 3, 4)]
for left, right in zip(nodes, nodes[1:]):
    left.next = right
nodes[-1].next = nodes[1]
print(cycle_start(nodes[0]))
```

```text
2
```

The distance from the head to the cycle start equals the distance from the meeting point to it, modulo the cycle length.

</details>
