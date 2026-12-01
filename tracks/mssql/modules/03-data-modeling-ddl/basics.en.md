---
title: "Data modeling and DDL: basics"
lang: en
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

# Data modeling and DDL: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](../01-mssql-basics/basics.en.md), [queries](../02-tsql-queries/basics.en.md) · **Time:** ~3 h

## Types

| Data | Type | Note |
|---|---|---|
| integers | `int`, `bigint` | |
| exact fractions, money | `decimal(p,s)` | not `float` |
| strings | `nvarchar(n)`, `varchar(n)` | `nvarchar` for Unicode |
| date and time | `date`, `datetime2`, `datetimeoffset` | `datetime` is the old type |
| boolean | `bit` | |
| identifier | `uniqueidentifier` | GUID |

## Related tables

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

Name your constraints: errors become readable and they are easier to manage.

## Constraints protect data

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

`ON DELETE CASCADE` removes items together with their order:

```sql
DELETE FROM orders WHERE id = 1;
SELECT COUNT(*) AS items FROM order_items;
```

```text
items
0
```

## Primary key and clustered index

By default `PRIMARY KEY` creates a **clustered** index: table rows are physically ordered by it. A foreign key creates **no** index.

## Beginner mistakes

- ❌ `float` for money.
- ❌ `varchar` without a length: `DECLARE @v varchar` is one character.
- ❌ Relying on application checks only.
- ❌ Forgetting an index on the foreign key column.

## Related materials

- [DDL in PostgreSQL](../../../postgresql/modules/03-data-modeling-ddl/overview.en.md)

## Sources

- [Data types](https://learn.microsoft.com/sql/t-sql/data-types/data-types-transact-sql?view=sql-server-ver16)
- [Primary and foreign key constraints](https://learn.microsoft.com/sql/relational-databases/tables/primary-and-foreign-key-constraints?view=sql-server-ver16)
