---
title: "Distributed processing: basics"
lang: en
track: data-engineering
kind: module
doc: basics
slug: 07-distributed-processing
part: 2
tags: [data-engineering, spark, distributed-processing, partitioning, shuffle, data-skew]
versions: "Python 3.13; Apache Spark 4 (from the documentation)"
status: draft
updated: 2026-12-30
---

# Distributed processing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL](../../../sql/overview.en.md): `GROUP BY`, `JOIN` · **Time:** ~3 h

## What this module is about

The Tea Shop joined a large marketplace: 90% of orders now come from one "customer". The per-customer calculation on four machines takes almost as long as on one.

By the end you can explain what partitions and a shuffle are and recognise skew.

## The model

Counting votes by precinct. Each precinct counts its ballots independently. To get totals by candidate, the intermediate protocols are brought together by candidate — the most expensive part. If nearly all votes are for one, that table is swamped and the others idle.

```mermaid
flowchart LR
  P1["partition 1"] --> M1["local work"] --> S["shuffle by key"]
  P2["partition 2"] --> M2["local work"] --> S
  S --> R1["reducer: keys A"]
  S --> R2["reducer: keys B"]
```

## Key concepts

**A partition** is a part of a dataset processed by one task.

**An executor** is a process on a cluster machine running tasks; **the driver** builds the plan and hands out work.

**A shuffle** redistributes rows between machines by key value: disk and network.

**Data skew** — a few partitions much larger than the rest.

**Salting** is an addition to a key that splits a hot key into several.

**Lazy evaluation** — transformations only build a plan; execution starts on an action (`count`, `write`).

## Skew and what is done about it

A model in plain Python: keys are spread over four workers by hash.

```python
from collections import Counter
from zlib import crc32

# 90% of the orders belong to one marketplace account
orders = [("marketplace", 1)] * 90_000 + [(f"shop-{i % 1000}", 1) for i in range(10_000)]
WORKERS = 4

def worker(key):
    return crc32(key.encode()) % WORKERS

load = Counter(worker(key) for key, _ in orders)
print("rows per worker:       ", [load[w] for w in range(WORKERS)])

salted = Counter(worker(f"{key}#{i % 8}") for i, (key, _) in enumerate(orders))
print("with a salted key:     ", [salted[w] for w in range(WORKERS)])

# pre-aggregating on each input part shrinks what has to be moved
parts = [orders[i::WORKERS] for i in range(WORKERS)]
partial = [Counter(key for key, _ in part) for part in parts]
print("rows sent without combine:", len(orders))
print("rows sent with combine:   ", sum(len(c) for c in partial))
```

```text
rows per worker:        [2510, 2490, 92510, 2490]
with a salted key:      [25070, 25070, 24930, 24930]
rows sent without combine: 100000
rows sent with combine:    1004
```

Reading it:

- One worker got 92,510 rows of 100,000: it finishes last and the others wait.
- With salt the hot key became eight different ones and the load levelled. A second aggregation is then needed to add the eight partial sums.
- Pre-aggregation on input parts cut the transfer from 100,000 rows to 1004. Engines do this themselves for sums and counts.

Adding machines does not cure skew: all rows of one key still land in one place.

## The same in Spark

```python
from pyspark.sql import SparkSession, functions as F

spark = SparkSession.builder.appName("sales").getOrCreate()
orders = spark.read.parquet("lake/orders")
result = (orders.filter(F.col("day") == "2026-03-01")
                .groupBy("customer")
                .agg(F.sum("total").alias("revenue")))
result.write.mode("overwrite").parquet("lake/revenue/day=2026-03-01")
```

> ⚠️ Check: the code was not run — Spark needs Java, which the verification environment lacks.

`filter` and `groupBy` only describe the plan. Reading and the shuffle happen at `write`.

## When to use what

| Situation | Tool |
|---|---|
| up to tens of gigabytes | DuckDB, an ordinary database |
| SQL analytics over large tables | a cloud warehouse, [ClickHouse](../../../clickhouse/overview.en.md) |
| terabytes, complex transformation code | Spark |
| a continuous stream | [stream engines](../08-stream-processing/overview.en.md) |

Distribution means overhead and operations; it pays off only at volume.

## Try it yourself

<details>
<summary>Set 16 workers instead of 4.</summary>

The hot worker still gets over 90,000 rows.

</details>

<details>
<summary>Salt with 2 values instead of 8.</summary>

The hot key splits in half — about 47,500 on two workers: better but uneven.

</details>

<details>
<summary>Replace the sum with a median.</summary>

Pre-aggregation stops working: a median cannot be assembled from medians of parts.

</details>

## Beginner mistakes

- ❌ Spark for a gigabyte.
- ❌ `collect()` of the whole set into the driver.
- ❌ Python functions where built-ins exist.
- ❌ Not looking at the key distribution.
- ❌ Writing thousands of tiny files.

## Summary

- Parallelism is by partitions.
- The expensive part is the shuffle.
- Skew is cured by splitting the key, not by hardware.
- Check one machine first.

**Next:** what changes when data never ends — [module 08](../08-stream-processing/overview.en.md). Kinds of joins are in [advanced theory](advanced.en.md).

## Related materials

- [Distributed systems](../../../distributed-systems/overview.en.md)

## Sources

- [Spark: RDD programming guide, shuffle](https://spark.apache.org/docs/latest/rdd-programming-guide.html#shuffle-operations)
- [Spark: SQL performance tuning](https://spark.apache.org/docs/latest/sql-performance-tuning.html)
