---
title: "Quiz: high availability"
lang: en
track: mssql
kind: module
doc: quiz
slug: 11-high-availability
part: 3
tags: [mssql,high-availability,always-on,replication,log-shipping,failover]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Quiz: high availability

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is RPO?

<details><summary>Answer</summary>

Tolerable data loss. → [Basics](basics.en.md)

</details>

## 2. 🟢 Where is an FCI's data?

<details><summary>Answer</summary>

On shared storage, one copy. → [Basics](basics.en.md)

</details>

## 3. 🟢 Does an AG replace backups?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 4. 🟢 Does log shipping fail over automatically?

<details><summary>Answer</summary>

No. → [Basics](basics.en.md)

</details>

## 5. 🟡 The price of synchronous commit?

<details><summary>Answer</summary>

Transaction latency. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does `CLUSTER_TYPE = NONE` give?

<details><summary>Answer</summary>

A group without a cluster manager, for read scale. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 What can you do with an asynchronous replica in a disaster?

<details><summary>Answer</summary>

Forced failover with possible loss. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 Maximum synchronous replicas?

<details><summary>Answer</summary>

Five including the primary. → [Expert](expert.en.md)

</details>

## 9. 🔴 Select limits of a basic AG

- [ ] A) one database
- [ ] B) two replicas
- [ ] C) reads on the secondary
- [ ] D) backups on the secondary

<details><summary>Answer</summary>

**A, B.** There are no reads or backups on the secondary. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: design protection for an online shop with two sites.

<details><summary>Key points of a good answer</summary>

RPO/RTO; a synchronous replica nearby, an asynchronous one at the other site; backups outside both; a listener and retries; drills.

→ [Expert](expert.en.md)

</details>
