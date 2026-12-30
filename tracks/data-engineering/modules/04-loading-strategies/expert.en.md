---
title: "Loading strategies: expert"
lang: en
track: data-engineering
kind: module
doc: expert
slug: 04-loading-strategies
part: 1
tags: [data-engineering, incremental-load, cdc, idempotency, backfill, upsert]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Loading strategies: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Why rows get lost

The `updated_at` value is assigned at the moment of the statement (or transaction start), while the row becomes visible at commit. Commit order does not match the order of marks; the same holds for `id` sequences.

## Snapshot plus stream

The initial CDC load is a consistent snapshot and reading the log from the snapshot position. Incremental snapshots split a table into portions without blocking the stream.

## Outbox

The application writes the change and the event in one transaction into an `outbox` table; CDC delivers the events. It solves the dual-write problem.

## Gotchas

- `TRUNCATE` and schema changes need separate handling.
- A mass `UPDATE` produces an avalanche of events.
- Without a primary key (replica identity) deletes cannot be applied.
- A failover to a replica may lose the position.
- Clocks of different servers differ.

## Trade-offs

CDC gives completeness and freshness at the price of infrastructure and coupling to the source's internals.

## Code review

Bad:

```python
mark = datetime.now() - timedelta(hours=1)
rows = src.query("SELECT * FROM orders WHERE updated_at > %s", mark)
dst.insert(rows)
save_mark(datetime.now())
```

Comments: the window is tied to the loader's clock and hourly runs; a failure loses an hour; duplicates; the mark is saved separately.

Better: a mark from the loaded data, overlap, upsert, saved in one transaction.

## Code review checklist

- What happens to a late commit and a delete?
- Is a retry safe?
- Where and when is the mark saved?
- How is completeness checked?

## Interview questions

**1. What is a watermark?**

<details><summary>Answer</summary>

The boundary of what is loaded.

</details>

**2. Why does incremental loading lose rows?**

<details><summary>Answer</summary>

Commit comes later than the time assignment.

</details>

**3. How to catch deletes?**

<details><summary>Answer</summary>

Soft delete, comparing keys, CDC.

</details>

**4. What is CDC?**

<details><summary>Answer</summary>

Changes from the database log.

</details>

**5. What is an upsert?**

<details><summary>Answer</summary>

Insert or update by key.

</details>

**6. Why overlap?**

<details><summary>Answer</summary>

To pick up latecomers.

</details>

**7. How to apply out-of-order events?**

<details><summary>Answer</summary>

Compare a version or position.

</details>

**8. What is an outbox?**

<details><summary>Answer</summary>

An event in the same transaction.

</details>

**9. What is dangerous about a replication slot?**

<details><summary>Answer</summary>

WAL accumulation.

</details>

**10. How to backfill?**

<details><summary>Answer</summary>

In portions by period with the same code.

</details>

**11. When is a full load better?**

<details><summary>Answer</summary>

When it fits the window.

</details>

## Cheat sheet

- Full → `updated_at` + overlap + upsert → CDC; always reconcile.

## Related materials

- [Distributed systems](../../../distributed-systems/overview.en.md)

## Sources

- [Debezium: Outbox event router](https://debezium.io/documentation/reference/stable/transformations/outbox-event-router.html)
- [PostgreSQL: Transaction isolation](https://www.postgresql.org/docs/current/transaction-iso.html)
