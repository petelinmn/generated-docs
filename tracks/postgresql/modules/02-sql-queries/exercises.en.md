---
title: "Exercises: SQL queries"
lang: en
track: postgresql
kind: module
doc: exercises
slug: 02-sql-queries
part: 1
tags: [sql, select, group-by, having, null]
status: verified
updated: 2026-11-30
---

# Exercises: SQL queries

🌐 [Русский](exercises.ru.md) · **English**

Use the `orders` table from the [fundamentals](basics.en.md).

## 1. 🟢 Filtering

Select paid orders above 30, most expensive first.

<details><summary>Solution</summary>

```sql
SELECT * FROM orders
WHERE status = 'paid' AND amount > 30
ORDER BY amount DESC, id;
```

Result: orders 5 and 2.

</details>

## 2. 🟢 Aggregation

Customers whose total is at least 50.

<details><summary>Solution</summary>

```sql
SELECT customer, sum(amount) AS total
FROM orders GROUP BY customer
HAVING sum(amount) >= 50 ORDER BY total DESC;
```

Result: Grace 180, Ada 65.

</details>

## 3. 🟡 Best order per customer

<details><summary>Hint</summary>

`DISTINCT ON`, `NULLS LAST`.

</details>

<details><summary>Solution</summary>

```sql
SELECT DISTINCT ON (customer) customer, id, amount
FROM orders ORDER BY customer, amount DESC NULLS LAST, id;
```

</details>

## 4. 🟡 Status report in one row

Count paid, new and canceled orders in three columns.

<details><summary>Solution</summary>

```sql
SELECT count(*) FILTER (WHERE status = 'paid')     AS paid,
       count(*) FILTER (WHERE status = 'new')      AS new,
       count(*) FILTER (WHERE status = 'canceled') AS canceled
FROM orders;
```

Result: 3, 2, 1.

</details>

## 5. 🔴 Two orders per customer

Print at most the two most expensive orders of each customer.

<details><summary>Solution</summary>

```sql
SELECT customer, id, amount
FROM (SELECT *, row_number() OVER (PARTITION BY customer
                                   ORDER BY amount DESC NULLS LAST, id) AS n
      FROM orders) t
WHERE n <= 2
ORDER BY customer, n;
```

</details>
