---
title: "Упражнения: sELECT"
lang: ru
track: sql
kind: module
doc: exercises
slug: 02-select
part: 1
tags: [select, where, order-by, limit, offset, keyset-pagination, distinct, like, expressions, sql]
status: draft
updated: 2026-12-15
---

# Упражнения: sELECT

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Фильтр

Выберите названия товаров дороже 30 и дешевле 100, не из категории `display`, по возрастанию цены.

<details><summary>Подсказка</summary>

`BETWEEN`/`AND`, `<>`.

</details>

<details><summary>Решение</summary>

`SELECT name FROM products WHERE price > 30 AND price < 100 AND category <> 'display' ORDER BY price;`

</details>

## 2. NULL

Покажите товары без данных об остатке и сразу поставьте их в конец списка по остаткам.

<details><summary>Подсказка</summary>

`NULLS LAST`.

</details>

<details><summary>Решение</summary>

`SELECT name, stock FROM products ORDER BY stock DESC NULLS LAST;`; товары с `stock IS NULL` — `USB hub`, `Laptop stand`.

</details>

## 3. Пагинация

Напишите keyset-запрос для страницы по 3 товара после `id = 6`.

<details><summary>Подсказка</summary>

`WHERE id > ...`.

</details>

<details><summary>Решение</summary>

`SELECT id, name FROM products WHERE id > 6 ORDER BY id LIMIT 3;`

</details>

## 4. CASE

Разбейте цены на `cheap` (<25), `mid` (<100), `premium`.

<details><summary>Подсказка</summary>

`CASE WHEN`.

</details>

<details><summary>Решение</summary>

`CASE WHEN price < 25 THEN 'cheap' WHEN price < 100 THEN 'mid' ELSE 'premium' END`.

</details>
