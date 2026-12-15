---
title: "Quiz: transactions"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 10-transactions
part: 2
tags: [ef-core, transactions, savepoint, isolation-level, execution-strategy]
status: draft
updated: 2026-12-15
---

# Quiz: transactions

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How many records remain if two `SaveChanges` in one explicit transaction ended with `Rollback`?

- A) both
- B) only the first
- C) none
- D) only the second

<details><summary>Answer</summary>

**C.** Both are undone (checked: 6 products, as before).
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What happens if you leave `using var tx` without `Commit`?

- A) a commit
- B) a rollback
- C) an exception
- D) depends on the provider

<details><summary>Answer</summary>

**B.** `Dispose` rolls back an unfinished transaction.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Is an explicit transaction needed around one `SaveChanges`?

- A) yes, always
- B) no, it is already atomic
- C) only in SQLite
- D) only in SQL Server

<details><summary>Answer</summary>

**B.** The implicit transaction covers all commands of one call.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Can `ExecuteUpdate` be included in an atomic unit with `SaveChanges`?

- A) no
- B) yes, inside an explicit transaction
- C) only after `SaveChanges`
- D) only in the async version

<details><summary>Answer</summary>

**B.** Checked: with `Rollback` the price returned to `25`.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `RollbackToSavepoint` do?

- A) rolls back the whole transaction
- B) rolls back the work after the point
- C) commits the transaction
- D) closes the connection

<details><summary>Answer</summary>

**B.** What came before the point stays (`Keep` in the example).
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What happens with `AutoTransactionBehavior.Never` if the second object is invalid?

- A) both are rolled back
- B) the first is saved
- C) both are saved
- D) a hang

<details><summary>Answer</summary>

**B.** Checked: `1` added product.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is needed for two contexts to use one transaction?

- A) one connection and `UseTransaction`
- B) identical context types
- C) `AsNoTracking`
- D) nothing

<details><summary>Answer</summary>

**A.** The second context joins the first one's `DbTransaction`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `Database.CurrentTransaction` return outside a transaction?

- A) an empty transaction
- B) `null`
- C) an exception
- D) `false`

<details><summary>Answer</summary>

**B.** `null`; inside — an object.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 How many times does the `Execute` delegate run with a perpetual transient error and `maxRetryCount: 3`?

- A) 1
- B) 3
- C) 4
- D) forever

<details><summary>Answer</summary>

**C.** The first attempt + 3 retries, then `RetryLimitExceededException`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is `ChangeTracker.Clear()` needed at the start of a repeatable unit?

- A) to speed up the query
- B) the tracker holds the states of the cancelled attempt: an identity conflict is possible
- C) SQLite requires it
- D) to close the connection

<details><summary>Answer</summary>

**B.** Checked: without it the second insert fails.
→ [Expert](expert.en.md)

</details>
