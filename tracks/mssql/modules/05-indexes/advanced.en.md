---
title: "Indexes: advanced"
lang: en
track: mssql
kind: module
doc: advanced
slug: 05-indexes
part: 2
tags: [mssql,indexes,clustered-index,covering-index,columnstore,sargability]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Indexes: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Key lookup and covering index

If a needed column is not in the nonclustered index, the server visits the clustered one for each row found (Key Lookup). `INCLUDE` adds columns to the leaves:

```sql
SELECT SUM(amount) FROM sales WHERE customer_id = 42;   -- logical reads 317 (lookups)

CREATE INDEX ix_sales_customer ON sales (customer_id) INCLUDE (amount) WITH (DROP_EXISTING = ON);

SELECT SUM(amount) FROM sales WHERE customer_id = 42;   -- logical reads 3
```

## Composite key

An index on `(a, b)` helps searches by `a` and by `a` with `b`, but gives no seek by `b` alone. Put equality columns first, then range ones.

## Filtered index

Indexes only part of the rows: smaller and cheaper.

```sql
CREATE INDEX ix_open ON sales (created) INCLUDE (amount) WHERE status = 'open';
-- on the test bed: 5 pages, versus 248-309 pages of the full nonclustered indexes
```

It is used only when the optimizer is sure the query condition falls within the filter; with a parameter instead of a constant that is not always so.

## Unique index and NULL

In SQL Server a unique index allows **only one** `NULL` (PostgreSQL allows many by default). The workaround is a filter:

```sql
CREATE TABLE u (x int NULL);
CREATE UNIQUE INDEX ux ON u (x) WHERE x IS NOT NULL;
INSERT u VALUES (NULL), (NULL);   -- allowed
```

## SARG: a search-friendly condition

| Condition with an index on `code varchar` | Plan |
|---|---|
| `code = 'C5'` | Index Seek |
| `code LIKE 'C5%'` | Index Seek |
| `code = N'C5'` | Index Scan |
| `LEFT(code, 2) = 'C5'` | Index Scan |
| `code LIKE '%5'` | Index Scan |

A function over the column and an implicit conversion of the column's type prevent seeking. `N'...'` against `varchar` forced the **column** to be converted to `nvarchar`. Behaviour depends on the database collation; the result comes from the container's default settings. Watch the parameter types your application sends.

## Best practices

- A clustered key should be narrow, unique, unchanging and increasing: it is part of every nonclustered index.
- Check usage (`sys.dm_db_index_usage_stats`) and drop the unused.

## Sources

- [Create indexes with included columns](https://learn.microsoft.com/sql/relational-databases/indexes/create-indexes-with-included-columns?view=sql-server-ver16)
- [Create filtered indexes](https://learn.microsoft.com/sql/relational-databases/indexes/create-filtered-indexes?view=sql-server-ver16)

## Related materials

- [Performance and plans](../09-performance-plans/overview.en.md)
