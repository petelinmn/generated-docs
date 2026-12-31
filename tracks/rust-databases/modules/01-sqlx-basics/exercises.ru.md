---
title: "Упражнения: 01 · sqlx: запросы и пул"
lang: ru
track: rust-databases
kind: module
doc: exercises
slug: 01-sqlx-basics
part: 1
tags: [rust, sqlx, postgresql, connection-pool]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 01 · sqlx: запросы и пул

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Поиск по имени

**Задача:** найдите товары по части имени без учёта регистра.

<details>
<summary>Решение</summary>


```rust
let found: Vec<Product> = sqlx::query_as("SELECT id, name, price FROM products WHERE name ILIKE $1")
    .bind(format!("%{part}%"))
    .fetch_all(&pool)
    .await?;
```

Подстановка в значение безопасна; символы `%` и `_` внутри `part` при необходимости экранируют.


</details>

## 2. Выборка по списку

**Задача:** выберите товары по идентификаторам.

<details>
<summary>Подсказка</summary>


`ANY`.


</details>

<details>
<summary>Решение</summary>


```rust
let ids: Vec<i64> = vec![1, 3];
sqlx::query_as("SELECT id, name, price FROM products WHERE id = ANY($1)")
    .bind(&ids)
    .fetch_all(&pool)
    .await?;
```


</details>

## 3. Своя ошибка

**Задача:** превратите дубликат имени в `ShopError::Exists`.

<details>
<summary>Решение</summary>


```rust
match result {
    Err(sqlx::Error::Database(e)) if e.is_unique_violation() => Err(ShopError::Exists),
    Err(other) => Err(ShopError::Db(other)),
    Ok(_) => Ok(()),
}
```


</details>
