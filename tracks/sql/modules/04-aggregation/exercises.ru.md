---
title: "Упражнения: агрегация"
lang: ru
track: sql
kind: module
doc: exercises
slug: 04-aggregation
part: 1
tags: [aggregation, group-by, having, filter, distinct, grouping-sets, rollup, cube, string-agg, percentile]
status: draft
updated: 2026-12-15
---

# Упражнения: агрегация

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Группы

Посчитайте число продаж и выручку (`qty*price`) по продуктам.

<details><summary>Подсказка</summary>

`GROUP BY product`.

</details>

<details><summary>Решение</summary>

`SELECT product, count(*), sum(qty*price) FROM sales GROUP BY product ORDER BY 1;`

</details>

## 2. HAVING

Оставьте только регионы с более чем 20 проданными единицами.

<details><summary>Подсказка</summary>

`sum(qty)`.

</details>

<details><summary>Решение</summary>

`... GROUP BY region HAVING sum(qty) > 20;` — `south` (25).

</details>

## 3. Сводка

Постройте таблицу «регион × продукт» с количествами в столбцах `pen`, `book`, `lamp`.

<details><summary>Подсказка</summary>

Три `FILTER`.

</details>

<details><summary>Решение</summary>

`sum(qty) FILTER (WHERE product='pen') AS pen, ...` с `GROUP BY region`.

</details>

## 4. Итоги

Добавьте к выручке по регионам общий итог.

<details><summary>Подсказка</summary>

`ROLLUP`.

</details>

<details><summary>Решение</summary>

`SELECT COALESCE(region,'ALL'), sum(qty*price) FROM sales GROUP BY ROLLUP (region);`

</details>
