---
title: "Упражнения: основы SQL Server"
lang: ru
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

# Упражнения: основы SQL Server

🌐 **Русский** · [English](exercises.en.md)

> Работайте в пустой базе: `CREATE DATABASE ex1; GO USE ex1; GO`

## 1. 🟢 Своя схема

**Задача:** схема `lib` и таблица книг с автономером и Unicode-названием.

<details><summary>Решение</summary>

```sql
CREATE SCHEMA lib;
GO
CREATE TABLE lib.books (id int IDENTITY PRIMARY KEY, title nvarchar(200) NOT NULL);
INSERT INTO lib.books (title) VALUES (N'Война и мир');
SELECT id, title FROM lib.books;
```

</details>

## 2. 🟢 Кто я и где

**Задача:** выведите базу, логин и версию сервера.

<details><summary>Решение</summary>

```sql
SELECT DB_NAME() AS db, SUSER_SNAME() AS login_name, SERVERPROPERTY('ProductVersion') AS version;
```

</details>

## 3. 🟡 Список столбцов

**Задача:** выведите столбцы таблицы `lib.books` с типами.

<details><summary>Подсказка</summary>

`sys.columns` и `sys.types`.

</details>

<details><summary>Решение</summary>

```sql
SELECT c.name, t.name AS type_name, c.max_length, c.is_nullable
FROM sys.columns c JOIN sys.types t ON t.user_type_id = c.user_type_id
WHERE c.object_id = OBJECT_ID('lib.books')
ORDER BY c.column_id;
```

`max_length` задан в байтах: у `nvarchar(200)` это 400.

</details>
