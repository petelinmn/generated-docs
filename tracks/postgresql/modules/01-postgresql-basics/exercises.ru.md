---
title: "Упражнения: основы PostgreSQL"
lang: ru
track: postgresql
kind: module
doc: exercises
slug: 01-postgresql-basics
part: 1
tags: [postgresql, psql, database, schema, table]
status: verified
updated: 2026-11-30
---

# Упражнения: основы PostgreSQL

🌐 **Русский** · [English](exercises.en.md)

Нужен сервер из [базовой теории](basics.ru.md).

## 1. 🟢 Осмотр сервера

Выясните имя базы, роль, версию и список баз.

<details><summary>Подсказка</summary>

Функции `current_*` и метакоманда `\l`.

</details>

<details><summary>Решение</summary>

```sql
SELECT current_database(), current_user, version();
\l
```

</details>

## 2. 🟢 Своя схема

Создайте схему `shop`, таблицу товаров с identity-ключом и вставьте две строки, вернув их.

<details><summary>Решение</summary>

```sql
CREATE SCHEMA shop;
CREATE TABLE shop.products (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    title text NOT NULL
);
INSERT INTO shop.products (title) VALUES ('Pen'), ('Book') RETURNING *;
```

</details>

## 3. 🟡 search_path

Сделайте так, чтобы `SELECT * FROM products` работал только внутри одной транзакции.

<details><summary>Решение</summary>

```sql
BEGIN;
SET LOCAL search_path TO shop;
SELECT * FROM products;
COMMIT;
```

</details>

## 4. 🟡 Откат DDL

Создайте таблицу в транзакции, убедитесь, что она есть, откатите и убедитесь, что её нет.

<details><summary>Решение</summary>

```sql
BEGIN;
CREATE TABLE shop.audit_log (event text);
SELECT to_regclass('shop.audit_log');
ROLLBACK;
SELECT to_regclass('shop.audit_log');   -- NULL
```

</details>

## 5. 🔴 Что создала одна команда

Найдите все объекты схемы `shop` и объясните, откуда взялись лишние.

<details><summary>Решение</summary>

```sql
SELECT relname, relkind FROM pg_class
WHERE relnamespace = 'shop'::regnamespace ORDER BY 1;
```

Кроме таблицы есть последовательность (для identity) и индекс (для первичного ключа).

</details>
