---
title: "Quiz: 04 · Selecting and filtering"
lang: en
track: pandas
kind: module
doc: quiz
slug: 04-selecting-and-filtering
part: 1
tags: [pandas, indexing, boolean-mask, copy-on-write]
versions: "pandas 3.1; NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Quiz: 04 · Selecting and filtering

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `df[["price"]]` return?

<details>
<summary>Answer</summary>


A `DataFrame`. → [Basics](basics.en.md)


</details>

## 2. 🟢 How many rows does `loc["p2":"p4"]` give in the example?

- A) 2
- B) 3
- C) 4
- D) 0

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What combines conditions?

<details>
<summary>Answer</summary>


`&`, `|`, `~` with parentheses. → [Basics](basics.en.md)


</details>

## 4. 🟢 How to zero `sold` for expensive ones correctly?

<details>
<summary>Answer</summary>


`df.loc[df["price"] > 500, "sold"] = 0`. → [Basics](basics.en.md)


</details>

## 5. 🟡 Does `df[mask]["a"] = 1` change the table?

<details>
<summary>Answer</summary>


No, there is a warning. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 What does `@limit` in `query` mean?

<details>
<summary>Answer</summary>


A Python variable. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 `s = df["a"]; s.iloc[0] = 1`. Does `df` change?

<details>
<summary>Answer</summary>


No. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 How is a `Series` with another label order assigned?

<details>
<summary>Answer</summary>


By labels. → [Expert](expert.en.md)


</details>

## 9. 🔴 `s[0]` with the index `[2, 0, 1]`:

<details>
<summary>Answer</summary>


The value labelled 0. → [Expert](expert.en.md)


</details>

## 10. 🔴 How does `where` differ from `mask`?

<details>
<summary>Answer</summary>


Opposite replacement conditions. → [Expert](expert.en.md)


</details>
