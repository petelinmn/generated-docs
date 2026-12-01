---
title: "Exercises: SSMS"
lang: en
track: mssql
kind: library
doc: exercises
slug: ssms
part: 1
tags: [mssql,ssms,administration,execution-plan]
versions: "SSMS 22"
status: draft
updated: 2026-12-01
---

# Exercises: SSMS

🌐 [Русский](exercises.ru.md) · **English**

> Exercises in the graphical interface; T-SQL is given to check.

## 1. 🟢 List databases

<details><summary>Hint</summary>

Object Explorer, then the same list with a query.

</details>

<details><summary>Solution</summary>

```sql
SELECT name FROM sys.databases ORDER BY name;
```

</details>

## 2. 🟡 A query plan

**Task:** turn on the actual plan and find the read operator.

<details><summary>Hint</summary>

Query a system view.

</details>

<details><summary>Solution</summary>

```sql
SELECT name, create_date FROM sys.objects WHERE type = 'U';
```

</details>

## 3. 🟡 Script an action

**Task:** in the new database dialog press Script and compare with a hand-written version.

<details><summary>Hint</summary>

Do not press OK.

</details>

<details><summary>Solution</summary>

```sql
CREATE DATABASE ssms_demo;
GO
DROP DATABASE ssms_demo;
```

</details>
