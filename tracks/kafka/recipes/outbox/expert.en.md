---
title: "Transactional outbox: expert"
lang: en
track: kafka
kind: recipe
doc: expert
slug: outbox
part: 3
tags: [kafka, outbox, dual-write, change-data-capture, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2; SQLite"
status: draft
updated: 2026-12-08
---

# Transactional outbox: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Several relays, CDC and operations.

## Several relays on PostgreSQL

```sql
BEGIN;
SELECT seq, event_id, topic, key, payload
FROM outbox
WHERE sent = false
ORDER BY seq
LIMIT 100
FOR UPDATE SKIP LOCKED;
-- publish, wait for acknowledgements, then:
DELETE FROM outbox WHERE seq = ANY($1);
COMMIT;
```

`SKIP LOCKED` keeps two relays from taking the same rows, but then batches go out in parallel and per-key ordering may break. If ordering matters, keep one active relay (say, under an advisory lock) or partition the work by key hash.

> ⚠️ Check: the PostgreSQL SQL was not run in this recipe.

## CDC instead of polling

Debezium reads the database transaction log (logical replication in PostgreSQL) and publishes inserts into the outbox; the Outbox Event Router transformation picks the topic and key from columns. There is no table polling or interval delay and the order follows commit order, but you gain Kafka Connect and a replication slot whose lag must be watched: it holds WAL.

> ⚠️ Check: Debezium was not run.

## Operations and alternatives

- Metrics: the number of unsent rows and the age of the oldest; alert on growth.
- A row that can never be sent (too large, no topic) must not block the queue forever: an attempt counter and a separate status.
- Put a schema version into the event; consumers outlive formats.
- Alternatives: event sourcing (the event is the source of truth); "Kafka first" with the database built by a consumer; two-phase commit is generally not used.

## Interview questions

<details><summary>1. Why not send an event inside the database transaction?</summary>

A rollback does not recall the message.

→ [basics](basics.en.md#the-dual-write)

</details>

<details><summary>2. What is atomic in an outbox?</summary>

The change and the event row.

→ [basics](basics.en.md#the-outbox-table)

</details>

<details><summary>3. When to mark a row sent?</summary>

After the broker acknowledges.

→ [basics](basics.en.md#the-relay)

</details>

<details><summary>4. What delivery guarantee does an outbox give?</summary>

At-least-once.

→ [advanced](advanced.en.md#a-relay-crash)

</details>

<details><summary>5. How to filter duplicates?</summary>

By event id.

→ [advanced](advanced.en.md#an-idempotent-consumer)

</details>

<details><summary>6. Why not "seq greater than the last"?</summary>

A lower number may commit later.

→ [advanced](advanced.en.md#ordering)

</details>

<details><summary>7. What do several relays break?</summary>

Ordering.

→ [expert](expert.en.md#several-relays-on-postgresql)

</details>

<details><summary>8. Why is a lagging replication slot dangerous?</summary>

WAL piles up.

→ [expert](expert.en.md#cdc-instead-of-polling)

</details>

<details><summary>9. What to monitor?</summary>

The age of the oldest unsent row.

→ [expert](expert.en.md#operations-and-alternatives)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [08 · Kafka Connect](../../modules/08-kafka-connect/overview.en.md)
- [Exactly-once pipeline](../../recipes/exactly-once-pipeline/overview.en.md)
- [RabbitMQ: outbox](../../../rabbitmq/recipes/outbox/overview.en.md)
- [System design: distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md)

## Sources

- [Debezium outbox event router](https://debezium.io/documentation/reference/stable/transformations/outbox-event-router.html)
- [PostgreSQL SELECT: the locking clause](https://www.postgresql.org/docs/current/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [Message delivery semantics](https://kafka.apache.org/43/documentation/#semantics)
