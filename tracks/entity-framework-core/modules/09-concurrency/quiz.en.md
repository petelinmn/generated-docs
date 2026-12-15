---
title: "Quiz: concurrency"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 09-concurrency
part: 2
tags: [ef-core, concurrency, optimistic-concurrency, concurrency-token, rowversion]
status: draft
updated: 2026-12-15
---

# Quiz: concurrency

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a lost update?

- A) a transaction rollback
- B) one user's write overwrote another's without an error
- C) an exception on `SaveChanges`
- D) deleting a row

<details><summary>Answer</summary>

**B.** Without a concurrency token the second `UPDATE` silently overwrites the first.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How does EF Core detect a conflict?

- A) locks the row
- B) adds the token's original value to `WHERE`
- C) compares tables
- D) uses a `Serializable` transaction

<details><summary>Answer</summary>

**B.** 0 affected rows means a conflict.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Which exception is thrown?

- A) `InvalidOperationException`
- B) `DbUpdateConcurrencyException`
- C) `TimeoutException`
- D) `SqliteException` always

<details><summary>Answer</summary>

**B.** A descendant of `DbUpdateException` with `Entries`.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What stays in the database if the second writer got the exception?

- A) the second's value
- B) the first's value
- C) the sum
- D) `NULL`

<details><summary>Answer</summary>

**B.** Checked: `110`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How do you implement "database wins"?

- A) `Entries.Single().Reload()`
- B) repeat `SaveChanges`
- C) `ChangeTracker.Clear()` and save
- D) delete the entity

<details><summary>Answer</summary>

**A.** `Reload` takes the database values; edits are lost.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How do you implement "client wins"?

- A) `Reload()`
- B) `OriginalValues.SetValues(GetDatabaseValues())` and `SaveChanges` again
- C) turn the token off
- D) `ExecuteDelete`

<details><summary>Answer</summary>

**B.** The new "original" values match the database, and the write goes through.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How many attempts did the merge with a retry need in the example?

- A) 1
- B) 2
- C) 3
- D) infinitely

<details><summary>Answer</summary>

**B.** The first is a conflict, the second a success; the result is `130`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why does `ExecuteUpdate(s => s.SetProperty(a => a.Balance, a => a.Balance + 10))` not lose updates?

- A) it uses a table lock
- B) the arithmetic runs in SQL in one command
- C) it checks tokens
- D) it rolls back other transactions

<details><summary>Answer</summary>

**B.** Read-modify-write in one command.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does `GetDatabaseValues()` return if the row was deleted?

- A) an empty set
- B) `null`
- C) an exception
- D) the old values

<details><summary>Answer</summary>

**B.** Checked.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why does SQLite need a "manual" version number?

- A) SQLite does not support `UPDATE`
- B) there is no automatic `rowversion`
- C) EF Core forbids tokens in SQLite
- D) the version is stored in `__EFMigrationsHistory`

<details><summary>Answer</summary>

**B.** The application keeps the version and increments it on every write.
→ [Expert](expert.en.md)

</details>
