---
title: "Упражнения: запросы T-SQL"
lang: ru
track: mssql
kind: module
doc: exercises
slug: 02-tsql-queries
part: 1
tags: [mssql,t-sql,select,aggregates,window-functions,pagination]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Упражнения: запросы T-SQL

🌐 **Русский** · [English](exercises.en.md)

> В пустой базе создайте таблицу и данные из [базовой теории](basics.ru.md), затем решайте.

## 0. Данные

```sql
CREATE TABLE orders (id int PRIMARY KEY, customer nvarchar(50) NOT NULL, status varchar(20) NOT NULL, total decimal(10,2) NOT NULL, discount decimal(10,2) NULL);
INSERT INTO orders VALUES (1,N'ann','paid',30,NULL),(2,N'bob','new',20,5),(3,N'ann','paid',50,0),(4,N'cat','new',20,NULL),(5,N'bob','canceled',70,NULL);
```

## 1. 🟢 Сумма без отменённых

**Задача:** сумма заказов по клиентам, не считая отменённых, по убыванию.

<details><summary>Решение</summary>

```sql
SELECT customer, SUM(total) AS total FROM orders
WHERE status <> 'canceled' GROUP BY customer ORDER BY total DESC;
```

`ann` 80, затем `bob` и `cat` по 20.

</details>

## 2. 🟡 Крупнейший заказ каждого

**Задача:** по одному самому дорогому заказу на клиента.

<details><summary>Подсказка</summary>

`ROW_NUMBER` в CTE.

</details>

<details><summary>Решение</summary>

```sql
WITH ranked AS (
    SELECT id, customer, total, ROW_NUMBER() OVER (PARTITION BY customer ORDER BY total DESC, id) AS rn
    FROM orders)
SELECT id, customer, total FROM ranked WHERE rn = 1 ORDER BY customer;
```

</details>

## 3. 🟡 Доля от общего

**Задача:** для каждого заказа — его доля в общей сумме в процентах.

<details><summary>Решение</summary>

```sql
SELECT id, CAST(100.0 * total / SUM(total) OVER () AS decimal(5,1)) AS percent_of_all
FROM orders ORDER BY id;
```

</details>
