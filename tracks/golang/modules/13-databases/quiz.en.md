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
updated: 2026-12-07
---

# Quiz: 13 · Databases

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Scanning `NULL` into a `string`:

- A) The string `NULL`
- B) An error
- C) An empty string
- D) A panic

<details><summary>Answer</summary>

**B.** A NULL-aware type is needed.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which is safe from injection?

- A) `Query(fmt.Sprintf("… = '%s'", name))`
- B) `Query("… = " + strconv.Quote(name))`
- C) `Query("… WHERE name = ?", name)`
- D) `Query("… WHERE name = '" + name + "'")`

<details><summary>Answer</summary>

**C.** The value never becomes SQL.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A `DELETE` is run with:

- A) `Query` without `Close`
- B) `QueryRow`
- C) `Prepare`
- D) `Exec`

<details><summary>Answer</summary>

**D.** `Exec` returns no rows.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `Commit` succeeded, then the deferred `tx.Rollback()` ran:

- A) The data stays
- B) Everything rolls back
- C) A panic
- D) The connection closes

<details><summary>Answer</summary>

**A.** `Rollback` returns an ignored error.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A pool of 1, `rows` left open, a new query with a deadline:

- A) A panic
- B) `context deadline exceeded`
- C) Runs at once
- D) Opens a second connection

<details><summary>Answer</summary>

**B.** It waits for the connection.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which metric shows a connection shortage?

- A) `LastInsertId`
- B) `NumGoroutine`
- C) `Stats().WaitCount`
- D) `RowsAffected`

<details><summary>Answer</summary>

**C.** It counts waits.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `ExecContext` with an already cancelled context:

- A) Runs the statement
- B) Ignores the context
- C) Panics
- D) Returns `context.Canceled`

<details><summary>Answer</summary>

**D.** It is checked before running.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 The `SetMaxOpenConns` default:

- A) Unlimited
- B) 2
- C) 10
- D) CPU count

<details><summary>Answer</summary>

**A.** 2 is the idle default.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A sort column name from a user:

- A) Quote it manually
- B) Pick from an allow-list
- C) Pass as a `?` parameter
- D) Concatenate as is

<details><summary>Answer</summary>

**B.** A parameter is a value, not an identifier.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 To get a new row's id in PostgreSQL:

- A) `RowsAffected`
- B) `db.Stats()`
- C) `INSERT … RETURNING id`
- D) `LastInsertId`

<details><summary>Answer</summary>

**C.** PostgreSQL drivers do not provide `LastInsertId`.
→ [Expert theory](expert.en.md)

</details>
