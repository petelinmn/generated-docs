---
title: "Stream processing: expert"
lang: en
track: kafka
kind: module
doc: expert
slug: 12-stream-processing
part: 3
tags: [kafka, stream-processing, kafka-streams, windowing, state-store]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Stream processing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Guarantees, scaling, operations and alternatives.

## Tasks and scaling

- The topology is split into sub-topologies at repartition topics; each yields one task per partition.
- Tasks are spread over threads (`num.stream.threads`) and instances. Instances beyond the task count idle.
- Local state is kept in RocksDB on the node's disk by default.
- `num.standby.replicas` keeps warm copies of state and shortens recovery.

> ⚠️ Check: the scaling settings were not tested by running several instances.

## Processing guarantees

`processing.guarantee` defaults to `at_least_once`. The `exactly_once_v2` value puts results, changelog and offsets into one transaction — like [manual transactions](../05-delivery-semantics/overview.en.md). The guarantee holds only inside Kafka: an email or an HTTP call from the topology may still repeat. Readers of the output topic must use `isolation.level=read_committed`.

## Final window results

By default an aggregate publishes updates as events arrive, so consumers see intermediate values. The `suppress(untilWindowCloses(...))` operator holds the result until the window and its grace period end. Closing is driven by stream time: with no new events the last window never closes.

> ⚠️ Check: `suppress` was not run.

## Operations

- Changing the topology can change internal topic names: name operators and stores explicitly.
- To reprocess from the start: stop all instances, reset the application and delete the local state (the command is below).
- Watch group lag, restoration speed and state disk usage.
- `application.id` sets the group, the internal topic prefix and the state directory: changing it makes a new application.

```console
$ kafka-streams-application-reset.sh --bootstrap-server localhost:9092 --application-id streams-wordcount --input-topics streams-plaintext-input --force
Force deleting all active members in the group: streams-wordcount
Reset-offsets for input topics [streams-plaintext-input]
Following input topics offsets will be reset to (for consumer group streams-wordcount)
Topic: streams-plaintext-input Partition: 0 Offset: 0
Done.
Deleting inferred internal topics [streams-wordcount-KSTREAM-AGGREGATE-STATE-STORE-0000000003-changelog, streams-wordcount-KSTREAM-AGGREGATE-STATE-STORE-0000000003-repartition]
Done.
```

The tool rewinds the input topic offsets to the beginning and deletes the internal topics. It does not touch the output topic: clean it yourself or expect duplicates. `--force` removes group members that have not expired yet.

## ksqlDB, Flink and Python

```sql
CREATE TABLE order_totals AS
  SELECT customer, SUM(total) AS amount
  FROM orders
  WINDOW TUMBLING (SIZE 1 HOUR)
  GROUP BY customer
  EMIT CHANGES;
```

ksqlDB runs SQL over Kafka Streams on its own servers; it is distributed under the Confluent Community License. Flink is a standalone engine with checkpoints and a rich time model. For Python there are PyFlink and libraries such as Quix Streams; hand-writing state and recovery is worth it only in the simplest cases.

> ⚠️ Check: the ksqlDB query and the listed engines were not run.

## Interview questions

<details><summary>1. How far does a group scale?</summary>

To the partition count.

→ [basics](basics.en.md#stateless-processing)

</details>

<details><summary>2. Why did the counter reset?</summary>

State was in memory, offsets committed.

→ [basics](basics.en.md#state)

</details>

<details><summary>3. Does Kafka Streams need its own cluster?</summary>

No, it is a library.

→ [basics](basics.en.md#kafka-streams)

</details>

<details><summary>4. What is a grace period?</summary>

How long to wait for late events after a window ends.

→ [advanced](advanced.en.md#windows-and-late-events)

</details>

<details><summary>5. How does hopping differ from tumbling?</summary>

Windows overlap.

→ [advanced](advanced.en.md#window-types)

</details>

<details><summary>6. What does joining streams require?</summary>

Co-partitioning.

→ [advanced](advanced.en.md#stream-and-table)

</details>

<details><summary>7. Why a changelog topic?</summary>

To restore state.

→ [advanced](advanced.en.md#internal-topics)

</details>

<details><summary>8. What do standby replicas do?</summary>

Keep a warm copy of state.

→ [expert](expert.en.md#tasks-and-scaling)

</details>

<details><summary>9. Does `exactly_once_v2` cover HTTP calls?</summary>

No.

→ [expert](expert.en.md#processing-guarantees)

</details>

<details><summary>10. Why does the last window never close?</summary>

Stream time does not advance without events.

→ [expert](expert.en.md#final-window-results)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [03 · Consumers and groups](../../modules/03-consumers-and-groups/overview.en.md)
- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [04 · Topics and retention](../../modules/04-topics-and-retention/overview.en.md)
- module 13 of the roadmap (Internals)
- [Exactly-once pipeline](../../recipes/exactly-once-pipeline/overview.en.md)

## Sources

- [Kafka Streams core concepts](https://kafka.apache.org/43/documentation/streams/core-concepts)
- [Kafka Streams DSL](https://kafka.apache.org/43/documentation/streams/developer-guide/dsl-api.html)
- [Kafka Streams quickstart](https://kafka.apache.org/43/documentation/streams/quickstart)
- [ksqlDB documentation](https://docs.confluent.io/platform/current/ksqldb/overview.html)
