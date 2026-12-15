---
title: "Упражнения: продвинутые запросы"
lang: ru
track: sql
kind: module
doc: exercises
slug: 14-advanced-queries
part: 3
tags: [gaps-and-islands, top-n-per-group, pivot, sessionization, deduplication, recursive-cte, window-functions, json-aggregation, percentile, generate-series]
status: draft
updated: 2026-12-15
---

# Упражнения: продвинутые запросы

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Серия подряд

Найдите самую длинную серию дней входа каждого пользователя.

<details><summary>Подсказка</summary>

Серии + `max` по группе.

</details>

<details><summary>Решение</summary>

`WITH s AS (...gaps and islands...) SELECT user_id, max(days) FROM s GROUP BY user_id;` (для данных примера: 3 у пользователя 1 и 2 у пользователя 2).

</details>

## 2. Топ-N

Выведите самый дешёвый товар в каждой категории.

<details><summary>Подсказка</summary>

`DISTINCT ON` или `row_number()` по возрастанию цены.

</details>

<details><summary>Решение</summary>

`SELECT DISTINCT ON (category) category, name, price FROM products ORDER BY category, price;`

</details>

## 3. Сводная таблица

Постройте таблицу «регион × квартал» с итогом по региону и нулями вместо пропусков.

<details><summary>Подсказка</summary>

`coalesce(sum(...) FILTER (...), 0)`.

</details>

<details><summary>Решение</summary>

`SELECT region, coalesce(sum(amount) FILTER (WHERE quarter=1),0) q1, ..., sum(amount) total FROM sales GROUP BY region;`

</details>

## 4. Удалить дубли

Удалите дубликаты email, оставив самую раннюю запись, и добавьте защиту от повторов.

<details><summary>Подсказка</summary>

`rn > 1` по `created ASC`, затем уникальный индекс.

</details>

<details><summary>Решение</summary>

`DELETE ... WHERE id IN (SELECT id FROM (SELECT id, row_number() OVER (PARTITION BY email ORDER BY created) rn FROM dups) s WHERE rn > 1); CREATE UNIQUE INDEX ON dups (email);`

</details>
