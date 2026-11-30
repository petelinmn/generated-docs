---
title: "psql: advanced"
lang: en
track: postgresql
kind: library
doc: advanced
slug: psql
part: 1
tags: [psql,cli,scripting]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# psql: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Output formats for scripts

```bash
psql -At -F, -c "select * from items order by id"
psql --csv -c "select * from items order by id"
```

```text
1,pen
2,ink

id,name
1,pen
2,ink
```

`-A` is unaligned, `-t` rows only, `-F` the separator. `--csv` quotes values properly, unlike `-F,`.

## Scripts and exit codes

By default `psql -f` **carries on after an error and exits with 0**:

```bash
printf 'select 1;\nselect * from nope;\nselect 2;\n' > s.sql
psql -f s.sql; echo $?                       # runs "select 2" too, prints 0
psql -v ON_ERROR_STOP=1 -f s.sql; echo $?    # stops, prints 3
```

| Code | |
|---|---|
| 0 | finished normally |
| 1 | a fatal error of its own; also a failing `-c` |
| 2 | the connection went bad, non-interactive |
| 3 | a script error with `ON_ERROR_STOP` |

For CI and migrations: `psql -X -v ON_ERROR_STOP=1 -1 -f file.sql`. `-X` skips `.psqlrc`, `-1` wraps everything in one transaction.

## Variables

```bash
psql -v col=name -v tbl=items -v val="O'Hara" <<'SQL'
SELECT :"col" FROM :"tbl" WHERE :"col" = :'val';
SELECT ':val' AS quoted;
SQL
```

`:'val'` substitutes a quoted literal, `:"col"` an identifier, `:var` raw text (unsafe). There is no substitution inside quotes: the second query returns the text `:val`. Variables are not substituted in `-c`:

```bash
psql -v n=pen -c "select :'n'"   # ERROR: syntax error at or near ":"
```

## \copy

```bash
psql -c "\copy items to '/tmp/items.csv' with (format csv, header)"
psql -c "create table items2(like items)"
psql -c "\copy items2 from '/tmp/items.csv' with (format csv, header)"
```

`\copy` reads and writes the file **on the client** with your OS rights; a server-side `COPY` with a file runs on the server and needs special privileges.

## Common mistakes

- ❌ A CI script without `ON_ERROR_STOP` → ✅ always set it.
- ❌ A password on the command line → ✅ `PGPASSWORD` from a secret or `.pgpass`.

## Related materials

- [Safe configuration](../../recipes/configuration/overview.en.md)

## Sources

- [psql](https://www.postgresql.org/docs/17/app-psql.html)
