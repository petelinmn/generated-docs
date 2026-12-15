---
title: "SQL dialects: advanced"
lang: en
track: sql
kind: module
doc: advanced
slug: 15-dialects
part: 3
tags: [sql-dialects, portability, postgresql, sql-server, sqlite, mysql, t-sql, standard-sql, null-ordering, upsert]
versions: "PostgreSQL 17.5, SQL Server 2025 (17.0), SQLite 3.50.4, SQL:2023"
status: draft
updated: 2026-12-15
---

# SQL dialects: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Boolean type

PostgreSQL has a real `boolean`. SQL Server has no boolean type in a `SELECT` list: a comparison is not a value, `CASE`/`BIT` is needed. SQLite booleans are integers 0/1:

```sql
SELECT 1 = 1 AS b, true AND false AS c;
```

```text
 b | c
---+---
 t | f
(1 row)
```

```sql
SELECT 1 = 1 AS b;
```

```text
Msg 102, Level 15, State 1, Server localhost, Line 1
Incorrect syntax near '='.
```

```sql
SELECT 1 = 1 AS b, typeof(1 = 1) AS t;
```

```text
b t
- -------
1 integer
```

## Aliases in GROUP BY

PostgreSQL and SQLite allow an alias in `GROUP BY`; SQL Server does not (repeat the expression):

```sql
SELECT g % 2 AS parity, count(*) FROM generate_series(1,5) g GROUP BY parity ORDER BY parity;
```

```text
 parity | count
--------+-------
      0 |     2
      1 |     3
(2 rows)
```

```sql
SELECT n % 2 AS parity, count(*) AS c FROM (VALUES (1),(2),(3),(4),(5)) v(n) GROUP BY parity;
```

```text
Msg 207, Level 16, State 1, Server localhost, Line 1
Invalid column name 'parity'.
```

```sql
WITH v(n) AS (VALUES (1),(2),(3),(4),(5)) SELECT n % 2 AS parity, count(*) AS c FROM v GROUP BY parity ORDER BY parity;
```

```text
parity c
------ -
0      2
1      3
```

## String aggregation

```sql
SELECT string_agg(n::text, ',' ORDER BY n) FROM (VALUES (3),(1),(2)) v(n);
```

```text
 string_agg
------------
 1,2,3
(1 row)
```

```sql
SELECT STRING_AGG(CAST(n AS varchar(5)), ',') WITHIN GROUP (ORDER BY n) AS s FROM (VALUES (3),(1),(2)) v(n);
```

```text
s
--------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
1,2,3

(1 rows affected)
```

```sql
WITH v(n) AS (VALUES (3),(1),(2)) SELECT group_concat(n, ',') AS s FROM (SELECT n FROM v ORDER BY n);
```

```text
s
-----
1,2,3
```

`string_agg` (PostgreSQL), `STRING_AGG ... WITHIN GROUP` (SQL Server 2017+), `group_concat` (SQLite; element order is not guaranteed — we sorted in a subquery).

## Typing

PostgreSQL and SQL Server are strict: you cannot insert `'abc'` into `int`. SQLite uses **dynamic typing**: a column type is only an "affinity", the value is stored as is:

```sql
CREATE TEMP TABLE t (i int); INSERT INTO t VALUES ('abc');
```

```text
ERROR:  invalid input syntax for type integer: "abc"
LINE 1: INSERT INTO t VALUES ('abc');
                              ^
```

```sql
CREATE TABLE #t (i int); INSERT INTO #t VALUES ('abc');
```

```text
Msg 245, Level 16, State 1, Server localhost, Line 1
Conversion failed when converting the varchar value 'abc' to data type int.
```

```sql
CREATE TABLE t (i INTEGER); INSERT INTO t VALUES ('abc');
SELECT i, typeof(i) AS type FROM t;
```

```text
i   type
--- ----
abc text
```

This is a source of bugs that other DBMSs catch with the schema. SQLite's `STRICT` mode (3.37+) enables strict types for a table.

## NULL-safe comparison

```sql
SELECT 1 IS DISTINCT FROM NULL AS d1, NULL IS DISTINCT FROM NULL AS d2;
```

```text
 d1 | d2
----+----
 t  | f
(1 row)
```

```sql
SELECT CASE WHEN 1 IS DISTINCT FROM NULL THEN 1 ELSE 0 END AS d1, CASE WHEN NULL IS DISTINCT FROM NULL THEN 1 ELSE 0 END AS d2;
```

```text
d1          d2
----------- -----------
          1           0

(1 rows affected)
```

```sql
SELECT 1 IS NOT NULL AS d1, NULL IS NOT NULL AS d2, 1 IS NULL AS n1;
```

```text
d1 d2 n1
-- -- --
1  0  0
```

`IS DISTINCT FROM` exists in PostgreSQL and SQL Server 2022+; in SQLite the analog is `IS`/`IS NOT`. Note that in SQL Server a comparison result cannot be returned as a value without `CASE`.

## Auto-numbering and RETURNING

```sql
CREATE TEMP TABLE t (id int GENERATED ALWAYS AS IDENTITY, v text); INSERT INTO t (v) VALUES ('a'),('b') RETURNING id;
```

```text
 id
----
  1
  2
(2 rows)
```

```sql
CREATE TABLE #t (id int IDENTITY(1,1), v varchar(10)); INSERT INTO #t (v) OUTPUT inserted.id VALUES ('a'),('b');
```

```text
id
-----------
          1
          2

(2 rows affected)
```

```sql
CREATE TABLE t (id INTEGER PRIMARY KEY AUTOINCREMENT, v TEXT); INSERT INTO t (v) VALUES ('a'),('b') RETURNING id;
```

```text
id
--
1
2
```

PostgreSQL: `GENERATED ... AS IDENTITY` + `RETURNING`; SQL Server: `IDENTITY(1,1)` + `OUTPUT inserted.id`; SQLite: `INTEGER PRIMARY KEY AUTOINCREMENT` + `RETURNING` (3.35+).

## Upsert

```sql
CREATE TEMP TABLE kv (k text PRIMARY KEY, v int); INSERT INTO kv VALUES ('a',1); INSERT INTO kv VALUES ('a',5) ON CONFLICT (k) DO UPDATE SET v = EXCLUDED.v; SELECT * FROM kv;
```

```text
 k | v
---+---
 a | 5
(1 row)
```

```sql
CREATE TABLE #kv (k varchar(10) PRIMARY KEY, v int); INSERT INTO #kv VALUES ('a',1);
MERGE #kv AS t USING (VALUES ('a',5)) AS s(k,v) ON t.k = s.k WHEN MATCHED THEN UPDATE SET v = s.v WHEN NOT MATCHED THEN INSERT (k,v) VALUES (s.k, s.v);
SELECT * FROM #kv;
```

```text
(1 rows affected)

(1 rows affected)
k          v
---------- -----------
a                    5

(1 rows affected)
```

```sql
CREATE TABLE kv (k TEXT PRIMARY KEY, v INTEGER); INSERT INTO kv VALUES ('a',1); INSERT INTO kv VALUES ('a',5) ON CONFLICT (k) DO UPDATE SET v = excluded.v; SELECT * FROM kv;
```

```text
k v
- -
a 5
```

PostgreSQL and SQLite: `INSERT ... ON CONFLICT`; SQL Server: `MERGE` (with known pitfalls under concurrent insertion, see [module 05](../05-data-modification/expert.en.md)).

## Dates

```sql
SELECT date '2026-01-31' + 7 AS plus7, date_trunc('month', date '2026-03-15')::date AS m, (date '2026-03-01' - date '2026-01-01') AS days;
```

```text
   plus7    |     m      | days
------------+------------+------
 2026-02-07 | 2026-03-01 |   59
(1 row)
```

```sql
SELECT DATEADD(day, 7, CAST('2026-01-31' AS date)) AS plus7, DATETRUNC(month, CAST('2026-03-15' AS date)) AS m, DATEDIFF(day, '2026-01-01', '2026-03-01') AS days;
```

```text
plus7            m                days
---------------- ---------------- -----------
      2026-02-07       2026-03-01          59

(1 rows affected)
```

```sql
SELECT date('2026-01-31', '+7 day') AS plus7, date('2026-03-15', 'start of month') AS m, julianday('2026-03-01') - julianday('2026-01-01') AS days;
```

```text
plus7      m          days
---------- ---------- ----
2026-02-07 2026-03-01 59.0
```

In PostgreSQL date + number = date, `date_trunc`; in SQL Server `DATEADD`, `DATEDIFF`, `DATETRUNC` (2022+); SQLite has no date type — they are strings/numbers and the functions `date()`, `julianday()`.

## FULL JOIN and row generation

```sql
SELECT a.x, b.x FROM (VALUES (1),(2)) a(x) FULL JOIN (VALUES (2),(3)) b(x) ON a.x = b.x ORDER BY 1, 2;
```

```text
 x | x
---+---
 1 |
 2 | 2
   | 3
(3 rows)
```

```sql
SELECT a.x AS ax, b.x AS bx FROM (VALUES (1),(2)) a(x) FULL JOIN (VALUES (2),(3)) b(x) ON a.x = b.x ORDER BY 1, 2;
```

```text
ax          bx
----------- -----------
       NULL           3
          1        NULL
          2           2

(3 rows affected)
```

```sql
WITH a(x) AS (VALUES (1),(2)), b(x) AS (VALUES (2),(3)) SELECT a.x AS ax, b.x AS bx FROM a FULL JOIN b ON a.x = b.x ORDER BY 1, 2;
```

```text
ax   bx
---- ----
NULL 3
1    NULL
2    2
```

```sql
SELECT g FROM generate_series(1,3) g;
```

```text
 g
---
 1
 2
 3
(3 rows)
```

```sql
SELECT value FROM GENERATE_SERIES(1,3);
```

```text
value
-----------
          1
          2
          3

(3 rows affected)
```

```sql
WITH RECURSIVE g(n) AS (SELECT 1 UNION ALL SELECT n+1 FROM g WHERE n < 3) SELECT n FROM g;
```

```text
n
-
1
2
3
```

`FULL JOIN` in SQLite — since 3.39. `GENERATE_SERIES` in SQL Server — since 2022; SQLite uses a recursive CTE.

## DDL and transactions

DDL in PostgreSQL and SQLite rolls back with the transaction (verified); in SQL Server too:

```sql
BEGIN; CREATE TABLE tx (a int); ROLLBACK; SELECT to_regclass('tx') IS NULL AS gone;
```

```text
 gone
------
 t
(1 row)
```

```sql
BEGIN TRAN; CREATE TABLE #tx (a int); ROLLBACK; SELECT CASE WHEN OBJECT_ID('tempdb..#tx') IS NULL THEN 1 ELSE 0 END AS gone;
```

```text
gone
-----------
          1

(1 rows affected)
```

```sql
BEGIN; CREATE TABLE tx (a int); ROLLBACK;
SELECT count(*) AS tables_left FROM sqlite_master WHERE name = 'tx';
```

```text
tables_left
-----------
0
```

## Identifier quoting

The SQL standard is double quotes. SQL Server additionally allows `[square brackets]`; SQLite — brackets and backticks (for MySQL compatibility):

```sql
SELECT 1 AS "My Col";
```

```text
 My Col
--------
      1
(1 row)
```

```sql
SELECT 1 AS [My Col], 2 AS "Other Col";
```

```text
My Col      Other Col
----------- -----------
          1           2

(1 rows affected)
```

```sql
SELECT 1 AS "My Col", 2 AS [Other Col], 3 AS `Third`;
```

```text
My Col Other Col Third
------ --------- -----
1      2         3
```

## MySQL and Oracle (from documentation)

> ⚠️ Verify: MySQL and Oracle were not run; the information below comes from the MySQL 8.4 and Oracle Database documentation and may depend on version and settings (`sql_mode` in MySQL).

| Topic | PostgreSQL | MySQL | Oracle |
|---|---|---|---|
| Pagination | `LIMIT/OFFSET`, `FETCH FIRST` | `LIMIT n OFFSET m` | `FETCH FIRST n ROWS ONLY` (12c+) |
| Concatenation | `\|\|` | `CONCAT()` (by default `\|\|` is logical OR) | `\|\|` |
| Identifier quotes | `"x"` | `` `x` `` | `"x"` |
| Auto-numbering | `IDENTITY` | `AUTO_INCREMENT` | `IDENTITY` (12c+) / sequences |
| Upsert | `ON CONFLICT` | `ON DUPLICATE KEY UPDATE` | `MERGE` |
| `FROM`-less select | allowed | allowed | needs `DUAL` (23ai allows) |
| Empty string | differs from `NULL` | differs from `NULL` | **equals `NULL`** |
| DDL in a transaction | rolls back | implicit commit | implicit commit |
| `FULL JOIN` | yes | no | yes |
| Boolean type | `boolean` | `TINYINT(1)` / `BOOLEAN` | none in SQL queries (23ai has it) |

## Portable SQL

To make queries portable between DBMSs:

- write standard constructs: `COALESCE`, `CASE`, `CAST`, `FETCH FIRST`, `JOIN ... ON`, `WITH`;
- do not rely on `NULL` order and comparison case: set explicitly (`COLLATE`, `COALESCE`, `CASE`);
- isolate dialect parts (dates, concatenation, upsert) in one layer — a repository, a view or an ORM ([module 16](../16-sql-in-applications/basics.en.md));
- test on the target DBMS: neither emulation nor SQLite instead of PostgreSQL guarantees identical behavior.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: SQL Syntax and Functions](https://www.postgresql.org/docs/17/sql.html)
- [SQL Server (T-SQL) reference](https://learn.microsoft.com/en-us/sql/t-sql/language-reference)
- [SQLite: SQL as understood by SQLite](https://www.sqlite.org/lang.html)
- [SQLite: Datatypes in SQLite](https://www.sqlite.org/datatype3.html)
- [MySQL 8.4 Reference Manual: SQL Statements](https://dev.mysql.com/doc/refman/8.4/en/sql-statements.html)
- [ISO/IEC 9075 (SQL standard) — overview](https://www.iso.org/standard/76583.html)
