---
title: "Consumer with retries and a dead-letter topic: expert"
lang: en
track: kafka
kind: recipe
doc: expert
slug: consumer-with-retries
part: 2
tags: [kafka, retry, dead-letter-queue, error-handling, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Consumer with retries and a dead-letter topic: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Ordering, throughput and alternatives.

## Ordering and poison messages

- When per-key order matters, moving one event to a retry topic lets later ones overtake it. Options: blocking retries, or marking the key as "blocked" and diverting its following events there too.
- A deserialisation error is permanent; handle it before business logic, or the consumer crashes on one offset forever.
- Bound the total number of retries with a counter header, or a message circles between topics.
- Do not fill the DLT during a dependency outage: a circuit breaker with `pause` preserves order and avoids a pile-up.

## Throughput

- A synchronous `commit` and `flush` per message, as in the examples, is simple and slow. Production code commits per batch: process the batch, `flush`, then one `commit`.
- An alternative is `enable.auto.offset.store=false` with `store_offsets` after processing, auto-commit on.
- Parallel processing within a partition needs bookkeeping: only a contiguous prefix of finished offsets may be committed.

> ⚠️ Check: batch commits and parallel processing were not run in this recipe.

## Operations and alternatives

- Alert on messages appearing in the DLT and on its growth.
- Give the DLT long retention and restricted access: it holds real data.
- Kafka Connect has a built-in dead-letter topic for sink connectors (`errors.tolerance`, `errors.deadletterqueue.topic.name`).
- Share groups give per-record acknowledgement and broker-side redelivery, without ordering.
- Spring Kafka and Kafka Streams offer ready-made error handlers.

> ⚠️ Check: the listed alternatives were not run.

## Interview questions

<details><summary>1. Which errors are not retried?</summary>

Permanent ones: bad data.

→ [basics](basics.en.md#the-handler-and-retry-policy)

</details>

<details><summary>2. When to commit the offset?</summary>

After processing or the DLT write.

→ [basics](basics.en.md#the-main-loop)

</details>

<details><summary>3. Why headers in the DLT?</summary>

Reason and origin without touching the value.

→ [basics](basics.en.md#what-the-dead-letter-topic-holds)

</details>

<details><summary>4. Why `pause` instead of `sleep`?</summary>

`poll` must continue.

→ [advanced](advanced.en.md#delayed-retry-topics)

</details>

<details><summary>5. Why not use the offset as an event id?</summary>

A copy has another one.

→ [advanced](advanced.en.md#an-idempotent-handler)

</details>

<details><summary>6. What to mind when replaying?</summary>

Ordering is lost.

→ [advanced](advanced.en.md#replaying-the-dlt)

</details>

<details><summary>7. How to keep order with retries?</summary>

Blocking retries or blocking the key.

→ [expert](expert.en.md#ordering-and-poison-messages)

</details>

<details><summary>8. What may be committed with parallel processing?</summary>

Only a contiguous prefix.

→ [expert](expert.en.md#throughput)

</details>

<details><summary>9. What ordering do share groups guarantee?</summary>

None.

→ [expert](expert.en.md#operations-and-alternatives)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [03 · Consumers and groups](../../modules/03-consumers-and-groups/overview.en.md)
- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [confluent-kafka](../../libraries/confluent-kafka/overview.en.md)
- [RabbitMQ: task queue with retries](../../../rabbitmq/recipes/task-queue-with-retries/overview.en.md)
- [System design: retries and timeouts](../../../system-design/modules/09-reliability-patterns/overview.en.md)

## Sources

- [Consumer configuration](https://kafka.apache.org/43/documentation/#consumerconfigs)
- [confluent-kafka Consumer API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#pythonclient-consumer)
- [Kafka Connect error handling](https://kafka.apache.org/43/documentation/#sinkconnectorconfigs_errors.deadletterqueue.topic.name)
