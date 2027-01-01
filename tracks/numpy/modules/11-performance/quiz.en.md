---
title: "Quiz: 11 · Performance"
lang: en
track: numpy
kind: module
doc: quiz
slug: 11-performance
part: 3
tags: [numpy, performance, vectorization, profiling, numba]
versions: "NumPy 2.6; Numba 0.68 (NumPy 2.5); Python 3.13"
status: draft
updated: 2027-01-01
---

# Quiz: 11 · Performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why is `for i in range(len(a)): total += a[i]` slow?

- A) adding fractional numbers is expensive
- B) every step is a separate passage from Python to NumPy
- C) the array is copied at every step
- D) because of type checks when the array is created

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Why is the smallest of several measurements taken?

- A) it reflects the code itself without interference more exactly
- B) it is customary for the sake of nice numbers
- C) the first measurement is always wrong
- D) the mean cannot be computed

<details>
<summary>Answer</summary>


**A.** Interference only increases the time. → [Basics](basics.en.md)


</details>

## 3. 🟢 What is faster for a list of three numbers?

- A) `np.array(x).sum()`
- B) `sum(x)`
- C) the same
- D) `np.vectorize`

<details>
<summary>Answer</summary>


**B.** The cost of a NumPy call exceeds the work. → [Basics](basics.en.md)


</details>

## 4. 🟢 A loop with the discount `if c >= 10` has to be removed. With what?

- A) `np.vectorize`
- B) `np.where(count >= 10, 0.9, 1.0)`
- C) `try/except`
- D) `np.append`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 A database query takes 9 seconds, the NumPy calculation 0.2. What to speed up?

<details>
<summary>Answer</summary>


The query: even a free calculation would reduce the total time by only 2%. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does `np.multiply(a, b, out=c)` do?

- A) adds the result to `c`
- B) writes the result to the ready array `c`
- C) prints to the screen
- D) creates a copy of `c`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 `a` is `(10000, 100)`, `b` is `(5000, 100)`. How much does `a[:, None] - b` take in `float64`?

- A) 8 MB
- B) 400 MB
- C) 40 GB
- D) 4 GB

<details>
<summary>Answer</summary>


**C.** 10⁴ · 5·10³ · 10² · 8 bytes. Processing in chunks is needed. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 The sum by groups numbered 0…k−1:

- A) `np.bincount(g, weights=x)`
- B) `np.cumsum(x)[g]`
- C) `x[g].sum()`
- D) `np.unique(x)`

<details>
<summary>Answer</summary>


**A.** → [Advanced](advanced.en.md)


</details>

## 9. 🟡 How does `x += 1` differ from `x = x + 1` for an array?

<details>
<summary>Answer</summary>


The first changes the same array and is visible to everyone who refers to it; the second creates a new one. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Which loop cannot be expressed by ordinary array operations?

- A) a sum of squares
- B) `r[i] = w*x[i] + (1-w)*r[i-1]`
- C) a cumulative sum
- D) the maximum by rows

<details>
<summary>Answer</summary>


**B.** A step depends on the previous result; Numba or `lfilter` will help. For C there is `cumsum`. → [Expert](expert.en.md)


</details>

## 11. 🔴 A function with `@njit` is slower than Python in a test. What to check?

<details>
<summary>Answer</summary>


Whether the measurement includes the compilation of the first call. → [Expert](expert.en.md)


</details>

## 12. 🔴 Eight threads add two large arrays hardly faster than two. Why?

<details>
<summary>Answer</summary>


The limit is the bandwidth of memory, not the processor. → [Expert](expert.en.md)


</details>
