---
title: "Упражнения: 07 · Репозитории и слои"
lang: ru
track: rust-databases
kind: module
doc: exercises
slug: 07-repositories
part: 2
tags: [rust, sqlx, repository-pattern, transactions, architecture]
versions: "Rust 1.101, SQLx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 07 · Репозитории и слои

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Возврат товара

**Задача:** добавьте `products::give_back` и сценарий возврата, удаляющий заказ.

<details>
<summary>Решение</summary>


```rust
async fn return_order(pool: &PgPool, id: i64) -> sqlx::Result<bool> {
    let mut tx = pool.begin().await?;
    let deleted: Option<(i64, i32)> =
        sqlx::query_as("DELETE FROM orders WHERE id = $1 RETURNING product_id, quantity")
            .bind(id)
            .fetch_optional(&mut *tx)
            .await?;
    let Some((product, quantity)) = deleted else { return Ok(false) };
    products::give_back(&mut tx, product, quantity).await?;
    tx.commit().await?;
    Ok(true)
}
```

`DELETE … RETURNING` не даёт вернуть товар дважды.


</details>

## 2. Проверьте правило без базы

**Задача:** правило «скидка 10% от трёх пачек» сейчас внутри сценария с базой. Как проверить его обычным тестом?

<details>
<summary>Подсказка</summary>


Скидке не нужны ни база, ни `async`.


</details>

<details>
<summary>Решение</summary>


Вынести `fn total(price: u32, quantity: u32) -> u32` и вызывать её из сценария. Трейт и подделка здесь лишние: чистая функция проверяется напрямую.


</details>

## 3. Две таблицы, один трейт

**Задача:** спроектируйте методы хранилища для «перевести бонусы от одного покупателя другому».

<details>
<summary>Решение</summary>


Один метод `transfer(from, to, amount) -> Result<(), TransferError>` с вариантами `NotEnough` и `NoSuchCustomer`. Два метода `withdraw` и `deposit` потребовали бы общей транзакции снаружи и позволили бы забыть второй.


</details>
