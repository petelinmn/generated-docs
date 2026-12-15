---
title: "Exercises: dDL and constraints"
lang: en
track: sql
kind: module
doc: exercises
slug: 06-ddl-and-constraints
part: 1
tags: [ddl, constraints, primary-key, foreign-key, check, data-types, alter-table, identity]
status: draft
updated: 2026-12-15
---

# Exercises: dDL and constraints

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Table with constraints

Create `products(id, sku, price, qty)`: primary key, unique `sku`, `price >= 0`, `qty >= 0` default 0.

<details><summary>Hint</summary>

Each invariant is a constraint.

</details>

<details><summary>Solution</summary>

`CREATE TABLE products (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, sku text NOT NULL UNIQUE, price numeric(10,2) NOT NULL CHECK (price >= 0), qty int NOT NULL DEFAULT 0 CHECK (qty >= 0));`

</details>

## 2. Foreign key

Add `order_items(order_id, product_id)` referencing `products`; deleting a product is forbidden, deleting an order cascades.

<details><summary>Hint</summary>

Two different `ON DELETE`.

</details>

<details><summary>Solution</summary>

`product_id int REFERENCES products(id) ON DELETE RESTRICT, order_id int REFERENCES orders(id) ON DELETE CASCADE`; plus indexes on both columns.

</details>

## 3. Safe constraint

Add `CHECK (price < 100000)` to a big table without long locking.

<details><summary>Hint</summary>

`NOT VALID`, then `VALIDATE`.

</details>

<details><summary>Solution</summary>

`ALTER TABLE products ADD CONSTRAINT price_max CHECK (price < 100000) NOT VALID; ALTER TABLE products VALIDATE CONSTRAINT price_max;`

</details>

## 4. Booking

Forbid overlapping bookings of one room.

<details><summary>Hint</summary>

Exclusion + `btree_gist`.

</details>

<details><summary>Solution</summary>

`CREATE EXTENSION btree_gist; ... EXCLUDE USING gist (room_id WITH =, during WITH &&)`.

</details>
