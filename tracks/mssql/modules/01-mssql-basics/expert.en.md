---
title: "SQL Server basics: expert"
lang: en
track: mssql
kind: module
doc: expert
slug: 01-mssql-basics
part: 1
tags: [mssql,sql-server,sqlcmd,schema,batch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# SQL Server basics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

The client sends a batch over the TDS protocol. The server parses it, builds or takes a cached plan and executes it. Data lives in 8 KB pages in `.mdf`/`.ndf` files, and changes are written to the transaction log (`.ldf`) first.

```mermaid
flowchart LR
  C["client"] -- TDS --> P["parser"]
  P --> O["optimizer / plan cache"]
  O --> E["execution engine"]
  E --> B["buffer pool"]
  B --> D[("data files")]
  E --> L[("transaction log")]
```

## Reference

| What | Value |
|---|---|
| default port | 1433 |
| default schema | `dbo` |
| object name | `server.database.schema.object` |
| identifier quoting | `[name]`; `"name"` with `QUOTED_IDENTIFIER ON` |
| variables | `@name`, batch scope |
| temporary tables | `#local`, `##global` in `tempdb` |
| session facts | `@@SPID`, `@@TRANCOUNT`, `@@VERSION`, `SERVERPROPERTY` |
| editions | Express, Standard, Enterprise, Developer (not for production) |

| Catalog | Shows |
|---|---|
| `sys.databases`, `sys.schemas`, `sys.tables`, `sys.columns` | objects |
| `sys.indexes`, `sys.check_constraints`, `sys.foreign_keys` | indexes and constraints |
| `sys.dm_*` | dynamic management views of server state |

## Gotchas

### QUOTED_IDENTIFIER in sqlcmd

Without `-I`, creating a filtered index or a persisted computed column fails:

```text
Msg 1934, Level 16, State 1
CREATE INDEX failed because the following SET options have incorrect settings: 'QUOTED_IDENTIFIER'. ...
```

### A literal without N

```sql
CREATE TABLE lit (v varchar(10), n nvarchar(10));
INSERT INTO lit VALUES ('Ж', 'Ж');
INSERT INTO lit VALUES (N'Ж', N'Ж');
SELECT * FROM lit;
```

```text
v  n
?  ?
?  Ж
```

A literal without `N` goes through the code page and loses the letter even in `nvarchar`.

### SCOPE_IDENTITY in a new batch

`SCOPE_IDENTITY()` belongs to the current scope: in another batch it returns `NULL`. To get inserted values use `OUTPUT`:

```sql
INSERT INTO app.users (name) OUTPUT inserted.id, inserted.name VALUES (N'Barbara');
```

## Trade-offs and alternatives

| | SQL Server | PostgreSQL |
|---|---|---|
| dialect | T-SQL | SQL + PL/pgSQL |
| license | commercial, free editions exist | free |
| default string case | depends on collation, often insensitive | case-sensitive |
| ecosystem | .NET, SSMS, Azure SQL | extensions, many platforms |

## Interview questions

**1. What is `GO`?**

<details><summary>Answer</summary>

A client batch separator, not a T-SQL statement.

</details>

**2. A database versus a schema?**

<details><summary>Answer</summary>

A database is isolated storage with its own log; a schema is a namespace inside it.

</details>

**3. What is `tempdb`?**

<details><summary>Answer</summary>

A shared system database for temporary objects and intermediate results, recreated at startup.

</details>

**4. Trick: are `IDENTITY` numbers gapless?**

<details><summary>Answer</summary>

No.

</details>

**5. Why `N` before a string?**

<details><summary>Answer</summary>

So the literal is Unicode.

</details>

**6. What does `sqlcmd -b` do?**

<details><summary>Answer</summary>

Aborts and returns a non-zero code on error.

</details>

**7. What is a collation?**

<details><summary>Answer</summary>

Rules for comparing and sorting strings.

</details>

## Cheat sheet

- `USE db; GO`, `schema.object`, `N'...'`.
- `sqlcmd -C -I -b`.
- `sys.*` for metadata.

## Related materials

- [T-SQL queries](../02-tsql-queries/overview.en.md)

## Sources

- [Database identifiers](https://learn.microsoft.com/sql/relational-databases/databases/database-identifiers?view=sql-server-ver16)
- [OUTPUT clause](https://learn.microsoft.com/sql/t-sql/queries/output-clause-transact-sql?view=sql-server-ver16)
- [Pages and extents](https://learn.microsoft.com/sql/relational-databases/pages-and-extents-architecture-guide?view=sql-server-ver16)
