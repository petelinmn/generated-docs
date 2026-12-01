---
title: "Procedures, functions and triggers: expert"
lang: en
track: mssql
kind: module
doc: expert
slug: 07-programmability
part: 2
tags: [mssql,stored-procedure,function,trigger,error-handling,sql-injection]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Procedures, functions and triggers: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

On first execution a procedure is compiled and the plan is cached, taking that call's parameter values into account (parameter sniffing, see [module 09](../09-performance-plans/overview.en.md)).

Scalar functions used to run row by row. From compatibility level 150 many are inlined into the query. The flag is `sys.sql_modules.is_inlineable`.

## Temporary tables and table variables

| | `#temp` | `@table` |
|---|---|---|
| lives in | `tempdb` | `tempdb` |
| column statistics | yes | no |
| affected by `ROLLBACK` | yes | **no** |
| visibility | session and nested calls | batch, procedure |

```sql
DECLARE @t TABLE (x int);
BEGIN TRAN;
INSERT @t VALUES (1);
CREATE TABLE #t (x int); INSERT #t VALUES (1);
SAVE TRAN s;
INSERT @t VALUES (2); INSERT #t VALUES (2);
ROLLBACK TRAN s;
COMMIT;
SELECT COUNT(*) FROM @t;   -- 2
SELECT COUNT(*) FROM #t;   -- 1
```

## Gotchas

### OUTPUT without INTO and triggers

If the table has an enabled trigger, `UPDATE ... OUTPUT` without `INTO` raises error **334**. Among other things this breaks some applications after a trigger is added.

### Deferred name resolution

A procedure reading a non-existent table is created without error; the error appears at execution.

### A trigger over several rows

`DECLARE @id int = (SELECT id FROM inserted)` breaks on a bulk change.

## Trigger kinds

| Type | When |
|---|---|
| `AFTER` | after the table change |
| `INSTEAD OF` | instead of the operation, also on a view |
| DDL | on `CREATE`, `ALTER`, `DROP` |
| logon | on login |

## Trade-offs

| Logic in the database | Logic in the application |
|---|---|
| fewer round trips, permissions on procedures | easier to version and test |
| the same rules for every client | scales with the application |

Triggers hide behaviour; consider constraints and explicit code first.

## Interview questions

**1. Procedure versus function?**

<details><summary>Answer</summary>

A function is used inside a query and is limited in side effects; a procedure is called with `EXEC` and may change data.

</details>

**2. How many times does a trigger fire when 100 rows are updated?**

<details><summary>Answer</summary>

Once.

</details>

**3. What is in `inserted` and `deleted`?**

<details><summary>Answer</summary>

The new and old row versions.

</details>

**4. `#temp` or `@table`?**

<details><summary>Answer</summary>

For large sets usually `#temp`: it has statistics.

</details>

**5. Trick: is a table variable rolled back?**

<details><summary>Answer</summary>

No.

</details>

**6. How do you prevent injection in dynamic SQL?**

<details><summary>Answer</summary>

`sp_executesql` parameters and `QUOTENAME` for names.

</details>

**7. Why is `SCOPE_IDENTITY` better than `@@IDENTITY`?**

<details><summary>Answer</summary>

`@@IDENTITY` may return a value created by a trigger.

</details>

**8. What is an inline TVF and why is it good?**

<details><summary>Answer</summary>

A single `SELECT` the optimizer expands into the query.

</details>

**9. Why `SET NOCOUNT ON`?**

<details><summary>Answer</summary>

It removes row-count messages.

</details>

**10. How do you pass a list of ids?**

<details><summary>Answer</summary>

A table-valued parameter.

</details>

## Cheat sheet

- Inline TVF rather than multi-statement.
- Set-based triggers.
- Dynamic SQL only with parameters.
- `THROW` in `CATCH` keeps the original error.

## Sources

- [Scalar UDF inlining](https://learn.microsoft.com/sql/relational-databases/user-defined-functions/scalar-udf-inlining?view=sql-server-ver16)
- [table variables](https://learn.microsoft.com/sql/t-sql/data-types/table-transact-sql?view=sql-server-ver16)
- [OUTPUT clause](https://learn.microsoft.com/sql/t-sql/queries/output-clause-transact-sql?view=sql-server-ver16)

## Related materials

- [Performance](../09-performance-plans/overview.en.md)
