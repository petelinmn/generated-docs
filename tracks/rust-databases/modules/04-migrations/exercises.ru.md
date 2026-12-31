---
title: "Упражнения: 04 · Миграции"
lang: ru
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

# Упражнения: 04 · Миграции

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Уникальное имя

**Задача:** напишите миграцию, запрещающую два товара с одним именем. Что будет, если повторы уже есть?

<details>
<summary>Решение</summary>


```sql
ALTER TABLE products ADD CONSTRAINT products_name_key UNIQUE (name);
```

При повторах миграция упадёт и откатится. Сначала нужно решить судьбу дублей отдельной миграцией или задачей.


</details>

## 2. Обязательная колонка в большой таблице

**Задача:** сделайте `origin` обязательной без долгой блокировки.

<details>
<summary>Подсказка</summary>


Проверку ограничения можно отделить от его добавления.


</details>

<details>
<summary>Решение</summary>


```sql
-- migration 5
ALTER TABLE products ADD CONSTRAINT origin_set CHECK (origin IS NOT NULL) NOT VALID;
-- migration 6
ALTER TABLE products VALIDATE CONSTRAINT origin_set;
-- migration 7
ALTER TABLE products ALTER COLUMN origin SET NOT NULL;
ALTER TABLE products DROP CONSTRAINT origin_set;
```

`VALIDATE` не мешает чтению и записи, а `SET NOT NULL` доверяет проверенному ограничению и не просматривает таблицу.


</details>

## 3. Существующая база

**Задача:** схему production создали вручную, она совпадает с миграцией 1. Как подключить миграции?

<details>
<summary>Решение</summary>


Отметить её применённой без выполнения: `migrator.skip(&pool, Some(1)).await?`, затем обычный `run`.


</details>
