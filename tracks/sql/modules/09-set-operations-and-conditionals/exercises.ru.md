---
title: "Упражнения: операции над множествами и условные выражения"
lang: ru
track: sql
kind: module
doc: exercises
slug: 09-set-operations-and-conditionals
part: 2
tags: [union, intersect, except, case, coalesce, nullif, set-operations, conditional-expressions, null]
status: draft
updated: 2026-12-15
---

# Упражнения: операции над множествами и условные выражения

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Объединить без дублей

Выведите все значения из `a` и `b` один раз каждое.

<details><summary>Подсказка</summary>

`UNION`.

</details>

<details><summary>Решение</summary>

`SELECT v FROM a UNION SELECT v FROM b ORDER BY v;`

</details>

## 2. Разность без NOT IN

Найдите значения `a`, которых нет в `b`, безопасно для `NULL`.

<details><summary>Подсказка</summary>

`EXCEPT` или `NOT EXISTS`.

</details>

<details><summary>Решение</summary>

`SELECT v FROM a EXCEPT SELECT v FROM b;`

</details>

## 3. Категории заказов

Присвойте заказам категорию `free` (total=0), `small` (<50), `big`, учитывая `NULL` в `total`.

<details><summary>Подсказка</summary>

Первая ветка — `total IS NULL`.

</details>

<details><summary>Решение</summary>

`CASE WHEN total IS NULL THEN 'unknown' WHEN total = 0 THEN 'free' WHEN total < 50 THEN 'small' ELSE 'big' END`

</details>

## 4. Безопасное деление

Посчитайте долю `discount / total`, не падая на нулевом `total`, и подставьте 0 вместо `NULL`.

<details><summary>Подсказка</summary>

`COALESCE(discount / NULLIF(total, 0), 0)`.

</details>

<details><summary>Решение</summary>

`SELECT id, COALESCE(discount / NULLIF(total, 0), 0) AS share FROM orders;`

</details>
