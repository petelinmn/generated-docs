---
title: "Quiz: 02 · Indexing and slicing"
lang: en
track: numpy
kind: module
doc: quiz
slug: 02-indexing
part: 1
tags: [numpy, indexing, slicing, boolean-mask, views]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# Quiz: 02 · Indexing and slicing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to take the column number 2 of the table `a`?

- A) `a[2]`
- B) `a[:, 2]`
- C) `a[2, :]`
- D) `a[:][2]`

<details>
<summary>Answer</summary>


**B.** A, C and D give a row: `a[:]` is the whole table, and `[2]` takes a row again. → [Basics](basics.en.md)


</details>

## 2. 🟢 `a = np.array([3, 5, 0, 2])`. What does `a[1:3]` return?

- A) `[3 5 0]`
- B) `[5 0]`
- C) `[5 0 2]`
- D) `[3 5]`

<details>
<summary>Answer</summary>


**B.** Positions 1 and 2, the right boundary is excluded. → [Basics](basics.en.md)


</details>

## 3. 🟢 On how many days were the sales at least 5?

- A) `(sold >= 5).sum()`
- B) `len(sold >= 5)`
- C) `sold[sold >= 5].sum()`
- D) `sold.count(5)`

<details>
<summary>Answer</summary>


**A.** The sum of a mask is the number of `True`. B is the length of the whole array, C adds up the sales themselves. → [Basics](basics.en.md)


</details>

## 4. 🟢 Find the error: `sold[sold > 0 & sold < 4]`.

<details>
<summary>Answer</summary>


There are no parentheses: `&` is evaluated before the comparisons, which gives `sold > (0 & sold) < 4` and `ValueError`. Right: `sold[(sold > 0) & (sold < 4)]`. → [Basics](basics.en.md)


</details>

## 5. 🟢 The shape of `a` is `(3, 7)`. What is the shape of `a[:, 3:4]`?

- A) `(3,)`
- B) `(3, 1)`
- C) `(1, 3)`
- D) `(3, 2)`

<details>
<summary>Answer</summary>


**B.** A slice keeps the axis even if it has one element. → [Basics](basics.en.md)


</details>

## 6. 🟡 `b = a[:2]; b[0] = 100`. What happens to `a`?

- A) it does not change
- B) `a[0]` becomes 100
- C) an error
- D) it changes only after `a.update()`

<details>
<summary>Answer</summary>


**B.** A slice is a view. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Which expressions return a copy? (several are correct)

- A) `a[1:3]`
- B) `a[[1, 2]]`
- C) `a[a > 0]`
- D) `a[::-1]`

<details>
<summary>Answer</summary>


**B and C.** A list of positions and a mask are advanced indexing. Reversal is a slice with a negative step, that is, a view. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Rows 0 and 2, columns 1 and 3 are needed as a 2×2 table:

- A) `a[[0, 2], [1, 3]]`
- B) `a[np.ix_([0, 2], [1, 3])]`
- C) `a[0:2, 1:3]`
- D) `a[(0, 2)][(1, 3)]`

<details>
<summary>Answer</summary>


**B.** A returns two elements in pairs, C is another block. → [Advanced](advanced.en.md)


</details>

## 9. 🟡 How does `np.where(a < 0, 0, a)` differ from `a[a < 0] = 0`?

<details>
<summary>Answer</summary>


The first creates a new array, the second changes `a`. → [Advanced](advanced.en.md)


</details>

## 10. 🔴 What does the code print?

```python
c = np.zeros(2, dtype=int)
c[[1, 1, 1]] += 1
print(c)
```

- A) `[0 3]`
- B) `[0 1]`
- C) `[1 1]`
- D) an error

<details>
<summary>Answer</summary>


**B.** Repetitions do not accumulate; `np.add.at` is needed. → [Expert](expert.en.md)


</details>

## 11. 🔴 Why does `a[a > 2][0] = 99` not change `a`?

<details>
<summary>Answer</summary>


`a[a > 2]` creates a copy, and the write goes there. Right: `a[np.flatnonzero(a > 2)[0]] = 99`. → [Expert](expert.en.md)


</details>

## 12. 🔴 A function read a file of 1 GB and returned `data[:10]`. What is the problem?

<details>
<summary>Answer</summary>


The result is a view, and it holds the whole gigabyte. `data[:10].copy()` is needed. → [Expert](expert.en.md)


</details>
