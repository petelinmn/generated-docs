---
title: "Quiz: 02 · Compile-time checked queries"
lang: en
track: rust-databases
kind: module
doc: quiz
slug: 02-checked-queries
part: 1
tags: [rust, sqlx, postgresql, compile-time-checks, macros]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 02 · Compile-time checked queries

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where does `query!` learn types from?

<details>
<summary>Answer</summary>


From the database at `DATABASE_URL` or from offline data. → [Basics](basics.en.md)


</details>

## 2. 🟢 The type of a nullable `text`?

<details>
<summary>Answer</summary>


`Option<String>`. → [Basics](basics.en.md)


</details>

## 3. 🟢 When is a non-existent column found?

<details>
<summary>Answer</summary>


At build time. → [Basics](basics.en.md)


</details>

## 4. 🟢 How to pass parameters to the macro?

<details>
<summary>Answer</summary>


As arguments after the text. → [Basics](basics.en.md)


</details>

## 5. 🟢 What does `query_as!` give?

<details>
<summary>Answer</summary>


Filling your struct with checking. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does `"total!"` mean?

<details>
<summary>Answer</summary>


The value is not `NULL`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How to build a project without a database?

<details>
<summary>Answer</summary>


Save `.sqlx` in advance. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 Is uniqueness checked at build time?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>

## 9. 🔴 Is the query executed during the build?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>

## 10. 🔴 Can the row type of `query!` be named?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>
