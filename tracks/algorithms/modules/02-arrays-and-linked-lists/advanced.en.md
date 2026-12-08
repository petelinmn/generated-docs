---
title: "Arrays and linked lists: advanced"
lang: en
track: algorithms
kind: module
doc: advanced
slug: 02-arrays-and-linked-lists
part: 1
tags: [computer-science, data-structures, array, linked-list, two-pointers]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Arrays and linked lists: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Two pointers

Two indexes move over the data and together do in one pass what would otherwise need nested loops.

**Towards each other** — a pair with a given sum in a sorted array:

```python
def pair_sorted(a, target):
    i, j = 0, len(a) - 1
    while i < j:
        total = a[i] + a[j]
        if total == target:
            return i, j
        if total < target:
            i += 1
        else:
            j -= 1
    return None

print(pair_sorted([1, 3, 4, 6, 9], 10))
```

```text
(0, 4)
```

**Reader and writer** — removing duplicates in place:

```python
def dedupe_sorted(a):
    write = 0
    for x in a:
        if write == 0 or a[write - 1] != x:
            a[write] = x
            write += 1
    del a[write:]
    return a

print(dedupe_sorted([1, 1, 2, 2, 2, 3]))
```

```text
[1, 2, 3]
```

## Dummy node

An extra node before the head removes the special case "we are deleting the first element":

```python
class Node:
    def __init__(self, value, next=None):
        self.value, self.next = value, next

def remove_all(head, value):
    dummy = Node(None, head)
    node = dummy
    while node.next:
        if node.next.value == value:
            node.next = node.next.next
        else:
            node = node.next
    return dummy.next

head = remove_all(Node(7, Node(1, Node(7, Node(2)))), 7)
print(head.value, head.next.value, head.next.next)
```

```text
1 2 None
```

## Reversing a list

```python
class Node:
    def __init__(self, value, next=None):
        self.value, self.next = value, next

def reverse(head):
    previous = None
    while head:
        head.next, previous, head = previous, head, head.next
    return previous

node = reverse(Node(1, Node(2, Node(3))))
while node:
    print(node.value, end=" ")
    node = node.next
```

```text
3 2 1
```

Time `O(n)`, memory `O(1)`.

## Fast and slow pointers

One steps 1 node, the other 2 (Floyd's algorithm). If there is a cycle, they meet; if not, the fast one reaches the end. The same technique finds the middle.

```python
class Node:
    def __init__(self, value):
        self.value, self.next = value, None

def has_cycle(head):
    slow = fast = head
    while fast and fast.next:
        slow, fast = slow.next, fast.next.next
        if slow is fast:
            return True
    return False

a, b, c = Node(1), Node(2), Node(3)
a.next, b.next = b, c
print(has_cycle(a))
c.next = b
print(has_cycle(a))
```

```text
False
True
```

## Memory locality

The processor reads memory in cache lines (usually 64 bytes). Traversing an array loads neighbours in advance, while following list references may miss the cache on every node. So with the same `O(n)`, traversing an array is usually much faster in practice. More in the [computer architecture](../../../computer-architecture/overview.en.md) track.

## Best practices

- Start with an array; switch to another structure because of measurements or a clear asymptotic reason.
- For lists, draw the references before and after an operation.
- Check edge cases: empty, one element, head, tail.

## Common mistakes

- ❌ Modifying a `list` while iterating over it → ✅ build a new one or use two pointers.
- ❌ Applying "towards each other" to an unsorted array → ✅ sort first or use a set.
- ❌ Comparing nodes by value when detecting a cycle → ✅ compare by identity (`is`).

## Comparison with other tracks

In C#, `List<T>` is a dynamic array and `LinkedList<T>` a doubly linked list. For value types `List<T>` stores the values themselves side by side, while a Python `list` stores references.

## Related materials

- Next: [expert theory](expert.en.md)
- [C# collections](../../../csharp/modules/06-collections-and-generics/overview.en.md)

## Sources

- [Python: collections.deque](https://docs.python.org/3/library/collections.html#collections.deque)
- [.NET: `LinkedList<T>`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.linkedlist-1)
