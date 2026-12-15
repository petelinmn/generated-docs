---
title: "Проектирование схемы: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 13-schema-design
part: 3
tags: [schema-design, normalization, denormalization, surrogate-key, many-to-many, soft-delete, temporal-data, jsonb, multi-tenancy, foreign-key]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Проектирование схемы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [DDL и ограничения](../06-ddl-and-constraints/basics.ru.md), [реляционная модель](../01-relational-model/basics.ru.md) · **Время:** ~2 ч

PostgreSQL 17.5, вывод скопирован из запуска. Проектирование схемы — это выбор таблиц, ключей и ограничений так, чтобы факт хранился **в одном месте**, а недопустимые состояния были невозможны.

## Проблема плоской таблицы

Все данные заказа в одной таблице:

```sql
CREATE TABLE orders_flat (order_id int, customer_name text, customer_email text, product text, price numeric(8,2), qty int);
INSERT INTO orders_flat VALUES (1,'Ann','ann@x.com','Pen',1.50,10),(1,'Ann','ann@x.com','Book',12.00,1),(2,'Ann','ann@x.com','Pen',1.50,3),(3,'Bob','bob@x.com','Lamp',30.00,1);
```

Email Ann повторяется в трёх строках. Обновим его в одной строке:

```sql
UPDATE orders_flat SET customer_email = 'ann@new.com' WHERE order_id = 1 AND product = 'Pen';
SELECT DISTINCT customer_name, customer_email FROM orders_flat ORDER BY 1, 2;
```

```text
 customer_name | customer_email
---------------+----------------
 Ann           | ann@new.com
 Ann           | ann@x.com
 Bob           | bob@x.com
(3 rows)
```

Теперь у Ann два разных email: **аномалия обновления** (update anomaly). Дублирование приводит и к аномалиям вставки (нельзя завести клиента без заказа) и удаления (удалив последний заказ, теряем клиента).

## Нормализация

Решение — разнести сущности по таблицам и связать внешними ключами (нормальные формы подробно — в [модуле 01](../01-relational-model/advanced.ru.md)):

```sql
CREATE TABLE customers (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, name text NOT NULL, email text NOT NULL UNIQUE);
CREATE TABLE products (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, name text NOT NULL UNIQUE, price numeric(8,2) NOT NULL CHECK (price >= 0));
CREATE TABLE orders (id int PRIMARY KEY, customer_id int NOT NULL REFERENCES customers(id), placed date NOT NULL DEFAULT current_date);
CREATE TABLE order_items (order_id int NOT NULL REFERENCES orders(id) ON DELETE CASCADE, product_id int NOT NULL REFERENCES products(id), qty int NOT NULL CHECK (qty > 0), unit_price numeric(8,2) NOT NULL, PRIMARY KEY (order_id, product_id));
CREATE INDEX ON order_items (product_id);
INSERT INTO customers (name, email) VALUES ('Ann','ann@x.com'),('Bob','bob@x.com');
INSERT INTO products (name, price) VALUES ('Pen',1.50),('Book',12.00),('Lamp',30.00);
INSERT INTO orders VALUES (1,1,'2026-01-10'),(2,1,'2026-01-11'),(3,2,'2026-01-12');
INSERT INTO order_items VALUES (1,1,10,1.50),(1,2,1,12.00),(2,1,3,1.50),(3,3,1,30.00);
```

Теперь email хранится один раз:

```sql
UPDATE customers SET email = 'ann@new.com' WHERE name = 'Ann';
SELECT c.name, c.email, o.id AS order_id, p.name AS product, i.qty, i.unit_price FROM customers c JOIN orders o ON o.customer_id = c.id JOIN order_items i ON i.order_id = o.id JOIN products p ON p.id = i.product_id ORDER BY o.id, p.id;
```

```text
 name |    email    | order_id | product | qty | unit_price
------+-------------+----------+---------+-----+------------
 Ann  | ann@new.com |        1 | Pen     |  10 |       1.50
 Ann  | ann@new.com |        1 | Book    |   1 |      12.00
 Ann  | ann@new.com |        2 | Pen     |   3 |       1.50
 Bob  | bob@x.com   |        3 | Lamp    |   1 |      30.00
(4 rows)
```

Заметьте столбец `unit_price` в `order_items`: это **снимок цены** на момент заказа. Если взять цену из `products`, то после изменения цены итоги старых заказов «поплывут»:

```sql
UPDATE products SET price = 2.00 WHERE name = 'Pen';
SELECT o.id, sum(i.qty * i.unit_price) AS total_snapshot, sum(i.qty * p.price) AS total_if_current FROM orders o JOIN order_items i ON i.order_id = o.id JOIN products p ON p.id = i.product_id GROUP BY o.id ORDER BY o.id;
```

```text
 id | total_snapshot | total_if_current
----+----------------+------------------
  1 |          27.00 |            32.00
  2 |           4.50 |             6.00
  3 |          30.00 |            30.00
(3 rows)
```

`total_snapshot` — правильный итог (27,00 при заказе), `total_if_current` — искажённый. Это пример разумного дублирования: исторический факт не должен меняться вслед за справочником.

Ключи и ссылки защищают целостность:

```sql
INSERT INTO order_items VALUES (1, 1, 5, 1.50);
```

```text
ERROR:  duplicate key value violates unique constraint "order_items_pkey"
DETAIL:  Key (order_id, product_id)=(1, 1) already exists.
```

```sql
INSERT INTO orders VALUES (9, 99, '2026-02-01');
```

```text
ERROR:  insert or update on table "orders" violates foreign key constraint "orders_customer_id_fkey"
DETAIL:  Key (customer_id)=(99) is not present in table "customers".
```

## Связь «многие ко многим»

Студент проходит много курсов, на курсе много студентов. Нужна таблица-связка; её составной первичный ключ запрещает дубли, а столбцы связи (`grade`) описывают сам факт участия:

```sql
CREATE TABLE students (id int PRIMARY KEY, name text NOT NULL);
CREATE TABLE courses (id int PRIMARY KEY, title text NOT NULL);
CREATE TABLE enrollments (student_id int REFERENCES students(id) ON DELETE CASCADE, course_id int REFERENCES courses(id) ON DELETE CASCADE, grade int CHECK (grade BETWEEN 1 AND 5), PRIMARY KEY (student_id, course_id));
INSERT INTO students VALUES (1,'Ann'),(2,'Bob'); INSERT INTO courses VALUES (10,'SQL'),(20,'Go');
INSERT INTO enrollments VALUES (1,10,5),(1,20,4),(2,10,3);
```

```sql
SELECT s.name, count(*) AS courses, round(avg(e.grade), 2) AS avg_grade FROM students s JOIN enrollments e ON e.student_id = s.id GROUP BY s.name ORDER BY s.name;
```

```text
 name | courses | avg_grade
------+---------+-----------
 Ann  |       2 |      4.50
 Bob  |       1 |      3.00
(2 rows)
```

```sql
INSERT INTO enrollments VALUES (1,10,2);
```

```text
ERROR:  duplicate key value violates unique constraint "enrollments_pkey"
DETAIL:  Key (student_id, course_id)=(1, 10) already exists.
```

## Соглашения об именах

| Что | Соглашение |
|---|---|
| Таблицы и столбцы | `snake_case`, без пробелов и регистра в кавычках |
| Таблица | существительное, чаще множественное число (`orders`) |
| Первичный ключ | `id` или `<таблица>_id` — единообразно по всей схеме |
| Внешний ключ | `<сущность>_id` (`customer_id`) |
| Время | `created_at`, `updated_at`, `deleted_at` (`timestamptz`) |
| Логические | `is_active`, `has_...` или просто `active` |
| Ограничения и индексы | явные имена: `orders_customer_id_fkey`, `accounts_email_active` |

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Range Types](https://www.postgresql.org/docs/17/rangetypes.html)
- [PostgreSQL: JSON Types](https://www.postgresql.org/docs/17/datatype-json.html)
- [PostgreSQL: ltree](https://www.postgresql.org/docs/17/ltree.html)
- [PostgreSQL: Partial Indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
