---
title: "Quiz: 01 · NumPy arrays"
lang: en
track: pandas
kind: module
doc: quiz
slug: 01-numpy-arrays
part: 1
tags: [numpy, arrays, vectorization, broadcasting, dtype]
versions: "NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Quiz: 01 · NumPy arrays

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 `np.array([1, 2]) * 2`:

- A) `[1, 2, 1, 2]`
- B) `[2 4]`
- C) an error
- D) `6`

<details>
<summary>Answer</summary>


**B.** Repetition is what lists do. → [Basics](basics.en.md)


</details>

## 2. 🟢 An array of shape `(3, 4)`, `a.sum(axis=0).shape`:

- A) `(3,)`
- B) `(4,)`
- C) `()`
- D) `(3, 4)`

<details>
<summary>Answer</summary>


**B.** Dimension 0 disappears. → [Basics](basics.en.md)


</details>

## 3. 🟢 How to select the positive elements?

- A) `a[a > 0]`
- B) `a.filter(> 0)`
- C) `a if a > 0`
- D) `a.positive()`

<details>
<summary>Answer</summary>


**A.** → [Basics](basics.en.md)


</details>

## 4. 🟢 How many `dtype`s does an array have?

- A) one per element
- B) one
- C) one per row
- D) none

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟡 Adding shapes `(2, 3)` and `(2,)`:

- A) `(2, 3)`
- B) an error
- C) `(2, 2)`
- D) `(6,)`

<details>
<summary>Answer</summary>


**B.** From the end, 3 and 2 are compared. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 `v = a[1:4]; v[0] = 9`. What about `a`?

- A) unchanged
- B) `a[1]` becomes 9
- C) an error
- D) `a[0]` becomes 9

<details>
<summary>Answer</summary>


**B.** A slice is a view. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `argsort` return?

- A) sorted values
- B) positions in sorted order
- C) the maximum
- D) a copy of the array

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🔴 `np.array([120], dtype=np.int8) * 2`:

<details>
<summary>Answer</summary>


`[-16]`: overflow without an error. → [Expert](expert.en.md)


</details>

## 9. 🔴 `ints = np.array([1, 2]); ints[0] = 7.9` gives:

<details>
<summary>Answer</summary>


`[7 2]`: the fraction is dropped. → [Expert](expert.en.md)


</details>

## 10. 🔴 What does `np.array([1.0, np.nan]).mean()` return?

<details>
<summary>Answer</summary>


`nan`; use `np.nanmean` to skip it. → [Expert](expert.en.md)


</details>
