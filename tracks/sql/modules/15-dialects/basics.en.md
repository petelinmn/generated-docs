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
updated: 2026-12-15
---

# SQL dialects: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** any basic modules of the track · **Time:** ~2 h

A single SQL standard (ISO/IEC 9075) exists, but every DBMS implements it partially and adds its own. The whole track uses PostgreSQL; this module compares it to the two other DBMSs that could be **run**: Microsoft SQL Server 2025 (T-SQL) and SQLite 3.50.4. Real output is given for both comparisons. For MySQL and Oracle there is a documentation summary marked as not verified by running.

Block order: the PostgreSQL query first, then SQL Server, then SQLite. SQL Server messages ran with `SET LANGUAGE us_english`, the server name in messages is replaced with `localhost`. SQL Server tables are temporary (`#t`), SQLite uses an in-memory database.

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

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: SQL Syntax and Functions](https://www.postgresql.org/docs/17/sql.html)
- [SQL Server (T-SQL) reference](https://learn.microsoft.com/en-us/sql/t-sql/language-reference)
- [SQLite: SQL as understood by SQLite](https://www.sqlite.org/lang.html)
- [SQLite: Datatypes in SQLite](https://www.sqlite.org/datatype3.html)
- [MySQL 8.4 Reference Manual: SQL Statements](https://dev.mysql.com/doc/refman/8.4/en/sql-statements.html)
- [ISO/IEC 9075 (SQL standard) — overview](https://www.iso.org/standard/76583.html)
