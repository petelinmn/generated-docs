---
title: "Quiz: 08 · Linear algebra"
lang: en
track: numpy
kind: module
doc: quiz
slug: 08-linear-algebra
part: 2
tags: [numpy, linear-algebra, matrix-multiplication, einsum]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Quiz: 08 · Linear algebra

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The shape of `(4, 3) @ (3, 5)`:

- A) `(4, 5)`
- B) `(3, 3)`
- C) `(4, 3, 5)`
- D) an error

<details>
<summary>Answer</summary>


**A.** The inner sizes disappear. → [Basics](basics.en.md)


</details>

## 2. 🟢 What is `np.array([1, 2, 3]) @ np.array([10, 20, 30])`?

- A) `[10 40 90]`
- B) 140
- C) a 3×3 matrix
- D) an error

<details>
<summary>Answer</summary>


**B.** 10 + 40 + 90. A is the result of `*`. → [Basics](basics.en.md)


</details>

## 3. 🟢 How to solve the system `A x = b`?

- A) `b / A`
- B) `np.linalg.solve(A, b)`
- C) `A @ b`
- D) `np.solve(b, A)`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 `sales` is days × products `(7, 3)`, `price` is `(3,)`. How to get the revenue by day?

- A) `sales @ price`
- B) `price @ sales`
- C) `sales * price`
- D) `sales.T @ price`

<details>
<summary>Answer</summary>


**A.** C leaves the products separate, in B and D the sizes 3 and 7 do not match. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why did `solve` report `Singular matrix`?

<details>
<summary>Answer</summary>


The equations are dependent: one repeats another, and there is no unique solution. → [Basics](basics.en.md)


</details>

## 6. 🟡 100 observations, 3 coefficients. What to use?

- A) `solve`
- B) `lstsq`
- C) `inv`
- D) `det`

<details>
<summary>Answer</summary>


**B.** `solve` and `inv` require a square matrix. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `np.einsum("ij,ij->i", a, b)` compute?

- A) the product of matrices
- B) the sum of products in every row
- C) the trace
- D) the element-wise product

<details>
<summary>Answer</summary>


**B.** The letter `j` disappeared, and the sum goes over it. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 `a` is `(50, 4, 4)`, `b` is `(50, 4, 4)`. The shape of `a @ b`?

- A) `(50, 50, 4, 4)`
- B) `(50, 4, 4)`
- C) `(4, 4)`
- D) an error

<details>
<summary>Answer</summary>


**B.** The first axis is a stack. A resembles the behavior of `np.dot`. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 The cosine similarity of two customers is 0. What does it mean?

<details>
<summary>Answer</summary>


They have no products in common: the vectors are perpendicular. It says nothing about the number of purchases. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 The condition number of a matrix is 10¹². What to expect from `solve` with `float64`?

- A) an error
- B) about three or four correct digits
- C) an exact answer
- D) zeros

<details>
<summary>Answer</summary>


**B.** About 12 of 15–16 digits are lost. → [Expert](expert.en.md)


</details>

## 11. 🔴 How to compute `A @ B @ v` faster for large square matrices?

<details>
<summary>Answer</summary>


`A @ (B @ v)`: two multiplications by a vector cost O(n²), while `A @ B` costs O(n³). → [Expert](expert.en.md)


</details>

## 12. 🔴 Why is multiplying two `int64` matrices 2000×2000 much slower than `float64`?

<details>
<summary>Answer</summary>


BLAS works with fractional types only; for integers NumPy uses a simple loop in one thread. → [Expert](expert.en.md)


</details>
