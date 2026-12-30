---
title: "Quiz: Two pointers and sliding window"
lang: en
track: algorithms
kind: module
doc: quiz
slug: 04a-two-pointers
part: 1
tags: [algorithms, two-pointers, sliding-window, prefix-sums]
versions: "Python 3.13"
status: draft
updated: 2026-12-29
---

# Quiz: Two pointers and sliding window

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 The precondition of `pair_with_sum`?

- A) no duplicates
- B) the array is sorted
- C) even length
- D) positive numbers

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Complexity of `best_window`?

<details><summary>Answer</summary>

O(n) after the first sum.

</details>

## 3. 🟢 What does `best_window([4, 2, 9, 1, 7, 3], 3)` print?

<details><summary>Answer</summary>

```text
17
```

The window `9, 1, 7`.

</details>

## 4. 🟢 Why `left < right` rather than `<=`?

<details><summary>Answer</summary>

Otherwise one element is taken as a pair.

</details>

## 5. 🟡 What does `longest_unique("abba")` print?

<details><summary>Answer</summary>

```text
2
```

→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements

- [ ] A) A variable sum window needs non-negative numbers.
- [ ] B) Prefix sums work with any signs.
- [ ] C) An inner `while` always gives O(n²).
- [ ] D) A monotonic deque runs in O(n·k).

<details><summary>Answer</summary>

**A, B.**

</details>

## 7. 🟡 Find the bug: a window maximum using `list.pop(0)`.

<details><summary>Answer</summary>

`pop(0)` is linear: use `deque.popleft()`.

</details>

## 8. 🟡 How do you count segments with sum X?

<details><summary>Key points of a good answer</summary>

- a prefix;
- a dictionary of prefix frequencies;
- look up `prefix - X`.

</details>

## 9. 🔴 Why is `min_len_at_least([3, -2, 5], 5)` wrong?

<details><summary>Answer</summary>

A negative number breaks monotonicity: the window does not shrink to `[5]`.

</details>

## 10. 🔴 How do you get "exactly K distinct"?

<details><summary>Answer</summary>

`atMost(K) - atMost(K-1)`.
→ [Expert](expert.en.md)

</details>
