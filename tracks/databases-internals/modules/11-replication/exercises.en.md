---
title: "Exercises: replication"
lang: en
track: databases-internals
kind: module
doc: exercises
slug: 11-replication
part: 3
tags: [replication, streaming-replication, logical-replication, replication-lag, failover, synchronous-replication, replication-slot, read-your-writes, wal-shipping, logical-decoding]
status: draft
updated: 2026-12-28
---

# Exercises: replication

🌐 [Русский](exercises.ru.md) · **English**

Analysis and database tasks; answers are under spoilers.

## 1. Monotonic reads

How should a client's reads be routed to replicas so that time does not go backwards for it? Explain why the method works.

<details><summary>Hint</summary>

Choose the replica by a hash of the client identifier.

</details>

<details><summary>Solution</summary>

One client always reads from one replica: its value only gets newer with time, so the client will not see `v2` and then `v1`.

</details>

## 2. Quorum

There are three replicas and the primary acknowledges a write after two of them received it. Find how many acknowledged writes are lost on a leader failure and what the write latency is.

<details><summary>Hint</summary>

The acknowledgement comes from the second-fastest replica.

</details>

<details><summary>Solution</summary>

The acknowledgement comes after 2 of 3 replicas: the chosen "best" replica has all acknowledged writes; the latency equals the second-smallest delivery delay.

</details>

## 3. Lag monitoring

Write a query for the replica showing the apply backlog in bytes and the pause flag.

<details><summary>Hint</summary>

`pg_wal_lsn_diff`, `pg_last_wal_receive_lsn`, `pg_last_wal_replay_lsn`.

</details>

<details><summary>Solution</summary>

`SELECT pg_wal_lsn_diff(pg_last_wal_receive_lsn(), pg_last_wal_replay_lsn()) AS backlog_bytes, pg_is_wal_replay_paused() AS paused;`

</details>

## 4. A logical subscription

Describe the steps to replicate the table `orders` into another database and what to do about DDL when a column is added.

<details><summary>Hint</summary>

`wal_level = logical`, a publication, a table at the subscriber, a subscription.

</details>

<details><summary>Solution</summary>

`wal_level = logical`; `CREATE PUBLICATION … FOR TABLE orders`; create the same table at the subscriber; `CREATE SUBSCRIPTION …`. A new column is added at the subscriber first and then on the primary (DDL is not replicated).

</details>
