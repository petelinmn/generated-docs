---
title: "Exactly-once pipeline: expert"
lang: en
track: kafka
kind: recipe
doc: expert
slug: exactly-once-pipeline
part: 3
tags: [kafka, exactly-once, transactions, consume-process-produce, zombie-fencing]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Exactly-once pipeline: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Scaling, cost and the limits of the guarantee.

## Scaling and rebalancing

- With `send_offsets_to_transaction` and group metadata the broker rejects offsets from a member of an old group generation (KIP-447), so one producer per instance suffices rather than one per partition.
- Give each instance its own `transactional.id` (for example from the pod ordinal in a StatefulSet).
- When partitions are revoked, finish or abort the open transaction in `on_revoke`.
- An open transaction holds back `read_committed` readers: they see nothing past it (the last stable offset).

> ⚠️ Check: rebalancing behaviour was not tested with several instances.

## Cost and settings

- Every transaction adds control records and coordinator round trips: commit in batches, not per record.
- Bigger batches cut overhead but delay visibility and increase rework.
- `transaction.timeout.ms` (60 s by default) bounds a transaction; the broker aborts a stuck one.
- Transactions need the internal `__transaction_state` topic with replication 3 on a production cluster.
- Idempotence and `acks=all` are enabled automatically with `transactional.id`.

## Where the guarantee ends

- An HTTP call, an email or a database write inside processing may repeat. Use idempotency keys.
- For a database sink the robust method is storing offsets in the same database transaction and `seek`ing on start.
- Copying between clusters (MirrorMaker 2) needs its own configuration and does not give the same guarantee by default.
- Transactions do not remove duplicates created by the source before the input topic.

## Interview questions

<details><summary>1. Where do at-least-once duplicates come from?</summary>

A crash between write and commit.

→ [basics](basics.en.md#why-at-least-once-is-not-enough)

</details>

<details><summary>2. Who commits offsets in a transaction?</summary>

The producer.

→ [basics](basics.en.md#the-pipeline)

</details>

<details><summary>3. What does `read_committed` see?</summary>

Committed data only.

→ [basics](basics.en.md#a-crash-and-a-restart)

</details>

<details><summary>4. What does `init_transactions` do to an old instance?</summary>

Fences it by epoch.

→ [advanced](advanced.en.md#fencing-an-old-instance)

</details>

<details><summary>5. Why `seek` after an abort?</summary>

The position has already advanced.

→ [advanced](advanced.en.md#rewinding-after-an-abort)

</details>

<details><summary>6. What is the last stable offset?</summary>

The bound before the first open transaction.

→ [expert](expert.en.md#scaling-and-rebalancing)

</details>

<details><summary>7. Why not commit per record?</summary>

Overhead.

→ [expert](expert.en.md#cost-and-settings)

</details>

<details><summary>8. Does the transaction cover a database write?</summary>

No.

→ [expert](expert.en.md#where-the-guarantee-ends)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [12 · Stream processing](../../modules/12-stream-processing/overview.en.md)
- [Consumer with retries and DLT](../../recipes/consumer-with-retries/overview.en.md)
- [Transactional outbox](../outbox/overview.en.md)
- [System design: distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md)

## Sources

- [Message delivery semantics](https://kafka.apache.org/43/documentation/#semantics)
- [KIP-447: producer scalability for exactly once](https://cwiki.apache.org/confluence/display/KAFKA/KIP-447%3A+Producer+scalability+for+exactly+once+semantics)
- [confluent-kafka transactional API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#pythonclient-producer)
