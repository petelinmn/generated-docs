---
title: "Quiz: 10 · Testing"
lang: en
track: sqlalchemy
kind: module
doc: quiz
slug: 10-testing
part: 2
tags: [sqlalchemy, testing, pytest, fixtures, transactions, n-plus-one]
versions: "SQLAlchemy 2.1, pytest 9; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 10 · Testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 The code under test calls `commit()`. Why does the next test not see its data?

- A) `commit` is turned off in tests
- B) it commits a savepoint, and the outer transaction is rolled back
- C) the tables are recreated
- D) the database works in memory

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 How many times per run are the tables created?

<details>
<summary>Answer</summary>


Once: the `engine` fixture has the `session` scope. → [Basics](basics.en.md)


</details>

## 3. 🟢 What is the test that writes `count = -1` for?

<details>
<summary>Answer</summary>


It checks the constraint of the database itself. → [Basics](basics.en.md)


</details>

## 4. 🟢 Why is the address in `TEST_DATABASE_URL` and not in `DATABASE_URL`?

<details>
<summary>Answer</summary>


So that `drop_all` does not hit the production database. → [Basics](basics.en.md)


</details>

## 5. 🟢 What is bad about a stub of the session?

<details>
<summary>Answer</summary>


It does not check the query itself. → [Basics](basics.en.md)


</details>

## 6. 🟡 How does a test learn the number of queries?

<details>
<summary>Answer</summary>


From the event `before_cursor_execute`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Name a difference of SQLite that hides an error.

<details>
<summary>Answer</summary>


It does not check the length of a string; `LIKE` ignores the case. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What is `NullPool` in asynchronous tests for?

<details>
<summary>Answer</summary>


Connections do not outlive the event loop of their test. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Why can a race not be checked with a rollback of the outer transaction?

<details>
<summary>Answer</summary>


Everybody works in one connection and does not compete. → [Expert](expert.en.md)


</details>

## 10. 🔴 The test `assert order.id == 1` passed once and does not pass any more. Why?

<details>
<summary>Answer</summary>


A sequence is not rolled back. → [Expert](expert.en.md)


</details>
