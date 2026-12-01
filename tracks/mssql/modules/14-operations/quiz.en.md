---
title: "Quiz: operations"
lang: en
track: mssql
kind: module
doc: quiz
slug: 14-operations
part: 3
tags: [mssql,operations,dmv,tempdb,checkdb,monitoring]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Quiz: operations

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What checks integrity?

<details><summary>Answer</summary>

`DBCC CHECKDB`. → [Basics](basics.en.md)

</details>

## 2. 🟢 Should `AUTO_SHRINK` be on?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 3. 🟢 What runs scheduled jobs?

<details><summary>Answer</summary>

SQL Server Agent. → [Basics](basics.en.md)

</details>

## 4. 🟢 Where do you see database file sizes?

<details><summary>Answer</summary>

`sys.database_files`. → [Basics](basics.en.md)

</details>

## 5. 🟡 What does `blocking_session_id` give?

<details><summary>Answer</summary>

Who blocks the request. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 What happens to `tempdb` at start?

<details><summary>Answer</summary>

It is re-created. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why several `tempdb` files?

<details><summary>Answer</summary>

To reduce contention on allocation pages. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 What does `system_health` do?

<details><summary>Answer</summary>

Continuously collects diagnostic events, deadlocks included. → [Expert](expert.en.md)

</details>

## 9. 🔴 What follows `KILL` of a long transaction?

<details><summary>Answer</summary>

A rollback. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: the log disk is 99% full. What do you do?

<details><summary>Key points of a good answer</summary>

`log_reuse_wait_desc`; back up the log or find a long transaction or lagging replica; temporarily add a file or space; do not switch to `SIMPLE` without thinking.

→ [Expert](expert.en.md)

</details>
