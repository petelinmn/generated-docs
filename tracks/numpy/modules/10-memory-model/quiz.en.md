---
title: "Quiz: 10 · How an array is built"
lang: en
track: numpy
kind: module
doc: quiz
slug: 10-memory-model
part: 3
tags: [numpy, memory-layout, strides, cache]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Quiz: 10 · How an array is built

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The default strides of an `int64` array of shape `(2, 5)`:

- A) `(5, 1)`
- B) `(40, 8)`
- C) `(8, 40)`
- D) `(16, 8)`

<details>
<summary>Answer</summary>


**B.** A row is 5 · 8 bytes. A is in elements, not in bytes. → [Basics](basics.en.md)


</details>

## 2. 🟢 Which of these creates a copy?

- A) `a[2:5]`
- B) `a.T`
- C) `a[[0, 3]]`
- D) `a[::-1]`

<details>
<summary>Answer</summary>


**C.** A list of indices. The rest is described by strides. → [Basics](basics.en.md)


</details>

## 3. 🟢 How to check that arrays share memory?

- A) `a is b`
- B) `a == b`
- C) `np.shares_memory(a, b)`
- D) `id(a) == id(b)`

<details>
<summary>Answer</summary>


**C.** A view is another Python object. → [Basics](basics.en.md)


</details>

## 4. 🟢 `first = huge[0]; del huge`. Will the memory be freed?

- A) yes, all of it
- B) no, while `first` is alive
- C) yes, except the first row
- D) only after `gc.collect()`

<details>
<summary>Answer</summary>


**B.** `first.base` keeps the buffer. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why is transposing a gigabyte table instant?

<details>
<summary>Answer</summary>


Only the description changes: the shape and the strides. → [Basics](basics.en.md)


</details>

## 6. 🟡 Which traversal of a table in C order is faster?

- A) by rows
- B) by columns
- C) the same
- D) depends on the values

<details>
<summary>Answer</summary>


**A.** The neighboring numbers of a row get into one cache line. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 The shape of `sliding_window_view(x, 5)` for 100 numbers:

- A) `(20, 5)`
- B) `(96, 5)`
- C) `(100, 5)`
- D) `(5, 96)`

<details>
<summary>Answer</summary>


**B.** 100 − 5 + 1 windows. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What does `a = np.arange(4); a[1:] = a[:-1]; print(a)` print?

- A) `[0 0 0 0]`
- B) `[0 0 1 2]`
- C) an error
- D) `[0 1 2 3]`

<details>
<summary>Answer</summary>


**B.** NumPy notices the overlap and uses a temporary copy. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 Are the arrays `c` and `np.asfortranarray(c)` equal? How do they differ?

<details>
<summary>Answer</summary>


The values and the shape are equal, the layout in memory and the strides differ. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What does a stride of 0 mean?

- A) an empty axis
- B) a repetition of the same data along the axis
- C) an error
- D) one element

<details>
<summary>Answer</summary>


**B.** This is how `broadcast_to` works. → [Expert](expert.en.md)


</details>

## 11. 🔴 `a.T.ravel()[0] = 99` did not change `a`, while `a.ravel()[0] = 99` did. Why?

<details>
<summary>Answer</summary>


`a` is contiguous in C order, and `ravel` returned a view. For `a.T` reading in C order required a copy. → [Expert](expert.en.md)


</details>

## 12. 🔴 Why is `as_strided` considered dangerous?

<details>
<summary>Answer</summary>


The bounds are not checked: reading someone else's memory and a crash are possible; elements may coincide in memory. → [Expert](expert.en.md)


</details>
