---
title: "Data pipelines"
lang: en
track: data-engineering
kind: module
doc: overview
slug: 01-data-pipelines
part: 1
levels: [1, 2, 3, 4]
tags: [data-engineering, etl, elt, batch-processing, stream-processing, idempotency]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Data pipelines

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A data pipeline regularly takes data from sources, transforms it and puts it where people work with it. The main difficulty is not copying but that a pipeline fails, gets rerun and receives late data while the result has to stay correct.

## Key ideas

- A source does not adapt to analytics.
- Batch is simpler than streaming; streaming is for when seconds matter.
- ELT keeps raw data and transforms it in the warehouse.
- A rerun must not change the result.

## Minimal example

```sql
BEGIN;
DELETE FROM daily_sales WHERE day = DATE '2026-03-01';
INSERT INTO daily_sales SELECT created, count(*), sum(total) FROM orders
WHERE created = DATE '2026-03-01' GROUP BY created;
COMMIT;
```

## When you need it

- ✅ Reports and models over data from several systems.
- ❌ One report over one small database: a query or a view will do.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | sources and sinks, batch and stream, ETL and ELT, reruns |
| [2. Advanced](advanced.en.md) | data layers, SLAs, retries and a dead-letter queue |
| [3. Expert](expert.en.md) | delivery guarantees, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn data-engineering 01-data-pipelines level 5` |
| 6. Tests | not generated yet — `/learn data-engineering 01-data-pipelines level 6` |

## Related materials

- Next: [02 · File formats](../02-file-formats/overview.en.md), [04 · Loading strategies](../04-loading-strategies/overview.en.md)
- [SQL](../../../sql/overview.en.md), [Kafka](../../../kafka/overview.en.md)
