---
title: "Quiz: 06 · Loading strategies"
lang: en
track: sqlalchemy
kind: module
doc: quiz
slug: 06-loading-strategies
part: 2
tags: [sqlalchemy, orm, n-plus-one, selectinload, joinedload]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Quiz: 06 · Loading strategies

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 When does lazy loading run?

<details>
<summary>Answer</summary>


On the first access to the attribute. → [Basics](basics.en.md)


</details>

## 2. 🟢 10 orders, lazy access to `lines` only. Queries:

- A) 1
- B) 2
- C) 11
- D) 20

<details>
<summary>Answer</summary>


**C.** → [Basics](basics.en.md)


</details>

## 3. 🟢 Why is `selectinload` convenient for collections?

<details>
<summary>Answer</summary>


One extra query and no repeated rows. → [Basics](basics.en.md)


</details>

## 4. 🟢 When is `unique()` needed?

<details>
<summary>Answer</summary>


With `joinedload` of a collection. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why `raiseload`?

<details>
<summary>Answer</summary>


To turn an unplanned query into an error. → [Basics](basics.en.md)


</details>

## 6. 🟡 There is already a `join` for a filter. How to fill the relationship?

<details>
<summary>Answer</summary>


`contains_eager`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 `limit(2)` with `joinedload` of a collection returns:

<details>
<summary>Answer</summary>


Two orders: the query is wrapped in a subquery. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What does `load_only` do?

<details>
<summary>Answer</summary>


Reads only the listed columns. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 May one filter by a table from `joinedload`?

<details>
<summary>Answer</summary>


No: an explicit `join` is needed. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why `populate_existing`?

<details>
<summary>Answer</summary>


To refresh already loaded objects and relationships with the query result. → [Expert](expert.en.md)


</details>
