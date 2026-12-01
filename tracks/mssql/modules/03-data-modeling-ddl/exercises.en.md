---
title: "Exercises: modeling and DDL"
lang: en
track: mssql
kind: module
doc: exercises
slug: 03-data-modeling-ddl
part: 1
tags: [mssql,ddl,data-types,constraints,clustered-index,identity]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Exercises: modeling and DDL

🌐 [Русский](exercises.ru.md) · **English**

> Work in an empty database; run `sqlcmd` with `-I`.

## 1. 🟢 A library

**Task:** authors and books tables with a foreign key and a year check.

<details><summary>Solution</summary>

```sql
CREATE TABLE authors (id int IDENTITY PRIMARY KEY, name nvarchar(100) NOT NULL);
CREATE TABLE books (
    id int IDENTITY PRIMARY KEY,
    author_id int NOT NULL CONSTRAINT fk_books_author REFERENCES authors(id),
    title nvarchar(200) NOT NULL,
    year smallint NOT NULL CONSTRAINT ck_books_year CHECK (year BETWEEN 1450 AND 2100)
);
CREATE INDEX ix_books_author ON books (author_id);
```

</details>

## 2. 🟡 One active address

**Task:** a user may have many addresses but only one active.

<details><summary>Hint</summary>

A filtered unique index.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE addresses (id int IDENTITY PRIMARY KEY, user_id int NOT NULL, city nvarchar(50) NOT NULL, is_active bit NOT NULL);
CREATE UNIQUE INDEX ux_one_active ON addresses (user_id) WHERE is_active = 1;
INSERT INTO addresses (user_id, city, is_active) VALUES (1, N'a', 1), (1, N'b', 0), (1, N'c', 0);
INSERT INTO addresses (user_id, city, is_active) VALUES (1, N'd', 1);
```

The last insert fails on uniqueness.

</details>

## 3. 🟡 Widen a column safely

**Task:** make `title` longer, keeping `NOT NULL`.

<details><summary>Solution</summary>

```sql
ALTER TABLE books ALTER COLUMN title nvarchar(400) NOT NULL;
SELECT COLUMNPROPERTY(OBJECT_ID('books'), 'title', 'AllowsNull') AS allows_null;
```

The expected result is `0`.

</details>
