---
title: "Partitioning and sharding: expert"
lang: en
track: databases-internals
kind: module
doc: expert
slug: 12-partitioning-and-sharding
part: 3
tags: [partitioning, sharding, partition-pruning, consistent-hashing, hash-partitioning, range-partitioning, shard-key, scatter-gather, postgres-fdw, hotspot]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Partitioning and sharding: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**How PostgreSQL chooses a partition.** For range and list partitions the key is looked up by binary search over the bounds, for hash partitions a hash is computed and the remainder is taken. Pruning is done at planning time (for constants, verified in `EXPLAIN`) and at run time (for parameters and subqueries — "runtime pruning"). The parameter `enable_partition_pruning` is on by default (verified).

**Partition-wise operations.** The parameters `enable_partitionwise_join` and `enable_partitionwise_aggregate` (off by default): then joins and aggregation of two tables partitioned by the same key run pairwise by partition. ⚠️ From documentation.

**Indexes.** An index of a partitioned table is a set of per-partition indexes; there is no global index across partitions, so uniqueness is guaranteed only when the partition key is part of the index key (verified by the PRIMARY KEY error).

**Partition count.** Thousands of partitions increase planning time and memory use; the practical limit is hundreds. ⚠️ From documentation and experience.

**Consistent hashing.** Nodes and keys are mapped to a ring; a key belongs to the nearest node clockwise. Virtual nodes reduce load variance (verified: 4.40 → 1.05) and allow giving more powerful nodes more points. An alternative is **rendezvous hashing** (highest random weight): a key belongs to the node with the highest `hash(key, node)`; no ring is needed. ⚠️ From literature.

**Placement in real systems.** Cassandra and Dynamo use a ring with virtual nodes; Redis Cluster divides keys into 16,384 slots and assigns slots to nodes; MongoDB and CockroachDB divide the space into ranges and move ranges between nodes; Citus and Vitess implement sharding on top of PostgreSQL and MySQL with a coordinator. ⚠️ From documentation.

**Hot keys.** Even with hashing, one popular key overloads its shard. Solutions: adding a "salt" to the key (writes are spread, reads are gathered from all), caching, key splitting.

**Secondary indexes in sharding.** A local index: writes are fast, a lookup by it is scatter–gather (verified by the scheme above); a global index: lookups are fast but a write touches several shards and needs a distributed transaction.

> ⚠️ Verify: partition-wise joins and aggregates, rendezvous hashing, the internals of Redis Cluster, MongoDB, CockroachDB, Citus, Vitess and partition count limits are described from documentation and literature (Karger et al., 1997; DeCandia et al., 2007); partitions, pruning, the key constraint, `ATTACH`/`DETACH`, hash partitions, consistent hashing, virtual nodes, `postgres_fdw` and scatter–gather were verified by running.

## Reference

| Strategy | Pros | Cons |
|---|---|---|
| Range | fast range queries; one shard per range | hotspots with monotonic keys (all 10,000 writes on one shard) |
| Hash `mod N` | even load (9868–10067 rows per partition) | order lost; changing `N` moves 79.7% of keys |
| A ring with virtual nodes | adding a node moves ~1/N (19.4%) | ring metadata; order lost |
| Directory | flexible placement | the directory is a bottleneck |

| Indicator | Value (verified) |
|---|---|
| virtual nodes 1 / 10 / 100 / 1000 | skew 4.40 / 1.79 / 1.36 / 1.05 |
| `enable_partition_pruning` | on |
| rows in `shard0` / `shard1` of 1000 | 535 / 465 |
| scatter–gather for top 5 | 20 rows to the coordinator out of 10,000 |

| PostgreSQL operation | What it does |
|---|---|
| `PARTITION BY RANGE / LIST / HASH` | declares the splitting method |
| `PARTITION OF … DEFAULT` | accepts rows outside the ranges |
| `ATTACH` / `DETACH PARTITION` | attach / detach a partition |
| `postgres_fdw` + `FOREIGN TABLE … PARTITION OF` | a partition on another server |

## Gotchas

### Gotcha 1. A primary key without the partition key

`PRIMARY KEY (id)` on a table partitioned by `ts` is forbidden: uniqueness is checked within a partition (verified).

### Gotcha 2. A condition not on the key reads all partitions

`WHERE payload = 'x'` gave an `Append` over all four (verified).

### Gotcha 3. A row outside the ranges without `DEFAULT`

It would raise an error; with a default partition a 2030 row went to `events_default` (verified), and it grows unattended.

### Gotcha 4. `mod N` when the node count changes

79.7% of keys change shard at 4→5 (verified); use a ring or slots.

### Gotcha 5. A range by time is a hotspot

All new writes go to the last shard (10,000 of 10,000, verified).

### Gotcha 6. A query without the shard key is costly

`WHERE name = …` gave an `Append` over both shards (verified); with hundreds of shards — hundreds of queries.

## Code review checklist

- [ ] The partition key matches the conditions of frequent queries; pruning is checked via `EXPLAIN`.
- [ ] There is a process for creating future partitions and dropping old ones (`DETACH` + `DROP`).
- [ ] The default partition is monitored: data must not pile up in it.
- [ ] A key without hotspots and without monotonic growth is chosen for sharding.
- [ ] The placement scheme survives adding nodes (a ring, slots), not `mod N`.
- [ ] Queries without the shard key are accounted for and limited.
- [ ] Related tables are sharded by one key.

## Interview questions

**1. How does partitioning differ from sharding?**

<details><summary>Answer</summary>

Partitioning is inside one database, sharding is across servers.

</details>

**2. What is partition pruning?**

<details><summary>Answer</summary>

The planner does not read partitions that do not match the partition key condition: the date query read one of four.

</details>

**3. (Trick) (Trick) Why can't you create `PRIMARY KEY (id)` on a table partitioned by `ts`?**

<details><summary>Answer</summary>

Uniqueness is checked within a partition; the key must include the partition column (verified).

</details>

**4. How to quickly delete old data from a partitioned table?**

<details><summary>Answer</summary>

`DETACH PARTITION` and `DROP TABLE`: no `DELETE` and no `VACUUM`.

</details>

**5. What is bad about range sharding by time?**

<details><summary>Answer</summary>

A hotspot: all new writes go to the last shard (10,000 of 10,000).

</details>

**6. (Trick) (Trick) How many keys move under `hash mod N` when the nodes go from 4 to 5?**

<details><summary>Answer</summary>

About 80% (79.7%), not 20%; with a ring — 19.4%.

</details>

**7. What are virtual nodes for?**

<details><summary>Answer</summary>

They even out the load on the ring: skew 4.40 with one point, 1.05 with a thousand.

</details>

**8. How does scatter–gather work for `ORDER BY … LIMIT n`?**

<details><summary>Answer</summary>

Each shard returns its own `n` best rows, the coordinator picks the final `n` (20 rows of 10,000).

</details>

**9. How does `postgres_fdw` enable sharding?**

<details><summary>Answer</summary>

The table's partitions are foreign tables on other servers; the planner prunes extra shards by the key.

</details>

**10. What is a hot key and how to fight it?**

<details><summary>Answer</summary>

One popular key overloads its shard; salting the key, caching, key splitting. ⚠️ From literature.

</details>

**11. What is worse about a local secondary index in sharding?**

<details><summary>Answer</summary>

A lookup by it goes to all shards (scatter–gather).

</details>

**12. How does Redis Cluster distribute keys?**

<details><summary>Answer</summary>

16,384 slots, slots are assigned to nodes. ⚠️ From documentation.

</details>

## Cheat sheet

```text
partitions: PARTITION BY RANGE/LIST/HASH; pruning when the key is in WHERE; a PK includes the key
DETACH+DROP instead of DELETE; watch the DEFAULT partition
hash mod N: 79.7% of keys move; ring: 19.4%; vnodes even out (4.40→1.05)
sharding: by key — one shard, without a key — all (scatter–gather)
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL 17: Table Partitioning](https://www.postgresql.org/docs/17/ddl-partitioning.html)
- [PostgreSQL 17: postgres_fdw](https://www.postgresql.org/docs/17/postgres-fdw.html)
- [PostgreSQL 17: CREATE TABLE (PARTITION BY, PARTITION OF)](https://www.postgresql.org/docs/17/sql-createtable.html)
- Karger et al. Consistent Hashing and Random Trees, STOC 1997
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 6 (O'Reilly)
- Alex Petrov. Database Internals, part II (O'Reilly)
