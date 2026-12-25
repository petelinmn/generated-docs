---
title: "psql: expert"
lang: en
track: postgresql
kind: library
doc: expert
slug: psql
part: 1
tags: [psql,cli,scripting]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-25
---

# psql: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Reference

| Option | Effect |
|---|---|
| `-h -p -U -d` | where to connect |
| `-c`, `-f` | command, file |
| `-v name=value` | variable |
| `-X` | skip `psqlrc` |
| `-1` | single transaction |
| `-A -t -F`, `--csv`, `-H` | format |
| `-q` | fewer notices |
| `-o`, `-L` | output file, session log |

| Meta-command | Effect |
|---|---|
| `\d+`, `\di`, `\dv`, `\df`, `\du`, `\dn`, `\dp`, `\dx` | details, indexes, views, functions, roles, schemas, privileges, extensions |
| `\i`, `\o`, `\e` | run a file, output to a file, editor |
| `\set`, `\unset`, `\getenv`, `\setenv` | variables |
| `\gset`, `\gexec`, `\gx` | result into variables, execute the result, expanded |
| `\if`, `\elif`, `\else`, `\endif` | conditions |
| `\watch` | repeat a query |
| `\password` | change a password without sending clear text in SQL |
| `\pset` | output settings |
| `\!` | shell command |

## gset and gexec

```sql
SELECT count(*) AS n FROM items \gset
\echo :n
SELECT format('CREATE TABLE tmp%s(id int)', i) FROM generate_series(1,2) i \gexec
\dt tmp*
```

```text
2
CREATE TABLE
CREATE TABLE
        List of relations
 Schema | Name | Type  |  Owner
--------+------+-------+----------
 public | tmp1 | table | postgres
 public | tmp2 | table | postgres
```

## Gotchas

### \if takes only booleans

`\if :n` with `n = 2` gives `unrecognized value "2" for "\if expression": Boolean expected`. Compute the condition in SQL (`SELECT count(*) > 0 AS has \gset`).

### A script error does not change the exit code

Without `ON_ERROR_STOP` it is 0.

### -1 without ON_ERROR_STOP

Set both: together they give all-or-nothing and a non-zero code.

## Alternatives

[pgAdmin](../pgadmin/overview.en.md) is a graphical client; drivers are for applications.

## Interview questions

**1. `\copy` versus `COPY`?**

<details><summary>Answer</summary>

A file on the client versus a file on the server.

</details>

**2. How do you stop a script on error?**

<details><summary>Answer</summary>

`ON_ERROR_STOP=1`.

</details>

**3. How do you substitute a value safely?**

<details><summary>Answer</summary>

`:'var'`; an identifier with `:"var"`.

</details>

**4. Why `-X` in automation?**

<details><summary>Answer</summary>

So personal settings do not change behaviour.

</details>

**5. How do you see the SQL behind `\d`?**

<details><summary>Answer</summary>

Start with `-E` (`--echo-hidden`).

</details>

## Code review checklist

- The script runs with `-X -v ON_ERROR_STOP=1`, related changes with `-1`.
- Values are substituted with `:'var'` and `:"var"`, not a bare `:var`.
- The password is neither on the command line nor in the repository.
- `\copy` and `COPY` are not confused: it is clear on which side the file is.
- The calling script checks the exit code.

## Cheat sheet

- `\d`, `\x`, `\timing`, `\copy`.
- `-X -v ON_ERROR_STOP=1 -1 -f`.

## Related materials

- [pg_dump](../pg-dump/overview.en.md)

## Sources

- [psql](https://www.postgresql.org/docs/17/app-psql.html)
