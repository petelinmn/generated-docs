---
title: "Exercises: SQL Server basics"
lang: en
track: mssql
kind: module
doc: exercises
slug: 01-mssql-basics
part: 1
tags: [mssql,sql-server,sqlcmd,schema,batch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Exercises: SQL Server basics

🌐 [Русский](exercises.ru.md) · **English**

> Work in an empty database: `CREATE DATABASE ex1; GO USE ex1; GO`

## 1. 🟢 Your own schema

**Task:** a schema `lib` and a books table with an auto number and a Unicode title.

<details><summary>Solution</summary>

```sql
CREATE SCHEMA lib;
GO
CREATE TABLE lib.books (id int IDENTITY PRIMARY KEY, title nvarchar(200) NOT NULL);
INSERT INTO lib.books (title) VALUES (N'Война и мир');
SELECT id, title FROM lib.books;
```

</details>

## 2. 🟢 Who and where

**Task:** show the database, login and server version.

<details><summary>Solution</summary>

```sql
SELECT DB_NAME() AS db, SUSER_SNAME() AS login_name, SERVERPROPERTY('ProductVersion') AS version;
```

</details>

## 3. 🟡 Column list

**Task:** list the columns of `lib.books` with their types.

<details><summary>Hint</summary>

`sys.columns` and `sys.types`.

</details>

<details><summary>Solution</summary>

```sql
SELECT c.name, t.name AS type_name, c.max_length, c.is_nullable
FROM sys.columns c JOIN sys.types t ON t.user_type_id = c.user_type_id
WHERE c.object_id = OBJECT_ID('lib.books')
ORDER BY c.column_id;
```

`max_length` is in bytes: 400 for `nvarchar(200)`.

</details>
