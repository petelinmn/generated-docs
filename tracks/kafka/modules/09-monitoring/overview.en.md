---
title: "Kafka monitoring and operations"
lang: en
track: kafka
kind: module
doc: overview
slug: 09-monitoring
part: 2
levels: [1, 2, 3, 4]
tags: [kafka,monitoring,consumer-lag,jmx,metrics,operations]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Kafka monitoring and operations

🌐 [Русский](overview.ru.md) · **English**

> What to watch to know the cluster is healthy and consumers keep up: group lag, replica and controller state, load on the brokers.

## In short

The main Kafka indicator is **consumer lag**: how many records a consumer is behind the end of a partition. The rest is broker health: under-replicated partitions, the number of active controllers, idle time of the request threads and latencies. Broker and client metrics are exposed through JMX; console tools are enough for quick checks.

## Key ideas

- **Lag = log end − committed offset** (`LOG-END-OFFSET − CURRENT-OFFSET`); growing lag with a live consumer means it cannot keep up or is stuck.
- **`kafka-consumer-groups.sh`** shows lag, group state and members; the same lag is computed on the client with `get_watermark_offsets` and `committed`.
- **Group state**: `Stable`, `PreparingRebalance`, `Empty` and others; frequent rebalances are a warning sign.
- **Broker metrics** come over JMX (`kafka.server`, `kafka.controller`, `kafka.network`); JMX is off by default and is enabled with the `JMX_PORT` variable.
- **Alert on** under-replicated partitions, an active controller count other than 1, request thread idle time below about 0.3, growing lag.
- **A client publishes its own statistics** (`statistics.interval.ms` in librdkafka), no JMX needed.
- **`kafka-metadata-quorum.sh`** shows the KRaft leader, epoch and follower lag.

## Minimal example

```python
print(kafka("kafka-consumer-groups.sh", "--describe", "--group", "mon-group"))
```

Everything was run against a real Apache Kafka 4.3.1 in Docker (see the [basic theory](basics.en.md)).

## When to use and when not

| Need | Tool |
|---|---|
| A quick look at a group's lag | `kafka-consumer-groups.sh --describe` |
| Lag in application code | `get_watermark_offsets` + `committed` |
| Cluster health and history | JMX metrics in a monitoring system |
| Controller state | `kafka-metadata-quorum.sh describe --status` |

- ❌ Do not judge health by record counts alone: watch lag and replica state.
- ❌ Do not enable JMX without authentication outside a disposable rig.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | lag, group state, offsets |
| [2. Advanced theory](advanced.en.md) | JMX, broker metrics, client statistics, the quorum |
| [3. Expert theory](expert.en.md) | reference of metrics and tools, alerts, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kafka 09-monitoring level 5` |
| 6. Tests | not created yet — `/learn kafka 09-monitoring level 6` |

## Related materials

- Prerequisites: [03 · Consumers and groups](../03-consumers-and-groups/overview.en.md), [07 · Replication and availability](../07-replication-and-availability/overview.en.md)
- Next: [10 · Performance](../10-performance/overview.en.md)
- RabbitMQ analogue: [09 · Monitoring and operations](../../../rabbitmq/modules/09-monitoring/overview.en.md)
- [Linux](../../../linux/overview.en.md) — node diagnostics
- [Tool: Kafka CLI](../../tools/kafka-cli/overview.en.md)
