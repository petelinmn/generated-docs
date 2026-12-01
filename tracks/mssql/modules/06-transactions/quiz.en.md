---
title: "Quiz: transactions and locking"
lang: en
track: mssql
kind: module
doc: quiz
slug: 06-transactions
part: 2
tags: [mssql,transaction,isolation-level,locking,deadlock,rcsi]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Quiz: transactions and locking

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is atomicity?

<details><summary>Answer</summary>

All changes apply or none. → [Basics](basics.en.md)

</details>

## 2. 🟢 A constraint error without `XACT_ABORT`: is the transaction rolled back?

<details><summary>Answer</summary>

No, only the statement is cancelled. → [Basics](basics.en.md)

</details>

## 3. 🟢 What does a reader do by default when a row is changed and uncommitted?

<details><summary>Answer</summary>

It waits. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does `XACT_STATE() = -1` mean?

<details><summary>Answer</summary>

Only `ROLLBACK`. → [Basics](basics.en.md)

</details>

## 5. 🟡 Is RCSI on by default on a normal installation?

<details><summary>Answer</summary>

No. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select levels without phantoms

- [ ] A) `REPEATABLE READ`
- [ ] B) `SERIALIZABLE`
- [ ] C) `SNAPSHOT`
- [ ] D) `READ COMMITTED`

<details><summary>Answer</summary>

**B, C.** → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does error 3960 mean?

<details><summary>Answer</summary>

An update conflict under `SNAPSHOT`. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 Who is the deadlock victim by default?

<details><summary>Answer</summary>

The transaction cheapest to roll back (at equal priority). → [Advanced](advanced.en.md)

</details>

## 9. 🟡 Find the problem: `SELECT` the balance, then `UPDATE` in a `READ COMMITTED` transaction.

<details><summary>Answer</summary>

The balance may change in between; use `UPDLOCK` or an atomic `UPDATE`. → [Advanced](advanced.en.md)

</details>

## 10. 🔴 `@@TRANCOUNT` after `BEGIN TRAN; BEGIN TRAN; ROLLBACK`?

<details><summary>Answer</summary>

0. → [Expert](expert.en.md)

</details>

## 11. 🔴 The lock escalation threshold?

<details><summary>Answer</summary>

About 5,000 locks by one statement on a table or index. → [Expert](expert.en.md)

</details>

## 12. 🔴 Open question: reports block order placement. What do you do?

<details><summary>Key points of a good answer</summary>

RCSI or a read replica; indexes to read less; short transactions; do not cure it with `NOLOCK`.

→ [Expert](expert.en.md)

</details>
