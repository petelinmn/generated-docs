---
title: "Quiz: 07 · Joins and reshaping"
lang: en
track: pandas
kind: module
doc: quiz
slug: 07-joins-and-reshaping
part: 2
tags: [pandas, joins, reshaping, pivot, tidy-data]
versions: "pandas 3.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 07 · Joins and reshaping

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 A price must be added to all orders even if there is no price. What do you choose?

- A) `merge(how="inner")`
- B) `merge(how="left")`
- C) `concat(axis=1)`
- D) `merge(how="cross")`

<details>
<summary>Answer</summary>


**B.** A loses orders without a price. → [Basics](basics.en.md)


</details>

## 2. 🟢 There were 4 orders, after the join there are 6 rows. The reason?

<details>
<summary>Answer</summary>


The key repeats in the price list. → [Basics](basics.en.md)


</details>

## 3. 🟢 What does `indicator=True` give?

<details>
<summary>Answer</summary>


The column `_merge`: a pair, only left or only right. → [Basics](basics.en.md)


</details>

## 4. 🟢 How do you turn month columns into rows?

<details>
<summary>Answer</summary>


`melt`. → [Basics](basics.en.md)


</details>

## 5. 🟢 `pivot` reports duplicate entries. What do you do?

<details>
<summary>Answer</summary>


`pivot_table` with a suitable `aggfunc`. → [Basics](basics.en.md)


</details>

## 6. 🟡 The price changes once a month. How do you find the one valid on the order date?

<details>
<summary>Answer</summary>


`merge_asof` on sorted dates. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A cell contains a list of teas. How do you get a row for each?

<details>
<summary>Answer</summary>


`explode`. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What does `stack("month")` do?

<details>
<summary>Answer</summary>


Moves the column level `month` into rows. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Both tables have empty keys. What happens?

<details>
<summary>Answer</summary>


They match each with each and give false rows. → [Expert](expert.en.md)


</details>

## 10. 🔴 Which function does `pivot_table` apply without `aggfunc`?

<details>
<summary>Answer</summary>


The mean. → [Expert](expert.en.md)


</details>
