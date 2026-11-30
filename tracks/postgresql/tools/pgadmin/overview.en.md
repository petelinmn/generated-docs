---
title: "pgAdmin"
lang: en
track: postgresql
kind: library
doc: overview
slug: pgadmin
part: 1
levels: [1, 2, 3, 4]
tags: [pgadmin,gui,administration]
versions: "pgAdmin 4 9.19, PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# pgAdmin

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

pgAdmin 4 is a graphical tool for PostgreSQL: object tree, Query Tool, plans, backups, ERD.

## Key ideas

- Desktop or server mode.
- The Query Tool shows plans; Explain Analyze runs the query.
- Backup and Restore use `pg_dump` and `pg_restore`.

## Minimal example

```bash
docker run -d -p 8080:80 -e PGADMIN_DEFAULT_EMAIL=admin@example.com -e PGADMIN_DEFAULT_PASSWORD=learn dpage/pgadmin4
```

## When to use and when not

- ✅ Exploring a schema, ad hoc queries, visual plans.
- ❌ Automation and reproducible changes.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | running, connecting, Query Tool |
| [2. Advanced](advanced.en.md) | plans, backups, import, ERD |
| [3. Expert](expert.en.md) | modes, passwords, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn postgresql pgadmin level 5` |
| 6. Tests | not created yet — `/learn postgresql pgadmin level 6` |

## Related materials

- Prerequisites: [basics](../../modules/01-postgresql-basics/overview.en.md)
- The same with other means: [psql](../psql/overview.en.md)
