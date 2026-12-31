---
title: "Упражнения: 05 · Diesel"
lang: ru
track: rust-databases
kind: module
doc: exercises
slug: 05-diesel
part: 2
tags: [rust, diesel, orm, query-builder, postgresql]
versions: "Rust 1.101, Diesel 2.4, diesel-async 0.10, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 05 · Diesel

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Поиск товара

**Задача:** найдите товары, в названии которых есть заданная строка без учёта регистра.

<details>
<summary>Решение</summary>


```rust
let found = products::table
    .filter(products::name.ilike(format!("%{text}%")))
    .select(Product::as_select())
    .load(&mut conn)
    .await?;
```

`ilike` приходит из `PgTextExpressionMethods`, который входит в `prelude` при включённом PostgreSQL. Символы `%` и `_` во вводе пользователя остаются шаблонами: при необходимости их экранируют.


</details>

## 2. Вставить или обновить

**Задача:** добавьте товар, а если имя уже занято, обновите цену.

<details>
<summary>Подсказка</summary>


`on_conflict` требует уникального ограничения.


</details>

<details>
<summary>Решение</summary>


```rust
diesel::insert_into(products::table)
    .values(&tea)
    .on_conflict(products::name)
    .do_update()
    .set(products::price.eq(diesel::upsert::excluded(products::price)))
    .execute(&mut conn)
    .await?;
```

На `name` нужен `UNIQUE`, иначе PostgreSQL вернёт ошибку.


</details>

## 3. Страница заказов

**Задача:** верните страницу товаров, начиная после заданного `id`.

<details>
<summary>Решение</summary>


```rust
let page = products::table
    .filter(products::id.gt(after))
    .order(products::id)
    .limit(20)
    .select(Product::as_select())
    .load(&mut conn)
    .await?;
```

В отличие от `offset`, база не перебирает пропущенные строки.


</details>
