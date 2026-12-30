---
title: "Data pipelines: expert"
lang: en
track: data-engineering
kind: module
doc: expert
slug: 01-data-pipelines
part: 1
tags: [data-engineering, etl, elt, batch-processing, stream-processing, idempotency]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Data pipelines: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Delivery guarantees

At-most-once loses, at-least-once duplicates. An "exactly once" result comes from at-least-once with an idempotent write, or from a transaction covering both the result and the read position.

## Atomic publication

A transaction; writing to a temporary table and renaming; swapping a partition. For files — writing to a new directory and switching a pointer.

## Lambda and Kappa

Lambda keeps a batch path and a stream path; Kappa keeps one stream path and replays the log. Two paths are two implementations of the logic that drift apart.

## Gotchas

- "Yesterday" depends on the time zone.
- Event time and load time differ.
- A source corrects old records.
- An empty API response looks like a successful load.
- Two simultaneous runs of one period conflict.

## Trade-offs

Freshness, completeness and cost: the earlier we compute, the more data has not arrived yet.

## Code review

Bad:

```python
day = date.today() - timedelta(days=1)
rows = api.get_orders(day)
for r in rows:
    db.execute("INSERT INTO orders_raw VALUES (?, ?)", (r["id"], r["total"]))
```

Comments: the date cannot be set; a retry duplicates; the server's time zone; no transaction and no check for an empty response.

Better: the day is a parameter; replace the period or upsert in a transaction; an empty response is treated as suspicious.

## Code review checklist

- Can any period be rerun?
- Is the write atomic?
- What happens to late and bad rows?
- Who learns of a failure and how?

## Interview questions

**1. ETL versus ELT?**

<details><summary>Answer</summary>

Transformation before loading or inside the warehouse.

</details>

**2. What is idempotency?**

<details><summary>Answer</summary>

A repeat does not change the result.

</details>

**3. Why a raw layer?**

<details><summary>Answer</summary>

To recompute after fixing an error.

</details>

**4. When is streaming needed?**

<details><summary>Answer</summary>

When a reaction is needed within seconds.

</details>

**5. How to get "exactly once"?**

<details><summary>Answer</summary>

At-least-once plus idempotency or a shared transaction.

</details>

**6. What is a backfill?**

<details><summary>Answer</summary>

Loading past periods.

</details>

**7. What to do with a bad row?**

<details><summary>Answer</summary>

Set it aside, report, do not lose it.

</details>

**8. Event time or processing time?**

<details><summary>Answer</summary>

Event time for business metrics.

</details>

**9. What is wrong with Lambda?**

<details><summary>Answer</summary>

Duplicated logic.

</details>

**10. What is a freshness SLA?**

<details><summary>Answer</summary>

By what time data is ready.

</details>

**11. Why not report on the production database?**

<details><summary>Answer</summary>

Load, and no history.

</details>

## Cheat sheet

- Period parameter → raw layer → atomic write → check → alert.

## Related materials

- [Distributed systems](../../../distributed-systems/overview.en.md)

## Sources

- [Kafka: Message delivery semantics](https://kafka.apache.org/documentation/#semantics)
- [Questioning the Lambda Architecture](https://www.oreilly.com/radar/questioning-the-lambda-architecture/)
