---
title: "Quiz: 11 · Polars"
lang: en
track: pandas
kind: module
doc: quiz
slug: 11-polars
part: 3
tags: [pandas, polars, lazy-evaluation, query-optimization, performance]
versions: "Polars 2.2, pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 11 · Polars

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 When does the query `scan_parquet(...).filter(...)` run?

- A) at once on `scan_parquet`
- B) on `filter`
- C) on `collect()`
- D) when the result is printed

<details>
<summary>Answer</summary>


**C.** Before that only a plan exists. → [Basics](basics.en.md)


</details>

## 2. 🟢 What is `pl.col("packs").sum()` by itself?

<details>
<summary>Answer</summary>


An expression: a description and not a number. → [Basics](basics.en.md)


</details>

## 3. 🟢 How do you add a column `total`?

<details>
<summary>Answer</summary>


`with_columns(total=...)`. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `SELECTION` inside reading Parquet in a plan mean?

<details>
<summary>Answer</summary>


The filter is applied during reading. → [Basics](basics.en.md)


</details>

## 5. 🟢 How do you get a row by an index number?

<details>
<summary>Answer</summary>


There is no index; filter by the key column. → [Basics](basics.en.md)


</details>

## 6. 🟡 What replaces `groupby("tea")["packs"].transform("sum")`?

<details>
<summary>Answer</summary>


`pl.col("packs").sum().over("tea")`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 `then("large")` looks for a column. Why?

<details>
<summary>Answer</summary>


A string means a name; a value needs `pl.lit("large")`. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 The result does not fit in memory. How do you save it?

<details>
<summary>Answer</summary>


`sink_parquet`. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 After moving from pandas the mean became `nan`. The reason?

<details>
<summary>Answer</summary>


The data contains `NaN`, and Polars skips only `null`. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why does `map_elements` slow down neighbouring steps too?

<details>
<summary>Answer</summary>


The optimizer does not see through a Python function. → [Expert](expert.en.md)


</details>
