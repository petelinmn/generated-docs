---
title: "Exercises: migrations"
lang: en
track: mssql
kind: recipe
doc: exercises
slug: schema-migrations
part: 2
tags: [mssql,migrations,ddl,zero-downtime,deployment]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Exercises: migrations

🌐 [Русский](exercises.ru.md) · **English**

> The `schema_version` table from the [minimal solution](basics.en.md).

## 1. 🟢 Migration 1

**Task:** create a `products` table idempotently.

<details><summary>Hint</summary>

Check the version inside a transaction.

</details>

<details><summary>Solution</summary>


```sql
SET XACT_ABORT ON;
BEGIN TRAN;
EXEC sp_getapplock @Resource = 'migrations', @LockMode = 'Exclusive';
IF NOT EXISTS (SELECT 1 FROM schema_version WHERE version = 1)
BEGIN
    CREATE TABLE products (id int IDENTITY PRIMARY KEY, name nvarchar(100) NOT NULL);
    INSERT schema_version (version) VALUES (1);
END
COMMIT;
SELECT version FROM schema_version;
```

</details>

## 2. 🟡 A mandatory column

**Task:** add a `NOT NULL` column `sku` with a named default.

<details><summary>Hint</summary>

The constraint name helps when removing it.

</details>

<details><summary>Solution</summary>


```sql
CREATE TABLE items (id int);
GO
ALTER TABLE items ADD sku varchar(20) NOT NULL CONSTRAINT df_items_sku DEFAULT '';
GO
SELECT COL_LENGTH('items', 'sku');
```

</details>

## 3. 🟡 Rolling back DDL

**Task:** verify a table disappears after `ROLLBACK`.

<details><summary>Hint</summary>

`OBJECT_ID`.

</details>

<details><summary>Solution</summary>


```sql
BEGIN TRAN;
CREATE TABLE temp_check (i int);
ROLLBACK;
SELECT OBJECT_ID('temp_check');
```

</details>
