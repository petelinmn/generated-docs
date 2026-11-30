---
title: "pg_dump"
lang: en
track: postgresql
kind: library
doc: overview
slug: pg-dump
part: 2
levels: [1, 2, 3, 4]
tags: [pg-dump,pg-restore,backup]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# pg_dump

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

`pg_dump` makes a logical copy of one database; `pg_restore` restores the archive formats.

## Key ideas

- `-Fc` is a good default, `-Fd -j` for large databases.
- Roles are separate.
- Selecting with `-t` brings no dependencies.

## Minimal example

```bash
pg_dump -Fc -f app.dump app
```

## When to use and when not

- ✅ Moves and selective restores.
- ❌ Point-in-time recovery: see [PITR](../../modules/12-backups-and-recovery/overview.en.md).

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | dump and restore |
| [2. Advanced](advanced.en.md) | selecting objects, the archive, roles |
| [3. Expert](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn postgresql pg-dump level 5` |
| 6. Tests | not created yet — `/learn postgresql pg-dump level 6` |

## Related materials

- Prerequisites: [psql](../psql/overview.en.md)
- Next: [backups](../../modules/12-backups-and-recovery/overview.en.md)
