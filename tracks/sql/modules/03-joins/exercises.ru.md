---
title: "Упражнения: соединения (JOIN)"
lang: ru
track: sql
kind: module
doc: exercises
slug: 03-joins
part: 1
tags: [join, inner-join, left-join, outer-join, cross-join, self-join, semi-join, anti-join, exists, sql]
status: draft
updated: 2026-12-15
---

# Упражнения: соединения (JOIN)

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. LEFT JOIN

Выведите всех клиентов и сумму заказов (0 для тех, у кого их нет).

<details><summary>Подсказка</summary>

`COALESCE`, `GROUP BY`.

</details>

<details><summary>Решение</summary>

`SELECT c.name, COALESCE(sum(o.total),0) FROM customers c LEFT JOIN orders o ON o.customer_id=c.id GROUP BY c.name;`

</details>

## 2. ON и WHERE

Выведите всех клиентов и их заказы дороже 50, сохранив клиентов без таких заказов.

<details><summary>Подсказка</summary>

Условие в `ON`.

</details>

<details><summary>Решение</summary>

`... LEFT JOIN orders o ON o.customer_id=c.id AND o.total > 50`

</details>

## 3. Anti-join

Найдите заказы без клиента.

<details><summary>Подсказка</summary>

`customer_id IS NULL` или `NOT EXISTS`.

</details>

<details><summary>Решение</summary>

`SELECT id FROM orders o WHERE NOT EXISTS (SELECT 1 FROM customers c WHERE c.id=o.customer_id);` — заказ 13.

</details>

## 4. Иерархия

Выведите сотрудников, у которых есть подчинённые.

<details><summary>Подсказка</summary>

Self join или `EXISTS`.

</details>

<details><summary>Решение</summary>

`SELECT name FROM employees m WHERE EXISTS (SELECT 1 FROM employees e WHERE e.manager_id=m.id);` — Ivan, Olga.

</details>
