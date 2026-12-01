---
title: "Quiz: sqlcmd"
lang: en
track: mssql
kind: library
doc: quiz
slug: sqlcmd
part: 1
tags: [mssql,sqlcmd,cli,scripting]
versions: "sqlcmd (ODBC) 18.6, SQL Server 2022"
status: draft
updated: 2026-12-01
---

# Quiz: sqlcmd

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 The switch for one query?

<details><summary>Answer</summary>

`-Q`. → [Basics](basics.en.md)

</details>

## 2. 🟢 What sends a batch?

<details><summary>Answer</summary>

`GO`. → [Basics](basics.en.md)

</details>

## 3. 🟢 The switch for a file?

<details><summary>Answer</summary>

`-i`. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does `-d` do?

<details><summary>Answer</summary>

Selects the database. → [Basics](basics.en.md)

</details>

## 5. 🟡 Why `-b` in CI?

<details><summary>Answer</summary>

So an error fails the step. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 How do you refer to a variable?

<details><summary>Answer</summary>

`$(name)`. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the problem: a migration script without `-b` "succeeds" despite an error.

<details><summary>Answer</summary>

Execution continued, exit code 0. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 `-I` in the Go variant?

<details><summary>Answer</summary>

Ignored. → [Expert](expert.en.md)

</details>

## 9. 🔴 Is `GO` part of T-SQL?

<details><summary>Answer</summary>

No. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: how do you apply scripts in a pipeline?

<details><summary>Key points of a good answer</summary>

`-b`, secrets from the environment, idempotent scripts, a migration tool.

→ [Expert](expert.en.md)

</details>
