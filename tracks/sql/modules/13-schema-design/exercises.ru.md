---
title: "Упражнения: проектирование схемы"
lang: ru
track: sql
kind: module
doc: exercises
slug: 13-schema-design
part: 3
tags: [schema-design, normalization, denormalization, surrogate-key, many-to-many, soft-delete, temporal-data, jsonb, multi-tenancy, foreign-key]
status: draft
updated: 2026-12-15
---

# Упражнения: проектирование схемы

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Нормализация

Преобразуйте таблицу `orders_flat` в 3 таблицы: клиенты, товары, позиции заказа.

<details><summary>Подсказка</summary>

Вынести повторяющиеся группы.

</details>

<details><summary>Решение</summary>

`customers(id, name, email UNIQUE)`, `products(id, name UNIQUE, price)`, `order_items(order_id, product_id, qty, unit_price, PK(order_id, product_id))` + FK.

</details>

## 2. Теги

Статьи имеют несколько тегов, теги — несколько статей. Спроектируйте схему.

<details><summary>Подсказка</summary>

Таблица-связка.

</details>

<details><summary>Решение</summary>

`articles(id)`, `tags(id, name UNIQUE)`, `article_tags(article_id REFERENCES articles, tag_id REFERENCES tags, PRIMARY KEY (article_id, tag_id))` + индекс `(tag_id, article_id)`.

</details>

## 3. Мягкое удаление

Пользователь удаляется «мягко», но email можно регистрировать заново. Как?

<details><summary>Подсказка</summary>

Частичный уникальный индекс.

</details>

<details><summary>Решение</summary>

`CREATE UNIQUE INDEX ON users (email) WHERE deleted_at IS NULL;`

</details>

## 4. Бронирование

Запретите две брони одного номера на пересекающиеся даты.

<details><summary>Подсказка</summary>

`daterange` + `EXCLUDE`.

</details>

<details><summary>Решение</summary>

`EXCLUDE USING gist (room_id WITH =, stay WITH &&)` при `stay daterange` и расширении `btree_gist`.

</details>
