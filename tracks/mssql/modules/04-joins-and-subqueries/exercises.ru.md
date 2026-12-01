---
title: "Упражнения: соединения и подзапросы"
lang: ru
track: mssql
kind: module
doc: exercises
slug: 04-joins-and-subqueries
part: 1
tags: [mssql,join,subquery,apply,cte,recursion]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Упражнения: соединения и подзапросы

🌐 **Русский** · [English](exercises.en.md)

> Используйте данные из [базовой теории](basics.ru.md) и таблицу `emp` из [продвинутой](advanced.ru.md).

## 1. 🟢 Клиенты без заказов

**Задача:** выведите имена клиентов без заказов.

<details><summary>Подсказка</summary>

`NOT EXISTS`.

</details>

<details><summary>Решение</summary>

```sql
SELECT name FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);
```

</details>

## 2. 🟡 Сумма по каждому клиенту, включая нулевую

<details><summary>Подсказка</summary>

`LEFT JOIN` и `COALESCE`.

</details>

<details><summary>Решение</summary>

```sql
SELECT c.name, COALESCE(SUM(o.total), 0) AS total
FROM customers c LEFT JOIN orders o ON o.customer_id = c.id
GROUP BY c.id, c.name
ORDER BY total DESC, c.id;
```

</details>

## 3. 🟡 Два последних заказа каждого клиента

<details><summary>Подсказка</summary>

`OUTER APPLY` с `TOP (2)`.

</details>

<details><summary>Решение</summary>

```sql
SELECT c.name, x.id
FROM customers c
OUTER APPLY (SELECT TOP (2) id FROM orders o WHERE o.customer_id = c.id ORDER BY id DESC) AS x
ORDER BY c.id, x.id DESC;
```

</details>

## 4. 🔴 Путь в дереве сотрудников

**Задача:** для каждого сотрудника выведите путь вида `Root/Lead/Dev`.

<details><summary>Подсказка</summary>

Типы столбцов в якоре и рекурсивной части должны совпадать — приведите явно.

</details>

<details><summary>Решение</summary>

```sql
WITH tree AS (
    SELECT id, CAST(name AS nvarchar(200)) AS path FROM emp WHERE boss IS NULL
    UNION ALL
    SELECT e.id, CAST(CONCAT(t.path, N'/', e.name) AS nvarchar(200))
    FROM emp e JOIN tree t ON e.boss = t.id
)
SELECT path FROM tree ORDER BY path;
```

</details>
