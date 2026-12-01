---
title: "Exercises: security"
lang: en
track: mssql
kind: module
doc: exercises
slug: 13-security
part: 3
tags: [mssql,security,roles,row-level-security,encryption,data-masking]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Exercises: security

🌐 [Русский](exercises.ru.md) · **English**

> Start with `sales.orders` from [basics](basics.en.md). Afterwards remove the learning login with `DROP LOGIN`.

## 1. 🟢 A read-only role

**Task:** a user without a login who reads schema `sales`.

<details><summary>Hint</summary>

`CREATE USER ... WITHOUT LOGIN`.

</details>

<details><summary>Solution</summary>

```sql
CREATE USER auditor WITHOUT LOGIN;
CREATE ROLE auditors;
GRANT SELECT ON SCHEMA::sales TO auditors;
ALTER ROLE auditors ADD MEMBER auditor;
EXECUTE AS USER = 'auditor';
SELECT COUNT(*) FROM sales.orders;
REVERT;
```

</details>

## 2. 🟡 A narrow action

**Task:** allow deleting an order by `id` without granting `DELETE` on the table.

<details><summary>Hint</summary>

Ownership chaining.

</details>

<details><summary>Solution</summary>

```sql
CREATE PROCEDURE sales.delete_order @id int AS DELETE FROM sales.orders WHERE id = @id;
GO
CREATE USER clerk WITHOUT LOGIN;
GRANT EXECUTE ON sales.delete_order TO clerk;
EXECUTE AS USER = 'clerk';
EXEC sales.delete_order 2;
REVERT;
SELECT COUNT(*) FROM sales.orders;
```

</details>

## 3. 🟡 Hide a column

<details><summary>Hint</summary>

A column `DENY`.

</details>

<details><summary>Solution</summary>

```sql
CREATE USER support WITHOUT LOGIN;
GRANT SELECT ON sales.orders TO support;
DENY SELECT ON sales.orders (card) TO support;
EXECUTE AS USER = 'support';
SELECT id, tenant FROM sales.orders;
REVERT;
```

</details>
