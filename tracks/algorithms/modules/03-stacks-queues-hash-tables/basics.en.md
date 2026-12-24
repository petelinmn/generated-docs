---
title: "Stacks, queues and hash tables: basics"
lang: en
track: algorithms
kind: module
doc: basics
slug: 03-stacks-queues-hash-tables
part: 1
tags: [computer-science, data-structures, stack, queue, hash-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Stacks, queues and hash tables: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [arrays and linked lists](../02-arrays-and-linked-lists/basics.en.md) · **Time:** ~1 h

## What this module is about

The array and the linked list from [module 02](../02-arrays-and-linked-lists/basics.en.md) store a sequence. More often something else matters: in what order to process elements or how quickly to find a value by key. A stack, a queue and a hash table serve this. By the end of the module the reader can:

- apply a stack (LIFO) and a queue (FIFO) and choose the right implementation in Python;
- explain how a hash table searches by key in `O(1)` on average;
- describe collisions, chains and the load factor;
- use `dict`, `set` and `Counter` instead of scanning.

## The model: a stack of plates, a checkout queue and a card file

A **stack** is a stack of plates: you take the last one put down (LIFO: last in, first out). Undo and bracket checking work this way. A **queue** is a checkout line: people are served in order of arrival (FIFO). A **hash table** is a card file with a cabinet of drawers: a **hash function** turns a key into a number and the number into a drawer number so the needed card is found at once and not by leafing through all. If two keys get one drawer that is a **collision**; they are kept as a chain inside the drawer. When drawers overflow the cabinet is enlarged and the cards are laid out again.

```mermaid
flowchart LR
  K["key"] --> H["hash(key)"] --> I["index = hash mod size"] --> S["slot: chain of pairs"]
  S --> V["value"]
```

## Why it matters

Often what matters is not random access but order — what to process next — or fast lookup: what is attached to this key.

## Stack

LIFO (last in, first out). The classic task is checking brackets:

```python
def balanced(text):
    pairs = {")": "(", "]": "[", "}": "{"}
    stack = []
    for ch in text:
        if ch in pairs.values():
            stack.append(ch)
        elif ch in pairs:
            if not stack or stack.pop() != pairs[ch]:
                return False
    return not stack

print(balanced("a[(b)]{}"), balanced("([)]"), balanced("(("))
```

```text
True False False
```

## Queue

FIFO (first in, first out): serve in order of arrival.

```python
from collections import deque

jobs = deque(["build", "test"])
jobs.append("deploy")
while jobs:
    print(jobs.popleft(), end=" ")
```

```text
build test deploy
```

`list.pop(0)` shifts every element and costs `O(n)`; `deque.popleft` costs `O(1)`.

## Hash table

A hash function turns a key into a number, and the number into a slot. So lookup does not depend on the number of elements (on average).

```mermaid
flowchart LR
    K["key"] --> H["hash(key)"] --> I["index = hash mod size"] --> S["slot"]
```

In Python these are `dict` (key → value) and `set` (keys only).

```python
from collections import Counter

counts = {}
for word in "to be or not to be".split():
    counts[word] = counts.get(word, 0) + 1
print(counts)
print(Counter("to be or not to be".split()).most_common(2))
```

```text
{'to': 2, 'be': 2, 'or': 1, 'not': 1}
[('to', 2), ('be', 2)]
```

`dict` preserves key insertion order.

## A scenario: your own hash table with chains

A table of ten words shows three ideas at once: collisions (different keys in one slot), chains inside a slot and rebuilding on growth. The hash here is simple, the sum of character codes: the words `tea`, `eat`, `ate` are anagrams and always collide. The built-in `hash()` for strings in Python is random between runs so it does not suit reproducible output.

```python
class HashTable:
    """A hash table with chaining: every slot holds a list of (key, value) pairs."""

    def __init__(self, size=4):
        self.slots = [[] for _ in range(size)]
        self.count = 0

    def _slot(self, key):
        # A fixed hash instead of hash(): str hashes change between Python runs.
        return sum(map(ord, key)) % len(self.slots)

    def put(self, key, value):
        slot = self.slots[self._slot(key)]
        for i, (k, _) in enumerate(slot):
            if k == key:
                slot[i] = (key, value)
                return
        slot.append((key, value))
        self.count += 1
        if self.count > 2 * len(self.slots):      # load factor too high: grow and rehash
            self._grow()

    def get(self, key):
        for k, v in self.slots[self._slot(key)]:
            if k == key:
                return v
        raise KeyError(key)

    def _grow(self):
        old = [pair for slot in self.slots for pair in slot]
        self.slots = [[] for _ in range(len(self.slots) * 2)]
        self.count = 0
        for k, v in old:
            self.put(k, v)

    def longest_chain(self):
        return max(len(slot) for slot in self.slots)

table = HashTable()
for name in ["tea", "eat", "ate", "milk", "bread", "apple", "pear", "plum", "fig", "kiwi"]:
    table.put(name, len(name))
    print(f"{name:>6}: slots={len(table.slots):>2}, longest chain={table.longest_chain()}")
print(table.get("kiwi"), table.get("tea"))

# Why dict keys must be immutable:
try:
    {["a", "list"]: 1}
except TypeError as error:
    print("TypeError:", error)
```

```text
   tea: slots= 4, longest chain=1
   eat: slots= 4, longest chain=2
   ate: slots= 4, longest chain=3
  milk: slots= 4, longest chain=3
 bread: slots= 4, longest chain=4
 apple: slots= 4, longest chain=5
  pear: slots= 4, longest chain=5
  plum: slots= 4, longest chain=6
   fig: slots= 8, longest chain=4
  kiwi: slots= 8, longest chain=4
4 3
TypeError: unhashable type: 'list'
```

### Walkthrough

- Three anagrams land in one slot: a chain of length 3 right after `ate`. A search in such a chain goes by scanning so long chains turn `O(1)` into `O(n)`.
- When the number of pairs exceeds twice the number of slots (the load factor is above 2) the table doubles and all pairs are redistributed (`_grow`). It is an expensive but rare operation; that is why insertion stays `O(1)` **amortized** (like the growth of a list in [module 02](../02-arrays-and-linked-lists/basics.en.md)).
- The quality of the hash function decides everything: a good one spreads keys evenly and a bad one (like the sum of codes) makes clumps.
- Dictionary keys must be immutable: a list as a key gives `TypeError: unhashable type: 'list'` because changing a key in place would change its hash and "lose" the value.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| nesting checks (brackets, tags), undo | a stack (`list.append`/`pop`) | a queue |
| processing in order of arrival (jobs, breadth-first traversal) | a queue (`deque`) | `list.pop(0)` |
| fast lookup by key, counting, uniqueness | `dict`, `set`, `Counter` | scanning a list (`O(n)`) |
| data must be ordered by key | a sorted list or a tree ([module 06](../06-trees/basics.en.md)) | a hash table (the order is not by key) |
| mutable keys (lists) | convert to a `tuple` or a string | a list as a key (`TypeError`) |

Comparison with analogues: A hash table gives lookup in `O(1)` on average but is not ordered by key and in the worst case (many collisions) drops to `O(n)`; a balanced tree gives `O(log n)` and order. In Python `dict` has preserved insertion order since 3.7 but that is not order by key. Other languages have the same structures for a stack and a queue (`Stack<T>`, `Queue<T>` in C#, channels and slices in Go). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does `balanced("([)]")` return and why?
2. Why does `put` in the example rebuild the table when there are many pairs?
3. What happens if a list is used as a dictionary key?

<details>
<summary>Answers</summary>

1. `False`: after `(` and `[` the bracket `)` does not match the stack top `[`; the stack checks nesting and not only the count.
2. Long chains slow search; when the table grows the chains get shorter. A rare expensive rebuild gives `O(1)` amortized.
3. `TypeError: unhashable type: 'list'`: a mutable object cannot be hashed otherwise changing a key would break lookup.

</details>

## Beginner mistakes

- ❌ `stack.pop()` without checking for emptiness → ✅ `if stack:`.
- ❌ `d[key]` for a possibly missing key → ✅ `d.get(key, default)` or `defaultdict`.
- ❌ A list as a key → ✅ a tuple: a list is mutable and unhashable.

## Summary

- A stack (LIFO) and a queue (FIFO) define the processing order; a queue is built on `deque`.
- A hash table turns a key into a slot number with a hash function: search, insertion and deletion are `O(1)` on average.
- Collisions are resolved with chains; at a high load the table grows and redistributes keys.
- Keys must be hashable (immutable); a hash table gives no order by key.
- `dict`, `set` and `Counter` instead of scanning a list turn `O(n)` into `O(1)`.

**Next:** how to split a task into smaller ones of the same kind — recursion and binary search — in [module 04](../04-recursion-and-binary-search/basics.en.md).

## Related materials

- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [Python: Using Lists as Stacks and Queues](https://docs.python.org/3/tutorial/datastructures.html#using-lists-as-stacks)
- [Python: Mapping Types — dict](https://docs.python.org/3/library/stdtypes.html#mapping-types-dict)
