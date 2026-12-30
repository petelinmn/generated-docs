---
title: "Quiz: 03 · Loading and saving"
lang: en
track: pandas
kind: module
doc: quiz
slug: 03-loading-data
part: 1
tags: [pandas, csv, parquet, excel, sql]
versions: "pandas 3.1; PyArrow; openpyxl; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Quiz: 03 · Loading and saving

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 A `;`-separated file is read without arguments:

- A) an error
- B) split on commas, wrong columns
- C) the separator is detected
- D) an empty table

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Why `index=False` in `to_csv`?

- A) faster writing
- B) no index column is added
- C) removes the header
- D) compresses the file

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 How to read fractions like `1,5`?

- A) `decimal=","`
- B) `sep=","`
- C) `float=True`
- D) `parse_dates`

<details>
<summary>Answer</summary>


**A.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Which format keeps types?

- A) CSV
- B) Parquet
- C) TXT
- D) none

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟡 `zip = 00501` without `dtype`:

- A) the string `00501`
- B) the number `501`
- C) missing
- D) an error

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 6. 🟡 `to_sql` into an existing table without `if_exists`:

- A) appends rows
- B) `ValueError`
- C) replaces the table
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What cannot be combined across chunks by simple addition?

- A) a sum
- B) a count
- C) a median
- D) a minimum

<details>
<summary>Answer</summary>


**C.** → [Advanced](advanced.en.md)


</details>

## 8. 🔴 A `code` column with the value `NA` (Namibia):

<details>
<summary>Answer</summary>


Read as missing; `keep_default_na=False` is needed. → [Expert](expert.en.md)


</details>

## 9. 🔴 `05/04/2026` with `parse_dates` and no `dayfirst` gives:

<details>
<summary>Answer</summary>


4 May: month comes first by default. → [Expert](expert.en.md)


</details>

## 10. 🔴 What is dangerous to load from someone else's source?

- A) CSV
- B) pickle
- C) Parquet
- D) JSON

<details>
<summary>Answer</summary>


**B.** It executes code. → [Expert](expert.en.md)


</details>
