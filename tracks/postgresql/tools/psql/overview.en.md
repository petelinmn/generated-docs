---
title: "psql"
lang: en
track: postgresql
kind: library
doc: overview
slug: psql
part: 1
levels: [1, 2, 3, 4]
tags: [psql,cli,scripting]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# psql

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

`psql` is the PostgreSQL console client for interactive work and scripts.

## Key ideas

- Meta-commands such as `\d`, `\x`, `\copy` run on the client.
- In automation: `-X -v ON_ERROR_STOP=1`.
- Variables: `:'literal'` and `:"identifier"`.

## Minimal example

```bash
psql -c "select version()"
```

## When to use and when not

- ✅ Administration, debugging, scripts.
- ❌ Application logic: use a driver.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | connecting, meta-commands |
| [2. Advanced](advanced.en.md) | scripts, variables, `\copy` |
| [3. Expert](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn postgresql psql level 5` |
| 6. Tests | not created yet — `/learn postgresql psql level 6` |

## Related materials

- Prerequisites: [basics](../../modules/01-postgresql-basics/overview.en.md)
- Next: [pg_dump](../pg-dump/overview.en.md)
- [clickhouse-client — the ClickHouse command-line client](../../../clickhouse/tools/clickhouse-client/overview.en.md)
The Redis counterpart: [redis-cli](../../../redis/tools/redis-cli/overview.en.md).
