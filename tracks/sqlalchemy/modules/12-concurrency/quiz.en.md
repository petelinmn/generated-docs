---
title: "Quiz: 12 · Concurrency"
lang: en
track: sqlalchemy
kind: module
doc: quiz
slug: 12-concurrency
part: 3
tags: [sqlalchemy, concurrency, locking, isolation-levels, optimistic-locking, transactions]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 12 · Concurrency

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which line is safe with two simultaneous sales?

- A) `stock.count = stock.count - 1`
- B) `update(Stock).values(count=Stock.count - 1)`
- C) `stock.count -= 1` inside `session.begin()`
- D) all are safe

<details>
<summary>Answer</summary>


**B.** The database itself subtracts. A and C write a number computed from an old read. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does the second call with `with_for_update=True` do?

<details>
<summary>Answer</summary>


Waits for the end of the first transaction and reads the new value. → [Basics](basics.en.md)


</details>

## 3. 🟢 What does `StaleDataError` mean?

<details>
<summary>Answer</summary>


The row was changed after we had read it. → [Basics](basics.en.md)


</details>

## 4. 🟢 A form is edited for ten minutes. Which protection?

<details>
<summary>Answer</summary>


A version number: a lock cannot be held. → [Basics](basics.en.md)


</details>

## 5. 🟢 Does `CHECK (count >= 0)` save from a lost update?

<details>
<summary>Answer</summary>


No: both write an acceptable number. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why did a row lock not help with the rule "at least five"?

<details>
<summary>Answer</summary>


The sellers change different rows. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why is the whole transaction repeated?

<details>
<summary>Answer</summary>


The decision was made from a stale read. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 What returns a job to the queue if a worker crashed?

<details>
<summary>Answer</summary>


The rollback of its transaction. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Two functions lock the same rows in a different order. How does it end?

<details>
<summary>Answer</summary>


With a deadlock; sort the rows. → [Expert](expert.en.md)


</details>

## 10. 🔴 What is dangerous about `pg_try_advisory_lock` without `xact` in a pool?

<details>
<summary>Answer</summary>


It lives until the connection is closed, and a pool does not close it. → [Expert](expert.en.md)


</details>
