---
title: "Упражнения: dDL и ограничения"
lang: ru
track: sql
kind: module
doc: exercises
slug: 06-ddl-and-constraints
part: 1
tags: [ddl, constraints, primary-key, foreign-key, check, data-types, alter-table, identity]
status: draft
updated: 2026-12-15
---

# Упражнения: dDL и ограничения

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Таблица с ограничениями

Создайте `products(id, sku, price, qty)`: первичный ключ, уникальный `sku`, `price >= 0`, `qty >= 0` по умолчанию 0.

<details><summary>Подсказка</summary>

Каждый инвариант — ограничение.

</details>

<details><summary>Решение</summary>

`CREATE TABLE products (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, sku text NOT NULL UNIQUE, price numeric(10,2) NOT NULL CHECK (price >= 0), qty int NOT NULL DEFAULT 0 CHECK (qty >= 0));`

</details>

## 2. Внешний ключ

Добавьте `order_items(order_id, product_id)` со ссылкой на `products`; при удалении товара запретить, при удалении заказа — каскад.

<details><summary>Подсказка</summary>

Два разных `ON DELETE`.

</details>

<details><summary>Решение</summary>

`product_id int REFERENCES products(id) ON DELETE RESTRICT, order_id int REFERENCES orders(id) ON DELETE CASCADE`; плюс индексы на оба столбца.

</details>

## 3. Безопасное ограничение

Добавьте `CHECK (price < 100000)` в большую таблицу, не блокируя её надолго.

<details><summary>Подсказка</summary>

`NOT VALID`, затем `VALIDATE`.

</details>

<details><summary>Решение</summary>

`ALTER TABLE products ADD CONSTRAINT price_max CHECK (price < 100000) NOT VALID; ALTER TABLE products VALIDATE CONSTRAINT price_max;`

</details>

## 4. Бронирование

Запретите пересекающиеся бронирования одной комнаты.

<details><summary>Подсказка</summary>

Exclusion + `btree_gist`.

</details>

<details><summary>Решение</summary>

`CREATE EXTENSION btree_gist; ... EXCLUDE USING gist (room_id WITH =, during WITH &&)`.

</details>
