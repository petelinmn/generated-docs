---
title: "Quiz: Bit manipulation"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 04b-bit-manipulation
part: 1
tags: [algorithms, bit-manipulation, bitmask, xor]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Quiz: Bit manipulation

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is `1 << 3`?

<details><summary>Answer</summary>

8.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How do you check a bit?

- A) `flags | MASK`
- B) `flags & MASK`
- C) `flags ^ MASK`
- D) `flags >> MASK`

<details><summary>Answer</summary>

**B.**

</details>

## 3. 🟢 What does `print(12 & (12 - 1), 12 & -12)` print?

<details><summary>Answer</summary>

```text
8 4
```

</details>

## 4. 🟢 What does `^` mean?

<details><summary>Answer</summary>

Exclusive "or", not a power.

</details>

## 5. 🟡 What does `single([4, 1, 2, 1, 2])` print?

<details><summary>Answer</summary>

```text
4
```

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements

- [ ] A) `a ^ a == 0`.
- [ ] B) n elements have n² subsets.
- [ ] C) `(1 << n) - 1` is a mask of n ones.
- [ ] D) `x & ~m` sets bits.

<details><summary>Answer</summary>

**A, C.**

</details>

## 7. 🟡 Find the bug: `if flags & SHIPPED == True:`

<details><summary>Answer</summary>

`4 == True` is compared, which is false. Use `if flags & SHIPPED:`.

</details>

## 8. 🔴 What does `print(~5, -5 >> 1)` print?

<details><summary>Answer</summary>

```text
-6 -3
```

→ [Expert](expert.en.md)

</details>

## 9. 🔴 What is `1 + 1 << 2`?

<details><summary>Answer</summary>

8.

</details>

## 10. 🔴 Why a mask in the assignment problem?

<details><summary>Key points of a good answer</summary>

- the state is the set of taken jobs;
- subproblems are reused;
- O(2ⁿ·n) instead of O(n!).

</details>
