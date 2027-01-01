---
title: "Quiz: 04 · Broadcasting"
lang: en
track: numpy
kind: module
doc: quiz
slug: 04-broadcasting
part: 1
tags: [numpy, broadcasting, shape, newaxis]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Quiz: 04 · Broadcasting

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is the shape of the sum of the arrays `(3, 4)` and `(4,)`?

- A) `(3, 4)`
- B) `(4,)`
- C) `(7, 4)`
- D) an error

<details>
<summary>Answer</summary>


**A.** The last sizes are equal, and the row is applied to each of the three. → [Basics](basics.en.md)


</details>

## 2. 🟢 `sales` is 3 products × 7 days, `price` is 3 prices. How to get the revenue?

- A) `sales * price`
- B) `sales * price[:, np.newaxis]`
- C) `sales @ price`
- D) `sales * price.T`

<details>
<summary>Answer</summary>


**B.** The column `(3, 1)` is needed. A and D compare 7 and 3: transposing a row changes nothing. C requires 7 and 3 to match. → [Basics](basics.en.md)


</details>

## 3. 🟢 Which pairs are compatible? (several are correct)

- A) `(5, 1)` and `(1, 6)`
- B) `(2, 3)` and `(2,)`
- C) `(4, 3)` and `(1,)`
- D) `(4, 3)` and `(4, 1)`

<details>
<summary>Answer</summary>


**A, C, D.** In B 3 and 2 are compared from the end. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `a[:, np.newaxis]` do with an array of the shape `(5,)`?

- A) `(5, 1)`
- B) `(1, 5)`
- C) `(5, 5)`
- D) copies it

<details>
<summary>Answer</summary>


**A.** The new axis is added after the existing one. → [Basics](basics.en.md)


</details>

## 5. 🟢 A 7×7 sales table is multiplied by 7 product prices without `newaxis`. What happens?

<details>
<summary>Answer</summary>


There is no error, but the prices are applied to the columns (days), not to the rows (products): a row is always treated as a row. → [Basics](basics.en.md)


</details>

## 6. 🟡 The shape of `a[:, None, :] - b[None, :, :]` for `a` `(100, 3)` and `b` `(20, 3)`:

- A) `(100, 20)`
- B) `(100, 20, 3)`
- C) `(120, 3)`
- D) an error

<details>
<summary>Answer</summary>


**B.** All pairs, by three coordinates. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How to subtract from every row its mean?

- A) `a - a.mean()`
- B) `a - a.mean(axis=1)`
- C) `a - a.mean(axis=1, keepdims=True)`
- D) `a - a.mean(axis=0)`

<details>
<summary>Answer</summary>


**C.** The total stays a column. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why can pairwise differences exhaust the memory if broadcasting does not copy the operands?

<details>
<summary>Answer</summary>


The operands are not copied, but the result is a real array of the size n×m×d. Blocks or special functions help. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 What is the stride along a stretched axis?

- A) `itemsize`
- B) 1
- C) 0
- D) the size of the axis

<details>
<summary>Answer</summary>


**C.** The address does not change, the same cell is read. → [Expert](expert.en.md)


</details>

## 10. 🔴 `y` has the shape `(n,)`, `pred` has `(n, 1)`. What is wrong with `((y - pred) ** 2).mean()`?

<details>
<summary>Answer</summary>


The difference becomes an n×n table, and the mean is computed over all pairs. The shapes must be aligned: `pred.ravel()`. → [Expert](expert.en.md)


</details>

## 11. 🔴 `row` has the shape `(3,)`, `table` has `(2, 3)`. What happens on `row += table`?

- A) `row` becomes `(2, 3)`
- B) `ValueError`
- C) the first row is added
- D) both rows are added

<details>
<summary>Answer</summary>


**B.** The target is not stretched. → [Expert](expert.en.md)


</details>
