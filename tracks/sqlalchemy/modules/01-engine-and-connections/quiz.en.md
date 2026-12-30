---
title: "Quiz: 01 · Engine and connections"
lang: en
track: sqlalchemy
kind: module
doc: quiz
slug: 01-engine-and-connections
part: 1
tags: [sqlalchemy, engine, connection, transactions, sql-injection]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Quiz: 01 · Engine and connections

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 When does `create_engine` open a connection?

- A) at once
- B) on first use
- C) on `dispose`
- D) never

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What happens to an `UPDATE` inside `engine.connect()` without `commit()`?

- A) it is committed
- B) it is rolled back
- C) an error
- D) depends on the block length

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 The right way to pass a value?

- A) `text(f"... = '{name}'")`
- B) `text("... = :name")` and a dictionary
- C) `text("... = " + name)`
- D) `text("... = %s" % name)`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 An exception inside `engine.begin()`:

- A) changes are kept
- B) the transaction rolls back and the exception propagates
- C) the exception is swallowed
- D) the connection stays open

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟡 The query returned two rows, `scalar_one()` is called:

- A) the first row
- B) `MultipleResultsFound`
- C) `None`
- D) a list

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 6. 🟡 What does `begin_nested()` do?

- A) a new connection
- B) a savepoint
- C) a second database
- D) a commit

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A second `result.all()` returns:

- A) the same rows
- B) an empty list
- C) a connection error
- D) `None`

<details>
<summary>Answer</summary>


**B.** The cursor has been read. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 `conn.begin()` after `conn.execute(...)`:

<details>
<summary>Answer</summary>


`InvalidRequestError`: a transaction has already started implicitly. → [Expert](expert.en.md)


</details>

## 9. 🔴 What does `close()` of a pooled connection do? (several answers)

- A) rolls back an unfinished transaction
- B) returns the connection to the pool
- C) always closes the socket
- D) destroys the engine

<details>
<summary>Answer</summary>


**A, B.** → [Expert](expert.en.md)


</details>

## 10. 🔴 `pool_size=1, max_overflow=0`, two connections are taken at once:

<details>
<summary>Answer</summary>


The second request waits `pool_timeout` and gets `TimeoutError`. → [Expert](expert.en.md)


</details>
