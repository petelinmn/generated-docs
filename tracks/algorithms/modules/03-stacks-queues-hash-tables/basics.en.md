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
updated: 2026-12-08
---

# Stacks, queues and hash tables: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [arrays and linked lists](../02-arrays-and-linked-lists/basics.en.md) · **Time:** ~1 h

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

## Beginner mistakes

- ❌ `stack.pop()` without checking for emptiness → ✅ `if stack:`.
- ❌ `d[key]` for a possibly missing key → ✅ `d.get(key, default)` or `defaultdict`.
- ❌ A list as a key → ✅ a tuple: a list is mutable and unhashable.

## Related materials

- [Python types and data structures](../../../python/modules/02-types-and-data-structures/overview.en.md)
- Next: [advanced theory](advanced.en.md)

## Sources

- [Python: Using Lists as Stacks and Queues](https://docs.python.org/3/tutorial/datastructures.html#using-lists-as-stacks)
- [Python: Mapping Types — dict](https://docs.python.org/3/library/stdtypes.html#mapping-types-dict)
