---
title: "Distributed processing"
lang: en
track: data-engineering
kind: module
doc: overview
slug: 07-distributed-processing
part: 2
levels: [1, 2, 3, 4]
tags: [data-engineering, spark, distributed-processing, partitioning, shuffle, data-skew]
versions: "Python 3.13; Apache Spark 4 (from the documentation)"
status: draft
updated: 2026-12-30
---

# Distributed processing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

When data does not fit on one machine or takes too long, it is split into parts computed in parallel. The cost of such processing is mainly determined by moving data between machines and by the unevenness of the parts.

## Key ideas

- Data is split into partitions, a task per partition.
- Grouping and joining require a shuffle.
- One "hot" key holds everyone up.
- First check whether one machine is enough.

## Minimal example

```python
df.groupBy("customer").sum("total")
```

## When you need it

- ✅ Hundreds of gigabytes and more, heavy transformations.
- ❌ The data fits into a database or DuckDB on one server.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | partitions, shuffle, skew, salting |
| [2. Advanced](advanced.en.md) | stages, broadcast join, caching, settings |
| [3. Expert](expert.en.md) | the execution plan, adaptive execution, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn data-engineering 07-distributed-processing level 5` |
| 6. Tests | not generated yet — `/learn data-engineering 07-distributed-processing level 6` |

## Related materials

- Before: [02 · File formats](../02-file-formats/overview.en.md)
- Next: [08 · Stream processing](../08-stream-processing/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
