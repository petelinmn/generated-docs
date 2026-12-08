---
title: "Quiz: replication and sharding"
lang: en
track: clickhouse
kind: module
doc: quiz
slug: 11-replication-and-sharding
part: 3
tags: [clickhouse, replication, sharding, clickhouse-keeper, distributed-table, quorum]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Quiz: replication and sharding

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is the difference between shards and replicas?

a) это синонимы / they are synonyms
b) шарды — разные данные, реплики — копии / shards hold different data, replicas copies
c) реплики — разные данные / replicas hold different data

<details><summary>Answer</summary>

**b.** Shards scale capacity, replicas protect against failure.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does the code print on two shards with the key `id`?

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;
CREATE TABLE shop.q ON CLUSTER learn_shards (id UInt32) ENGINE = MergeTree ORDER BY id;
CREATE TABLE shop.q_all ON CLUSTER learn_shards AS shop.q
ENGINE = Distributed(learn_shards, shop, q, id);
INSERT INTO shop.q_all SELECT number FROM numbers(7) SETTINGS distributed_foreground_insert = 1;
SELECT (SELECT count() FROM shop.q) AS local, count() AS total FROM shop.q_all;
```

<details><summary>Answer</summary>

`4, 7`: the even 0, 2, 4, 6 are on the first shard, seven rows in total.

→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does ClickHouse Keeper store?

a) копии всех данных / copies of all data
b) метаданные и журнал репликации / metadata and the replication log
c) результаты запросов / query results

<details><summary>Answer</summary>

**b.** Replicas transfer parts to each other directly.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `ON CLUSTER` do?

a) реплицирует строки / replicates rows
b) выполняет DDL на всех узлах кластера / runs DDL on every node of the cluster
c) создаёт `Distributed` / creates a `Distributed` table

<details><summary>Answer</summary>

**b.** Only a `Replicated…` engine replicates rows.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does a successful insert into `Distributed` mean with default settings?

a) строки на всех шардах / the rows are on all shards
b) часть строк может ждать отправки в локальной очереди / some rows may be waiting in a local queue
c) строки на двух репликах / the rows are on two replicas

<details><summary>Answer</summary>

**b.** `distributed_foreground_insert = 0`.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Which statements about replication are true? (several)

a) вставлять можно на любую реплику / you can insert on any replica
b) она асинхронна / it is asynchronous
c) `DROP PARTITION` реплицируется / `DROP PARTITION` is replicated
d) она заменяет резервные копии / it replaces backups

<details><summary>Answer</summary>

**a, b, c.** Point c is exactly why replication is not a backup.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Find the problem: events are sharded by `toYYYYMM(ts)`.

<details><summary>Answer</summary>

All current inserts go to one shard while the others idle, and queries over fresh data load only it too. The key must spread writes evenly, for example a hash of the user.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 An insert with `insert_quorum = 2` timed out. What about the data?

a) точно отменены / certainly rolled back
b) статус неизвестен, на первой реплике могут быть / status unknown, they may be on the first replica
c) точно записаны на две / certainly written to two

<details><summary>Answer</summary>

**b.** Retry the same block: deduplication protects you.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why did a `SELECT` over `Distributed` suddenly return half the numbers without errors?

<details><summary>Answer</summary>

Probably `skip_unavailable_shards` is on and one of two shards is unreachable. Other causes: an undelivered send queue or inserts bypassing `Distributed`. Check `system.clusters`, `system.distribution_queue` and counts by `_shard_num`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: 20 TB of events growing 100 GB a day, reports per customer, losing one server must be tolerated. Describe the topology.

<details><summary>Key points of a good answer</summary>

- Estimate compressed volume and load: how many shards are really needed.
- At least 2 replicas per shard in different zones; 3 separate Keeper nodes.
- A hash of the customer as the sharding key (check skew), `ORDER BY` starting with the customer.
- Big insert blocks with retries; `Distributed` for reading only or with synchronous inserts.
- Separately: backups, TTL or cold storage, monitoring of queues and lag.

→ [Expert](expert.en.md)

</details>
