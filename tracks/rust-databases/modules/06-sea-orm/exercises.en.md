---
title: "Exercises: 06 · SeaORM"
lang: en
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

# Exercises: 06 · SeaORM

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A discount on everything

**Task:** cut the price of all products above 400 by 10% with one query.

<details>
<summary>Hint</summary>


`update_many` and an expression instead of a value.


</details>

<details>
<summary>Solution</summary>


```rust
use sea_orm::sea_query::{Expr, ExprTrait};

let result = product::Entity::update_many()
    .col_expr(product::Column::Price, Expr::col(product::Column::Price).mul(9).div(10))
    .filter(product::Column::Price.gt(400))
    .exec(&db)
    .await?;
println!("{}", result.rows_affected);
```

The division is integer, the remainder is dropped.


</details>

## 2. A partial update from HTTP

**Task:** a PATCH request may contain a name, a price or both. Build an `ActiveModel`.

<details>
<summary>Solution</summary>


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

A field not sent stays `NotSet` and does not change.


</details>

## 3. Choosing the loading

**Task:** products having an order of more than 10 pieces are needed. Does `load_many` fit?

<details>
<summary>Solution</summary>


No: it loads the relations of products already selected. A `JOIN` or a subquery with a condition is needed: `product::Entity::find().inner_join(order::Entity).filter(order::Column::Quantity.gt(10)).distinct()`.


</details>
