---
title: "Quiz: testing"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 14-testing
part: 3
tags: [ef-core, testing, sqlite-in-memory, inmemory-provider, testcontainers, test-isolation, timeprovider]
status: draft
updated: 2026-12-15
---

# Quiz: testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What happens when two users with one `Email` are saved on InMemory with a unique index?

- A) `DbUpdateException`
- B) both rows are saved
- C) one is saved
- D) `InvalidOperationException`

<details><summary>Answer</summary>

**B.** Checked: 2 rows. InMemory does not apply constraints.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What about `BeginTransaction()` on InMemory?

- A) it works
- B) `InvalidOperationException`
- C) it is ignored
- D) it needs a package

<details><summary>Answer</summary>

**B.** Checked: an exception.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What keeps an SQLite in-memory database alive?

- A) the database name
- B) an open connection
- C) a file
- D) the first context

<details><summary>Answer</summary>

**B.** Close the connection and the database is gone.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Why not mock `DbSet<T>`?

- A) it is slow
- B) LINQ in memory does not behave like SQL
- C) it is forbidden
- D) no package

<details><summary>Answer</summary>

**B.** A query that does not translate to SQL passes on a mock.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How do you make time deterministic in a test?

- A) `Thread.Sleep`
- B) accept a `TimeProvider`
- C) `DateTime.Now`
- D) read from the database

<details><summary>Answer</summary>

**B.** `FixedClock` in a test, `TimeProvider.System` in production.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What did the rollback test `(1, 0)` show?

- A) one row inside the transaction, zero after the rollback
- B) the insert did not work
- C) a rollback is not needed
- D) the database is corrupted

<details><summary>Answer</summary>

**A.** Isolation without cleanup.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How many commands does the guard test see for the N+1 version with three users?

- A) 1
- B) 3
- C) 4
- D) 0

<details><summary>Answer</summary>

**C.** One query of users and one for each.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `Register` return when the same address is registered again?

- A) `true`
- B) `false`, one row
- C) an exception
- D) `null`

<details><summary>Answer</summary>

**B.** `(true, false, 1)`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is the condition of the "rollback" strategy?

- A) the code does not commit its own transaction
- B) Docker is needed
- C) InMemory only
- D) no conditions

<details><summary>Answer</summary>

**A.** Otherwise the data stays in the database.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why `("old@x", "new@x")` after an `ExecuteUpdate` from another context?

- A) a bug
- B) the tracked instance holds the old value, `AsNoTracking` reads the database
- C) a second-level cache
- D) a `Refresh` is needed

<details><summary>Answer</summary>

**B.** The fix: a new context or `ChangeTracker.Clear()`.
→ [Expert](expert.en.md)

</details>

## 11. 🔴 In what order do you clean the `Users` and `Posts` tables?

- A) `Users` first
- B) `Posts` first
- C) any
- D) in parallel

<details><summary>Answer</summary>

**B.** Child rows before parent ones.
→ [Expert](expert.en.md)

</details>

## 12. 🔴 What will a test on `EnsureCreated` not catch?

- A) a missing table
- B) a broken migration
- C) a unique index
- D) a foreign key

<details><summary>Answer</summary>

**B.** `EnsureCreated` does not use migrations.
→ [Expert](expert.en.md)

</details>
