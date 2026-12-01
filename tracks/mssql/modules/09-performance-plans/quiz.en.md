---
title: "Quiz: performance"
lang: en
track: mssql
kind: module
doc: quiz
slug: 09-performance-plans
part: 2
tags: [mssql,performance,execution-plan,statistics,parameter-sniffing,query-store]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Quiz: performance

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a plan show?

<details><summary>Answer</summary>

How the server will run or ran a query. → [Basics](basics.en.md)

</details>

## 2. 🟢 Is the query run with `SHOWPLAN_TEXT ON`?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 3. 🟢 What measures reads?

<details><summary>Answer</summary>

`SET STATISTICS IO ON`. → [Basics](basics.en.md)

</details>

## 4. 🟢 What is cheaper when a value matches most of the table?

- A) Seek with lookups
- B) Scan

<details><summary>Answer</summary>

**B.** A lookup per row costs more. → [Basics](basics.en.md)

</details>

## 5. 🟡 What is parameter sniffing?

<details><summary>Answer</summary>

A plan built for the first call's values. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 The price of `OPTION (RECOMPILE)`?

<details><summary>Answer</summary>

Compilation on every execution. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Is Query Store on in new 2022 databases?

<details><summary>Answer</summary>

Yes. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does a large `modification_counter` mean?

<details><summary>Answer</summary>

Many changes since statistics were updated. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What is a memory grant?

<details><summary>Answer</summary>

Memory for sorts and hashes. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: a procedure suddenly got slow with no code change. What do you do?

<details><summary>Key points of a good answer</summary>

Query Store: did the plan change; the actual plan and estimates; statistics; sniffing; blocking and waits.

→ [Expert](expert.en.md)

</details>
