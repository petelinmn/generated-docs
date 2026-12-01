---
title: "Моделирование и DDL: базовая теория"
lang: ru
track: mssql
kind: module
doc: basics
slug: 03-data-modeling-ddl
part: 1
tags: [mssql,ddl,data-types,constraints,clustered-index,identity]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Моделирование и DDL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы](../01-mssql-basics/basics.ru.md), [запросы](../02-tsql-queries/basics.ru.md) · **Время:** ~3 ч

## Типы

| Данные | Тип | Замечание |
|---|---|---|
| целые | `int`, `bigint` | |
| точные дробные, деньги | `decimal(p,s)` | не `float` |
| строки | `nvarchar(n)`, `varchar(n)` | `nvarchar` для Unicode |
| дата и время | `date`, `datetime2`, `datetimeoffset` | `datetime` — старый тип |
| логический | `bit` | |
| идентификатор | `uniqueidentifier` | GUID |

## Связанные таблицы

```sql
CREATE TABLE customers (
    id int IDENTITY PRIMARY KEY,
    email nvarchar(200) NOT NULL CONSTRAINT uq_customers_email UNIQUE
);
CREATE TABLE products (
    id int IDENTITY PRIMARY KEY,
    sku varchar(20) NOT NULL UNIQUE,
    price decimal(12,2) NOT NULL CONSTRAINT ck_products_price CHECK (price >= 0)
);
CREATE TABLE orders (
    id int IDENTITY PRIMARY KEY,
    customer_id int NOT NULL CONSTRAINT fk_orders_customer REFERENCES customers(id),
    created_at datetimeoffset(0) NOT NULL DEFAULT SYSUTCDATETIME()
);
CREATE TABLE order_items (
    order_id int NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    product_id int NOT NULL REFERENCES products(id),
    quantity int NOT NULL CHECK (quantity > 0),
    CONSTRAINT pk_order_items PRIMARY KEY (order_id, product_id)
);
INSERT INTO customers (email) VALUES (N'ada@example.com');
INSERT INTO products (sku, price) VALUES ('A', 10);
INSERT INTO orders (customer_id) VALUES (1);
INSERT INTO order_items VALUES (1, 1, 2);
```

Давайте ограничениям имена: по ним понятны ошибки и ими удобно управлять.

## Ограничения защищают данные

```sql
INSERT INTO customers (email) VALUES (N'ada@example.com');
GO
INSERT INTO products (sku, price) VALUES ('B', -1);
GO
INSERT INTO orders (customer_id) VALUES (99);
GO
DELETE FROM customers WHERE id = 1;
```

```text
Msg 2627 ... Violation of UNIQUE KEY constraint 'uq_customers_email'. ... The duplicate key value is (ada@example.com).
Msg 547 ... The INSERT statement conflicted with the CHECK constraint "ck_products_price". ...
Msg 547 ... The INSERT statement conflicted with the FOREIGN KEY constraint "fk_orders_customer". ...
Msg 547 ... The DELETE statement conflicted with the REFERENCE constraint "fk_orders_customer". ...
```

`ON DELETE CASCADE` удаляет позиции вместе с заказом:

```sql
DELETE FROM orders WHERE id = 1;
SELECT COUNT(*) AS items FROM order_items;
```

```text
items
0
```

## Первичный ключ и кластерный индекс

По умолчанию `PRIMARY KEY` создаёт **кластерный** индекс: строки таблицы физически упорядочены по нему. Внешний ключ индекс **не** создаёт.

## Ошибки новичка

- ❌ `float` для денег.
- ❌ `varchar` без длины: `DECLARE @v varchar` — это один символ.
- ❌ Полагаться только на проверки в приложении.
- ❌ Забыть индекс на столбце внешнего ключа.

## Связанные материалы

- [DDL в PostgreSQL](../../../postgresql/modules/03-data-modeling-ddl/overview.ru.md)

## Источники

- [Data types](https://learn.microsoft.com/sql/t-sql/data-types/data-types-transact-sql?view=sql-server-ver16)
- [Primary and foreign key constraints](https://learn.microsoft.com/sql/relational-databases/tables/primary-and-foreign-key-constraints?view=sql-server-ver16)
