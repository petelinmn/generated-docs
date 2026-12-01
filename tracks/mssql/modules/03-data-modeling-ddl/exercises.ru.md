---
title: "Упражнения: моделирование и DDL"
lang: ru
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

# Упражнения: моделирование и DDL

🌐 **Русский** · [English](exercises.en.md)

> Работайте в пустой базе; `sqlcmd` запускайте с `-I`.

## 1. 🟢 Библиотека

**Задача:** таблицы авторов и книг с внешним ключом и проверкой года.

<details><summary>Решение</summary>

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

## 2. 🟡 Один активный адрес

**Задача:** у пользователя может быть много адресов, но только один активный.

<details><summary>Подсказка</summary>

Фильтрованный уникальный индекс.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE addresses (id int IDENTITY PRIMARY KEY, user_id int NOT NULL, city nvarchar(50) NOT NULL, is_active bit NOT NULL);
CREATE UNIQUE INDEX ux_one_active ON addresses (user_id) WHERE is_active = 1;
INSERT INTO addresses (user_id, city, is_active) VALUES (1, N'a', 1), (1, N'b', 0), (1, N'c', 0);
INSERT INTO addresses (user_id, city, is_active) VALUES (1, N'd', 1);
```

Последняя вставка падает с ошибкой уникальности.

</details>

## 3. 🟡 Безопасно расширить столбец

**Задача:** увеличьте длину `title`, сохранив `NOT NULL`.

<details><summary>Решение</summary>

```sql
ALTER TABLE books ALTER COLUMN title nvarchar(400) NOT NULL;
SELECT COLUMNPROPERTY(OBJECT_ID('books'), 'title', 'AllowsNull') AS allows_null;
```

Ожидаемый результат — `0`.

</details>
