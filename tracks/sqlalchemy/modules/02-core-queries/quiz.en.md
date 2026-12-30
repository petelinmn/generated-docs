---
title: "Quiz: 02 · Core queries"
lang: en
track: sqlalchemy
kind: module
doc: quiz
slug: 02-core-queries
part: 1
tags: [sqlalchemy, sql-expression-language, select, join, core]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Quiz: 02 · Core queries

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is `product.c.price`?

- A) a price value
- B) a column object
- C) an SQL string
- D) a method

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 How to express "price > 1 and price < 5"?

- A) `where(c.price > 1 and c.price < 5)`
- B) `where(c.price > 1, c.price < 5)`
- C) `where("1 < price < 5")`
- D) `where(1 < c.price < 5)`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 `query.where(...)` without assignment:

- A) changes `query`
- B) does not: a new object is returned
- C) an error
- D) runs the query

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 `create_all` when the description of an existing table changed:

- A) adds the column
- B) changes nothing
- C) recreates the table
- D) an error

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟡 `where(c.id.in_([]))` returns:

- A) all rows
- B) nothing
- C) an SQL error
- D) rows with `NULL`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 6. 🟡 Categories without products must be in the report too:

- A) `join`
- B) `outerjoin`
- C) `union`
- D) `where`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What filters the result of `count`?

- A) `where`
- B) `having`
- C) `order_by`
- D) `limit`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🔴 Why is `literal_binds` dangerous?

<details>
<summary>Answer</summary>


Values are put into the SQL text; such a string with user data must not be executed. → [Expert](expert.en.md)


</details>

## 9. 🔴 What does `update(t).values(name="x")` without `where` do?

<details>
<summary>Answer</summary>


Changes every row without a warning. → [Expert](expert.en.md)


</details>

## 10. 🔴 Which functions put a string into SQL as is? (several answers)

- A) `text`
- B) `literal_column`
- C) `bindparam`
- D) `func.lower`

<details>
<summary>Answer</summary>


**A, B.** → [Expert](expert.en.md)


</details>
