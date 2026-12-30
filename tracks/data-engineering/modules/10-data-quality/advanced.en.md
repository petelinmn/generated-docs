---
title: "Data quality: advanced"
lang: en
track: data-engineering
kind: module
doc: advanced
slug: 10-data-quality
part: 3
tags: [data-engineering, data-quality, data-contracts, data-observability, data-testing]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Data quality: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A data contract

```yaml
dataset: orders
owner: shop-team
schema:
  id: {type: integer, unique: true, required: true}
  total: {type: decimal, min: 0, required: true}
freshness: 2h
```

Checked in the producer's CI: a breaking change does not pass unnoticed.

## Volume anomalies

Compare with the same weekday of past weeks, not with a fixed number.

## Quarantine

```sql
CREATE TABLE quarantine AS
SELECT *, 'negative total' AS reason FROM staging WHERE total < 0;
```

## Write–audit–publish

Write to a temporary place, check, then publish atomically.

## Best practices

- A check appears after every incident.
- A history of check results.

## Common mistakes

- ❌ Silently filtering bad rows.

## Related materials

- [Data pipelines](../01-data-pipelines/overview.en.md)

## Sources

- [Open Data Contract Standard](https://bitol-io.github.io/open-data-contract-standard/latest/)
- [Google SRE: Data processing pipelines](https://sre.google/workbook/data-processing/)
