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
updated: 2026-12-08
---

# Quiz: Kafka on Kubernetes

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does a client get from the bootstrap server?

- A) The CA certificate
- B) Metadata with broker addresses
- C) All topic data
- D) Only its offset

<details><summary>Answer</summary>

**B.** It then talks to leaders directly.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Why can brokers not just sit behind one shared Service?

- A) Kafka uses UDP
- B) The licence forbids it
- C) A client needs a specific partition leader
- D) Services lack TCP

<details><summary>Answer</summary>

**C.** Requests are not interchangeable.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Which Strimzi resource declares a topic?

- A) `KafkaNodePool`
- B) `ConfigMap`
- C) `KafkaConnect`
- D) `KafkaTopic`

<details><summary>Answer</summary>

**D.** The Topic Operator reconciles it.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 How many controllers survive one failure?

- A) 3
- B) 1
- C) 2
- D) Any even number

<details><summary>Answer</summary>

**A.** A majority is needed.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 RF=3, min.isr=2, one replica already lags. Restarting another broker holding a replica:

- A) Grows the ISR
- B) Stops `acks=all` writes
- C) Goes unnoticed
- D) Deletes the topic

<details><summary>Answer</summary>

**B.** One in-sync replica remains.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `rack.topologyKey` do?

- A) Encrypts cross-zone traffic
- B) Adds partitions
- C) Spreads replicas over zones
- D) Creates zones

<details><summary>Answer</summary>

**C.** Through `broker.rack`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why `deleteClaim: false`?

- A) Forbids deleting topics
- B) Disables expansion
- C) Speeds up the disk
- D) Volumes survive cluster deletion

<details><summary>Answer</summary>

**D.** Data protection.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 What does empty `--under-replicated-partitions` output mean?

- A) All replicas are in sync
- B) There are no topics
- C) The cluster is down
- D) Replication is off

<details><summary>Answer</summary>

**A.** Only problem partitions are listed.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🔴 A fourth broker was added and load did not change. Why?

- A) The controller prevents it
- B) Partitions were not reassigned
- C) Clients need a restart
- D) The broker is a standby

<details><summary>Answer</summary>

**B.** A rebalance is needed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 The Kafka upgrade order:

- A) Everything at once
- B) metadataVersion only
- C) Operator, Kafka version, then metadataVersion
- D) metadataVersion first

<details><summary>Answer</summary>

**C.** It keeps rollback possible.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 Why is deleting the Strimzi CRDs dangerous?

- A) Only completion is lost
- B) The operator upgrades
- C) It is harmless
- D) All related resources and clusters are removed

<details><summary>Answer</summary>

**D.** Cascading deletion.
→ [Expert theory](expert.en.md)

</details>
