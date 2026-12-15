---
title: "Упражнения: подзапросы и CTE"
lang: ru
track: sql
kind: module
doc: exercises
slug: 07-subqueries-and-cte
part: 2
tags: [subquery, cte, recursive-cte, exists, lateral, correlated-subquery, with]
status: draft
updated: 2026-12-15
---

# Упражнения: подзапросы и CTE

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Выше среднего

Найдите сотрудников с зарплатой выше средней по компании.

<details><summary>Подсказка</summary>

Скалярный подзапрос с `avg`.

</details>

<details><summary>Решение</summary>

`SELECT name FROM emps WHERE salary > (SELECT avg(salary) FROM emps);`

</details>

## 2. Пустые отделы

Найдите отделы без сотрудников без `NOT IN`.

<details><summary>Подсказка</summary>

`NOT EXISTS`.

</details>

<details><summary>Решение</summary>

`SELECT name FROM depts d WHERE NOT EXISTS (SELECT 1 FROM emps e WHERE e.dept_id = d.id);`

</details>

## 3. Цепочка начальников

Для Eve выведите всех её начальников вверх по цепочке.

<details><summary>Подсказка</summary>

Рекурсия вверх: якорь — Eve, шаг — `JOIN` по `manager_id`.

</details>

<details><summary>Решение</summary>

`WITH RECURSIVE up AS (SELECT id, name, manager_id FROM emps WHERE name='Eve' UNION ALL SELECT e.id, e.name, e.manager_id FROM emps e JOIN up ON e.id = up.manager_id) SELECT name FROM up WHERE name <> 'Eve';`

</details>

## 4. Топ-2 на отдел

Выведите двух самых высокооплачиваемых сотрудников каждого отдела.

<details><summary>Подсказка</summary>

`LATERAL` с `ORDER BY ... LIMIT 2`.

</details>

<details><summary>Решение</summary>

`SELECT d.name, t.name, t.salary FROM depts d CROSS JOIN LATERAL (SELECT name, salary FROM emps e WHERE e.dept_id=d.id ORDER BY salary DESC LIMIT 2) t;`

</details>
