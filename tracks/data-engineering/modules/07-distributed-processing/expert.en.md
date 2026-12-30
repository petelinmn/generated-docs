---
title: "Distributed processing: expert"
lang: en
track: data-engineering
kind: module
doc: expert
slug: 07-distributed-processing
part: 2
tags: [data-engineering, spark, distributed-processing, partitioning, shuffle, data-skew]
versions: "Python 3.13; Apache Spark 4 (from the documentation)"
status: draft
updated: 2026-12-30
---

# Distributed processing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## The execution plan

Catalyst optimizes the logical plan (filter pushdown, join choice) and builds a physical one; `df.explain()` shows it. Tungsten manages memory in binary form and generates code.

## Adaptive execution

AQE uses statistics at run time: merges small partitions, changes the join strategy, splits skewed partitions in joins.

> ⚠️ Check: behaviour and defaults depend on the Spark version.

## Fault tolerance

A lost partition is recomputed from the lineage of transformations.

## Gotchas

- An action repeats the whole plan without caching.
- Non-deterministic functions give different results on recomputation.
- `repartition` before writing affects the number of files.
- Executor memory shortage looks like a lost executor.
- Speculative tasks require idempotent writing.

## Trade-offs

Code and flexibility against the simplicity of SQL in a warehouse.

## Code review

Bad:

```python
rows = orders.collect()
total = sum(r["total"] for r in rows)
```

Comments: all data into the driver.

Better:

```python
total = orders.agg(F.sum("total")).first()[0]
```

## Code review checklist

- No `collect` of large data?
- Filters and columns before the shuffle?
- Is skew considered?
- How many files result?

## Interview questions

**1. What is a partition?**

<details><summary>Answer</summary>

The unit of parallelism.

</details>

**2. What causes a shuffle?**

<details><summary>Answer</summary>

Grouping, joining, repartitioning.

</details>

**3. What is skew?**

<details><summary>Answer</summary>

Unequal partitions.

</details>

**4. How to cure it?**

<details><summary>Answer</summary>

Salt, broadcast, AQE.

</details>

**5. Lazy evaluation?**

<details><summary>Answer</summary>

The plan runs on an action.

</details>

**6. Broadcast join?**

<details><summary>Answer</summary>

The small table is copied to everyone.

</details>

**7. `repartition` versus `coalesce`?**

<details><summary>Answer</summary>

A full shuffle versus merging.

</details>

**8. What is a stage?**

<details><summary>Answer</summary>

A part of the plan between shuffles.

</details>

**9. How are losses recovered?**

<details><summary>Answer</summary>

By recomputing from lineage.

</details>

**10. Why is a Python UDF slower?**

<details><summary>Answer</summary>

Transfer between processes and no optimization.

</details>

**11. When is Spark not needed?**

<details><summary>Answer</summary>

When one machine is enough.

</details>

## Cheat sheet

- Less data before the shuffle; watch the longest task.

## Related materials

- [Kubernetes](../../../kubernetes/overview.en.md)

## Sources

- [Spark: Adaptive Query Execution](https://spark.apache.org/docs/latest/sql-performance-tuning.html#adaptive-query-execution)
- [Spark: Tuning](https://spark.apache.org/docs/latest/tuning.html)
