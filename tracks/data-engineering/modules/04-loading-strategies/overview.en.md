---
title: "Loading strategies"
lang: en
track: data-engineering
kind: module
doc: overview
slug: 04-loading-strategies
part: 1
levels: [1, 2, 3, 4]
tags: [data-engineering, incremental-load, cdc, idempotency, backfill, upsert]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Loading strategies

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Rereading a whole table every time is expensive; taking only the new is clever but loses changes easily. Choosing a loading strategy is choosing which changes of the source must not get lost.

## Key ideas

- A full reload is simple and correct while data is small.
- A watermark misses late-committed rows and deletes.
- Overlap plus upsert makes a load robust.
- CDC reads the database log and sees everything, deletes included.

## Minimal example

```sql
INSERT INTO target SELECT * FROM changes
ON CONFLICT (id) DO UPDATE SET status = excluded.status, updated_at = excluded.updated_at;
```

## When you need it

- ✅ Tables that cannot be reread whole in time.
- ❌ A reference list of a hundred rows — reload it whole.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | full and incremental loads, the watermark, upsert, deletes, CDC |
| [2. Advanced](advanced.en.md) | overlap and deduplication, backfill, order of changes |
| [3. Expert](expert.en.md) | CDC internals, snapshot plus stream, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn data-engineering 04-loading-strategies level 5` |
| 6. Tests | not generated yet — `/learn data-engineering 04-loading-strategies level 6` |

## Related materials

- Before: [01 · Data pipelines](../01-data-pipelines/overview.en.md)
- Next: [05 · Orchestration](../05-orchestration/overview.en.md)
- [PostgreSQL: replication](../../../postgresql/overview.en.md), [Kafka](../../../kafka/overview.en.md)
