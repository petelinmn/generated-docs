---
title: "Quiz: psycopg"
lang: en
track: postgresql
kind: library
doc: quiz
slug: psycopg
part: 1
tags: [psycopg,python,postgresql,connection-pool,sql-injection]
versions: "psycopg 3.3.9, psycopg-pool 3.3.3, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# Quiz: psycopg

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 The correct call with one parameter?

- A) `execute("SELECT %s", "x")`
- B) `execute("SELECT %s", ("x",))`
- C) `execute("SELECT '%s'", ("x",))`
- D) `execute(f"SELECT '{x}'")`

<details><summary>Answer</summary>

**B.** A passes a string, C has quotes, D is injectable. → [Basics](basics.en.md)

</details>

## 2. 🟢 An exception inside `with psycopg.connect(...)`

- A) Commit
- B) Rollback and close
- C) The connection stays open
- D) Retry

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 3. 🟢 `numeric` arrives as

- A) `float`
- B) `Decimal`
- C) `str`
- D) `int`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 4. 🟢 A literal `%` in a parameterized query

- A) `%`
- B) `%%`
- C) `\%`
- D) `{%}`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 5. 🟡 How do you filter by a list?

- A) `IN %s` with a tuple
- B) `= ANY(%s)` with a list
- C) `IN (%s)` with a comma-separated string
- D) An f-string

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 A nested `conn.transaction()` is

- A) A new independent transaction
- B) A savepoint
- C) An error
- D) Autocommit

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the bug: `UniqueViolation` was caught and a `SELECT` run right away.

<details><summary>Answer</summary>

The transaction is aborted: `InFailedSqlTransaction`. Use `rollback()` or a nested block. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What is faster for a million rows?

- A) `execute` in a loop
- B) `COPY`
- C) A connection per row
- D) `SELECT`

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 9. 🟡 All pool connections are busy

- A) An extra one is created
- B) Wait, then `PoolTimeout`
- C) An old one closes
- D) Data is lost

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 10. 🔴 What does async need on Windows?

- A) `SelectorEventLoop`
- B) `ProactorEventLoop` only
- C) Threads
- D) Nothing

<details><summary>Answer</summary>

**A.** → [Expert](expert.en.md)

</details>

## 11. 🔴 Open question: a service shows many `idle in transaction` sessions. Why?

<details><summary>Key points of a good answer</summary>

- Queries without `commit` while `autocommit=False`.
- Network calls inside a transaction.
- Fixes: `with`, short blocks, a timeout on the role.

→ [Expert](expert.en.md)

</details>
