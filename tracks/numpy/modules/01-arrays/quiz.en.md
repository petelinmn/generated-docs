---
title: "Quiz: 01 · Arrays"
lang: en
track: numpy
kind: module
doc: quiz
slug: 01-arrays
part: 1
tags: [numpy, arrays, dtype, shape, vectorization]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Quiz: 01 · Arrays

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `print(np.array([1, 2]) * 3)` print?

- A) `[1 2 1 2 1 2]`
- B) `[3 6]`
- C) `9`
- D) an error

<details>
<summary>Answer</summary>


**B.** Multiplication is element-wise. A is the behavior of a list, C would be the sum of the result. → [Basics](basics.en.md)


</details>

## 2. 🟢 The `shape` of an array is `(3, 7)`, rows are products, columns are days. What does `len(a)` return?

- A) 3
- B) 7
- C) 21
- D) 2

<details>
<summary>Answer</summary>


**A.** `len` is the size of the first axis. 21 is `size`, 2 is `ndim`. → [Basics](basics.en.md)


</details>

## 3. 🟢 `np.array([1, 2.5, 3]).dtype`:

- A) `int64`
- B) `object`
- C) `float64`
- D) every element has its own

<details>
<summary>Answer</summary>


**C.** There is one type, and it must hold all the values. → [Basics](basics.en.md)


</details>

## 4. 🟢 How to create a table of zeros with 2 rows and 3 columns?

- A) `np.zeros(2, 3)`
- B) `np.zeros((2, 3))`
- C) `np.zeros(6)`
- D) `np.zeros([2][3])`

<details>
<summary>Answer</summary>


**B.** The shape is one argument. In A the number 3 gets into `dtype` and causes an error, in C the array is one-dimensional. → [Basics](basics.en.md)


</details>

## 5. 🟢 Find the error: `stock = np.array([10, 4]); stock[0] = 9.7`.

<details>
<summary>Answer</summary>


The array is an integer one, so 9 is written: the fraction is dropped without a warning. `dtype=np.float64` is needed. → [Basics](basics.en.md)


</details>

## 6. 🟡 A scale from 0 to 1 with the step 0.1, including 1, is needed. What is more reliable?

- A) `np.arange(0, 1, 0.1)`
- B) `np.arange(0, 1.1, 0.1)`
- C) `np.linspace(0, 1, 11)`
- D) `np.linspace(0, 1, 10)`

<details>
<summary>Answer</summary>


**C.** Eleven points, the boundary is included. A does not contain 1, the length of B depends on rounding, in D the step is 1/9. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How many bytes does the data of `np.zeros((1000, 10), dtype=np.int32)` take?

- A) 10,000
- B) 40,000
- C) 80,000
- D) 4,000

<details>
<summary>Answer</summary>


**B.** 10,000 elements of 4 bytes. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why is `np.append` in a loop slow?

- A) it checks types
- B) it copies all the elements to a new array every time
- C) it sorts the array
- D) it holds the GIL

<details>
<summary>Answer</summary>


**B.** The size of an array does not change, so a new one is created. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 `np.zeros_like(a)`, where `a` is an integer array. What is the result? (several are correct)

- A) the shape of `a`
- B) the type `float64`
- C) an integer type
- D) a copy of the values of `a`

<details>
<summary>Answer</summary>


**A and C.** The shape and the type of the sample are taken, the values are zeros. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What does `np.array([1, 2], copy=False)` do in NumPy 2?

- A) returns an array without copying
- B) raises `ValueError`
- C) returns a list
- D) copies the data with a warning

<details>
<summary>Answer</summary>


**B.** A list cannot become an array without a copy, and `False` means "never". → [Expert](expert.en.md)


</details>

## 11. 🔴 Why does `json.dumps({"n": a[0]})` fail and how to fix it?

<details>
<summary>Answer</summary>


`a[0]` is an `np.int64`, which does not inherit from `int`. The fix: `a[0].item()` or `int(a[0])`, and `a.tolist()` for an array. → [Expert](expert.en.md)


</details>

## 12. 🔴 What does `np.array([[1, 2], [3]])` return?

- A) a `(2, 2)` array with a zero
- B) an `object` array
- C) `ValueError`
- D) a `(3,)` array

<details>
<summary>Answer</summary>


**C.** The rows have different lengths. An `object` array appears only with an explicit `dtype=object`. → [Expert](expert.en.md)


</details>
