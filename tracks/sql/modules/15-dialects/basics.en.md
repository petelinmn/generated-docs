---
title: "SQL dialects: basics"
lang: en
track: sql
kind: module
doc: basics
slug: 15-dialects
part: 3
tags: [sql-dialects, portability, postgresql, sql-server, sqlite, mysql, t-sql, standard-sql, null-ordering, upsert]
versions: "PostgreSQL 17.5, SQL Server 2025 (17.0), SQLite 3.50.4, SQL:2023"
status: draft
updated: 2026-12-24
---

# SQL dialects: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** any basic modules of the track · **Time:** ~2 h

## What this module is about

The whole track is written on PostgreSQL but other DBMSs are met at work and an application is often written on SQLite first and then moved. By the end of the module the reader can:

- tell the SQL standard from a dialect and find non-portable places in a query;
- translate pagination, string concatenation, `NULL` ordering and division between PostgreSQL, SQL Server and SQLite;
- avoid traps where the same query gives different results.

## The model: a language and its dialects

The **SQL standard** (ISO/IEC 9075) is like a literary language and a **dialect** is like a local speech: the core is shared (`SELECT`, `JOIN`, `GROUP BY`) but every DBMS implements the standard partially and adds its own features. The differences fall into three kinds: **syntax** (`LIMIT` or `TOP`), **semantics** (how strings are compared and where `NULL` goes in a sort) and **types and functions** (a boolean type, work with dates). The first differences usually show at once as an error and the second quietly change the result.

```mermaid
flowchart TB
  S["SQL standard (shared core)"] --> P["PostgreSQL"]
  S --> M["SQL Server (T-SQL)"]
  S --> L["SQLite"]
  S --> O["MySQL / Oracle"]
```

## Preparation

The comparison is between PostgreSQL 17 (the main DBMS of the track), Microsoft SQL Server 2025 and SQLite 3.50.4. Real results of runs are given for PostgreSQL and SQLite; SQLite is run from Python (`import sqlite3`, an in-memory database). The SQL Server tables in the sections are temporary (`#t`) and the server name in messages is replaced with `localhost`. For MySQL and Oracle only a summary from the documentation is given, marked as not verified by running.

## Versions

```sql
SELECT version();
```

```text
                                 version
-------------------------------------------------------------------------
 PostgreSQL 17.5 on x86_64-windows, compiled by msvc-19.43.34808, 64-bit
(1 row)
```

```sql
SELECT @@VERSION AS v;
```

```text
v
------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
Microsoft SQL Server 2025 (RTM) - 17.0.1000.7 (X64)
	Oct 21 2025 12:05:57
	Copyright (C) 2025 Microsoft Corporation
	Standard Developer Edition (64-bit) on Windows 10 Pro 10.0 <X64> (Build 26300: ) (Hypervisor)

(1 rows affected)
```

```sql
SELECT sqlite_version() AS v;
```

```text
v
------
3.50.4
```

## Pagination

PostgreSQL and SQLite use `LIMIT ... OFFSET`:

```sql
SELECT g FROM generate_series(1,5) g ORDER BY g LIMIT 2 OFFSET 1;
```

```text
 g
---
 2
 3
(2 rows)
```

```sql
WITH v(n) AS (VALUES (1),(2),(3),(4),(5)) SELECT n FROM v ORDER BY n LIMIT 2 OFFSET 1;
```

```text
n
-
2
3
```

SQL Server has no `LIMIT`: it uses `TOP`:

```sql
SELECT TOP 2 n FROM (VALUES (1),(2),(3),(4),(5)) v(n) ORDER BY n;
```

```text
n
-----------
          1
          2

(2 rows affected)
```

or the standard `OFFSET ... FETCH` (needs `ORDER BY`):

```sql
SELECT n FROM (VALUES (1),(2),(3),(4),(5)) v(n) ORDER BY n OFFSET 1 ROWS FETCH NEXT 2 ROWS ONLY;
```

```text
n
-----------
          2
          3

(2 rows affected)
```

`LIMIT` in SQL Server is a syntax error, and so is `OFFSET` without `ORDER BY`:

```sql
SELECT n FROM (VALUES (1),(2),(3)) v(n) ORDER BY n LIMIT 2;
```

```text
Msg 102, Level 15, State 1, Server localhost, Line 1
Incorrect syntax near 'LIMIT'.
```

```sql
SELECT n FROM (VALUES (1),(2),(3)) v(n) OFFSET 1 ROWS FETCH NEXT 2 ROWS ONLY;
```

```text
Msg 102, Level 15, State 1, Server localhost, Line 1
Incorrect syntax near 'OFFSET'.
Msg 153, Level 15, State 2, Server localhost, Line 1
Invalid usage of the option NEXT in the FETCH statement.
```

The standard `FETCH FIRST n ROWS ONLY` works in PostgreSQL ([module 02](../02-select/basics.en.md)) and SQL Server.

## Concatenation and NULL

PostgreSQL and SQLite use the `||` operator, SQL Server uses `+`. Concatenation with `NULL` gives `NULL`, while the `concat` function (PostgreSQL, SQL Server) skips `NULL`:

```sql
SELECT 'a' || 'b' AS c1, 'a' || NULL AS c2, concat('a', NULL, 'b') AS c3;
```

```text
 c1 | c2 | c3
----+----+----
 ab |    | ab
(1 row)
```

```sql
SELECT 'a' + 'b' AS c1, 'a' + CAST(NULL AS varchar(10)) AS c2, CONCAT('a', NULL, 'b') AS c3;
```

```text
c1 c2          c3
-- ----------- --
ab NULL        ab

(1 rows affected)
```

```sql
SELECT 'a' || 'b' AS c1, 'a' || NULL AS c2, 'a' || coalesce(NULL,'') || 'b' AS c3;
```

```text
c1 c2   c3
-- ---- --
ab NULL ab
```

## Division

Integer division `7/2` gives 3 everywhere; decimals appear when at least one operand is non-integer:

```sql
SELECT 7/2 AS i, 7/2.0 AS d, 7.0/2 AS d2;
```

```text
 i |         d          |         d2
---+--------------------+--------------------
 3 | 3.5000000000000000 | 3.5000000000000000
(1 row)
```

```sql
SELECT 7/2 AS i, 7/2.0 AS d, 7.0/2 AS d2;
```

```text
i           d          d2
----------- ---------- ---------
          3   3.500000  3.500000

(1 rows affected)
```

```sql
SELECT 7/2 AS i, 7/2.0 AS d, 7.0/2 AS d2;
```

```text
i d   d2
- --- ---
3 3.5 3.5
```

Division by zero: PostgreSQL and SQL Server raise an error, SQLite silently returns `NULL`:

```sql
SELECT 1/0;
```

```text
ERROR:  division by zero
```

```sql
SELECT 1/0;
```

```text
Msg 8134, Level 16, State 1, Server localhost, Line 1
Divide by zero error encountered.
```

```sql
SELECT 1/0 AS r;
```

```text
r
----
NULL
```

## NULL ordering

In PostgreSQL `NULL` is considered **greater** than any value (last in `ORDER BY ... ASC`), in SQL Server and SQLite it is **smaller** (first). Explicit `NULLS FIRST`/`NULLS LAST` exists in PostgreSQL and SQLite; SQL Server lacks it.

```sql
SELECT v FROM (VALUES (2),(NULL),(1)) t(v) ORDER BY v;
```

```text
 v
---
 1
 2

(3 rows)
```

```sql
SELECT v FROM (VALUES (2),(NULL),(1)) t(v) ORDER BY v;
```

```text
v
-----------
       NULL
          1
          2

(3 rows affected)
```

```sql
WITH t(v) AS (VALUES (2),(NULL),(1)) SELECT v FROM t ORDER BY v;
```

```text
v
----
NULL
1
2
```

## Case and spaces in comparisons

The result of `'a' = 'A'` depends on the collation. A SQL Server server with default settings compares case-insensitively and ignores trailing spaces; PostgreSQL and SQLite distinguish case and spaces:

```sql
SELECT 'a' = 'A' AS eq, 'a ' = 'a' AS pad;
```

```text
 eq | pad
----+-----
 f  | f
(1 row)
```

```sql
SELECT CASE WHEN 'a' = 'A' THEN 'true' ELSE 'false' END AS eq, CASE WHEN 'a ' = 'a' THEN 'true' ELSE 'false' END AS pad;
```

```text
eq   pad
---- ----
true true

(1 rows affected)
```

```sql
SELECT 'a' = 'A' AS eq, 'a ' = 'a' AS pad;
```

```text
eq pad
-- ---
0  0
```

> For SQL Server the result depends on the server/database collation: a server with default settings was used here.

## A scenario: one task in two dialects

A warehouse with automatic numbers, update on conflict, type checking, string aggregation and month arithmetic. The task is solved in PostgreSQL 17 (`psql`) and SQLite 3.50.4; the SQLite results are printed by a Python script (the `sqlite3` module) as “columns|values”.

### PostgreSQL

```text
-- 1. Auto-numbered keys and upsert
CREATE TABLE stock (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, item text UNIQUE NOT NULL, qty int NOT NULL);
CREATE TABLE
INSERT INTO stock (item, qty) VALUES ('pen', 10), ('book', 5);
INSERT 0 2
INSERT INTO stock (item, qty) VALUES ('pen', 3) ON CONFLICT (item) DO UPDATE SET qty = stock.qty + EXCLUDED.qty;
INSERT 0 1
SELECT id, item, qty FROM stock ORDER BY id;
 id | item | qty 
----+------+-----
  1 | pen  |  13
  2 | book |   5
(2 rows)

-- 2. A strict type check
INSERT INTO stock (item, qty) VALUES ('lamp', 'many');
ERROR:  invalid input syntax for type integer: "many"
LINE 1: INSERT INTO stock (item, qty) VALUES ('lamp', 'many');
                                                      ^
-- 3. String aggregation
SELECT string_agg(item, ', ' ORDER BY item) AS items FROM stock;
   items   
-----------
 book, pen
(1 row)

-- 4. Month arithmetic at the end of a month
SELECT DATE '2026-01-31' + INTERVAL '1 month' AS next_month, DATE '2026-01-31' + 7 AS plus_week;
     next_month      | plus_week  
---------------------+------------
 2026-02-28 00:00:00 | 2026-02-07
(1 row)
```

### SQLite

```text
sqlite> CREATE TABLE stock (id INTEGER PRIMARY KEY AUTOINCREMENT, item TEXT UNIQUE NOT NULL, qty INTEGER NOT NULL);
sqlite> INSERT INTO stock (item, qty) VALUES ('pen', 10), ('book', 5);
sqlite> INSERT INTO stock (item, qty) VALUES ('pen', 3) ON CONFLICT (item) DO UPDATE SET qty = qty + excluded.qty;
sqlite> SELECT id, item, qty FROM stock ORDER BY id;
id|item|qty
1|pen|13
2|book|5
sqlite> INSERT INTO stock (item, qty) VALUES ('lamp', 'many');
sqlite> SELECT id, item, qty, typeof(qty) AS t FROM stock WHERE item = 'lamp';
id|item|qty|t
4|lamp|many|text
sqlite> SELECT group_concat(item, ', ') AS items FROM (SELECT item FROM stock ORDER BY item);
items
book, lamp, pen
sqlite> SELECT date('2026-01-31', '+1 month') AS next_month, date('2026-01-31', '+7 days') AS plus_week;
next_month|plus_week
2026-03-03|2026-02-07
```

### Walkthrough

- Keys and upsert: PostgreSQL uses `GENERATED ALWAYS AS IDENTITY` and `ON CONFLICT ... DO UPDATE SET qty = stock.qty + EXCLUDED.qty`; SQLite uses `INTEGER PRIMARY KEY AUTOINCREMENT` and `qty = qty + excluded.qty`. The result is the same: `pen` became 13. In SQLite `lamp` has the number 4 and not 3: the attempted insert of `pen` used up the value 3.
- Types: PostgreSQL rejected `'many'` for an `integer` column. SQLite accepted the string into an `INTEGER` column and stored it as `text`: this follows from the “flexible” typing of SQLite (type affinity); strict tables are switched on separately (`STRICT`).
- String aggregation: `string_agg(item, ', ' ORDER BY item)` in PostgreSQL and `group_concat(item, ', ')` in SQLite; the order in SQLite is set by a subquery with `ORDER BY` but the standard does not guarantee it. SQLite already holds `lamp`, so its list is longer.
- Months: PostgreSQL rounds `January 31 + 1 month` to the last day of February (`2026-02-28`) while SQLite normalizes the non-existent date `2026-02-31` into `2026-03-03`. Expressions that look alike give different dates.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| the application works with one DBMS | its dialect and extensions in full | forced “portability” |
| a DBMS change is possible in the future | standard constructs, an ORM, tests on the target DBMS | dozens of non-standard functions in SQL |
| a prototype, tests without a server | SQLite | SQLite in tests as a replacement for PostgreSQL: behaviour differs |
| pagination | `FETCH FIRST n ROWS ONLY` (standard) | `LIMIT` or `TOP` if portability is needed |
| concatenation with `NULL` | `concat` or `coalesce` | `||` / `+` without protection from `NULL` |
| sorting with `NULL` | explicit `NULLS FIRST/LAST` (PostgreSQL, SQLite) | relying on the default order |
| type strictness | PostgreSQL or SQLite `STRICT` | ordinary SQLite tables |

Comparison with analogues: A table of the main differences (PostgreSQL, SQL Server and SQLite are verified by runs in the sections and the scenario; MySQL and Oracle by the documentation):

| Feature | PostgreSQL | SQL Server | SQLite | MySQL / Oracle |
|---|---|---|---|---|
| first N rows | `LIMIT`, `FETCH FIRST` | `TOP`, `OFFSET … FETCH` | `LIMIT` | MySQL: `LIMIT`; Oracle: `FETCH FIRST` ⚠️ |
| string concatenation | `\|\|`, `concat` | `+`, `CONCAT` | `\|\|` | MySQL: `CONCAT`; Oracle: `\|\|` ⚠️ |
| `NULL` in `ORDER BY ASC` | last | first | first | MySQL: first; Oracle: last ⚠️ |
| `1/0` | error | error | `NULL` | MySQL: `NULL` ⚠️ |
| case in `=` | distinguishes | does not by default | distinguishes | MySQL: does not by default ⚠️ |

> ⚠️ Verify: the cells for MySQL and Oracle are written from the documentation and are not verified by running.

More about individual DBMSs is in the tracks [PostgreSQL](../../../postgresql/overview.en.md), [SQL Server](../../../mssql/overview.en.md) and [Oracle](../../../oracle/overview.en.md). The query dialect of document databases is quite different, see [MongoDB](../../../mongodb/overview.en.md).

## Try it yourself

1. How do you get the first 5 rows in SQL Server and in PostgreSQL?
2. Why does `'a' || NULL` give `NULL` in PostgreSQL while `concat('a', NULL)` gives `a`?
3. What does replacing PostgreSQL with SQLite in application tests lead to?

<details>
<summary>Answers</summary>

1. SQL Server: `SELECT TOP 5 ...` or `OFFSET 0 ROWS FETCH NEXT 5 ROWS ONLY` (needs `ORDER BY`); PostgreSQL: `LIMIT 5` or `FETCH FIRST 5 ROWS ONLY` (section “Pagination”).
2. The operator `||` returns `NULL` with any `NULL` operand and the function `concat` skips `NULL` (section “Concatenation and NULL”).
3. The behaviour diverges: SQLite stores a string in an `INTEGER` column without an error and counts months differently; tests can pass where PostgreSQL would reject the data (scenario).

</details>

## Summary

- The SQL core is shared and the differences are in syntax, semantics and types.
- `LIMIT`, `TOP` and `FETCH FIRST` solve one task; of them only the standard `FETCH FIRST` is portable.
- Queries that look alike diverge on `NULL`: concatenation, sort order, division by zero.
- SQLite is loosely typed by default and PostgreSQL strictly.
- Test on the DBMS that runs in production.

**Next:** the question remains how all this is called from a program: connection, parameters and protection from injection are in [module 16](../16-sql-in-applications/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: SQL Syntax and Functions](https://www.postgresql.org/docs/17/sql.html)
- [SQL Server (T-SQL) reference](https://learn.microsoft.com/en-us/sql/t-sql/language-reference)
- [SQLite: SQL as understood by SQLite](https://www.sqlite.org/lang.html)
- [SQLite: Datatypes in SQLite](https://www.sqlite.org/datatype3.html)
- [MySQL 8.4 Reference Manual: SQL Statements](https://dev.mysql.com/doc/refman/8.4/en/sql-statements.html)
- [ISO/IEC 9075 (SQL standard) — overview](https://www.iso.org/standard/76583.html)
