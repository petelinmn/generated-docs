---
title: "SQL dialects: expert"
lang: en
track: sql
kind: module
doc: expert
slug: 15-dialects
part: 3
tags: [sql-dialects, portability, postgresql, sql-server, sqlite, mysql, t-sql, standard-sql, null-ordering, upsert]
versions: "PostgreSQL 17.5, SQL Server 2025 (17.0), SQLite 3.50.4, SQL:2023"
status: draft
updated: 2026-12-15
---

# SQL dialects: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Standard and conformance.** ISO/IEC 9075 consists of parts (the core SQL/Foundation, SQL/JSON, SQL/PGQ and others) and "features" with identifiers (e.g. T611 — window functions). DBMSs claim conformance to a subset; the PostgreSQL docs list supported and unsupported features in Appendix D. No one has full conformance.

**Why dialects diverge.** Historically: SQL Server and Sybase (T-SQL) developed a procedural language and `TOP`; Oracle — `ROWNUM`, `DUAL`, empty strings as `NULL`; MySQL — lax modes and implicit conversions; SQLite — an embedded library with dynamic types. The standard forms (`FETCH FIRST`, `COALESCE`, `MERGE`, windows, CTEs) were added later by almost everyone.

**Collation.** Collation rules define case, diacritics and character order; they determine the result of `=`, `ORDER BY`, `UNIQUE`. Collation differences between DBMSs and library versions (glibc/ICU) are a frequent cause of "broken" indexes after a move.

**Strictness modes.** MySQL is controlled by `sql_mode` (e.g. `ONLY_FULL_GROUP_BY`, `STRICT_TRANS_TABLES`, `PIPES_AS_CONCAT`) — the same query behaves differently in different configurations. PostgreSQL and SQL Server are strict by default; SQLite is not until `STRICT` is enabled.

**Migration.** A practical approach: isolate dialect parts, cover critical queries with tests on the target DBMS, compare plans and performance, check collation and sorting, as well as `NULL` and date handling (time zones!).

## Reference

| Feature | PostgreSQL 17 | SQL Server 2025 | SQLite 3.50 |
|---|---|---|---|
| Pagination | `LIMIT/OFFSET`, `FETCH FIRST` | `TOP`, `OFFSET…FETCH` | `LIMIT/OFFSET` |
| Concatenation | `\|\|`, `concat` | `+`, `CONCAT` | `\|\|` |
| `NULL` order (ASC) | last | first | first |
| `NULLS FIRST/LAST` | yes | no | yes |
| Division by 0 | error | error | `NULL` |
| Case in `=` | distinguishes | does not (default) | distinguishes |
| Boolean type | `boolean` | none (`bit`) | 0/1 |
| Alias in `GROUP BY` | yes | no | yes |
| `STRING_AGG` | `string_agg` | `STRING_AGG … WITHIN GROUP` | `group_concat` |
| Typing | strict | strict | dynamic |
| `IS DISTINCT FROM` | yes | yes (2022+) | `IS` / `IS NOT` |
| Auto-numbering | `IDENTITY` | `IDENTITY(1,1)` | `AUTOINCREMENT` |
| `RETURNING` | yes | `OUTPUT` | yes (3.35+) |
| Upsert | `ON CONFLICT`, `MERGE` | `MERGE` | `ON CONFLICT` |
| `FULL JOIN` | yes | yes | yes (3.39+) |
| `generate_series` | yes | yes (2022+) | no (CTE) |
| Transactional DDL | yes | yes | yes |

## Gotchas

### Gotcha 1. `NULL` and sorting

`ORDER BY v` placed `NULL` last in PostgreSQL and first in SQL Server (verified); pagination by such a column gives different pages.

### Gotcha 2. SQLite and `1/0`

SQLite returned `NULL` instead of an error (verified): a hidden data error.

### Gotcha 3. `'a' = 'A'` in SQL Server

True with the default collation (verified); `UNIQUE` will not tell `a` from `A` either.

### Gotcha 4. Trailing spaces

In SQL Server `'a ' = 'a'` is true (verified), in PostgreSQL for `text` it is false.

### Gotcha 5. SQLite accepts any value

`'abc'` in an `INTEGER` column was stored as `text` (verified).

### Gotcha 6. `+` for strings with `NULL`

In SQL Server `'a' + NULL` is `NULL`, while `CONCAT` skips it (verified).

### Gotcha 7. Alias in `GROUP BY` in SQL Server

Error "Invalid column name" (verified): repeat the expression.

## Code review checklist

- [ ] Dialect constructs (dates, concatenation, upsert) are collected in one layer.
- [ ] `NULL` order and collation are explicit where the result depends on them.
- [ ] Tests run on the same DBMS as production (or in a container with it).
- [ ] No "universal" wrappers hide DBMS features without need.
- [ ] Nonstandard constructs are documented (a comment or a migration guide).
- [ ] For SQLite in tests `STRICT`/type checks are enabled or SQLite does not stand in for the target DBMS.

## Interview questions

**1. How to paginate in SQL Server?**

<details><summary>Answer</summary>

`TOP n` or `ORDER BY ... OFFSET m ROWS FETCH NEXT n ROWS ONLY`; `LIMIT` is not supported (verified).

</details>

**2. (Trick) (Trick) Where does `NULL` land in `ORDER BY v ASC`?**

<details><summary>Answer</summary>

PostgreSQL — last; SQL Server and SQLite — first (verified).

</details>

**3. How does `'a' || NULL` differ from `concat('a', NULL)`?**

<details><summary>Answer</summary>

The operator gives `NULL`, the function skips `NULL` and returns `'a'`.

</details>

**4. (Trick) (Trick) What does `SELECT 1/0` return in SQLite?**

<details><summary>Answer</summary>

`NULL`: no error (verified); in PostgreSQL and SQL Server — a division by zero error.

</details>

**5. How is upsert implemented in the three DBMSs?**

<details><summary>Answer</summary>

PostgreSQL/SQLite — `INSERT ... ON CONFLICT`; SQL Server — `MERGE`; MySQL — `ON DUPLICATE KEY UPDATE`.

</details>

**6. (Trick) (Trick) Why does `WHERE flag = true` not port to SQL Server?**

<details><summary>Answer</summary>

T-SQL has no boolean type: `bit` and `flag = 1` are used; `true` is not an expression keyword.

</details>

**7. What is SQLite's dynamic typing?**

<details><summary>Answer</summary>

The column type is only an affinity; a value of any type is stored as is (verified with `'abc'` in `INTEGER`).

</details>

**8. What is collation and why does it matter?**

<details><summary>Answer</summary>

Rules of string comparison and sorting; they define `=`, `ORDER BY`, `UNIQUE` and indexes.

</details>

**9. (Trick) (Trick) Is DDL rolled back in SQL Server and MySQL?**

<details><summary>Answer</summary>

In SQL Server — yes (verified); in MySQL DDL implicitly commits (per documentation, not verified by running).

</details>

**10. How to write portable SQL?**

<details><summary>Answer</summary>

Standard constructs, explicit `NULL`/collation rules, isolating the dialect, tests on the target DBMS.

</details>

## Cheat sheet

```text
LIMIT | TOP / OFFSET…FETCH | FETCH FIRST   || vs +
NULL in ASC: PG last, MSSQL/SQLite first
1/0: PG, MSSQL error; SQLite NULL   MSSQL = case-insensitive
ON CONFLICT | MERGE   SQLite dynamic types
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL 17: SQL Syntax and Functions](https://www.postgresql.org/docs/17/sql.html)
- [SQL Server (T-SQL) reference](https://learn.microsoft.com/en-us/sql/t-sql/language-reference)
- [SQLite: SQL as understood by SQLite](https://www.sqlite.org/lang.html)
- [SQLite: Datatypes in SQLite](https://www.sqlite.org/datatype3.html)
- [MySQL 8.4 Reference Manual: SQL Statements](https://dev.mysql.com/doc/refman/8.4/en/sql-statements.html)
- [ISO/IEC 9075 (SQL standard) — overview](https://www.iso.org/standard/76583.html)
