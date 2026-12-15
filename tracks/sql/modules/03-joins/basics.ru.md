---
title: "Соединения (JOIN): базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 03-joins
part: 1
tags: [join, inner-join, left-join, outer-join, cross-join, self-join, semi-join, anti-join, exists, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Соединения (JOIN): базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SELECT](../02-select/basics.ru.md) · **Время:** ~2 ч

Запросы выполнены на PostgreSQL 17.5, вывод скопирован из запуска. Данные: четыре клиента (Boris и Dmitri без заказов), четыре заказа (заказ 13 без клиента), иерархия сотрудников.

## INNER JOIN

```sql
SELECT c.name, o.id, o.total FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
```

```text
 name  | id | total
-------+----+--------
 Anna  | 10 | 120.00
 Anna  | 11 |  35.50
 Clara | 12 |  80.00
(3 rows)
```

В результате только совпавшие пары: Boris, Dmitri и заказ 13 не попали.

## LEFT JOIN

```sql
SELECT c.name, o.id AS order_id FROM customers c LEFT JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;
```

```text
  name  | order_id
--------+----------
 Anna   |       10
 Anna   |       11
 Boris  |
 Clara  |       12
 Dmitri |
(5 rows)
```

Все клиенты сохранены; у Boris и Dmitri `order_id` пуст (`NULL`).

## RIGHT и FULL JOIN

```sql
SELECT c.name, o.id AS order_id FROM customers c RIGHT JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
```

```text
 name  | order_id
-------+----------
 Anna  |       10
 Anna  |       11
 Clara |       12
       |       13
(4 rows)
```

```sql
SELECT c.name, o.id AS order_id FROM customers c FULL JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;
```

```text
  name  | order_id
--------+----------
 Anna   |       10
 Anna   |       11
 Boris  |
 Clara  |       12
 Dmitri |
        |       13
(6 rows)
```

`RIGHT` сохраняет заказы без клиента (заказ 13), `FULL` — несовпавшие с обеих сторон. На практике `RIGHT` обычно переписывают как `LEFT`, поменяв таблицы местами.

## Клиенты без заказов (anti-join)

```sql
SELECT c.name FROM customers c LEFT JOIN orders o ON o.customer_id = c.id WHERE o.id IS NULL;
```

```text
  name
--------
 Boris
 Dmitri
(2 rows)
```

## CROSS JOIN

```sql
SELECT s.size, c.color FROM sizes s CROSS JOIN colors c ORDER BY 1, 2;
```

```text
 size | color
------+-------
 M    | blue
 M    | red
 S    | blue
 S    | red
(4 rows)
```

2 размера × 2 цвета = 4 комбинации.

## Self join

```sql
SELECT e.name AS employee, m.name AS manager FROM employees e LEFT JOIN employees m ON m.id = e.manager_id ORDER BY e.id;
```

```text
 employee | manager
----------+---------
 Ivan     |
 Olga     | Ivan
 Petr     | Ivan
 Rita     | Olga
(4 rows)
```

Таблица соединена сама с собой: `e` — сотрудник, `m` — его менеджер; у Ivan менеджера нет.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Joined Tables](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-JOIN)
- [PostgreSQL: Subquery Expressions (EXISTS)](https://www.postgresql.org/docs/17/functions-subquery.html)
- [PostgreSQL: Planner — join strategies](https://www.postgresql.org/docs/17/planner-optimizer.html)
