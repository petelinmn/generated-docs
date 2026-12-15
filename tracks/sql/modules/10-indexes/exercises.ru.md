---
title: "Упражнения: индексы"
lang: ru
track: sql
kind: module
doc: exercises
slug: 10-indexes
part: 2
tags: [index, b-tree, composite-index, covering-index, partial-index, gin, brin, explain, selectivity]
status: draft
updated: 2026-12-15
---

# Упражнения: индексы

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Ускорить поиск

Запрос `WHERE country = 'DE' AND age = 33` читает всю таблицу. Создайте индекс и подтвердите планом.

<details><summary>Подсказка</summary>

Составной индекс, `EXPLAIN (ANALYZE)`.

</details>

<details><summary>Решение</summary>

`CREATE INDEX ON users (country, age);` затем `EXPLAIN (ANALYZE, COSTS OFF) SELECT ...` — в плане `users_country_age_idx`.

</details>

## 2. Поиск без учёта регистра

Поиск `WHERE lower(email) = ...` медленный. Исправьте.

<details><summary>Подсказка</summary>

Индекс по выражению.

</details>

<details><summary>Решение</summary>

`CREATE INDEX ON users (lower(email));`

</details>

## 3. Редкое подмножество

Часто ищутся неактивные пользователи (10%). Постройте компактный индекс.

<details><summary>Подсказка</summary>

Частичный индекс.

</details>

<details><summary>Решение</summary>

`CREATE INDEX ON users (id) WHERE NOT active;` и запросы с `WHERE NOT active`.

</details>

## 4. Покрытие

Запрос `SELECT created, country WHERE created = ...` ходит в таблицу. Сделайте `Index Only Scan`.

<details><summary>Подсказка</summary>

`INCLUDE`, потом `VACUUM`.

</details>

<details><summary>Решение</summary>

`CREATE INDEX ON users (created) INCLUDE (country); VACUUM users;`

</details>
