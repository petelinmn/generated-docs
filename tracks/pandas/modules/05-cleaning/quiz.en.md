---
title: "Quiz: 05 · Data cleaning"
lang: en
track: pandas
kind: module
doc: quiz
slug: 05-cleaning
part: 1
tags: [pandas, data-cleaning, missing-values, duplicates, dtypes]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Quiz: 05 · Data cleaning

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why was the price column read as a string?

<details>
<summary>Answer</summary>


It contains `300 rub`. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `errors="coerce"` do?

- A) removes the row
- B) puts a gap
- C) puts 0
- D) raises an exception

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 How to check for gaps?

<details>
<summary>Answer</summary>


`isna()`. → [Basics](basics.en.md)


</details>

## 4. 🟢 How to remove spaces and case?

<details>
<summary>Answer</summary>


`str.strip().str.lower()`. → [Basics](basics.en.md)


</details>

## 5. 🟡 The `sum` of `[450, NaN, 900]`:

<details>
<summary>Answer</summary>


1350. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 What is `Int64`?

<details>
<summary>Answer</summary>


An integer type with gaps. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `keep="last"` set?

<details>
<summary>Answer</summary>


Keep the last of the repeated rows. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 `bool(pd.NA)`:

<details>
<summary>Answer</summary>


`TypeError`. → [Expert](expert.en.md)


</details>

## 9. 🔴 The default type of strings in pandas 3?

<details>
<summary>Answer</summary>


`str`. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why are large identifiers with gaps dangerous?

<details>
<summary>Answer</summary>


In `float64` they lose precision. → [Expert](expert.en.md)


</details>
