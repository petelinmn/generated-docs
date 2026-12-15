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
updated: 2026-12-15
---

# Exercises: replication

🌐 [Русский](exercises.ru.md) · **English**

Solutions with code are under spoilers; run them yourself.

## 1. Monotonicity in the model

Add a `read_sticky(client, t, key)` method to `Cluster` that pins a client to one replica. Show that time no longer goes backwards for the client.

<details><summary>Hint</summary>

Choose the replica by `hash(client) % len(delays)`.

</details>

<details><summary>Solution</summary>

One client always reads from one replica: its value only gets newer with time, so the client will not see `v2` and then `v1`.

</details>

## 2. Quorum in the model

For a `Cluster` with three replicas and `sync=2` find how many acknowledged writes are lost on a leader failure and what the write latency is.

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
