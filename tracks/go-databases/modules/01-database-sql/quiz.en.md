---
title: "Quiz: 01 · database/sql"
lang: en
track: go-databases
kind: module
doc: quiz
slug: 01-database-sql
part: 1
tags: [golang, database-sql, postgresql, sql, sql-injection]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Quiz: 01 · database/sql

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is `*sql.DB`?

- A) one connection
- B) a connection pool
- C) a transaction
- D) a driver

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 `QueryRow` found no rows:

- A) a panic
- B) `Scan` returns `sql.ErrNoRows`
- C) empty values without an error
- D) `nil`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 `NULL` into a `string`:

<details>
<summary>Answer</summary>


A `Scan` error. → [Basics](basics.en.md)


</details>

## 4. 🟢 What to call right after a successful `Query`?

<details>
<summary>Answer</summary>


`defer rows.Close()`. → [Basics](basics.en.md)


</details>

## 5. 🟡 What is safe?

- A) `"... WHERE name = '" + s + "'"`
- B) `fmt.Sprintf`
- C) `"... WHERE name = $1", s`
- D) escaping by hand

<details>
<summary>Answer</summary>


**C.** → [Advanced](advanced.en.md)


</details>

## 6. 🟡 A uniqueness violation is recognised by:

<details>
<summary>Answer</summary>


SQLSTATE `23505`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 A temporary table is visible:

<details>
<summary>Answer</summary>


Only in the same connection. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 `SetMaxIdleConns` by default:

- A) 0
- B) 2
- C) 10
- D) unlimited

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 9. 🔴 `db.Exec("BEGIN")`, then `db.Exec("UPDATE …")`:

<details>
<summary>Answer</summary>


`UPDATE` may go to another connection and run outside the transaction. → [Expert](expert.en.md)


</details>

## 10. 🔴 How to keep money from `numeric`?

<details>
<summary>Answer</summary>


A string or a decimal type, not `float64`. → [Expert](expert.en.md)


</details>
