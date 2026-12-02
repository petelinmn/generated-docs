---
title: "Quiz: Kafka monitoring"
lang: en
track: kafka
kind: module
doc: quiz
slug: 09-monitoring
part: 2
tags: [kafka,monitoring,consumer-lag,jmx,metrics,operations]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-02
---

# Quiz: Kafka monitoring

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is consumer lag?

- A) The partition size on disk
- B) The log end minus the group's committed offset
- C) The number of records in a topic
- D) Time since the last `poll`

<details><summary>Answer</summary>

**B.** Lag shows how many records the group has not processed yet.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which tool shows a group's lag?

- A) `kafka-configs.sh`
- B) `kafka-storage.sh`
- C) `kafka-consumer-groups.sh --describe`
- D) `kafka-topics.sh --list`

<details><summary>Answer</summary>

**C.** It prints offsets, the log end and LAG per partition.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 A group has no members but offsets are kept. Which state?

- A) `Stable`
- B) `Dead`
- C) `PreparingRebalance`
- D) `Empty`

<details><summary>Answer</summary>

**D.** `Empty` means no members; `Stable` means the group works.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How do you compute lag in client code?

- A) `get_watermark_offsets` and `committed`
- B) `list_topics` and `poll`
- C) `flush` and `commit`
- D) `seek` and `assign`

<details><summary>Answer</summary>

**A.** The watermark gives the log end, `committed` gives the committed offset.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 What is needed to make JMX work in the broker container?

- A) Restart the controller
- B) Set the `JMX_PORT` variable
- C) Nothing, JMX is open by default
- D) Enable the management plugin

<details><summary>Answer</summary>

**B.** Remote JMX is disabled in Kafka by default.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 After `JMX_PORT` a tool in the same container crashed. Why?

- A) The tool does not support KRaft
- B) Not enough topic permissions
- C) It tries to open the same JMX port
- D) The broker ran out of memory

<details><summary>Answer</summary>

**C.** Run the tool through `env -u JMX_PORT`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `consumer_lag = −1` mean in client statistics?

- A) The consumer is ahead of the producer
- B) The broker is unavailable
- C) The partition is empty
- D) The partition has no committed offset

<details><summary>Answer</summary>

**D.** Together with `committed_offset = −1001` it signals a missing offset.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 When is `stats_cb` called?

- A) From inside `poll` every `statistics.interval.ms`
- B) By itself in a separate application thread
- C) On every record
- D) Only when the client is closed

<details><summary>Answer</summary>

**A.** Without `poll` calls there are no statistics.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 What is the norm for `ActiveControllerCount` in a cluster?

- A) As many as there are brokers
- B) Exactly one broker returns 1
- C) Every broker returns 1
- D) All return 0

<details><summary>Answer</summary>

**B.** The sum over the cluster must be 1.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 A three-partition group's lag is `{0: 300, 1: 0, 2: 0}`. What is wrong with "100 on average, all fine"?

- A) Lag cannot be uneven
- B) The sum must be zero
- C) The average hides a lagging partition: look at the maximum
- D) Nothing, the average is the only correct indicator

<details><summary>Answer</summary>

**C.** One partition with lag 300 means part of the data is not being processed.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 The consumer is alive but lag grows and does not fall. What to check first?

- A) The broker's disk size
- B) The Python version
- C) The number of topics in the cluster
- D) Whether it calls `poll` and whether the group is rebalancing

<details><summary>Answer</summary>

**D.** A consumer without `poll` reads nothing; frequent rebalancing also stops reading.
→ [Expert theory](expert.en.md)

</details>

## 12. 🔴 On a single broker `UnderReplicatedPartitions` = 0. What does it prove?

- A) Almost nothing about replication: there are no replicas that could lag
- B) That replication is configured correctly
- C) That the disk is fast
- D) That lag is zero

<details><summary>Answer</summary>

**A.** Under-replicated partitions show only on a cluster with RF > 1.
→ [Expert theory](expert.en.md)

</details>
