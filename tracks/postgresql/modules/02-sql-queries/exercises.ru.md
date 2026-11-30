---
title: "Упражнения: SQL-запросы"
lang: ru
track: postgresql
kind: module
doc: exercises
slug: 02-sql-queries
part: 1
tags: [sql, select, group-by, having, null]
status: verified
updated: 2026-11-30
---

# Упражнения: SQL-запросы

🌐 **Русский** · [English](exercises.en.md)

Используйте таблицу `orders` из [базовой теории](basics.ru.md).

## 1. 🟢 Фильтрация

Выберите оплаченные заказы дороже 30, дорогие первыми.

<details><summary>Решение</summary>

```sql
SELECT * FROM orders
WHERE status = 'paid' AND amount > 30
ORDER BY amount DESC, id;
```

Результат: заказы 5 и 2.

</details>

## 2. 🟢 Агрегация

Клиенты с общей суммой не меньше 50.

<details><summary>Решение</summary>

```sql
SELECT customer, sum(amount) AS total
FROM orders GROUP BY customer
HAVING sum(amount) >= 50 ORDER BY total DESC;
```

Результат: Grace 180, Ada 65.

</details>

## 3. 🟡 Лучший заказ клиента

<details><summary>Подсказка</summary>

`DISTINCT ON`, `NULLS LAST`.

</details>

<details><summary>Решение</summary>

```sql
SELECT DISTINCT ON (customer) customer, id, amount
FROM orders ORDER BY customer, amount DESC NULLS LAST, id;
```

</details>

## 4. 🟡 Отчёт по статусам одной строкой

Посчитайте оплаченные, новые и отменённые заказы в трёх столбцах.

<details><summary>Решение</summary>

```sql
SELECT count(*) FILTER (WHERE status = 'paid')     AS paid,
       count(*) FILTER (WHERE status = 'new')      AS new,
       count(*) FILTER (WHERE status = 'canceled') AS canceled
FROM orders;
```

Результат: 3, 2, 1.

</details>

## 5. 🔴 Два заказа на клиента

Выведите не более двух самых дорогих заказов каждого клиента.

<details><summary>Решение</summary>

```sql
SELECT customer, id, amount
FROM (SELECT *, row_number() OVER (PARTITION BY customer
                                   ORDER BY amount DESC NULLS LAST, id) AS n
      FROM orders) t
WHERE n <= 2
ORDER BY customer, n;
```

</details>
