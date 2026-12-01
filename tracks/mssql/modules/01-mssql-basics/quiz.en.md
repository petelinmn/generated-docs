---
title: "Quiz: SQL Server basics"
lang: en
track: mssql
kind: module
doc: quiz
slug: 01-mssql-basics
part: 1
tags: [mssql,sql-server,sqlcmd,schema,batch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Quiz: SQL Server basics

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is `GO`?

- A) A T-SQL statement
- B) A client batch separator
- C) The start of a transaction
- D) A comment

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 2. 🟢 The default schema of `sa` in its database?

- A) `public`
- B) `dbo`
- C) `sys`
- D) `app`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 3. 🟢 Why `N'...'`?

<details><summary>Answer</summary>

A Unicode literal; without it you may get `?`. → [Basics](basics.en.md)

</details>

## 4. 🟡 What does `SELECT @x` after `GO` print if `@x` was declared before?

<details><summary>Answer</summary>

The error `Must declare the scalar variable "@x"`. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 A script failed, `sqlcmd` without `-b`. Exit code?

- A) 0
- B) 1
- C) 2
- D) 8134

<details><summary>Answer</summary>

**A.** → [Advanced](advanced.en.md)

</details>

## 6. 🟡 `'abc' = 'ABC'` under a `CI` collation

- A) True
- B) False
- C) Error
- D) `NULL`

<details><summary>Answer</summary>

**A.** → [Advanced](advanced.en.md)

</details>

## 7. 🟡 A transaction with an insert rolled back. The next `IDENTITY`

- A) The same number
- B) The next one: the number is lost
- C) Zero
- D) Random

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 8. 🔴 Why does creating a filtered index fail in `sqlcmd`?

<details><summary>Answer</summary>

`QUOTED_IDENTIFIER` is off; use `-I` or `SET QUOTED_IDENTIFIER ON`. → [Expert](expert.en.md)

</details>

## 9. 🔴 How do you get the values of inserted rows?

- A) `@@ROWCOUNT`
- B) `OUTPUT inserted.*`
- C) `PRINT`
- D) `SELECT TOP 1`

<details><summary>Answer</summary>

**B.** → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: what do you risk running an application as `sa`?

<details><summary>Key points of a good answer</summary>

- Any injection gives full control of the server.
- Actions cannot be limited or traced.
- Use a separate least-privileged login.

→ [Advanced](advanced.en.md)

</details>
