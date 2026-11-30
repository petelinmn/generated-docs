---
title: "Exercises: PostgreSQL basics"
lang: en
track: postgresql
kind: module
doc: exercises
slug: 01-postgresql-basics
part: 1
tags: [postgresql, psql, database, schema, table]
status: verified
updated: 2026-11-30
---

# Exercises: PostgreSQL basics

🌐 [Русский](exercises.ru.md) · **English**

Use the server from the [fundamentals](basics.en.md).

## 1. 🟢 Look around

Find the database name, role, version and the list of databases.

<details><summary>Hint</summary>

The `current_*` functions and the `\l` meta-command.

</details>

<details><summary>Solution</summary>

```sql
SELECT current_database(), current_user, version();
\l
```

</details>

## 2. 🟢 Your own schema

Create schema `shop`, a products table with an identity key, and insert two rows, returning them.

<details><summary>Solution</summary>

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

Make `SELECT * FROM products` work inside one transaction only.

<details><summary>Solution</summary>

```sql
BEGIN;
SET LOCAL search_path TO shop;
SELECT * FROM products;
COMMIT;
```

</details>

## 4. 🟡 Rolling back DDL

Create a table in a transaction, confirm it exists, roll back, confirm it is gone.

<details><summary>Solution</summary>

```sql
BEGIN;
CREATE TABLE shop.audit_log (event text);
SELECT to_regclass('shop.audit_log');
ROLLBACK;
SELECT to_regclass('shop.audit_log');   -- NULL
```

</details>

## 5. 🔴 What one command created

List every object in schema `shop` and explain where the extra ones came from.

<details><summary>Solution</summary>

```sql
SELECT relname, relkind FROM pg_class
WHERE relnamespace = 'shop'::regnamespace ORDER BY 1;
```

Besides the table there is a sequence (for identity) and an index (for the primary key).

</details>
