---
title: "Реляционная модель: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 01-relational-model
part: 1
tags: [relational-model, primary-key, foreign-key, null, three-valued-logic, normalization, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Реляционная модель: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** нет · **Время:** ~1,5 ч

Все запросы выполнены на PostgreSQL 17.5; вывод скопирован из запуска. Учебная схема: клиенты и заказы.

```sql
CREATE TABLE customers (id int PRIMARY KEY, name text NOT NULL, email text UNIQUE, city text);
CREATE TABLE orders (id int PRIMARY KEY, customer_id int NOT NULL REFERENCES customers(id),
                     total numeric(10,2) NOT NULL, status text NOT NULL);
```

## Таблицы, строки, ключи

Таблица описывает один вид сущностей. **Первичный ключ** — столбец (или набор), однозначно определяющий строку. **Внешний ключ** (`REFERENCES`) указывает на ключ другой таблицы. Соединение таблиц по ключу:

```sql
SELECT c.name, o.id AS order_id, o.total FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
```

```text
 name  | order_id | total
-------+----------+--------
 Anna  |       10 | 120.00
 Anna  |       11 |  35.50
 Clara |       12 |  80.00
(3 rows)
```

## Ограничения защищают данные

База сама отвергает нарушения:

```sql
INSERT INTO customers VALUES (1,'Fake','f@example.com','Riga');
```

```text
ERROR:  duplicate key value violates unique constraint "customers_pkey"
DETAIL:  Key (id)=(1) already exists.
```

```sql
INSERT INTO customers (id, name) VALUES (6, NULL);
```

```text
ERROR:  null value in column "name" of relation "customers" violates not-null constraint
DETAIL:  Failing row contains (6, null, null, null).
```

```sql
INSERT INTO orders VALUES (13, 99, 10.00, 'new');
```

```text
ERROR:  insert or update on table "orders" violates foreign key constraint "orders_customer_id_fkey"
DETAIL:  Key (customer_id)=(99) is not present in table "customers".
```

Дубликат ключа, `NULL` в `NOT NULL` и «осиротевшая» ссылка отвергаются. Удаление клиента, на которого ссылаются заказы, тоже запрещено по умолчанию:

```sql
DELETE FROM customers WHERE id = 1;
```

```text
ERROR:  update or delete on table "customers" violates foreign key constraint "orders_customer_id_fkey" on table "orders"
DETAIL:  Key (id)=(1) is still referenced from table "orders".
```

## NULL и трёхзначная логика

`NULL` означает «неизвестно». Любое сравнение с ним даёт `NULL`, а не истину или ложь:

```sql
SELECT NULL = NULL AS eq, NULL IS NULL AS is_null, NULL AND false AS and_false, NULL OR true AS or_true, NOT NULL::boolean AS not_null;
```

```text
 eq | is_null | and_false | or_true | not_null
----+---------+-----------+---------+----------
    | t       | f         | t       |
(1 row)
```

Пустое значение в `eq` — это `NULL`. Проверять нужно `IS NULL`. Операторы `AND`/`OR` следуют таблицам трёхзначной логики: `NULL AND false` — `false`, `NULL OR true` — `true`.

## WHERE и неизвестность

`WHERE` оставляет строки, где условие **истинно**; `NULL` отбрасывается. Клиентка Clara живёт в городе `NULL`, и вот что получается:

```sql
SELECT name, city FROM customers WHERE city <> 'Riga';
```

```text
 name  |  city
-------+---------
 Boris | Tallinn
(1 row)
```

Clara пропала: `NULL <> 'Riga'` — неизвестно. Чтобы учесть `NULL`, используют `IS DISTINCT FROM`:

```sql
SELECT name, city FROM customers WHERE city IS DISTINCT FROM 'Riga';
```

```text
 name  |  city
-------+---------
 Boris | Tallinn
 Clara |
(2 rows)
```

## Уникальность и NULL

`UNIQUE` допускает несколько `NULL`: два неизвестных значения не считаются равными.

```sql
INSERT INTO customers VALUES (4,'Dmitri',NULL,'Riga'), (5,'Elena',NULL,'Riga');
SELECT id, name FROM customers WHERE email IS NULL ORDER BY id;
```

```text
 id |  name
----+--------
  2 | Boris
  4 | Dmitri
  5 | Elena
(3 rows)
```

## Нормализация коротко

Храните каждый факт один раз: не повторяйте адрес клиента в каждой строке заказа, а ссылайтесь на `customers`. Это убирает противоречия при обновлении (подробнее — [проектирование схемы](../13-schema-design/overview.ru.md)).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Comparison Functions and Operators](https://www.postgresql.org/docs/17/functions-comparison.html)
- [PostgreSQL: Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [E. F. Codd, A Relational Model of Data for Large Shared Data Banks (1970)](https://dl.acm.org/doi/10.1145/362384.362685)
