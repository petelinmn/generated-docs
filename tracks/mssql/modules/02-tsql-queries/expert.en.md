---
title: "T-SQL queries: expert"
lang: en
track: mssql
kind: module
doc: expert
slug: 02-tsql-queries
part: 1
tags: [mssql,t-sql,select,aggregates,window-functions,pagination]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# T-SQL queries: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

The logical processing order: `FROM` → `WHERE` → `GROUP BY` → `HAVING` → `SELECT` → `DISTINCT` → `ORDER BY` → `TOP`/`OFFSET`. Physically the optimizer picks another order with the same result.

## Reference

| Construct | Purpose |
|---|---|
| `TOP (n) [PERCENT] [WITH TIES]` | limit |
| `OFFSET m ROWS FETCH NEXT n ROWS ONLY` | paging |
| `DISTINCT` | unique rows |
| `GROUP BY ROLLUP / CUBE / GROUPING SETS` | subtotals |
| `OVER (PARTITION BY ... ORDER BY ... ROWS/RANGE ...)` | windows |
| `ROW_NUMBER`, `RANK`, `DENSE_RANK`, `NTILE`, `LAG`, `LEAD`, `FIRST_VALUE` | window functions |
| `CASE`, `IIF`, `CHOOSE` | conditionals |
| `COALESCE`, `ISNULL`, `NULLIF` | `NULL` handling |
| `CONCAT`, `CONCAT_WS`, `STRING_AGG`, `STRING_SPLIT`, `TRIM` | strings |
| `CAST`, `CONVERT`, `TRY_CAST`, `TRY_CONVERT` | conversion |
| `EXISTS`, `IN`, `ANY`, `ALL` | subqueries |
| `CROSS APPLY`, `OUTER APPLY` | a subquery per row |
| `PIVOT`, `UNPIVOT` | rotation |

With `ORDER BY`, the default window frame is `RANGE BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW`: rows with equal keys are counted together.

## Subtotals

```sql
SELECT status, SUM(total) AS t FROM orders GROUP BY ROLLUP (status) ORDER BY status;
```

```text
status    t
NULL      190.00
canceled  70.00
new       40.00
paid      80.00
```

The `NULL` row is the grand total; `GROUPING(status)` tells it from a real `NULL`.

## Gotchas

### ISNULL truncates, COALESCE does not

```sql
SELECT ISNULL(CAST(NULL AS varchar(2)), 'long text') AS isnull_result,
       COALESCE(CAST(NULL AS varchar(2)), 'long text') AS coalesce_result;
```

```text
isnull_result  coalesce_result
lo             long text
```

`ISNULL` takes the type of the first argument.

### Plus and CONCAT

```sql
SELECT 'a' + NULL AS plus_result, CONCAT('a', NULL, 'b') AS concat_result;
SELECT 5 / 2 AS int_division, 5 / 2.0 AS decimal_division;
```

```text
plus_result  concat_result
NULL         ab

int_division  decimal_division
2             2.500000
```

### An alias in WHERE

```sql
SELECT total * 2 AS dbl FROM orders WHERE dbl > 50;
```

```text
Msg 207, Level 16, State 1
Invalid column name 'dbl'.
```

## Trade-offs and alternatives

A CTE helps readability but is not materialization: referenced several times it may run again; choose a temporary table then.

## Interview questions

**1. `WHERE` versus `HAVING`?**

<details><summary>Answer</summary>

Filtering rows before grouping versus filtering groups.

</details>

**2. `RANK` versus `DENSE_RANK`?**

<details><summary>Answer</summary>

After ties `RANK` skips numbers, `DENSE_RANK` does not.

</details>

**3. Why did `NOT IN` return nothing?**

<details><summary>Answer</summary>

The list contains a `NULL`.

</details>

**4. `ISNULL` versus `COALESCE`?**

<details><summary>Answer</summary>

`COALESCE` is standard, takes many arguments and types by precedence; `ISNULL` uses the first argument's type.

</details>

**5. What is wrong with `OFFSET` on far pages?**

<details><summary>Answer</summary>

Skipped rows are still read.

</details>

**6. What is `CROSS APPLY`?**

<details><summary>Answer</summary>

It evaluates a table expression for each left row.

</details>

**7. Trick: does a CTE guarantee single evaluation?**

<details><summary>Answer</summary>

No.

</details>

## Cheat sheet

- `TOP (n) ... ORDER BY`; `OFFSET ... FETCH`.
- Windows: `OVER (PARTITION BY ... ORDER BY ...)`.
- `NOT EXISTS` instead of `NOT IN` with `NULL`.

## Related materials

- [Data modeling and DDL](../03-data-modeling-ddl/overview.en.md)

## Sources

- [SELECT: logical processing order](https://learn.microsoft.com/sql/t-sql/queries/select-transact-sql?view=sql-server-ver16)
- [GROUP BY](https://learn.microsoft.com/sql/t-sql/queries/select-group-by-transact-sql?view=sql-server-ver16)
- [ISNULL](https://learn.microsoft.com/sql/t-sql/functions/isnull-transact-sql?view=sql-server-ver16)
