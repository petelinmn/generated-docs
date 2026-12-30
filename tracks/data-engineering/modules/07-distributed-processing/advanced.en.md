---
title: "Distributed processing: advanced"
lang: en
track: data-engineering
kind: module
doc: advanced
slug: 07-distributed-processing
part: 2
tags: [data-engineering, spark, distributed-processing, partitioning, shuffle, data-skew]
versions: "Python 3.13; Apache Spark 4 (from the documentation)"
status: draft
updated: 2026-12-30
---

# Distributed processing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Joins

| Kind | When | Transfer |
|---|---|---|
| broadcast hash join | one table is small | the small one is sent |
| sort-merge join | both large | shuffle of both |

```python
orders.join(F.broadcast(customers), "customer_id")
```

## Narrow and wide transformations

`filter`, `select` need no transfer; `groupBy`, `join`, `distinct`, `repartition` do and form stage boundaries.

## Number of partitions

`spark.sql.shuffle.partitions` (200 by default). `coalesce` reduces without a full shuffle.

## Caching

`cache()` is useful if a result is used several times.

## Best practices

- Filter and select columns early.
- Look at the longest tasks in the Spark UI.

## Common mistakes

- ❌ Broadcasting a large table — out of memory.

## Related materials

- [File formats](../02-file-formats/overview.en.md)

## Sources

- [Spark: Join hints](https://spark.apache.org/docs/latest/sql-ref-syntax-qry-select-hints.html)
- [Spark: Web UI](https://spark.apache.org/docs/latest/web-ui.html)
