---
title: "Quiz: 07 · Advanced queries"
lang: en
track: sqlalchemy
kind: module
doc: quiz
slug: 07-advanced-queries
part: 2
tags: [sqlalchemy, sql, cte, window-functions, upsert, subquery]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 07 · Advanced queries

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Every order and a running total must be shown. What do you choose?

- A) `group_by`
- B) `func.sum(...).over(order_by=...)`
- C) `scalar_subquery()`
- D) `union_all`

<details>
<summary>Answer</summary>


**B.** A window keeps the rows; A would squeeze them. → [Basics](basics.en.md)


</details>

## 2. 🟢 How do you refer to a column of a subquery?

<details>
<summary>Answer</summary>


Through `.c`: `spent.c.spent`. → [Basics](basics.en.md)


</details>

## 3. 🟢 When is a CTE more convenient than a subquery?

<details>
<summary>Answer</summary>


When the result is needed several times or there are many steps. → [Basics](basics.en.md)


</details>

## 4. 🟢 What is `excluded` in an upsert?

<details>
<summary>Answer</summary>


The row that was being inserted. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why is `insert` for an upsert taken from a dialect?

<details>
<summary>Answer</summary>


The conflict syntax differs between DBMSs. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does `aliased(Order, numbered)` do?

<details>
<summary>Answer</summary>


Maps the columns of a subquery to a model: the query returns objects. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why is there a condition on depth in recursion?

<details>
<summary>Answer</summary>


A cycle in the data would make the query endless. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why is `number == 1` checked in the outer query?

<details>
<summary>Answer</summary>


Windows are computed after `WHERE`. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 `NOT IN (subquery)` returned nothing although there are rows. The reason?

<details>
<summary>Answer</summary>


The subquery contains a `NULL`; use `NOT EXISTS`. → [Expert](expert.en.md)


</details>

## 10. 🔴 `last_value` returns the current row. How do you fix it?

<details>
<summary>Answer</summary>


Extend the window: `rows=(None, None)`. → [Expert](expert.en.md)


</details>
