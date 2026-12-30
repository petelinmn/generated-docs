---
title: "Stream processing: advanced"
lang: en
track: data-engineering
kind: module
doc: advanced
slug: 08-stream-processing
part: 2
tags: [data-engineering, stream-processing, windowing, watermark, exactly-once]
versions: "Python 3.13; Apache Flink and Spark Structured Streaming (from the documentation)"
status: draft
updated: 2026-12-30
---

# Stream processing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Window types

| Window | Property |
|---|---|
| tumbling | no overlap |
| hopping (sliding) | fixed size, step smaller than size |
| session | closes after a pause in activity |

## Stream joins

A stream with a reference table (enrichment) and a stream with a stream within a time window; without a window state grows endlessly.

## A Spark example

```python
(events.withWatermark("event_time", "10 minutes")
       .groupBy(F.window("event_time", "5 minutes"))
       .agg(F.sum("amount")))
```

> ⚠️ Check: the fragment was not run.

## Idle sources

If one partition is silent, the common watermark does not move; an idleness setting is needed.

## Best practices

- An event identifier for deduplication.
- State TTL.
- A consumer lag metric.

## Common mistakes

- ❌ Expecting a final result without the watermark moving.

## Related materials

- [Kafka](../../../kafka/overview.en.md)

## Sources

- [Flink: Windows](https://nightlies.apache.org/flink/flink-docs-stable/docs/dev/datastream/operators/windows/)
- [Flink: Watermark strategies](https://nightlies.apache.org/flink/flink-docs-stable/docs/dev/datastream/event-time/generating_watermarks/)
