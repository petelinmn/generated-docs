---
title: "Quiz: 06 · Grouping"
lang: en
track: pandas
kind: module
doc: quiz
slug: 06-groupby
part: 2
tags: [pandas, groupby, aggregation, pivot-table]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Quiz: 06 · Grouping

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What becomes the index of `groupby("city").sum()`?

<details>
<summary>Answer</summary>


The cities. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `nunique` do?

<details>
<summary>Answer</summary>


Counts distinct values. → [Basics](basics.en.md)


</details>

## 3. 🟢 How to name report columns?

<details>
<summary>Answer</summary>


`agg(name=(column, func))`. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `margins=True` add?

<details>
<summary>Answer</summary>


A total row and column. → [Basics](basics.en.md)


</details>

## 5. 🟡 How many values does `transform` return for 6 rows and 2 groups?

- A) 2
- B) 6
- C) 8
- D) 1

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 6. 🟡 Rows with a gap in the key:

<details>
<summary>Answer</summary>


Dropped by default. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 The analogue of `HAVING`:

<details>
<summary>Answer</summary>


`filter`. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 Does a function in `apply` get the key column in pandas 3?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>

## 9. 🔴 `size` and `count` differ when:

<details>
<summary>Answer</summary>


There are gaps. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why is `"sum"` better than `lambda x: x.sum()`?

<details>
<summary>Answer</summary>


It runs by the fast built-in path. → [Expert](expert.en.md)


</details>
