---
title: "Quiz: 02 · Series and DataFrame"
lang: en
track: pandas
kind: module
doc: quiz
slug: 02-series-and-dataframe
part: 1
tags: [pandas, dataframe, series, index, dtype]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Quiz: 02 · Series and DataFrame

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is `df["price"]`?

- A) a row
- B) a `Series`
- C) a list
- D) a `DataFrame`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 `df.sort_values("price")` without assignment:

- A) sorts `df`
- B) returns a new table, `df` is unchanged
- C) an error
- D) sorts the column only

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What stands to the left of the rows in the output?

- A) file line numbers
- B) the index
- C) the first column
- D) types

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 `df[["price"]]` is:

- A) a `Series`
- B) a `DataFrame`
- C) a number
- D) an error

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟡 `Series({"a": 1}) + Series({"b": 2})`:

- A) `a 1, b 2`
- B) both `NaN`
- C) `3`
- D) an error

<details>
<summary>Answer</summary>


**B.** The labels did not match. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 The type of a numeric column `[500, None]`:

- A) `int64`
- B) `float64`
- C) `Int64`
- D) `str`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What is true about `apply(axis=1)`?

- A) it is vectorized
- B) it calls a Python function for every row
- C) it changes the table
- D) it works with numbers only

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🔴 `col = df["price"]; col.iloc[0] = 1`. What is in `df`?

<details>
<summary>Answer</summary>


Unchanged: copy-on-write. → [Expert](expert.en.md)


</details>

## 9. 🔴 How to change the price in rows where `qty > 4`?

<details>
<summary>Answer</summary>


`df.loc[df["qty"] > 4, "price"] = 0` — in one access. → [Expert](expert.en.md)


</details>

## 10. 🔴 Index `[10, 20]`. What does `df["qty"][0]` do?

- A) the first row
- B) `KeyError`
- C) `NaN`
- D) the last row

<details>
<summary>Answer</summary>


**B.** `0` is a label. → [Expert](expert.en.md)


</details>
