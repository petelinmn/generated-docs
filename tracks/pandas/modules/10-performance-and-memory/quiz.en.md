---
title: "Quiz: 10 · Performance and memory"
lang: en
track: pandas
kind: module
doc: quiz
slug: 10-performance-and-memory
part: 3
tags: [pandas, performance, memory, vectorization, parquet]
versions: "pandas 3.1, NumPy 2.6, PyArrow; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 10 · Performance and memory

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What computes `packs * price` for a million rows the fastest?

- A) `iterrows`
- B) `apply(axis=1)`
- C) `sales["packs"] * sales["price"]`
- D) `itertuples`

<details>
<summary>Answer</summary>


**C.** The others are Python loops. → [Basics](basics.en.md)


</details>

## 2. 🟢 A city column: a million rows, three values. Which type?

<details>
<summary>Answer</summary>


`category`. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why are two columns read faster from Parquet than from CSV?

<details>
<summary>Answer</summary>


Parquet is laid out by columns; CSV has to be parsed whole. → [Basics](basics.en.md)


</details>

## 4. 🟢 What is `deep=True` for?

<details>
<summary>Answer</summary>


To count the text itself and not only the references to it. → [Basics](basics.en.md)


</details>

## 5. 🟢 Does `float32` suit money?

<details>
<summary>Answer</summary>


No: about seven significant digits. → [Basics](basics.en.md)


</details>

## 6. 🟡 How do you assemble a table from a thousand API records?

<details>
<summary>Answer</summary>


A list of dictionaries, then one `DataFrame`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A mean by portions was computed as the mean of means. What is wrong?

<details>
<summary>Answer</summary>


Portions may be of different size; the sum and the count are needed. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What replaces an `apply` with three `if` branches?

<details>
<summary>Answer</summary>


`pd.cut`, `np.select` or `case_when`. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 The sum of two `int8` columns gave negative numbers. Why?

<details>
<summary>Answer</summary>


An overflow: the largest value is 127. → [Expert](expert.en.md)


</details>

## 10. 🔴 After a filter `value_counts` shows a city with zero. Why?

<details>
<summary>Answer</summary>


The categories remained from the full table; `remove_unused_categories`. → [Expert](expert.en.md)


</details>
