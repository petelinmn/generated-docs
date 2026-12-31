---
title: "Quiz: 05 · Diesel"
lang: en
track: rust-databases
kind: module
doc: quiz
slug: 05-diesel
part: 2
tags: [rust, diesel, orm, query-builder, postgresql]
versions: "Rust 1.101, Diesel 2.4, diesel-async 0.10, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 05 · Diesel

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `table!` do?

- A) creates a table in the database
- B) describes a table to the compiler
- C) runs a migration
- D) loads rows

<details>
<summary>Answer</summary>


**B.** The table is created by migrations. → [Basics](basics.en.md)


</details>

## 2. 🟢 How does `Insertable` differ from `Queryable`?

<details>
<summary>Answer</summary>


The former struct is for inserting, the latter for reading. → [Basics](basics.en.md)


</details>

## 3. 🟢 How to see the SQL without running the query?

<details>
<summary>Answer</summary>


`diesel::debug_query`. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `first` return on an empty result?

<details>
<summary>Answer</summary>


A `NotFound` error; with `optional()`, `None`. → [Basics](basics.en.md)


</details>

## 5. 🟢 Which Rust type does a `Nullable<Text>` column have?

<details>
<summary>Answer</summary>


`Option<String>`. → [Basics](basics.en.md)


</details>

## 6. 🟡 How many queries does `belonging_to` make for 100 products?

<details>
<summary>Answer</summary>


One. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why is the sum after a `left_join` an `Option`?

<details>
<summary>Answer</summary>


A product may have no orders. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why does a transaction error need `From<diesel::result::Error>`?

<details>
<summary>Answer</summary>


`BEGIN` and `COMMIT` can fail too. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 A field in `AsChangeset` is `None`. What happens to the column?

<details>
<summary>Answer</summary>


It does not change. → [Expert](expert.en.md)


</details>

## 10. 🔴 What is risky about `Queryable` without `Selectable`?

<details>
<summary>Answer</summary>


Fields are matched by order. → [Expert](expert.en.md)


</details>
