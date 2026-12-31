---
title: "Упражнения: 06 · SeaORM"
lang: ru
track: rust-databases
kind: module
doc: exercises
slug: 06-sea-orm
part: 2
tags: [rust, sea-orm, orm, active-record, postgresql]
versions: "Rust 1.101, SeaORM 2.0, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 06 · SeaORM

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Скидка на всё

**Задача:** снизьте на 10 % цену всех товаров дороже 400 одним запросом.

<details>
<summary>Подсказка</summary>


`update_many` и выражение вместо значения.


</details>

<details>
<summary>Решение</summary>


```rust
use sea_orm::sea_query::{Expr, ExprTrait};

let result = product::Entity::update_many()
    .col_expr(product::Column::Price, Expr::col(product::Column::Price).mul(9).div(10))
    .filter(product::Column::Price.gt(400))
    .exec(&db)
    .await?;
println!("{}", result.rows_affected);
```

Деление целочисленное, копейки отбрасываются.


</details>

## 2. Частичное обновление из HTTP

**Задача:** запрос PATCH может содержать имя, цену или оба поля. Постройте `ActiveModel`.

<details>
<summary>Решение</summary>


```rust
let mut change = product::ActiveModel { id: Unchanged(id), ..Default::default() };
if let Some(name) = patch.name {
    change.name = Set(name);
}
if let Some(price) = patch.price {
    change.price = Set(price);
}
let updated = change.update(&db).await?;
```

Не переданное поле остаётся `NotSet` и не меняется.


</details>

## 3. Выбор загрузки

**Задача:** нужны товары, у которых есть заказ больше 10 штук. Подойдёт ли `load_many`?

<details>
<summary>Решение</summary>


Нет: он загружает связи уже выбранных товаров. Нужен `JOIN` или подзапрос с условием: `product::Entity::find().inner_join(order::Entity).filter(order::Column::Quantity.gt(10)).distinct()`.


</details>
