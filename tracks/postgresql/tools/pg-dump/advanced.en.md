---
title: "pg_dump: advanced"
lang: en
track: postgresql
kind: library
doc: advanced
slug: pg-dump
part: 2
tags: [pg-dump,pg-restore,backup]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# pg_dump: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Selecting objects

```bash
pg_dump --schema-only -t 'items*'          # pattern: items, items2, ...
pg_dump --data-only --inserts -t items     # INSERT instead of COPY
pg_dump --exclude-table-data=items2 -Fc -f x.dump   # structure yes, rows no
pg_dump -t nope                            # error: no matching tables were found
```

Quote patterns so the shell does not expand `*`. `--inserts` restores slower but is more portable.

## The archive as a source

```bash
pg_restore -l x.dump                       # table of contents
pg_restore -f - -t items --data-only lab.dump   # print SQL instead of connecting
```

In the `x.dump` from the example there is no `TABLE DATA` entry for `items2`.

## Roles

```bash
pg_dumpall --roles-only --no-role-passwords
```

Without `--no-role-passwords` the output contains password hashes.

## Common mistakes

- ❌ Ignoring the exit code → ✅ `set -e` in scripts and a trial restore.
- ❌ Overwriting the only copy → ✅ a new file name.

## Sources

- [pg_restore](https://www.postgresql.org/docs/17/app-pgrestore.html)
- [pg_dumpall](https://www.postgresql.org/docs/17/app-pg-dumpall.html)
