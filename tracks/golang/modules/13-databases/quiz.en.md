---
title: "Quiz: 13 · Databases"
lang: en
track: golang
kind: module
doc: quiz
slug: 13-databases
part: 2
tags: [golang, database, sql, transaction, connection-pool, sql-injection]
versions: "Go 1.27; database/sql; modernc.org/sqlite 1.64.0"
status: draft
updated: 2026-12-08
---

# Quiz: 13 · Databases

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `sql.Open` returned a `nil` error. That means:

- A) The tables exist
- B) A connection does not necessarily exist
- C) The database is reachable
- D) The password was verified

<details><summary>Answer</summary>

**B.** `Ping` checks it.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Scanning `NULL` into a `string`:

- A) A panic
- B) The string `NULL`
- C) An error
- D) An empty string

<details><summary>Answer</summary>

**C.** A NULL-aware type is needed.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which is safe from injection?

- A) `Query("… WHERE name = '" + name + "'")`
- B) `Query(fmt.Sprintf("… = '%s'", name))`
- C) `Query("… = " + strconv.Quote(name))`
- D) `Query("… WHERE name = ?", name)`

<details><summary>Answer</summary>

**D.** The value never becomes SQL.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 A `DELETE` is run with:

- A) `Exec`
- B) `Query` without `Close`
- C) `QueryRow`
- D) `Prepare`

<details><summary>Answer</summary>

**A.** `Exec` returns no rows.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 `Commit` succeeded, then the deferred `tx.Rollback()` ran:

- A) The connection closes
- B) The data stays
- C) Everything rolls back
- D) A panic

<details><summary>Answer</summary>

**B.** `Rollback` returns an ignored error.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A pool of 1, `rows` left open, a new query with a deadline:

- A) Opens a second connection
- B) A panic
- C) `context deadline exceeded`
- D) Runs at once

<details><summary>Answer</summary>

**C.** It waits for the connection.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Which metric shows a connection shortage?

- A) `RowsAffected`
- B) `LastInsertId`
- C) `NumGoroutine`
- D) `Stats().WaitCount`

<details><summary>Answer</summary>

**D.** It counts waits.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 `ExecContext` with an already cancelled context:

- A) Returns `context.Canceled`
- B) Runs the statement
- C) Ignores the context
- D) Panics

<details><summary>Answer</summary>

**A.** It is checked before running.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 The `SetMaxOpenConns` default:

- A) CPU count
- B) Unlimited
- C) 2
- D) 10

<details><summary>Answer</summary>

**B.** 2 is the idle default.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A sort column name from a user:

- A) Concatenate as is
- B) Quote it manually
- C) Pick from an allow-list
- D) Pass as a `?` parameter

<details><summary>Answer</summary>

**C.** A parameter is a value, not an identifier.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 To get a new row's id in PostgreSQL:

- A) `LastInsertId`
- B) `RowsAffected`
- C) `db.Stats()`
- D) `INSERT … RETURNING id`

<details><summary>Answer</summary>

**D.** PostgreSQL drivers do not provide `LastInsertId`.
→ [Expert theory](expert.en.md)

</details>
