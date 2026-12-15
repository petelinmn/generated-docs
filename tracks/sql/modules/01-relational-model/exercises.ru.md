---
title: "Упражнения: реляционная модель"
lang: ru
track: sql
kind: module
doc: exercises
slug: 01-relational-model
part: 1
tags: [relational-model, primary-key, foreign-key, null, three-valued-logic, normalization, sql]
status: draft
updated: 2026-12-15
---

# Упражнения: реляционная модель

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Таблицы

Создайте таблицу `products(id, title, price)` с `NOT NULL`, `CHECK (price > 0)` и первичным ключом.

<details><summary>Подсказка</summary>

`CREATE TABLE`.

</details>

<details><summary>Решение</summary>

`CREATE TABLE products (id int PRIMARY KEY, title text NOT NULL, price numeric(10,2) NOT NULL CHECK (price > 0));`

</details>

## 2. NULL

Выберите клиентов, чей город не `Riga`, включая тех, у кого город неизвестен.

<details><summary>Подсказка</summary>

`IS DISTINCT FROM`.

</details>

<details><summary>Решение</summary>

`SELECT name FROM customers WHERE city IS DISTINCT FROM 'Riga';` — вернёт Boris и Clara.

</details>

## 3. NOT IN

Перепишите `WHERE id NOT IN (SELECT customer_id FROM orders)` безопасно.

<details><summary>Подсказка</summary>

`NOT EXISTS`.

</details>

<details><summary>Решение</summary>

`WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = customers.id)`.

</details>

## 4. Нормализация

Таблица заказа хранит `customer_name` и `customer_city` в каждой строке. Какие аномалии возможны и как исправить?

<details><summary>Подсказка</summary>

Вынести клиента.

</details>

<details><summary>Решение</summary>

Аномалия обновления: смена города в одной строке рассогласует остальные. Исправление: таблица `customers` и внешний ключ `customer_id`.

</details>
