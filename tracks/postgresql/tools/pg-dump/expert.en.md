---
title: "pg_dump: expert"
lang: en
track: postgresql
kind: library
doc: expert
slug: pg-dump
part: 2
tags: [pg-dump,pg-restore,backup]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-25
---

# pg_dump: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Reference

| Option | Effect |
|---|---|
| `-F p\|c\|d\|t` | format |
| `-j N` | parallel dump (`d` only) |
| `-Z` | compression |
| `-s`, `-a` | structure, data |
| `--section=pre-data\|data\|post-data` | part of a dump |
| `-n/-N`, `-t/-T` | schemas and tables |
| `--exclude-table-data` | no rows |
| `--clean`, `--if-exists`, `-C` | drop and create objects |
| `--no-owner`, `-x` | without ownership and grants |
| `--inserts`, `--column-inserts`, `--rows-per-insert` | `INSERT` instead of `COPY` |
| `--snapshot` | share a snapshot with another session |
| `--lock-wait-timeout` | cap lock waits |

| `pg_restore` | |
|---|---|
| `-d` | target database; without it you need `-f` |
| `-l`, `-L` | list and selective order |
| `-j N` | parallel restore |
| `-1` | single transaction |
| `-e` | stop at the first error |

## Gotchas

- `-t` brings no dependencies: a partial restore may fail.
- `pg_dump` will not read a server newer than its major version.
- Recent minor releases put `\restrict`/`\unrestrict` commands for `psql` into SQL dumps: do not remove them and use an up-to-date `psql`.
- A dump has no statistics: `ANALYZE` after restoring.

## Interview questions

**1. Which format allows `-j` when dumping?**

<details><summary>Answer</summary>

Directory only.

</details>

**2. How do you restore one table?**

<details><summary>Answer</summary>

`pg_restore -t`, knowing keys and indexes are not pulled in, or an `-L` list.

</details>

**3. How do you move roles?**

<details><summary>Answer</summary>

`pg_dumpall --globals-only` or `--roles-only`.

</details>

**4. Is a dump consistent?**

<details><summary>Answer</summary>

Yes, a snapshot as of its start.

</details>

## Code review checklist

- The exit code is checked, a failed dump does not replace the previous one.
- Roles and global objects are dumped separately.
- Restoring is tested into an empty database, stopping at the first error.
- The `pg_dump` version is not older than the server version.
- The backup file with data and password hashes is protected from outsiders.

## Cheat sheet

- `pg_dump -Fc`, `pg_restore -d`, `pg_restore -l`.

## Related materials

- [Backups](../../modules/12-backups-and-recovery/overview.en.md)

## Sources

- [pg_dump](https://www.postgresql.org/docs/17/app-pgdump.html)
- [pg_restore](https://www.postgresql.org/docs/17/app-pgrestore.html)
