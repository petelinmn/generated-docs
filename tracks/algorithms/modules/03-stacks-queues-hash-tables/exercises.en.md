---
title: "Exercises: stacks, queues and hash tables"
lang: en
track: algorithms
kind: module
doc: exercises
slug: 03-stacks-queues-hash-tables
part: 1
tags: [computer-science, data-structures, stack, queue, hash-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: stacks, queues and hash tables

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Anagram groups

**Task:** group words made of the same letters.

**Expected result:**

```text
["eat", "tea", "tan", "ate", "nat"] -> [["eat", "tea", "ate"], ["tan", "nat"]]
```

<details><summary>Hint</summary>

What is the same for all anagrams?

</details>

<details><summary>Solution</summary>

```python
from collections import defaultdict

def group_anagrams(words):
    groups = defaultdict(list)
    for word in words:
        groups["".join(sorted(word))].append(word)
    return list(groups.values())

print(group_anagrams(["eat", "tea", "tan", "ate", "nat"]))
```

```text
[['eat', 'tea', 'ate'], ['tan', 'nat']]
```

The sorted letters are the shared key. Time `O(n·L log L)` for words of length `L`.

</details>

## 2. 🟡 A queue from two stacks

**Task:** implement queue `push` and `pop` using only two lists as stacks.

**Expected result:**

```text
push 1, push 2, pop -> 1, push 3, pop -> 2, pop -> 3
```

<details><summary>Hint</summary>

Moving from one stack to the other reverses the order.

</details>

<details><summary>Solution</summary>

```python
class Queue:
    def __init__(self):
        self.inbox, self.outbox = [], []

    def push(self, x):
        self.inbox.append(x)

    def pop(self):
        if not self.outbox:
            while self.inbox:
                self.outbox.append(self.inbox.pop())
        return self.outbox.pop()

q = Queue()
q.push(1)
q.push(2)
first = q.pop()
q.push(3)
print(first, q.pop(), q.pop())
```

```text
1 2 3
```

Every element is moved once, so `pop` is amortized `O(1)`.

</details>

## 3. 🔴 LRU cache

**Task:** a cache of `capacity` entries with `get` and `put` in `O(1)`; on overflow the least recently used one is evicted.

**Expected result:**

```text
capacity 2: put a, put b, get a, put c -> keys a, c
```

<details><summary>Hint</summary>

`OrderedDict.move_to_end` and `popitem(last=False)`.

</details>

<details><summary>Solution</summary>

```python
from collections import OrderedDict

class LRUCache:
    def __init__(self, capacity):
        self.capacity, self.data = capacity, OrderedDict()

    def get(self, key):
        if key not in self.data:
            return None
        self.data.move_to_end(key)
        return self.data[key]

    def put(self, key, value):
        self.data[key] = value
        self.data.move_to_end(key)
        if len(self.data) > self.capacity:
            self.data.popitem(last=False)

cache = LRUCache(2)
cache.put("a", 1)
cache.put("b", 2)
cache.get("a")
cache.put("c", 3)
print(list(cache.data))
```

```text
['a', 'c']
```

The order in the dictionary reflects recency: the front is the eviction candidate.

</details>
