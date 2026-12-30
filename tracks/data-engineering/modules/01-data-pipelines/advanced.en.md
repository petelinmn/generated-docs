---
title: "Data pipelines: advanced"
lang: en
track: data-engineering
kind: module
doc: advanced
slug: 01-data-pipelines
part: 1
tags: [data-engineering, etl, elt, batch-processing, stream-processing, idempotency]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Data pipelines: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Data layers

| Layer | Content | Rule |
|---|---|---|
| raw (bronze) | as the source sent it | append only |
| staging (silver) | types, duplicates, names | no business logic |
| marts (gold) | answers to questions | recomputable from the layers below |

## Failures

- **Temporary** (network, API limit) — retry with a growing pause.
- **Permanent** (bad format) — a retry will not help: put the row into a dead-letter table and report.
- **Partial** — writing a period must be atomic.

## Promises to consumers

An SLA is stated measurably: "yesterday's mart is ready by 07:00 on 99% of days". Watch freshness (when it was updated), volume and schema violations.

## Best practices

- Each task is one period and one result.
- A load timestamp and run identifier in every row of the raw layer.
- Code and schedule in a repository.

## Common mistakes

- ❌ Endless retries of a permanent error.
- ❌ Silently dropping bad rows.

## Related materials

- [Orchestration](../05-orchestration/overview.en.md), [Data quality](../10-data-quality/overview.en.md)

## Sources

- [Azure Architecture Center: Retry pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/retry)
- [Databricks: Medallion architecture](https://docs.databricks.com/aws/en/lakehouse/medallion)
