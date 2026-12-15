---
title: "Exercises: the relational model"
lang: en
track: sql
kind: module
doc: exercises
slug: 01-relational-model
part: 1
tags: [relational-model, primary-key, foreign-key, null, three-valued-logic, normalization, sql]
status: draft
updated: 2026-12-15
---

# Exercises: the relational model

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Tables

Create a table `products(id, title, price)` with `NOT NULL`, `CHECK (price > 0)` and a primary key.

<details><summary>Hint</summary>

`CREATE TABLE`.

</details>

<details><summary>Solution</summary>

`CREATE TABLE products (id int PRIMARY KEY, title text NOT NULL, price numeric(10,2) NOT NULL CHECK (price > 0));`

</details>

## 2. NULL

Select customers whose city is not `Riga`, including those whose city is unknown.

<details><summary>Hint</summary>

`IS DISTINCT FROM`.

</details>

<details><summary>Solution</summary>

`SELECT name FROM customers WHERE city IS DISTINCT FROM 'Riga';` — returns Boris and Clara.

</details>

## 3. NOT IN

Rewrite `WHERE id NOT IN (SELECT customer_id FROM orders)` safely.

<details><summary>Hint</summary>

`NOT EXISTS`.

</details>

<details><summary>Solution</summary>

`WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = customers.id)`.

</details>

## 4. Normalization

An order table stores `customer_name` and `customer_city` in every row. Which anomalies are possible and how to fix it?

<details><summary>Hint</summary>

Extract the customer.

</details>

<details><summary>Solution</summary>

An update anomaly: changing the city in one row desynchronizes the others. Fix: a `customers` table and a `customer_id` foreign key.

</details>
