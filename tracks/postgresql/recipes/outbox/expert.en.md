---
title: "Transactional outbox: scale and edge cases"
lang: en
track: postgresql
kind: recipe
doc: expert
slug: outbox
part: 3
tags: [transactional-outbox,messaging,idempotency,skip-locked]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Transactional outbox: scale and edge cases

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Ordering

Identity values are assigned at insert, but rows become visible at `COMMIT`. A transaction with a lower `id` may commit later, so a relay must not remember "the last processed id" and read only above it: rows would be lost. Select by `published_at IS NULL`.

Several relays with `SKIP LOCKED` do not keep a global order. If order matters per object, handle an object in one stream (for example one relay per key group).

## Notify instead of frequent polling

`LISTEN`/`NOTIFY` wakes the relay after commit. Notifications are not stored for disconnected listeners, so periodic polling is still required.

## Alternatives

| Approach | Plus | Minus |
|---|---|---|
| Polling the table | simple | latency and polling load |
| CDC from logical replication (for example Debezium) | no polling, commit order | extra infrastructure, [the slot retains WAL](../../modules/11-replication/overview.en.md) |
| A queue inside PostgreSQL | no broker | limited scale |
| Two-phase commit | atomicity | rarely supported by brokers, stuck transactions |

## Interview questions

**1. What problem does the outbox solve?**

<details><summary>Answer</summary>

The dual write to a database and a broker.

</details>

**2. What delivery guarantee?**

<details><summary>Answer</summary>

At least once.

</details>

**3. Why `SKIP LOCKED`?**

<details><summary>Answer</summary>

Parallel workers take different rows without waiting.

</details>

**4. Trick: why not read "`id` greater than the last one"?**

<details><summary>Answer</summary>

The order of assigning `id` is not the order of commits.

</details>

## Related materials

- [Distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md)
- [Kafka delivery semantics](../../../kafka/modules/05-delivery-semantics/overview.en.md)

## Sources

- [NOTIFY](https://www.postgresql.org/docs/17/sql-notify.html)
- [SELECT: locking clause](https://www.postgresql.org/docs/17/sql-select.html)
