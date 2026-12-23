---
title: "Exercises: Kafka monitoring"
lang: en
track: kafka
kind: module
doc: exercises
slug: 09-monitoring
part: 2
tags: [kafka,monitoring,consumer-lag,jmx,metrics,operations]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Exercises: Kafka monitoring

🌐 [Русский](exercises.ru.md) · **English**

> Work on a disposable broker (`docker run -d --name kafka -p 9092:9092 apache/kafka:4.3.1`); the setup with helpers is in the [basics](basics.en.md#preparation).

## 1. 🟢 Lag per partition

**Task:** write 900 records to a topic with three partitions, spread evenly, read with the group `shipping` 100 records from partition 0 and 300 from each of the others, committing offsets, and print the lag with `kafka-consumer-groups.sh`.

**Expected output:** lag only where unread records remain (200 in partition 0).

<details><summary>Hint</summary>

`enable.auto.commit=False` and `commit(asynchronous=False)` after reading.

</details>

<details><summary>Solution</summary>

See the code in the [basics](basics.en.md#what-lag-is).

</details>

## 2. 🟢 Group state

**Task:** print the group's state and members, then close the consumer and look at the state again.

**Expected output:** `Stable` with one member; after closing the tool prints `Consumer group 'shipping' has no active members.` (the group is `Empty`).

<details><summary>Hint</summary>

`--state` and `--members`; after `consumer.close()` wait a few seconds.

</details>

<details><summary>Solution</summary>

The commands are in the [basics](basics.en.md#group-state-and-members).

</details>

## 3. 🟡 Lag in code

**Task:** write a function that returns lag per partition without `kafka-consumer-groups.sh` and check it on the group from exercise 1.

**Expected output:** the same lag distribution the tool showed.

<details><summary>Hint</summary>

`get_watermark_offsets` for the log end, `committed` for offsets; with no offset count from the start.

</details>

<details><summary>Solution</summary>

See the `lag` function in the [basics](basics.en.md#lag-in-application-code).

</details>

## 4. 🟡 Client statistics

**Task:** enable `statistics.interval.ms=1000` and `stats_cb` on a consumer, read part of the records, pause reading and print `committed_offset`, `hi_offset` and `consumer_lag` per partition.

**Expected output:** lag for the partition with a committed offset and the values −1001 and −1 for partitions without one.

<details><summary>Hint</summary>

`pause(assignment())`, but keep calling `poll`: the callback fires only there.

</details>

<details><summary>Solution</summary>

See the code in the [advanced theory](advanced.en.md#client-statistics).

</details>

## 5. 🔴 JMX

**Task:** start a second broker with `-e JMX_PORT=9999`, read the metrics `ActiveControllerCount`, `LeaderCount` and `UnderReplicatedPartitions` with `kafka-jmx.sh`. Find out what happens if you run `kafka-topics.sh` in it without `env -u JMX_PORT`.

**Expected output:** `1, 0, 0`; the tool without `env -u JMX_PORT` fails.

<details><summary>Hint</summary>

The URL: `service:jmx:rmi:///jndi/rmi://localhost:9999/jmxrmi`.

</details>

<details><summary>Solution</summary>

The command is in the [advanced theory](advanced.en.md#broker-metrics-over-jmx). Afterwards remove the container: `docker rm -f kafkaj`.

</details>
