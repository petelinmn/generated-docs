---
title: "Quiz: 12 · Reliable pipelines"
lang: en
track: pandas
kind: module
doc: quiz
slug: 12-reliable-pipelines
part: 3
tags: [pandas, data-quality, validation, testing, idempotency]
versions: "pandas 3.1, pandera 0.37, pytest 9; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 12 · Reliable pipelines

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The supplier sent a new column. What does a schema with `strict=True` do?

- A) removes the column
- B) rejects the table
- C) skips the column
- D) adds it to the schema

<details>
<summary>Answer</summary>


**B.** A would be done by `strict="filter"`. → [Basics](basics.en.md)


</details>

## 2. 🟢 What is `lazy=True` for?

<details>
<summary>Answer</summary>


To get all violations at once. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why is reading a file separated from the calculation?

<details>
<summary>Answer</summary>


The calculation is checked on a table from a test, without files. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why is `assert_frame_equal` better than `(a == b).all()`?

<details>
<summary>Answer</summary>


It compares types, names and shows the difference; it considers missing values equal. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why is a silent error worse than a crash?

<details>
<summary>Answer</summary>


Decisions will be made from a wrong report. → [Basics](basics.en.md)


</details>

## 6. 🟡 The pipeline was run twice, the revenue doubled. What do you fix?

<details>
<summary>Answer</summary>


Replace the result of the day and do not append. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why write into a temporary file?

<details>
<summary>Answer</summary>


Renaming is atomic, nobody sees half a file. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 When must quarantine end in a stop?

<details>
<summary>Answer</summary>


When the share of bad rows is above the limit: the source is broken. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Prices became a hundred times larger, the schema is silent. How do you notice?

<details>
<summary>Answer</summary>


Compare the median with the previous days. → [Expert](expert.en.md)


</details>

## 10. 🔴 What is harmful about `coerce=True`?

<details>
<summary>Answer</summary>


It hides that the source changed a type. → [Expert](expert.en.md)


</details>
