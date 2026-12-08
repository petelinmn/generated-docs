---
title: "Stacks, queues and hash tables: expert"
lang: en
track: algorithms
kind: module
doc: expert
slug: 03-stacks-queues-hash-tables
part: 1
tags: [computer-science, data-structures, stack, queue, hash-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Stacks, queues and hash tables: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A CPython `dict` is a table with **open addressing**: a separate sparse array of indexes and a dense array of entries in insertion order (hence the preserved order). The table grows when about two thirds full. These are implementation details; the only language guarantee is insertion order.

Hashes of strings and bytes are randomized on every run (protection against collision attacks; controlled by `PYTHONHASHSEED`). The hash of a small integer is the number itself:

```python
print(hash(1), hash(12345), hash(-1), hash(1.0) == hash(1))
```

```text
1 12345 -2 True
```

In CPython `-1` is reserved as an error marker at the C level, so `hash(-1)` is `-2`.

## Reference

### Standard library structures

| Task | Type | Main operations |
|---|---|---|
| stack | `list` | `append`, `pop`, `[-1]` |
| queue, deque | `collections.deque` | `append`, `popleft`, `appendleft`, `pop` |
| thread-safe queue | `queue.Queue`, `LifoQueue` | `put`, `get`, blocking |
| queue for asyncio | `asyncio.Queue` | `await put`, `await get` |
| priority queue | `heapq`, `queue.PriorityQueue` | `heappush`, `heappop` |
| dictionary | `dict` | `get`, `setdefault`, `pop`, `\|` |
| set | `set`, `frozenset` | `\|`, `&`, `-`, `^` |
| with a default value | `defaultdict` | the factory is called on `d[key]` |
| counting | `Counter` | `most_common`, `+`, `-` |
| order with rearranging | `OrderedDict` | `move_to_end`, `popitem(last=False)` |
| combined view of dicts without copying | `ChainMap` | lookup along the chain |

### Complexity of `dict` and `set`

| Operation | Average | Worst |
|---|---|---|
| lookup, insert, delete | `O(1)` | `O(n)` |
| iteration | `O(n)` | `O(n)` |
| `a & b` for sets | `O(min(len(a), len(b)))` | `O(len(a)·len(b))` |

## Gotchas

### `1`, `1.0` and `True` are one key

```python
d = {1: "int"}
d[1.0] = "float"
d[True] = "bool"
print(d)
```

```text
{1: 'bool'}
```

They are equal and have equal hashes. The key stays the first inserted, the value is the last.

### A mutated key gets lost

```python
class Box:
    def __init__(self, value):
        self.value = value
    def __eq__(self, other):
        return self.value == other.value
    def __hash__(self):
        return hash(self.value)

box = Box(1)
table = {box: "here"}
box.value = 2
print(box in table, Box(1) in table, len(table))
```

```text
False False 1
```

The entry sits under the old hash while equality is already new.

### `defaultdict` creates a key on read

```python
from collections import defaultdict

d = defaultdict(list)
if d["missing"]:
    pass
print(dict(d), "other" in d, d.get("other"))
```

```text
{'missing': []} False None
```

`in` and `get` do not create the key.

### Changing size during iteration

```python
d = {"a": 1, "b": 2}
try:
    for key in d:
        d[key + "x"] = 0
except RuntimeError as error:
    print(error)
```

```text
dictionary changed size during iteration
```

## Trade-offs and alternatives

| You need | Use |
|---|---|
| lookup by key | hash table |
| key order and ranges | sorted array with `bisect`, search tree |
| string prefixes | trie |
| "maybe present" in little memory | Bloom filter |
| a queue between services | [message broker](../../../rabbitmq/overview.en.md) |

## Interview questions

**1. How do you build a queue from two stacks?**

<details><summary>Answer</summary>

Push into the input one, pop from the output one; when the output is empty, move everything over. Amortized `O(1)`.

</details>

**2. How do you get the minimum of a stack in `O(1)`?**

<details><summary>Answer</summary>

Store next to each element the minimum at that moment.

</details>

**3. What is a collision and how is it resolved?**

<details><summary>Answer</summary>

Different keys landed in the same slot. Chaining or open addressing.

</details>

**4. What does CPython's `dict` use?**

<details><summary>Answer</summary>

Open addressing.

</details>

**5. Why can't a list be a key?**

<details><summary>Answer</summary>

It is mutable: a content hash would change and the entry would be lost. So it has no `__hash__`.

</details>

**6. Why does `hash("a")` differ between runs?**

<details><summary>Answer</summary>

String hash randomization against collision attacks. Do not persist such hashes.

</details>

**7. Must equal hashes mean equal objects?**

<details><summary>Answer</summary>

No. The reverse is required: equal objects have equal hashes.

</details>

**8. Why is a ring buffer convenient for a fixed-size queue?**

<details><summary>Answer</summary>

Head and tail indexes wrap around: no shifting and no allocations.

</details>

**9. How do you find the first non-repeating character?**

<details><summary>Answer</summary>

Count frequencies, then walk the string a second time: `O(n)`.

</details>

**10. What happens if all keys have the same hash?**

<details><summary>Answer</summary>

The table still works correctly, but operations become `O(n)` and building it `O(n²)`.

</details>

## Cheat sheet

| Sign of the task | Structure |
|---|---|
| nesting, undo | stack |
| order of arrival | queue |
| next greater | monotonic stack |
| "seen before?" | `set` |
| frequencies | `Counter` |

## Related materials

- [Consistent hashing](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md)
- [Python data model](../../../python/modules/17-data-model-internals/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Python: `object.__hash__`](https://docs.python.org/3/reference/datamodel.html#object.__hash__)
- [Python: PYTHONHASHSEED](https://docs.python.org/3/using/cmdline.html#envvar-PYTHONHASHSEED)
- [CPython: dictobject.c](https://github.com/python/cpython/blob/main/Objects/dictobject.c)
- [Python: queue](https://docs.python.org/3/library/queue.html)
