---
title: "Упражнения: 02 · Проверка запросов при компиляции"
lang: ru
track: rust-databases
kind: module
doc: exercises
slug: 02-checked-queries
part: 1
tags: [rust, sqlx, postgresql, compile-time-checks, macros]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 02 · Проверка запросов при компиляции

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Функция выборки

**Задача:** верните товары дороже порога.

<details>
<summary>Решение</summary>


```rust
async fn expensive(pool: &PgPool, min: i32) -> sqlx::Result<Vec<Product>> {
    sqlx::query_as!(Product, "SELECT name, price, description FROM products WHERE price > $1", min)
        .fetch_all(pool)
        .await
}
```


</details>

## 2. Значение вместо NULL

**Задача:** получайте `String`, подставляя пустую строку.

<details>
<summary>Подсказка</summary>


`coalesce` и суффикс.


</details>

<details>
<summary>Решение</summary>


```sql
SELECT coalesce(description, '') AS "description!" FROM products
```


</details>

## 3. Вставка с возвратом

**Задача:** добавьте товар и получите его идентификатор.

<details>
<summary>Решение</summary>


```rust
let id: i64 = sqlx::query_scalar!(
    "INSERT INTO products (name, price) VALUES ($1, $2) RETURNING id",
    name,
    price
)
.fetch_one(pool)
.await?;
```


</details>
