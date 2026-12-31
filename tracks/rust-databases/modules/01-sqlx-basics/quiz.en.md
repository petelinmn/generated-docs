---
title: "Quiz: 01 · sqlx: queries and the pool"
lang: en
track: rust-databases
kind: module
doc: quiz
slug: 01-sqlx-basics
part: 1
tags: [rust, sqlx, postgresql, connection-pool]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 01 · sqlx: queries and the pool

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to pass a value into a query?

<details>
<summary>Answer</summary>


`bind`. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `fetch_optional` return with no rows?

- A) an error
- B) `Ok(None)`
- C) an empty vector
- D) a panic

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 The type for `bigserial`?

<details>
<summary>Answer</summary>


`i64`. → [Basics](basics.en.md)


</details>

## 4. 🟢 How many pools does an application need?

<details>
<summary>Answer</summary>


Usually one per database. → [Basics](basics.en.md)


</details>

## 5. 🟢 How to learn the number of changed rows?

<details>
<summary>Answer</summary>


`rows_affected` after `execute`. → [Basics](basics.en.md)


</details>

## 6. 🟡 The code of a uniqueness violation?

<details>
<summary>Answer</summary>


`23505`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What happens with an exhausted pool?

<details>
<summary>Answer</summary>


`PoolTimedOut` after `acquire_timeout`. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 How to express `IN` with a list?

<details>
<summary>Answer</summary>


`= ANY($1)`. → [Expert](expert.en.md)


</details>

## 9. 🔴 Can a `u32` be passed?

<details>
<summary>Answer</summary>


Not directly. → [Expert](expert.en.md)


</details>

## 10. 🔴 What reads `NULL`?

<details>
<summary>Answer</summary>


`Option<T>`. → [Expert](expert.en.md)


</details>
