---
title: "Quiz: Kafka on Kubernetes"
lang: en
track: kafka
kind: module
doc: quiz
slug: 14-kubernetes
part: 3
tags: [kafka, kubernetes, strimzi, operator, statefulset]
versions: "Apache Kafka 4.3.1; Strimzi 1.3.1"
status: draft
updated: 2026-12-07
---

# Quiz: Kafka on Kubernetes

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why can brokers not just sit behind one shared Service?

- A) The licence forbids it
- B) A client needs a specific partition leader
- C) Services lack TCP
- D) Kafka uses UDP

<details><summary>Answer</summary>

**B.** Requests are not interchangeable.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Which Strimzi resource declares a topic?

- A) `ConfigMap`
- B) `KafkaConnect`
- C) `KafkaTopic`
- D) `KafkaNodePool`

<details><summary>Answer</summary>

**C.** The Topic Operator reconciles it.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How many controllers survive one failure?

- A) 1
- B) 2
- C) Any even number
- D) 3

<details><summary>Answer</summary>

**D.** A majority is needed.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 RF=3, min.isr=2, one replica already lags. Restarting another broker holding a replica:

- A) Stops `acks=all` writes
- B) Goes unnoticed
- C) Deletes the topic
- D) Grows the ISR

<details><summary>Answer</summary>

**A.** One in-sync replica remains.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 What does `rack.topologyKey` do?

- A) Adds partitions
- B) Spreads replicas over zones
- C) Creates zones
- D) Encrypts cross-zone traffic

<details><summary>Answer</summary>

**B.** Through `broker.rack`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why `deleteClaim: false`?

- A) Disables expansion
- B) Speeds up the disk
- C) Volumes survive cluster deletion
- D) Forbids deleting topics

<details><summary>Answer</summary>

**C.** Data protection.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does empty `--under-replicated-partitions` output mean?

- A) There are no topics
- B) The cluster is down
- C) Replication is off
- D) All replicas are in sync

<details><summary>Answer</summary>

**D.** Only problem partitions are listed.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A fourth broker was added and load did not change. Why?

- A) Partitions were not reassigned
- B) Clients need a restart
- C) The broker is a standby
- D) The controller prevents it

<details><summary>Answer</summary>

**A.** A rebalance is needed.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 The Kafka upgrade order:

- A) metadataVersion only
- B) Operator, Kafka version, then metadataVersion
- C) metadataVersion first
- D) Everything at once

<details><summary>Answer</summary>

**B.** It keeps rollback possible.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is deleting the Strimzi CRDs dangerous?

- A) The operator upgrades
- B) It is harmless
- C) All related resources and clusters are removed
- D) Only completion is lost

<details><summary>Answer</summary>

**C.** Cascading deletion.
→ [Expert theory](expert.en.md)

</details>
