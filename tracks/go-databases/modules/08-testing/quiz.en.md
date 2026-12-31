---
title: "Quiz: 08 · Testing"
lang: en
track: go-databases
kind: module
doc: quiz
slug: 08-testing
part: 2
tags: [go, postgresql, testing, integration-testing, testcontainers]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 08 · Testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Columns of one type are mixed up in a query. Which test finds this?

- A) with a fake driver
- B) with a fake store
- C) on a real database
- D) the Go type check

<details>
<summary>Answer</summary>


**C.** The others do not run the query. → [Basics](basics.en.md)


</details>

## 2. 🟢 How does a test with a transaction clean up?

<details>
<summary>Answer</summary>


It rolls it back and saves nothing. → [Basics](basics.en.md)


</details>

## 3. 🟢 Why do the functions accept an interface and not a pool?

<details>
<summary>Answer</summary>


So that a test or a business operation can pass its own transaction. → [Basics](basics.en.md)


</details>

## 4. 🟢 When does `TestMain` run?

<details>
<summary>Answer</summary>


Once per package, around all tests. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why must a check of a database error be the last in a transaction?

<details>
<summary>Answer</summary>


After an error the transaction accepts no queries. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why is selling the last pack checked on a separate database?

<details>
<summary>Answer</summary>


Several connections and a real `COMMIT` are needed. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Two packages failed with "database already exists". The reason?

<details>
<summary>Answer</summary>


Packages run in parallel and use one template name. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Where do you start a container: in every test or in `TestMain`?

<details>
<summary>Answer</summary>


In `TestMain`: starting takes seconds. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Why can `id = 1` not be expected even after a rollback?

<details>
<summary>Answer</summary>


Sequences are not rolled back. → [Expert](expert.en.md)


</details>

## 10. 🔴 Cleaning in `t.Cleanup` fails with `context canceled`. Why?

<details>
<summary>Answer</summary>


`t.Context()` is already cancelled. → [Expert](expert.en.md)


</details>
