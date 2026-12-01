---
title: "Data modeling and DDL: expert"
lang: en
track: mssql
kind: module
doc: expert
slug: 03-data-modeling-ddl
part: 1
tags: [mssql,ddl,data-types,constraints,clustered-index,identity]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Data modeling and DDL: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A table without a clustered index is a **heap**; a nonclustered index points to a heap row by its address, and in a clustered table by the clustering key value.

## Reference

| Element | Variants |
|---|---|
| constraints | `PRIMARY KEY`, `FOREIGN KEY`, `UNIQUE`, `CHECK`, `DEFAULT`, `NOT NULL` |
| foreign key actions | `NO ACTION` (default), `CASCADE`, `SET NULL`, `SET DEFAULT` |
| auto numbers | `IDENTITY(seed, step)`, `SEQUENCE` |
| temporary objects | `#temp`, `@table` |
| computed | `AS (expr) [PERSISTED]` |
| other | temporal tables (`SYSTEM_VERSIONING`), `rowversion`, schemas |

`NULL` passes a `CHECK`: only false is rejected.

```sql
CREATE TABLE chk (x int CHECK (x > 0));
INSERT INTO chk VALUES (NULL);
SELECT COUNT(*) AS null_passes_check FROM chk;
CREATE SEQUENCE seq START WITH 100 INCREMENT BY 10;
SELECT NEXT VALUE FOR seq AS first_value;
SELECT NEXT VALUE FOR seq AS second_value;
```

```text
null_passes_check
1

first_value
100

second_value
110
```

## Gotchas

### ALTER COLUMN without NOT NULL

```sql
CREATE TABLE a (price decimal(12,2) NOT NULL);
ALTER TABLE a ALTER COLUMN price decimal(14,2);
SELECT COLUMNPROPERTY(OBJECT_ID('a'), 'price', 'AllowsNull') AS allows_null;
```

```text
allows_null
1
```

The column silently became nullable. Always repeat `NOT NULL`.

### A table variable does not roll back

```sql
CREATE TABLE #tmp (x int);
INSERT INTO #tmp VALUES (1);
DECLARE @t TABLE (x int);
BEGIN TRAN;
INSERT INTO @t VALUES (1);
INSERT INTO #tmp VALUES (2);
ROLLBACK;
SELECT (SELECT COUNT(*) FROM @t) AS table_variable, (SELECT COUNT(*) FROM #tmp) AS temp_table;
```

```text
table_variable  temp_table
1               1
```

The insert into `@t` survived the rollback, the one into `#tmp` did not.

### Multiple cascade paths

```sql
CREATE TABLE m1 (id int PRIMARY KEY);
CREATE TABLE m2 (id int PRIMARY KEY, a int REFERENCES m1 ON DELETE CASCADE, b int REFERENCES m1 ON DELETE CASCADE);
```

```text
Msg 1785 ... Introducing FOREIGN KEY constraint ... may cause cycles or multiple cascade paths. ...
```

SQL Server forbids such schemas; make one action `NO ACTION` and handle it in code or a trigger.

### A DEFAULT blocks dropping a column

`DROP COLUMN` fails with `The object 'df_active' is dependent on column 'active'`: drop the constraint first.

## Trade-offs and alternatives

| Choice | Plus | Minus |
|---|---|---|
| `IDENTITY int` | narrow, increasing | reveals order, tied to the database |
| random `uniqueidentifier` | generated anywhere | wider, fragments the clustered index |
| `NEWSEQUENTIALID()` | less fragmentation | only as a default, predictable |
| `SEQUENCE` | shared across tables | a separate object |

## Interview questions

**1. Clustered versus nonclustered index?**

<details><summary>Answer</summary>

The clustered one defines row storage and there is only one; nonclustered are separate structures.

</details>

**2. Does a foreign key create an index?**

<details><summary>Answer</summary>

No.

</details>

**3. How many `NULL`s does `UNIQUE` allow?**

<details><summary>Answer</summary>

One.

</details>

**4. What is an untrusted constraint?**

<details><summary>Answer</summary>

One not verified for all rows; the optimizer does not rely on it.

</details>

**5. `#temp` versus `@table`?**

<details><summary>Answer</summary>

Different statistics, scope and rollback behaviour.

</details>

**6. Trick: does `ALTER COLUMN` change only the type?**

<details><summary>Answer</summary>

No: without `NOT NULL` the column becomes nullable.

</details>

**7. Can `CREATE TABLE` be rolled back?**

<details><summary>Answer</summary>

Yes, DDL is transactional.

</details>

## Cheat sheet

- Named constraints.
- `decimal` for money, `datetime2`/`datetimeoffset` for time.
- Index the foreign key yourself.
- `ALTER COLUMN ... NOT NULL`.

## Related materials

- [T-SQL queries](../02-tsql-queries/overview.en.md)

## Sources

- [ALTER TABLE](https://learn.microsoft.com/sql/t-sql/statements/alter-table-transact-sql?view=sql-server-ver16)
- [Clustered and nonclustered indexes](https://learn.microsoft.com/sql/relational-databases/indexes/clustered-and-nonclustered-indexes-described?view=sql-server-ver16)
- [table (variable)](https://learn.microsoft.com/sql/t-sql/data-types/table-transact-sql?view=sql-server-ver16)
- [CREATE SEQUENCE](https://learn.microsoft.com/sql/t-sql/statements/create-sequence-transact-sql?view=sql-server-ver16)
