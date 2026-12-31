---
title: "Quiz: 06 · SeaORM"
lang: en
track: rust-databases
kind: module
doc: quiz
slug: 06-sea-orm
part: 2
tags: [rust, sea-orm, orm, active-record, postgresql]
versions: "Rust 1.101, SeaORM 2.0, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 06 · SeaORM

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does an `ActiveModel` represent?

- A) a table
- B) a row read
- C) a set of changes
- D) a connection

<details>
<summary>Answer</summary>


**C.** The table is `Entity`, the row is `Model`. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why `..Default::default()` on insert?

<details>
<summary>Answer</summary>


The other fields get `NotSet`, and the database assigns the `id`. → [Basics](basics.en.md)


</details>

## 3. 🟢 Which columns get into an `UPDATE`?

<details>
<summary>Answer</summary>


Only those marked `Set`. → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `find_by_id(99).one(&db)` return if there is no row?

<details>
<summary>Answer</summary>


`Ok(None)`. → [Basics](basics.en.md)


</details>

## 5. 🟢 Does changing a field of a `Model` reach the database?

<details>
<summary>Answer</summary>


No, not until you run `update` through an `ActiveModel`. → [Basics](basics.en.md)


</details>

## 6. 🟡 How many queries does `load_many` make for 50 products?

<details>
<summary>Answer</summary>


One, plus the original query of products. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A required field is forgotten. When is it found?

<details>
<summary>Answer</summary>


At run time, by a database error. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What makes `transaction` roll back?

<details>
<summary>Answer</summary>


An `Err` returned by the closure. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Why does `save` not suit a UUID created by the application?

<details>
<summary>Answer</summary>


The key is set, and `save` runs an `UPDATE` instead of an `INSERT`. → [Expert](expert.en.md)


</details>

## 10. 🔴 Does `before_save` fire on `update_many`?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>
