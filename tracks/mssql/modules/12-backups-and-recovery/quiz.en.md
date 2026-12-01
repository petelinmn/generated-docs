---
title: "Quiz: backups"
lang: en
track: mssql
kind: module
doc: quiz
slug: 12-backups-and-recovery
part: 3
tags: [mssql,backup,restore,recovery-model,point-in-time-recovery]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Quiz: backups

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Which model has no log backups?

<details><summary>Answer</summary>

`SIMPLE`. → [Basics](basics.en.md)

</details>

## 2. 🟢 What does `VERIFYONLY` do?

<details><summary>Answer</summary>

Checks that the backup is readable. → [Basics](basics.en.md)

</details>

## 3. 🟢 `FULL` model, no log backups. What happens?

<details><summary>Answer</summary>

The log keeps growing. → [Basics](basics.en.md)

</details>

## 4. 🟢 Where should backups be kept?

<details><summary>Answer</summary>

Off the database's disk and server. → [Basics](basics.en.md)

</details>

## 5. 🟡 What does a differential contain?

<details><summary>Answer</summary>

Changes since the last full backup. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 The restore order?

<details><summary>Answer</summary>

Full, differential, logs. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the bug: the full backup was restored with `RECOVERY`, then they try to apply a log.

<details><summary>Answer</summary>

`NORECOVERY` was needed. → [Advanced](advanced.en.md)

</details>

## 8. 🟡 What does `STOPAT` do?

<details><summary>Answer</summary>

Stops applying the log at a moment. → [Advanced](advanced.en.md)

</details>

## 9. 🔴 What does type `I` mean in `backupset`?

<details><summary>Answer</summary>

A differential backup. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: someone dropped a table at 14:05. What do you do?

<details><summary>Key points of a good answer</summary>

Back up the log tail; restore into a separate database to 14:04; move the data; analyse causes and permissions.

→ [Expert](expert.en.md)

</details>
