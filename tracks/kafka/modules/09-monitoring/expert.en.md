---
title: "Monitoring: expert"
lang: en
track: kafka
kind: module
doc: expert
slug: 09-monitoring
part: 2
tags: [kafka,monitoring,consumer-lag,jmx,metrics,operations]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Monitoring: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) theory. "Verified" means observed on a single Apache Kafka 4.3.1 broker; the rest comes from the Kafka 4.3 documentation.

## Reference

### Broker metrics (the documentation's table)

| Metric | MBean | Norm / meaning |
|---|---|---|
| `UnderReplicatedPartitions` | `kafka.server:type=ReplicaManager,name=UnderReplicatedPartitions` | 0 (verified) |
| `UnderMinIsrPartitionCount` | `kafka.server:type=ReplicaManager,name=UnderMinIsrPartitionCount` | 0 (verified) |
| `OfflineReplicaCount` | `kafka.server:type=ReplicaManager,name=OfflineReplicaCount` | 0 (verified) |
| `OfflinePartitionsCount` | `kafka.controller:type=KafkaController,name=OfflinePartitionsCount` | 0 (verified) |
| `ActiveControllerCount` | `kafka.controller:type=KafkaController,name=ActiveControllerCount` | exactly one broker returns 1 (verified) |
| `LeaderCount` | `kafka.server:type=ReplicaManager,name=LeaderCount` | leaders spread evenly |
| `IsrShrinksPerSec`, `IsrExpandsPerSec` | `kafka.server:type=ReplicaManager,name=…` | 0, except around broker failures |
| `MessagesInPerSec`, `BytesInPerSec`, `BytesOutPerSec` | `kafka.server:type=BrokerTopicMetrics,name=…[,topic=…]` | load; without `topic` over all topics |
| `RequestHandlerAvgIdlePercent` | `kafka.server:type=KafkaRequestHandlerPool,name=…` | ideally above 0.3 |
| `NetworkProcessorAvgIdlePercent` | `kafka.network:type=SocketServer,name=…` | ideally above 0.3 |
| `RequestQueueSize` | `kafka.network:type=RequestChannel,name=RequestQueueSize` | the request queue |
| `TotalTimeMs` | `kafka.network:type=RequestMetrics,name=TotalTimeMs,request={Produce\|FetchConsumer\|FetchFollower}` | total request latency; parts are `RequestQueueTimeMs`, `LocalTimeMs`, `RemoteTimeMs`, `ResponseQueueTimeMs`, `ResponseSendTimeMs` |
| `UncleanLeaderElectionsPerSec` | `kafka.controller:type=ControllerStats,name=…` | 0 |
| `LogFlushRateAndTimeMs` | `kafka.log:type=LogFlushStats,name=…` | writing the log to disk |

Every rate has a cumulative twin with the suffix `-total`. The full list is on the [Monitoring](https://kafka.apache.org/43/operations/monitoring/) page.

### KRaft and client metrics

| Metric | Where | What it shows |
|---|---|---|
| `current-state`, `current-leader`, `current-epoch`, `high-watermark`, `commit-latency-avg` | `kafka.server:type=raft-metrics` | the node's role in the quorum, the leader, the epoch (values `leader`, 1 verified) |
| `records-lag-max` | `kafka.consumer:type=consumer-fetch-manager-metrics,client-id=…` | the client's maximum lag (per the documentation) |
| `consumer_lag`, `committed_offset`, `hi_offset` | librdkafka statistics (`stats_cb`) | lag per partition (verified) |
| `cgrp.state`, `cgrp.rebalance_cnt` | librdkafka statistics | state and the number of rebalances (verified) |

For a consumer the documentation puts it like this: to keep up, the maximum lag must be below a threshold and the minimum fetch rate above zero.

### Console tools

| Command | Purpose | Verified |
|---|---|---|
| `kafka-consumer-groups.sh --describe --group G` | lag per partition (`--offsets` is the default) | yes |
| `… --describe --group G --state` | coordinator, strategy, state, member count | yes |
| `… --describe --group G --members [--verbose]` | members and partition counts (`--verbose` adds the assignment) | `--members`: yes |
| `kafka-consumer-groups.sh --list` | list groups | yes |
| `kafka-consumer-groups.sh --reset-offsets` (`--to-earliest`, `--to-latest`, `--to-datetime`, `--shift-by`, `--to-offset`, `--execute`) | shift offsets | not tested |
| `kafka-get-offsets.sh --topic T --time -1\|-2` | log end and start | yes |
| `kafka-metadata-quorum.sh describe --status\|--replication` | quorum state | `--status`: yes |
| `kafka-log-dirs.sh --describe --topic-list T` | partition sizes | yes |
| `kafka-jmx.sh --jmx-url … --object-name …` | read JMX | yes |
| `kafka-topics.sh --describe --under-replicated-partitions` | under-replicated partitions | see [module 07](../07-replication-and-availability/expert.en.md) |

### Group states

| State | Meaning |
|---|---|
| `Stable` | partitions are assigned, the group works (verified) |
| `Empty` | no members, offsets are kept |
| `PreparingRebalance`, `CompletingRebalance` | a rebalance is under way |
| `Dead` | the group was deleted or the coordinator lost it |

## Internals

- **Lag is computed between a partition's end offset and the offset committed by the group.** Committed offsets live in the internal topic `__consumer_offsets`, so a consumer that reads but does not commit looks as if it lags.
- **Broker metrics are JMX objects** (Yammer Metrics on the server, Kafka Metrics in Java clients), available through pluggable reporters.
- **Remote JMX is off by default**; it is enabled with the `JMX_PORT` variable for processes started by Kafka scripts; authentication is not configured by default, so for production it is set with Java system properties (`KAFKA_JMX_OPTS`).
- **Client statistics** are librdkafka JSON delivered by a callback from `poll`; without `poll` there is no callback.
- **The end of the log for a replicated topic** is the high watermark: a consumer reads up to it, not up to the last record written on the leader.

## Gotchas

### 1. Tools fail when `JMX_PORT` is set

In a container with `JMX_PORT` every client tool tries to open the same port and fails (verified: `kafka-producer-perf-test.sh` crashed). Run them through `env -u JMX_PORT`.

### 2. Negative lag values

`consumer_lag = −1` and `committed_offset = −1001` in the client statistics mean the partition has no committed offset, not a "negative lag" (verified).

### 3. The average hides a lagging partition

A group of three partitions with lag `{0: 300, 1: 0, 2: 0}` averages 100: watch the maximum.

### 4. Lag without `poll`

A consumer that does not call `poll` reads and commits nothing; lag grows although the process is alive (verified: 300 → 600). Such a consumer also drops out of the group after `max.poll.interval.ms`.

### 5. `stats_cb` without `poll`

Statistics arrive only inside `poll`: without it the callback never fires.

### 6. A single broker hides replication problems

On a single broker `UnderReplicatedPartitions` is always 0: replication is not exercised. Under-replicated partitions show up only on a cluster ([module 07](../07-replication-and-availability/expert.en.md)).

### 7. Metric norms are a guide

The `0.3` threshold for thread idle time comes from the documentation; on your load a sensible value can differ.

## Trade-offs and alternatives

| Choice | Pros | Cons |
|---|---|---|
| `kafka-consumer-groups.sh` | available at once | manual, no history |
| lag from the client (`committed` + watermark) | in application code | every call queries the broker |
| JMX into a monitoring system | history, alerts, a standard | an exporter and infrastructure |
| client statistics (`stats_cb`) | no JMX needed | JSON to be parsed |
| an external service (Burrow, Kafka Exporter) | ready lag alerts | a separate component; not tested here |

## Interview questions

<details><summary>1. What is consumer lag?</summary>

The difference between a partition's end of log and the offset committed by the group: how many records are not processed yet.

→ [Basics](basics.en.md#what-lag-is)

</details>

<details><summary>2. Trick: lag is zero. Does that mean the group is healthy?</summary>

Not necessarily: the group may have no committed offsets, may be empty, or the partition it reads may have nothing to read. Check the group state and the member count.

→ [Basics](basics.en.md#the-kafka-consumer-groups-tool)

</details>

<details><summary>3. How do you see lag without your own code?</summary>

`kafka-consumer-groups.sh --describe --group G`: offsets, log end and `LAG` per partition.

→ [Basics](basics.en.md#the-kafka-consumer-groups-tool)

</details>

<details><summary>4. How do you compute lag in code?</summary>

The log end is `get_watermark_offsets`, the committed offset is `committed`; lag is the difference (for a partition without an offset, from the start of the log).

→ [Basics](basics.en.md#lag-in-application-code)

</details>

<details><summary>5. Trick: lag grows with a live consumer. Causes?</summary>

The consumer cannot keep up (slow processing), does not call `poll`, rebalances constantly or left the group.

→ [Gotcha 4](#4-lag-without-poll)

</details>

<details><summary>6. Which broker metrics matter most?</summary>

`UnderReplicatedPartitions`, `UnderMinIsrPartitionCount`, `ActiveControllerCount`, idle time of request and network threads, request latencies `TotalTimeMs`.

→ [Reference](#broker-metrics-the-documentations-table)

</details>

<details><summary>7. Trick: `ActiveControllerCount` is 1 on one broker and 0 on the others. Is that an error?</summary>

No: in a cluster exactly one broker returns 1 and the rest 0; the alert fires if the sum is not 1.

→ [Reference](#broker-metrics-the-documentations-table)

</details>

<details><summary>8. How do you enable JMX on a broker?</summary>

With the `JMX_PORT` variable (for processes started by Kafka scripts) or Java system properties; in production with authentication (`KAFKA_JMX_OPTS`).

→ [Advanced theory](advanced.en.md#broker-metrics-over-jmx)

</details>

<details><summary>9. Trick: after enabling `JMX_PORT`, `kafka-topics.sh` in the container fails. Why?</summary>

It inherits the variable and tries to open the same JMX port; run it through `env -u JMX_PORT`.

→ [Gotcha 1](#1-tools-fail-when-jmx_port-is-set)

</details>

<details><summary>10. What does `kafka-metadata-quorum.sh describe --status` show?</summary>

The KRaft leader, epoch, high watermark, follower lag and the set of voting nodes.

→ [Advanced theory](advanced.en.md#the-controller-quorum)

</details>

<details><summary>11. How do you get client metrics without JMX?</summary>

In librdkafka `statistics.interval.ms` and `stats_cb`: JSON with lag, latencies and group state; the callback runs from `poll`.

→ [Advanced theory](advanced.en.md#client-statistics)

</details>

<details><summary>12. What do you build alerts on?</summary>

Under-replicated partitions, the controller count, thread idle time, the lag trend, frequent rebalances; thresholds tuned to the load.

→ [Advanced theory](advanced.en.md#what-to-alert-on)

</details>

## Cheat sheet

```text
lag      : kafka-consumer-groups.sh --describe --group G   (LAG = LOG-END-OFFSET - CURRENT-OFFSET)
offsets  : kafka-get-offsets.sh --topic T --time -1 (end) | -2 (start)
quorum   : kafka-metadata-quorum.sh describe --status
jmx      : JMX_PORT=9999 on the broker; client tools: env -u JMX_PORT ...
alert    : UnderReplicatedPartitions>0, ActiveControllerCount!=1, idle<0.3, lag trend, rebalances
```

- Watch lag per partition and its trend.
- Client tools in a container with JMX run without `JMX_PORT`.

## Related materials

- Previous level: [advanced theory](advanced.en.md)
- Before: [08 · Kafka Connect](../08-kafka-connect/expert.en.md)
- Next module: [10 · Performance](../10-performance/overview.en.md)

## Sources

- [Apache Kafka: Monitoring](https://kafka.apache.org/43/operations/monitoring/)
- [Apache Kafka: Basic Kafka operations](https://kafka.apache.org/43/operations/basic-kafka-operations/)
- [Apache Kafka: KRaft](https://kafka.apache.org/43/operations/kraft/)
