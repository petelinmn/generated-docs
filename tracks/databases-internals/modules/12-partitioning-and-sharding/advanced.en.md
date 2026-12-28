---
title: "Partitioning and sharding: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 12-partitioning-and-sharding
part: 3
tags: [partitioning, sharding, partition-pruning, consistent-hashing, hash-partitioning, range-partitioning, shard-key, scatter-gather, postgres-fdw, hotspot]
versions: "PostgreSQL 17.5"
status: draft
updated: 2026-12-28
---

# Partitioning and sharding: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Sharding strategies

The shard is chosen by the **shard key**. The main ways:

- **By range**: a shard gets an interval of values. Range queries are fast (one shard is read), but **hotspots** are possible.
- **By hash**: shard = `hash(key) mod N`. The load is even but the order is lost.
- **Directory**: a separate table "key → shard"; flexible, but the directory becomes a bottleneck.

```mermaid
flowchart TD
    K["key id"] --> R{"way"}
    R -->|range| A["0–24999 → shard 0<br/>25000–49999 → shard 1<br/>50000–74999 → shard 2<br/>75000–99999 → shard 3"]
    R -->|hash| B["hash(id) mod 4 → shard"]
    R -->|directory| C["table id → shard"]
```

The range and hash ways on keys `0…99999` and four shards:

| Load | Range sharding | Hash sharding |
|---|---|---|
| the 10,000 newest keys (`90000…99999`) | shard 3: 10,000 | shards 0–3: 2440, 2544, 2549, 2467 |
| range query `40000…40099` | shard 1 is asked | all 4 shards are asked |

Range sharding sent all new writes to **one** shard: a hotspot while the others idle. The hash spread the writes almost evenly. But the range query went to one shard with range sharding and to all four with hash sharding. The choice depends on the load: many range queries — range (with measures against hotspots such as a "salt" prefix), point reads and writes — hash.


## Adding a node: `mod N` versus a ring

The scheme `hash(key) mod N` breaks when `N` changes: almost all keys change shard. A key with hash 22 lives on node `22 mod 4 = 2` with 4 nodes and on node `22 mod 5 = 2` with 5; a key with hash 23 stays at 3; but a key with hash 24 moves from 0 to 4. The remainders coincide only for a small part of hashes (4 of every 20 consecutive ones).

**Consistent hashing** places nodes and keys on a ring of hash values: a key belongs to the next node clockwise. An added node takes only the neighbouring arc.

```mermaid
flowchart LR
    N0(("n0")) -->|"keys of the arc → n1"| N1(("n1"))
    N1 -->|"keys of the arc → n4"| N4(("n4, new"))
    N4 -->|"keys of the arc → n2"| N2(("n2"))
    N2 -->|"keys of the arc → n3"| N3(("n3"))
    N3 -->|"keys of the arc → n0"| N0
```

Before `n4` appeared the whole arc from `n1` to `n2` belonged to `n2`; after it the part of the arc up to `n4` goes to the new node and the other boundaries do not change. For 100,000 keys going from 4 nodes to 5:

| Scheme | Share of keys that move | Where they move |
|---|---|---|
| `hash mod N` | 79.7% | to any node |
| ring | 19.4% (ideal 1/5 = 20%) | only to the new one |

With `mod N` almost all the data would have to be reshuffled; with a ring the other nodes give no data to each other.

A plain ring is uneven: one node may get a large share. The solution is **virtual nodes**: each physical node takes many points on the ring. For 5 nodes and 100,000 keys:

| Virtual nodes per node | Ratio of the most to the least loaded |
|---|---|
| 1 | 4.40 |
| 10 | 1.79 |
| 100 | 1.36 |
| 1000 | 1.05 |

The price is more ring metadata. The approach is used by Dynamo and the systems built on it.


## Sharding via `postgres_fdw`

PostgreSQL can assemble a partitioned table whose **partitions live on other servers** (foreign tables, `postgres_fdw`). It is a simple model of sharding: the coordinator knows the schema, the shards store data. The experiment: two databases `shard0` and `shard1` and a coordinator with hash partitions:

```sql
CREATE EXTENSION IF NOT EXISTS postgres_fdw SCHEMA public;
CREATE SERVER shard0 FOREIGN DATA WRAPPER postgres_fdw OPTIONS (host '127.0.0.1', port '55432', dbname 'shard0');
CREATE SERVER shard1 FOREIGN DATA WRAPPER postgres_fdw OPTIONS (host '127.0.0.1', port '55432', dbname 'shard1');
CREATE USER MAPPING FOR postgres SERVER shard0 OPTIONS (user 'postgres');
CREATE USER MAPPING FOR postgres SERVER shard1 OPTIONS (user 'postgres');
CREATE TABLE users (id int, name text) PARTITION BY HASH (id);
CREATE FOREIGN TABLE users_s0 PARTITION OF users FOR VALUES WITH (MODULUS 2, REMAINDER 0) SERVER shard0 OPTIONS (schema_name 'public', table_name 'users_local');
CREATE FOREIGN TABLE users_s1 PARTITION OF users FOR VALUES WITH (MODULUS 2, REMAINDER 1) SERVER shard1 OPTIONS (schema_name 'public', table_name 'users_local');
```

Let us insert 1000 rows through the coordinator and see how they spread:

```sql
SELECT tableoid::regclass AS shard_table, count(*) FROM users GROUP BY 1 ORDER BY 1;
```

```text
 shard_table | count
-------------+-------
 users_s0    |   535
 users_s1    |   465
(2 rows)
```

Each row went to "its" partition. Let us confirm physically that the data lies in different databases:

```text
shard0> SELECT count(*) FROM users_local;
 count
-------
   535
(1 row)
shard1> SELECT count(*) FROM users_local;
 count
-------
   465
(1 row)
```

535 + 465 = 1000. Now the query plans. A query by the shard key:

```sql
EXPLAIN (COSTS OFF, VERBOSE) SELECT name FROM users WHERE id = 42;
```

```text
                             QUERY PLAN
---------------------------------------------------------------------
 Foreign Scan on di12.users_s0 users
   Output: users.name
   Remote SQL: SELECT name FROM public.users_local WHERE ((id = 42))
(3 rows)
```

The planner pruned the extra shard: one `Foreign Scan` remained and the query `... WHERE id = 42` goes to the shard. A query not by the key:

```sql
EXPLAIN (COSTS OFF) SELECT name FROM users WHERE name = 'user42';
```

```text
               QUERY PLAN
----------------------------------------
 Append
   ->  Foreign Scan on users_s0 users_1
   ->  Foreign Scan on users_s1 users_2
(3 rows)
```

An `Append` over both shards: the query went to all. The result is the same (the `user42` row was found), but the cost differs: the first query touches one server, the second all of them.

## Scatter and gather

A query without the shard key runs by **scatter–gather**: the coordinator sends it to every shard and merges the answers. For `ORDER BY ... LIMIT n` every shard returns only its own `n` best rows and the coordinator picks the final `n` from them. Top 5 of 10,000 rows on four shards:

```mermaid
sequenceDiagram
    participant C as Coordinator
    participant S as Shards 0–3
    C->>S: ORDER BY score DESC LIMIT 5 (to all four)
    S-->>C: 5 rows from each, 20 in total
    Note over C: merge and take the 5 best
```

| Query | Shards asked | Rows sent to the coordinator |
|---|---|---|
| lookup by `id` (the shard key) | 1 | 1 |
| top 5 by `score` | 4 | 20 of 10,000 |

The result matches the answer of a single database: a row of the overall top 5 is necessarily in the top 5 of its shard. The less data the shards return, the cheaper the gathering: that is why aggregates and `LIMIT` are pushed to the shards.


## What is harder across several servers

- **Joins** between tables with different keys require sending data between shards; a good key keeps related rows together (for example a customer's orders on the same shard as the customer).
- **Transactions** across shards require coordination ([module 13](../13-distributed-transactions/basics.en.md)).
- **Secondary indexes**: local (on each shard, a lookup by them goes to all shards) or global (partitioned by the index value; more costly to update).
- **Rebalancing** (resharding): moving data when shards are added — a ring with virtual nodes moves the minimum.

## Operations checklist

- The shard key is chosen by the most frequent queries and an even distribution; monotonic keys (time, auto-increment) are not used as the sole range key.
- Related tables are sharded by one key.
- Queries without the shard key are known and their count and cost are estimated.
- Rebalancing is thought through before there is much data.
- For partitioning inside one database a process to create and drop partitions is set up in advance.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Table Partitioning](https://www.postgresql.org/docs/17/ddl-partitioning.html)
- [PostgreSQL 17: postgres_fdw](https://www.postgresql.org/docs/17/postgres-fdw.html)
- [PostgreSQL 17: CREATE TABLE (PARTITION BY, PARTITION OF)](https://www.postgresql.org/docs/17/sql-createtable.html)
- Karger et al. Consistent Hashing and Random Trees, STOC 1997
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 6 (O'Reilly)
- Alex Petrov. Database Internals, part II (O'Reilly)
