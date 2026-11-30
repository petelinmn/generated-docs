---
title: "Проектирование схемы и DDL: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 03-data-modeling-ddl
part: 1
tags: [ddl, data-types, primary-key, foreign-key, constraints]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Проектирование схемы и DDL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL-запросы](../02-sql-queries/overview.ru.md) · **Время:** ~2 ч

## Зачем это нужно

Схема — это правила, которые база соблюдает всегда, какой бы код ни писал в неё данные. Ограничение, объявленное в таблице, нельзя обойти ошибкой в приложении или ручным запросом.

Результаты получены на PostgreSQL 17.11.

## Выбор типа

| Данные | Тип | Замечание |
|---|---|---|
| целые | `integer`, `bigint` | `bigint` для растущих ключей |
| деньги | `numeric(12,2)` | точная десятичная арифметика |
| измерения | `double precision` | приближённый |
| строки | `text` | `varchar(n)` если нужен предел |
| логический | `boolean` | |
| дата | `date` | |
| момент времени | `timestamptz` | |
| идентификатор | `uuid`, identity | |

```sql
SELECT 0.1::float8 + 0.2::float8 AS f, 0.1 + 0.2 AS n;
-- 0.30000000000000004 | 0.3
```

## Таблицы и ограничения

```sql
CREATE TABLE customers (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    email text NOT NULL UNIQUE);
CREATE TABLE products (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    sku   text NOT NULL UNIQUE,
    price numeric(12,2) NOT NULL CHECK (price >= 0));
CREATE TABLE orders (
    id          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    customer_id bigint NOT NULL REFERENCES customers(id),
    created_at  timestamptz NOT NULL DEFAULT now());
CREATE TABLE order_items (
    order_id   bigint NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    product_id bigint NOT NULL REFERENCES products(id),
    quantity   int NOT NULL CHECK (quantity > 0),
    PRIMARY KEY (order_id, product_id));

INSERT INTO customers (email) VALUES ('ada@example.com');
INSERT INTO products (sku, price) VALUES ('A', 10);
INSERT INTO orders (customer_id) VALUES (1);
INSERT INTO order_items VALUES (1, 1, 2);
```

```mermaid
erDiagram
    customers ||--o{ orders : places
    orders ||--o{ order_items : contains
    products ||--o{ order_items : appears_in
```

| Ограничение | Гарантирует |
|---|---|
| `PRIMARY KEY` | уникальность и не `NULL`; один на таблицу |
| `UNIQUE` | нет повторов |
| `NOT NULL` | значение есть |
| `CHECK` | условие не ложно |
| `REFERENCES` | родительская строка существует |
| `DEFAULT` | значение, если не задано (не ограничение) |

Нарушение отклоняет всю команду:

```sql
INSERT INTO products (sku, price) VALUES ('B', -1);
-- ERROR:  new row for relation "products" violates check constraint "products_price_check"
INSERT INTO orders (customer_id) VALUES (99);
-- ERROR:  insert or update on table "orders" violates foreign key constraint "orders_customer_id_fkey"
```

## Изменение и удаление

```sql
ALTER TABLE products ADD COLUMN active boolean NOT NULL DEFAULT true;
ALTER TABLE products DROP COLUMN active;
CREATE TABLE scratch (id int);
DROP TABLE scratch;
```

`DROP` удаляет вместе с данными. Сначала убедитесь, что есть резервная копия и что вы подключены к нужной базе.

## Ошибки новичка

- ❌ Деньги в `float` → ✅ `numeric`.
- ❌ Внешний ключ без `NOT NULL`, когда связь обязательна → ✅ добавить `NOT NULL`.
- ❌ Проверять уникальность только в приложении → ✅ `UNIQUE` в базе: два параллельных запроса пройдут проверку в коде.
- ❌ Список значений через запятую в одном столбце → ✅ отдельная таблица.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [PostgreSQL 17: data types](https://www.postgresql.org/docs/17/datatype.html)
- [PostgreSQL 17: constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL 17: modifying tables](https://www.postgresql.org/docs/17/ddl-alter.html)
