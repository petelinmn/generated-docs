---
title: "Exercises: schema design"
lang: en
track: sql
kind: module
doc: exercises
slug: 13-schema-design
part: 3
tags: [schema-design, normalization, denormalization, surrogate-key, many-to-many, soft-delete, temporal-data, jsonb, multi-tenancy, foreign-key]
status: draft
updated: 2026-12-15
---

# Exercises: schema design

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Normalization

Convert `orders_flat` into 3 tables: customers, products, order lines.

<details><summary>Hint</summary>

Extract repeating groups.

</details>

<details><summary>Solution</summary>

`customers(id, name, email UNIQUE)`, `products(id, name UNIQUE, price)`, `order_items(order_id, product_id, qty, unit_price, PK(order_id, product_id))` + FKs.

</details>

## 2. Tags

Articles have several tags, tags belong to several articles. Design the schema.

<details><summary>Hint</summary>

A junction table.

</details>

<details><summary>Solution</summary>

`articles(id)`, `tags(id, name UNIQUE)`, `article_tags(article_id REFERENCES articles, tag_id REFERENCES tags, PRIMARY KEY (article_id, tag_id))` + an index `(tag_id, article_id)`.

</details>

## 3. Soft deletion

A user is deleted "softly" but the email can be registered again. How?

<details><summary>Hint</summary>

A partial unique index.

</details>

<details><summary>Solution</summary>

`CREATE UNIQUE INDEX ON users (email) WHERE deleted_at IS NULL;`

</details>

## 4. Booking

Forbid two bookings of one room for overlapping dates.

<details><summary>Hint</summary>

`daterange` + `EXCLUDE`.

</details>

<details><summary>Solution</summary>

`EXCLUDE USING gist (room_id WITH =, stay WITH &&)` with `stay daterange` and the `btree_gist` extension.

</details>
