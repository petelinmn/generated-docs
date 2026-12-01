---
title: "Quiz: procedures, functions, triggers"
lang: en
track: mssql
kind: module
doc: quiz
slug: 07-programmability
part: 2
tags: [mssql,stored-procedure,function,trigger,error-handling,sql-injection]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Quiz: procedures, functions, triggers

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How do you return a value from a procedure through a parameter?

<details><summary>Answer</summary>

Declare the parameter `OUTPUT` and write `OUTPUT` at the call. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does `SCOPE_IDENTITY()` return?

<details><summary>Answer</summary>

The last identity value in the current scope. → [Basics](basics.en.md)

</details>

## 3. 🟢 Which function can be used in `FROM`?

<details><summary>Answer</summary>

A table-valued one. → [Basics](basics.en.md)

</details>

## 4. 🟢 Which prefix should your procedures avoid?

<details><summary>Answer</summary>

`sp_`. → [Basics](basics.en.md)

</details>

## 5. 🟡 A trigger when two rows are updated?

<details><summary>Answer</summary>

It runs once, with two rows in `inserted`. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `THROW` without arguments in `CATCH` do?

<details><summary>Answer</summary>

Re-raises the original error. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the vulnerability: `EXEC('SELECT * FROM p WHERE name=''' + @n + '''')`

<details><summary>Answer</summary>

SQL injection; use `sp_executesql` parameters. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What must a table-valued parameter be?

- A) `OUTPUT`
- B) `READONLY`

<details><summary>Answer</summary>

**B.** It cannot be modified inside the procedure. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does `COUNT(*)` of a table variable show after a savepoint rollback?

<details><summary>Answer</summary>

All inserted rows: the rollback does not touch it. → [Expert](expert.en.md)

</details>

## 10. 🔴 What is error 334 about?

<details><summary>Answer</summary>

`OUTPUT` without `INTO` on a table with a trigger. → [Expert](expert.en.md)

</details>

## 11. 🔴 Open question: where do you put the rule "balance is not negative"?

<details><summary>Key points of a good answer</summary>

A `CHECK` constraint is more reliable than a trigger and applies to every client.

→ [Expert](expert.en.md)

</details>
