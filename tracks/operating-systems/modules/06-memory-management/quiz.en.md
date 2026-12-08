---
title: "Quiz: memory management"
lang: en
track: operating-systems
kind: module
doc: quiz
slug: 06-memory-management
part: 2
tags: [computer-science, operating-systems, memory-allocator, fragmentation, segmentation, memory-leak]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Quiz: memory management

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 90 bytes free in three pieces of 30, 50 needed. This is…

- A) internal fragmentation
- B) external
- C) a leak

<details><summary>Answer</summary>

**B.** Memory is free but not contiguous. Internal means slack inside a block, and nothing leaked.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the buddy system give for 100 bytes?

- A) 100
- B) 112
- C) 128

<details><summary>Answer</summary>

**C.** The nearest power of two. 100 and 112 are not powers of two.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does the code print?

```python
print(64 ^ 32, 96 ^ 32)
```

<details><summary>Answer</summary>

```text
96 64
```

These are buddies of size 32.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 When is an arena convenient?

<details><summary>Answer</summary>

When all objects die at the same time.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Does GC help with an ever-growing cache dictionary?

<details><summary>Answer</summary>

No: the objects are reachable.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Find the bug: a pointer is used after `free`

<details><summary>Answer</summary>

Use-after-free: the block may be reissued; behaviour is undefined.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why coalesce neighbours?

<details><summary>Answer</summary>

To recreate large contiguous regions.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why does CPython need a cycle collector?

<details><summary>Answer</summary>

Objects in a cycle keep non-zero counts even when unreachable.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How does paging solve external fragmentation?

<details><summary>Answer</summary>

Any free frame serves any page.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question

A service grows by 100 MB a day. What is your plan?

<details><summary>Key points of a good answer</summary>

- Rule out warm-up.
- Heap snapshots over time and a diff.
- Caches, subscriptions, global collections.
- Native libraries.
- Limits and alerts until fixed.

→ [Expert](expert.en.md)

</details>
