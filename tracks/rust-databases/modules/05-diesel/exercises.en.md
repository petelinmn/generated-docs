---
title: "Exercises: 05 · Diesel"
lang: en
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

# Exercises: 05 · Diesel

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Finding a product

**Task:** find products whose name contains a given string, ignoring case.

<details>
<summary>Solution</summary>


```rust
let found = products::table
    .filter(products::name.ilike(format!("%{text}%")))
    .select(Product::as_select())
    .load(&mut conn)
    .await?;
```

`ilike` comes from `PgTextExpressionMethods`, which is in the `prelude` when PostgreSQL is enabled. The characters `%` and `_` in user input stay wildcards: escape them if needed.


</details>

## 2. Insert or update

**Task:** add a product, and if the name is taken, update the price.

<details>
<summary>Hint</summary>


`on_conflict` needs a unique constraint.


</details>

<details>
<summary>Solution</summary>


```rust
diesel::insert_into(products::table)
    .values(&tea)
    .on_conflict(products::name)
    .do_update()
    .set(products::price.eq(diesel::upsert::excluded(products::price)))
    .execute(&mut conn)
    .await?;
```

`name` needs `UNIQUE`, otherwise PostgreSQL returns an error.


</details>

## 3. A page of products

**Task:** return a page of products starting after a given `id`.

<details>
<summary>Solution</summary>


```rust
let page = products::table
    .filter(products::id.gt(after))
    .order(products::id)
    .limit(20)
    .select(Product::as_select())
    .load(&mut conn)
    .await?;
```

Unlike with `offset`, the database does not walk over the skipped rows.


</details>
