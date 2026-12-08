---
title: "Quiz: stacks, queues and hash tables"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 03-stacks-queues-hash-tables
part: 1
tags: [computer-science, data-structures, stack, queue, hash-table]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: stacks, queues and hash tables

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does the code print?

```python
stack = []
for x in "abc":
    stack.append(x)
print(stack.pop() + stack.pop())
```

<details><summary>Answer</summary>

```text
cb
```

LIFO: the last one comes off first.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What should implement a queue?

- A) `list` with `pop(0)`
- B) `collections.deque`
- C) `set`
- D) `tuple`

<details><summary>Answer</summary>

**B.** Both ends in `O(1)`. A works but in `O(n)`; C has no queue order, D is immutable.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is the average cost of a `dict` lookup by key?

- A) `O(1)`
- B) `O(log n)`
- C) `O(n)`
- D) `O(n log n)`

<details><summary>Answer</summary>

**A.** The slot is computed from the hash. B is about trees, C about the worst case.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Find the bug

```python
seen = set()
try:
    for point in [[1, 2], [3, 4]]:
        seen.add(point)
except TypeError:
    print("TypeError")
```

<details><summary>Answer</summary>

A list is put into a set, but it is mutable and unhashable. Use `seen.add(tuple(point))`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Why does a monotonic stack run in `O(n)` despite the nested `while`?

<details><summary>Answer</summary>

Each element is pushed once and popped at most once, so there are at most `2n` operations.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements

- [ ] A) When the table grows, element slots are recomputed
- [ ] B) A good hash function avoids collisions entirely for any keys
- [ ] C) Equal objects must have equal hashes
- [ ] D) `set` iteration order matches insertion order

<details><summary>Answer</summary>

**A, C.** The slot number depends on the table size. B is wrong: there are more possible keys than slots. D: `set` order is not guaranteed.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What happens to a class that defines only `__eq__`?

- A) the hash stays identity-based
- B) its objects become unhashable
- C) the hash is computed from the fields
- D) an error when the class is declared

<details><summary>Answer</summary>

**B.** Python sets `__hash__ = None` so that consistency is not broken.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is the load factor?

<details><summary>Answer</summary>

The number of elements divided by the number of slots. The higher it is, the more collisions, so the table grows.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does the code print?

```python
d = {True: "a", 1: "b", 1.0: "c"}
print(len(d), d)
```

<details><summary>Answer</summary>

```text
1 {True: 'c'}
```

All three keys are equal; the first key and the last value are kept.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

Why is it dangerous to change a field of an object that sits in a `set`?

<details><summary>Key points of a good answer</summary>

- The entry is placed by the old hash.
- The object is found neither by the new value nor by the old one.
- Fix: immutable keys (`frozen=True`, tuples).

</details>
