---
title: "Operations and observability"
lang: en
track: postgresql
kind: module
doc: overview
slug: 14-operations
part: 3
levels: [1, 2, 3, 4]
tags: [operations,configuration,monitoring,vacuum,extensions]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-30
---

# Operations and observability

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Operations means configuring the server, watching it and maintaining it: settings, statistics, logs, `VACUUM`, extensions.

## Key ideas

- `context` in `pg_settings` decides whether a restart is needed.
- Settings are layered: server, database, role, session.
- `pg_stat_activity` shows what happens now, `pg_stat_statements` what is expensive.
- Tune autovacuum instead of disabling it.
- Connections are expensive; use a pool.

## Minimal example

```sql
SELECT pid, state, left(query, 60) FROM pg_stat_activity WHERE state <> 'idle';
```

## When to use and when not

- ✅ Monitoring and alerts for every production database.
- ❌ Copying someone else's settings without measuring.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | settings, active queries, logs |
| [2. Advanced](advanced.en.md) | timeouts, `pg_stat_statements`, autovacuum, connections |
| [3. Expert](expert.en.md) | reference, diagnostics, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn postgresql 14-operations level 5` |
| 6. Tests | not created yet — `/learn postgresql 14-operations level 6` |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- [MVCC and VACUUM](../06a-mvcc-and-vacuum/overview.en.md)
- Prerequisites: [06 · Transactions](../06-transactions/overview.en.md), [09 · Performance](../09-performance-explain/overview.en.md)
- Next: libraries and recipes of the [PostgreSQL roadmap](../../overview.en.md)
- The same idea in other tracks: [observability and SLOs](../../../system-design/modules/14-observability-and-slo/overview.en.md)
