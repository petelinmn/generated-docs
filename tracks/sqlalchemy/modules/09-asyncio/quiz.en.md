---
title: "Quiz: 09 · Asynchronous access"
lang: en
track: sqlalchemy
kind: module
doc: quiz
slug: 09-asyncio
part: 2
tags: [sqlalchemy, asyncio, async-await, asyncpg, streaming]
versions: "SQLAlchemy 2.1, asyncpg 0.31, aiosqlite; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 09 · Asynchronous access

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Which of these needs no `await`?

- A) `session.commit()`
- B) `session.get(Order, 1)`
- C) `session.add(order)`
- D) `session.refresh(order)`

<details>
<summary>Answer</summary>


**C.** Adding changes only the session's memory. → [Basics](basics.en.md)


</details>

## 2. 🟢 How do you avoid `MissingGreenlet` for a relationship?

<details>
<summary>Answer</summary>


Load in advance (`selectinload`) or explicitly through `awaitable_attrs`. → [Basics](basics.en.md)


</details>

## 3. 🟢 What is `expire_on_commit=False` for?

<details>
<summary>Answer</summary>


So that reading attributes after a commit needs no query. → [Basics](basics.en.md)


</details>

## 4. 🟢 Does one query become faster with async?

<details>
<summary>Answer</summary>


No: the thread is freed and not the database. → [Basics](basics.en.md)


</details>

## 5. 🟢 Where is the driver chosen?

<details>
<summary>Answer</summary>


In the address: `postgresql+asyncpg://…`. → [Basics](basics.en.md)


</details>

## 6. 🟡 Why is `gather` with one session dangerous?

<details>
<summary>Answer</summary>


There is one connection: there is no gain, and an error appears depending on the pool. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How do you read a large table without filling the memory?

<details>
<summary>Answer</summary>


`stream_scalars` and `yield_per`. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 How do you call an old function that takes a `Session`?

<details>
<summary>Answer</summary>


`await session.run_sync(old_code)`. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Why does `await session.delete(order)` need `await` and `add` does not?

<details>
<summary>Answer</summary>


Deletion may load relationships for a cascade. → [Expert](expert.en.md)


</details>

## 10. 🔴 The second asynchronous test fails with an error about a foreign event loop. The reason?

<details>
<summary>Answer</summary>


The pool's connections are bound to the loop of the first test; use `NullPool` or one loop. → [Expert](expert.en.md)


</details>
