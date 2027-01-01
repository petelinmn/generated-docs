---
title: "Quiz: 09 · Files"
lang: en
track: numpy
kind: module
doc: quiz
slug: 09-files
part: 2
tags: [numpy, file-formats, npy, memory-mapping, csv]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Quiz: 09 · Files

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `.npy` keep and CSV does not?

- A) the numbers
- B) the type and the shape
- C) the order of the rows
- D) the sign of a number

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 How to save two arrays into one file?

- A) two calls of `np.save` with one name
- B) `np.savez("f.npz", a=a, b=b)`
- C) `np.save("f.npy", a, b)`
- D) it is impossible

<details>
<summary>Answer</summary>


**B.** A overwrites the file: the second array remains. → [Basics](basics.en.md)


</details>

## 3. 🟢 `np.loadtxt("f.csv", delimiter=",")` failed on the first line with the column names. What to add?

- A) `skiprows=1`
- B) `usecols=1`
- C) `ndmin=2`
- D) `dtype=str`, then nothing

<details>
<summary>Answer</summary>


**A.** D reads everything as text. → [Basics](basics.en.md)


</details>

## 4. 🟢 What type does `loadtxt` return without `dtype` for a file of integers?

- A) `int64`
- B) `float64`
- C) `str`
- D) `object`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 A table has dates, names and gaps. What to read it with?

<details>
<summary>Answer</summary>


pandas: every column has its own type and gaps are handled. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does `np.load("big.npy", mmap_mode="r")` do?

- A) reads the whole file into memory
- B) maps the file: parts are loaded on access
- C) compresses the file
- D) opens an `.npz`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `savez_compressed` compress worst?

- A) zeros
- B) a stock from 0 to 4 in `int64`
- C) random `float64`
- D) repeating rows of a table

<details>
<summary>Answer</summary>


**C.** There are no repetitions in random bits. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 `genfromtxt` met an empty field in a numeric column. What happens?

- A) an error
- B) `nan`
- C) 0
- D) the row is skipped

<details>
<summary>Answer</summary>


**B.** Zero only with `filling_values=0`. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 An instrument file is read as 256, 512, 768 instead of 1, 2, 3. What is the matter?

<details>
<summary>Answer</summary>


The byte order is mixed up: `">i2"` is needed instead of `"<i2"` or the other way round. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 Why does `np.load` refuse to read an array of objects?

- A) the format is outdated
- B) pickle can execute someone else's code
- C) the objects do not fit in memory
- D) it is a NumPy bug

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 11. 🔴 The code `table[:, 0]` after `loadtxt` works for a month and fails with `IndexError` on a day with one sale. Why?

<details>
<summary>Answer</summary>


One line of the file gave a one-dimensional array. `ndmin=2` is needed. → [Expert](expert.en.md)


</details>

## 12. 🔴 Why write to a temporary file and call `os.replace`?

<details>
<summary>Answer</summary>


After a failure in the middle of writing the whole old file remains, and a reader never sees half of the new one. → [Expert](expert.en.md)


</details>
