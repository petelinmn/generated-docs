---
title: "Stream processing"
lang: en
track: kafka
kind: module
doc: overview
slug: 12-stream-processing
part: 3
levels: [1, 2, 3, 4]
tags: [kafka, stream-processing, kafka-streams, windowing, state-store]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-28
---

# Stream processing

🌐 [Русский](overview.ru.md) · **English**

> Processing events continuously as they arrive: transformations, windowed aggregations, joins and state that survives a restart.

## In short

Simple transformations are a "read, process, write" loop. Once there is state (counters, windows, joins) you need recovery, scaling and handling of late events: libraries such as Kafka Streams take care of that. The Python examples and the bundled WordCount application ran on Kafka 4.3.1; the Java code and ksqlDB were not compiled or run.

## Key ideas

- Stateless processing scales trivially.
- State must be recoverable: it is logged to a changelog topic.
- Event time and processing time differ.
- Late events are bounded by a grace period.
- Only co-partitioned topics can be joined.

## Minimal example

```java
builder.<String, String>stream("streams-plaintext-input")
       .flatMapValues(line -> Arrays.asList(line.toLowerCase().split("\\W+")))
       .groupBy((key, word) -> word)
       .count()
       .toStream()
       .to("streams-wordcount-output", Produced.with(Serdes.String(), Serdes.Long()));
```

## When to use and when not

| Task | Tool |
|---|---|
| Filtering, transforming, routing | a plain consumer-producer or Kafka Connect SMTs |
| Aggregations and joins in a JVM application | Kafka Streams |
| SQL over streams | ksqlDB, Flink SQL |
| Complex event time, large state, many sources | Apache Flink |
| A daily report | batch processing |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | consume-process-produce, state and a ready Kafka Streams application |
| [2. Advanced theory](advanced.en.md) | windows, late events, joins, internal topics and scaling |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kafka 12-stream-processing level 5` |
| 6. Tests | not created yet — `/learn kafka 12-stream-processing level 6` |

## Related materials

- [03 · Consumers and groups](../../modules/03-consumers-and-groups/overview.en.md)
- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [04 · Topics and retention](../../modules/04-topics-and-retention/overview.en.md)
- module 13 of the roadmap (Internals)
- [Recipe: exactly-once pipeline](../../recipes/exactly-once-pipeline/overview.en.md)
