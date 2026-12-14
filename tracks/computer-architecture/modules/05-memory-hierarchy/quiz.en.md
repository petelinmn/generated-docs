---
title: "Quiz: memory hierarchy and caches"
lang: en
track: computer-architecture
kind: module
doc: quiz
slug: 05-memory-hierarchy
part: 2
tags: [computer-science, computer-architecture, cache, memory-hierarchy, locality, false-sharing]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: memory hierarchy and caches

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is spatial locality?

- A) re-accessing the same data
- B) accessing nearby addresses
- C) storing data near the CPU

<details><summary>Answer</summary>

**B.** A is temporal locality; C describes the cache, not a program property.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Typical x86-64 cache line size?

- A) 4 B
- B) 64 B
- C) 4 KiB

<details><summary>Answer</summary>

**B.** 4 bytes is an `int`, 4 KiB is a virtual memory page.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
print(0x1000 // 64 % 64, 0x1040 // 64 % 64)
```

<details><summary>Answer</summary>

```text
0 1
```

Adjacent lines go to adjacent sets.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Which is slower for row-major storage: row or column traversal?

<details><summary>Answer</summary>

Column traversal.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which miss is unavoidable on first access?

<details><summary>Answer</summary>

Compulsory.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the issue: two threads increment adjacent counters in an array

<details><summary>Answer</summary>

False sharing: the counters share a line. Separate them or accumulate locally.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 32 KiB, 8-way, 64 B lines. How many sets?

<details><summary>Answer</summary>

64\.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How do you reduce misses transposing a big matrix?

<details><summary>Answer</summary>

Process blocks that fit in cache.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why does LRU fail on a loop of N+1 items with capacity N?

<details><summary>Answer</summary>

It always evicts exactly the item needed next.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

How would you speed up summing one field over a million objects?

<details><summary>Key points of a good answer</summary>

- Keep the field in its own dense array.
- Traverse sequentially.
- Use a compact type.
- Consider vectorization.
- Confirm with a profile.

→ [Expert](expert.en.md)

</details>
