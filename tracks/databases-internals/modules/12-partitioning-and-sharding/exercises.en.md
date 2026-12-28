---
title: "Exercises: partitioning and sharding"
lang: en
track: databases-internals
kind: module
doc: exercises
slug: 12-partitioning-and-sharding
part: 3
tags: [partitioning, sharding, partition-pruning, consistent-hashing, hash-partitioning, range-partitioning, shard-key, scatter-gather, postgres-fdw, hotspot]
status: draft
updated: 2026-12-28
---

# Exercises: partitioning and sharding

🌐 [Русский](exercises.ru.md) · **English**

Design and database tasks; answers are under spoilers.

## 1. List partitions

Create a table partitioned by a list of countries (`PARTITION BY LIST (country)`) with a default partition. Show pruning.

<details><summary>Hint</summary>

`FOR VALUES IN ('NL', 'DE')`.

</details>

<details><summary>Solution</summary>

`CREATE TABLE t (id int, country text) PARTITION BY LIST (country); CREATE TABLE t_eu PARTITION OF t FOR VALUES IN ('NL','DE'); CREATE TABLE t_other PARTITION OF t DEFAULT;` — `EXPLAIN … WHERE country = 'NL'` reads one partition.

</details>

## 2. Rendezvous hashing

How is a node chosen in rendezvous hashing, and what share of keys moves when a node is added, compared with the ring?

<details><summary>Hint</summary>

The node for a key is the one with the largest value of `hash(key, node)`.

</details>

<details><summary>Solution</summary>

≈ 1/(N+1) of keys move, all to the new node; no ring is needed, but choosing a node costs O(N).

</details>

## 3. A salt for a hotspot

Change range sharding so that new writes with growing keys spread over 4 shards and explain what happens to reads.

<details><summary>Hint</summary>

Prefix the key with `hash(key) % 4`.

</details>

<details><summary>Solution</summary>

A composite key `(hash(key) % 4, key)` spreads writes evenly; a range query now goes to all 4 shards with a subsequent merge.

</details>

## 4. Your own directory

Describe a directory-based sharding scheme "key → shard" and two of its drawbacks.

<details><summary>Hint</summary>

What happens if the directory is lost?

</details>

<details><summary>Solution</summary>

A mapping table is stored separately and cached by clients; it lets individual keys be moved. Drawbacks: the directory is a single point of failure and a bottleneck; it must be replicated and kept consistent.

</details>
