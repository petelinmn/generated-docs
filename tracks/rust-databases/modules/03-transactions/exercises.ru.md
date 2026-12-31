---
title: "Упражнения: 03 · Транзакции"
lang: ru
track: rust-databases
kind: module
doc: exercises
slug: 03-transactions
part: 1
tags: [rust, sqlx, transactions, isolation-levels, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 03 · Транзакции

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Отмена заказа

**Задача:** удалите заказ и верните товар на склад.

<details>
<summary>Решение</summary>


```rust
let mut tx = pool.begin().await?;
let (product, quantity): (i64, i32) =
    sqlx::query_as("DELETE FROM orders WHERE id = $1 RETURNING product_id, quantity")
        .bind(order)
        .fetch_one(&mut *tx)
        .await?;
sqlx::query("UPDATE products SET stock = stock + $2 WHERE id = $1")
    .bind(product)
    .bind(quantity)
    .execute(&mut *tx)
    .await?;
tx.commit().await?;
```

Повторная отмена вернёт `RowNotFound`, и товар не прибавится дважды.


</details>

## 2. Общая функция

**Задача:** напишите функцию списания, пригодную для вызова из разных транзакций.

<details>
<summary>Подсказка</summary>


Принимайте соединение, а не пул.


</details>

<details>
<summary>Решение</summary>


```rust
async fn take(conn: &mut sqlx::PgConnection, id: i64, n: i32) -> sqlx::Result<bool> {
    let done = sqlx::query("UPDATE products SET stock = stock - $2 WHERE id = $1 AND stock >= $2")
        .bind(id)
        .bind(n)
        .execute(conn)
        .await?;
    Ok(done.rows_affected() == 1)
}
```

Вызов: `take(&mut tx, 1, 2).await?`. Границы транзакции остаются у вызывающего.


</details>

## 3. Заказ из нескольких товаров

**Задача:** как избежать взаимной блокировки, если два заказа содержат одни и те же товары?

<details>
<summary>Решение</summary>


Списывать товары в одном порядке, например по возрастанию идентификатора. Оставшиеся взаимные блокировки (`40P01`) повторять.


</details>
