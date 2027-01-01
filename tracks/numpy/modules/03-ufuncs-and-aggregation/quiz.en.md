---
title: "Quiz: 03 · Operations and aggregates"
lang: en
track: numpy
kind: module
doc: quiz
slug: 03-ufuncs-and-aggregation
part: 1
tags: [numpy, ufunc, aggregation, axis, nan]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Quiz: 03 · Operations and aggregates

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The shape of `sales` is `(3 products, 7 days)`. How to get the weekly sales of every product?

- A) `sales.sum()`
- B) `sales.sum(axis=0)`
- C) `sales.sum(axis=1)`
- D) `sales.sum(axis=7)`

<details>
<summary>Answer</summary>


**C.** The axis of days disappears. B gives totals by day, A one number, D an error. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `np.array([3, 9, 4]).argmax()` return?

- A) 9
- B) 1
- C) 2
- D) `[9]`

<details>
<summary>Answer</summary>


**B.** A position, not a value. → [Basics](basics.en.md)


</details>

## 3. 🟢 `np.array([1.0, np.nan, 3.0]).sum()`:

- A) `4.0`
- B) `nan`
- C) an error
- D) `0.0`

<details>
<summary>Answer</summary>


**B.** A gap spreads to the result; `nansum` gives 4.0. → [Basics](basics.en.md)


</details>

## 4. 🟢 How to find gaps?

- A) `a == np.nan`
- B) `a is np.nan`
- C) `np.isnan(a)`
- D) `a == None`

<details>
<summary>Answer</summary>


**C.** `nan` is not equal even to itself. → [Basics](basics.en.md)


</details>

## 5. 🟢 An element-wise maximum of two arrays is needed:

- A) `np.max(a, b)`
- B) `np.maximum(a, b)`
- C) `max(a, b)`
- D) `a.max(b)`

<details>
<summary>Answer</summary>


**B.** In A and D the second argument is the axis, C raises an error about the truth of an array. → [Basics](basics.en.md)


</details>

## 6. 🟡 What is `keepdims=True` good for?

- A) it speeds up the sum
- B) it leaves the folded axis with length 1, so the table can be divided by the total
- C) it keeps the type
- D) it forbids copying

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 `counts = np.array([1, 2]); counts *= 1.5`. What happens?

- A) `[1.5 3.]`
- B) `[1 3]`
- C) `UFuncTypeError`
- D) `[1 2]`

<details>
<summary>Answer</summary>


**C.** A fractional result cannot be written to an integer array. It is a subclass of `TypeError`. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Three shops, average receipts 100, 200, 300, orders 1, 1 and 8. What is the overall average receipt?

- A) 200
- B) 270
- C) 300
- D) 60

<details>
<summary>Answer</summary>


**B.** (100 + 200 + 2400) / 10. A mean of means (A) ignores the number of orders. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 What is wrong with `np.divide(a, b, where=b > 0)`?

<details>
<summary>Answer</summary>


There is no `out`: the places where the condition is false stay uninitialized. `out=np.zeros_like(a, dtype=float)` is needed. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Why is `series.std()` in pandas larger than `array.std()`?

<details>
<summary>Answer</summary>


pandas divides by n − 1 (`ddof=1`), NumPy by n (`ddof=0`). → [Expert](expert.en.md)


</details>

## 11. 🔴 What does `np.array([7, 4]) // np.array([0, 2])` return?

- A) a `ZeroDivisionError`
- B) `[inf 2]`
- C) `[0 2]` and a warning
- D) `[nan 2]`

<details>
<summary>Answer</summary>


**C.** Integers have no `inf` and `nan`. → [Expert](expert.en.md)


</details>

## 12. 🔴 Why is `sum()` of a million numbers `0.1` more accurate than a `for` loop?

<details>
<summary>Answer</summary>


NumPy adds in pairs: every number takes part in about log n additions instead of n, and the rounding error grows more slowly. → [Expert](expert.en.md)


</details>
