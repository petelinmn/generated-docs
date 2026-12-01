---
title: "Quiz: migrations"
lang: en
track: mssql
kind: recipe
doc: quiz
slug: schema-migrations
part: 2
tags: [mssql,migrations,ddl,zero-downtime,deployment]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Quiz: migrations

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does the version table hold?

<details><summary>Answer</summary>

Applied migrations. → [Minimal solution](basics.en.md)

</details>

## 2. 🟢 Why `sp_getapplock`?

<details><summary>Answer</summary>

One migrator at a time. → [Minimal solution](basics.en.md)

</details>

## 3. 🟢 What does a second run print?

<details><summary>Answer</summary>

`skipped 1`. → [Minimal solution](basics.en.md)

</details>

## 4. 🟡 The order of a safe column rename?

<details><summary>Answer</summary>

Add the new one, write both, move data, switch reads, drop the old. → [Production](advanced.en.md)

</details>

## 5. 🟡 Find the bug: `ADD col` and an `UPDATE` of `col` in one batch.

<details><summary>Answer</summary>

`Invalid column name`; use `GO`. → [Production](advanced.en.md)

</details>

## 6. 🟡 Why can't a column with a default be dropped?

<details><summary>Answer</summary>

A constraint depends on it. → [Production](advanced.en.md)

</details>

## 7. 🟡 How do you fill 100 million rows?

<details><summary>Answer</summary>

In batches. → [Production](advanced.en.md)

</details>

## 8. 🔴 What is `Sch-M`?

<details><summary>Answer</summary>

A schema modification lock. → [Scale](expert.en.md)

</details>

## 9. 🔴 What is the "desired state" approach?

<details><summary>Answer</summary>

The tool builds changes up to the described schema. → [Scale](expert.en.md)

</details>

## 10. 🔴 Open question: make a column `NOT NULL` on a large busy table.

<details><summary>Key points of a good answer</summary>

Always write values first, backfill in batches, verify, then alter minding locks and timeouts; a backup.

→ [Scale](expert.en.md)

</details>
