---
title: "Exercises: 04 · Migrations"
lang: en
track: rust-databases
kind: module
doc: exercises
slug: 04-migrations
part: 1
tags: [rust, sqlx, migrations, schema-evolution, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Exercises: 04 · Migrations

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A unique name

**Task:** write a migration forbidding two products with the same name. What happens if duplicates already exist?

<details>
<summary>Solution</summary>


```sql
ALTER TABLE products ADD CONSTRAINT products_name_key UNIQUE (name);
```

With duplicates the migration fails and rolls back. First the fate of the duplicates has to be decided in a separate migration or job.


</details>

## 2. A required column in a big table

**Task:** make `origin` required without a long lock.

<details>
<summary>Hint</summary>


Checking a constraint can be separated from adding it.


</details>

<details>
<summary>Solution</summary>


```sql
-- migration 5
ALTER TABLE products ADD CONSTRAINT origin_set CHECK (origin IS NOT NULL) NOT VALID;
-- migration 6
ALTER TABLE products VALIDATE CONSTRAINT origin_set;
-- migration 7
ALTER TABLE products ALTER COLUMN origin SET NOT NULL;
ALTER TABLE products DROP CONSTRAINT origin_set;
```

`VALIDATE` does not get in the way of reads and writes, and `SET NOT NULL` trusts the validated constraint and does not scan the table.


</details>

## 3. An existing database

**Task:** the production schema was created by hand and matches migration 1. How to bring migrations in?

<details>
<summary>Solution</summary>


Mark it as applied without running: `migrator.skip(&pool, Some(1)).await?`, then an ordinary `run`.


</details>
