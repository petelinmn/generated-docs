---
title: "Соединения (JOIN): продвинутая теория"
lang: ru
track: sql
kind: module
doc: advanced
slug: 03-joins
part: 1
tags: [join, inner-join, left-join, outer-join, cross-join, self-join, semi-join, anti-join, exists, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Соединения (JOIN): продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## ON против WHERE во внешних соединениях

Фильтр по правой таблице в `WHERE` отбрасывает строки с `NULL` и превращает `LEFT JOIN` во внутреннее соединение:

```sql
SELECT c.name, o.id FROM customers c LEFT JOIN orders o ON o.customer_id = c.id WHERE o.total > 50 ORDER BY 1, 2;
```

```text
 name  | id
-------+----
 Anna  | 10
 Clara | 12
(2 rows)
```

Перенос условия в `ON` сохраняет всех клиентов:

```sql
SELECT c.name, o.id FROM customers c LEFT JOIN orders o ON o.customer_id = c.id AND o.total > 50 ORDER BY c.id, o.id;
```

```text
  name  | id
--------+----
 Anna   | 10
 Boris  |
 Clara  | 12
 Dmitri |
(4 rows)
```

## Semi-join: EXISTS

Чтобы только проверить наличие связанных строк, не размножая результат, используйте `EXISTS`:

```sql
SELECT name FROM customers c WHERE EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id) ORDER BY 1;
```

```text
 name
-------
 Anna
 Clara
(2 rows)
```

```sql
SELECT name FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id) ORDER BY 1;
```

```text
  name
--------
 Boris
 Dmitri
(2 rows)
```

`NOT EXISTS` безопаснее `NOT IN` при возможных `NULL` ([реляционная модель](../01-relational-model/advanced.ru.md)).

## Размножение строк и агрегаты

Соединение «один ко многим» дублирует родителя. Два соединения с «многими» перемножаются: у Anna два заказа, и при соединении `orders` с собой по клиенту получается 2 × 2 = 4 строки:

```sql
SELECT c.name FROM customers c JOIN orders o ON o.customer_id = c.id JOIN orders o2 ON o2.customer_id = c.id ORDER BY 1;
```

```text
 name
-------
 Anna
 Anna
 Anna
 Anna
 Clara
(5 rows)
```

`count(*)` после `LEFT JOIN` считает и клиентов без заказов — нужен `count(o.id)`:

```sql
SELECT c.name, count(*) AS n, count(o.id) AS real_orders FROM customers c LEFT JOIN orders o ON o.customer_id = c.id GROUP BY c.name ORDER BY 1;
```

```text
  name  | n | real_orders
--------+---+-------------
 Anna   | 2 |           2
 Boris  | 1 |           0
 Clara  | 1 |           1
 Dmitri | 1 |           0
(4 rows)
```

## Self join для пар

```sql
SELECT a.name, b.name FROM customers a JOIN customers b ON a.city = b.city AND a.id < b.id;
```

```text
 name | name
------+-------
 Anna | Clara
(1 row)
```

Условие `a.id < b.id` исключает пару с собой и зеркальные дубликаты.

## Как выполняется соединение

```sql
EXPLAIN (COSTS OFF) SELECT c.name, o.id FROM customers c JOIN orders o ON o.customer_id = c.id;
```

```text
             QUERY PLAN
-------------------------------------
 Hash Join
   Hash Cond: (o.customer_id = c.id)
   ->  Seq Scan on orders o
   ->  Hash
         ->  Seq Scan on customers c
(5 rows)
```

Здесь выбран Hash Join: по меньшей таблице строится хеш-таблица, большая сканируется. Ещё есть Nested Loop (хорош с индексом и малым внешним набором) и Merge Join (по отсортированным входам) — подробнее в [планах запросов](../11-query-plans/overview.ru.md).

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Joined Tables](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-JOIN)
- [PostgreSQL: Subquery Expressions (EXISTS)](https://www.postgresql.org/docs/17/functions-subquery.html)
- [PostgreSQL: Planner — join strategies](https://www.postgresql.org/docs/17/planner-optimizer.html)
