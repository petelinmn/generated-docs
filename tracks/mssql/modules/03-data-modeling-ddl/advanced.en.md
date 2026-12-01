---
title: "Data modeling and DDL: advanced"
lang: en
track: mssql
kind: module
doc: advanced
slug: 03-data-modeling-ddl
part: 1
tags: [mssql,ddl,data-types,constraints,clustered-index,identity]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Data modeling and DDL: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The tables are from [basics](basics.en.md).

## Numeric precision

```sql
SELECT CAST(0.1 AS float) + CAST(0.2 AS float) AS f,
       CAST(0.1 AS decimal(10,2)) + CAST(0.2 AS decimal(10,2)) AS d;
GO
DECLARE @a money = 100, @b money = 3;
SELECT @a / @b * @b AS money_result, CAST(100 AS decimal(19,4)) / 3 * 3 AS decimal_result;
```

```text
f                    d
0.30000000000000004  .30

money_result  decimal_result
99.9999       99.999999
```

`money` keeps 4 decimals and loses precision in intermediate results; compute with `decimal` having spare digits and round at the end.

## Uniqueness and NULL

`UNIQUE` in SQL Server allows only **one** `NULL` (PostgreSQL allows many by default). For "many `NULL`s but unique values" use a filtered index:

```sql
CREATE TABLE phones (phone varchar(20) NULL);
CREATE UNIQUE INDEX ux_phones ON phones (phone) WHERE phone IS NOT NULL;
INSERT INTO phones VALUES (NULL), (NULL), ('1');
SELECT COUNT(*) AS rows_ok FROM phones;
```

```text
rows_ok
3
```

This needs `QUOTED_IDENTIFIER ON` (`sqlcmd -I`).

## Computed columns

```sql
CREATE TABLE invoices (net decimal(12,2) NOT NULL, tax decimal(12,2) NOT NULL, total AS (net + tax) PERSISTED);
INSERT INTO invoices (net, tax) VALUES (10, 2);
SELECT * FROM invoices;
```

```text
net    tax   total
10.00  2.00  12.00
```

`PERSISTED` stores the value; you cannot write to such a column directly.

## DDL is transactional

```sql
BEGIN TRAN;
CREATE TABLE temp_ddl (x int);
ALTER TABLE products ADD active bit NOT NULL CONSTRAINT df_active DEFAULT 1;
ROLLBACK;
SELECT OBJECT_ID('temp_ddl') AS tbl, COL_LENGTH('products', 'active') AS col;
```

```text
tbl   col
NULL  NULL
```

## Adding a constraint to an existing table

`WITH NOCHECK` skips old rows, but the constraint is then marked **not trusted** and the optimizer does not rely on it:

```sql
ALTER TABLE products WITH NOCHECK ADD CONSTRAINT ck_low CHECK (price < 5);
SELECT name, is_not_trusted FROM sys.check_constraints WHERE name = 'ck_low';
GO
ALTER TABLE products WITH CHECK CHECK CONSTRAINT ck_low;
GO
ALTER TABLE products DROP CONSTRAINT ck_low;
```

```text
name    is_not_trusted
ck_low  1

Msg 547 ... The ALTER TABLE statement conflicted with the CHECK constraint "ck_low". ...
```

`WITH CHECK CHECK CONSTRAINT` verifies all rows and restores trust; here the price of 10 violates the rule.

## You can choose the clustered key

```sql
CREATE TABLE events (id int NOT NULL, happened date NOT NULL, CONSTRAINT pk_events PRIMARY KEY NONCLUSTERED (id));
CREATE CLUSTERED INDEX cx_events ON events (happened);
SELECT name, type_desc, is_primary_key FROM sys.indexes WHERE object_id = OBJECT_ID('events') ORDER BY index_id;
```

```text
name       type_desc     is_primary_key
cx_events  CLUSTERED     0
pk_events  NONCLUSTERED  1
```

Pick a narrow, unchanging, increasing clustered key: it is part of every nonclustered index. More in the indexes module of the [roadmap](../../overview.en.md).

## Common mistakes

- ❌ A random GUID as the clustered key → fragmentation.
- ❌ Leaving constraints untrusted.

## Sources

- [CHECK constraints](https://learn.microsoft.com/sql/relational-databases/tables/unique-constraints-and-check-constraints?view=sql-server-ver16)
- [Filtered indexes](https://learn.microsoft.com/sql/relational-databases/indexes/create-filtered-indexes?view=sql-server-ver16)
- [money and smallmoney](https://learn.microsoft.com/sql/t-sql/data-types/money-and-smallmoney-transact-sql?view=sql-server-ver16)
