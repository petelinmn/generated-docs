---
title: "Quiz: 11 · Inheritance and custom types"
lang: en
track: sqlalchemy
kind: module
doc: quiz
slug: 11-inheritance-and-custom-types
part: 3
tags: [sqlalchemy, orm, inheritance, custom-types, hybrid-property, json]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-31
---

# Quiz: 11 · Inheritance and custom types

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why is `grams` in a single table declared as `int | None`?

- A) the weight may be unknown
- B) teapots have no such field, and the table is common
- C) `polymorphic_on` demands it
- D) SQLite does not support `NOT NULL`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `select(Product)` return?

<details>
<summary>Answer</summary>


Objects of different classes: `Tea`, `Teapot`. → [Basics](basics.en.md)


</details>

## 3. 🟢 Which method of a type works when reading from the database?

<details>
<summary>Answer</summary>


`process_result_value`. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why `hybrid_property` instead of `property`?

<details>
<summary>Answer</summary>


It can be used in `select` and `where`. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why not `float` for a price?

<details>
<summary>Answer</summary>


Binary fractions do not store 0.1 exactly. → [Basics](basics.en.md)


</details>

## 6. 🟡 A list of payments gave a query per payment. How do you fix it?

<details>
<summary>Answer</summary>


`selectin_polymorphic` or `with_polymorphic`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 `shop.settings["open"] = 9` was not saved. The reason?

<details>
<summary>Answer</summary>


Plain `JSON` does not watch its content; `MutableDict` is needed. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 How do you change a part of a composite value?

<details>
<summary>Answer</summary>


Assign a new object as a whole. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 The member `PAID` was renamed to `SETTLED`, and reading broke. Why?

<details>
<summary>Answer</summary>


The database stored the name and not the value. → [Expert](expert.en.md)


</details>

## 10. 🔴 What happens if `cache_ok` is not set?

<details>
<summary>Answer</summary>


A warning and building the SQL on every call. → [Expert](expert.en.md)


</details>
