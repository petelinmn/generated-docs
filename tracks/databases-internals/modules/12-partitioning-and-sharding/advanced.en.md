---
title: "Partitioning and sharding: advanced"
lang: en
track: databases-internals
kind: module
doc: advanced
slug: 12-partitioning-and-sharding
part: 3
tags: [partitioning, sharding, partition-pruning, consistent-hashing, hash-partitioning, range-partitioning, shard-key, scatter-gather, postgres-fdw, hotspot]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Partitioning and sharding: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Sharding strategies

The shard is chosen by the **shard key**. The main ways:

- **By range**: a shard gets an interval of values. Range queries are fast (one shard is read), but **hotspots** are possible.
- **By hash**: shard = `hash(key) mod N`. The load is even, but order is lost.
- **Directory**: a separate "key → shard" table; flexible, but the directory becomes a bottleneck.

Let us compare range and hash on the 10,000 newest rows with monotonically growing keys and on a range query:

```python
import hashlib, bisect

def h(key):
    """A stable 64-bit hash (Python's built-in hash() is randomized per process)."""
    return int.from_bytes(hashlib.sha256(str(key).encode()).digest()[:8], "big")

def mod_shard(key, n):
    return h(key) % n

class Ring:
    """Consistent hashing: nodes (with virtual nodes) are points on a ring; a key goes to the next point clockwise."""
    def __init__(self, nodes, vnodes=100):
        self.points = sorted((h(f"{node}#{v}"), node) for node in nodes for v in range(vnodes))
        self.keys = [p for p, _ in self.points]

    def shard(self, key):
        i = bisect.bisect(self.keys, h(key)) % len(self.points)
        return self.points[i][1]
```

```python
# (h, mod_shard from above)
from collections import Counter
N = 4
bounds = [25_000, 50_000, 75_000]                       # range sharding of ids 0..99_999 into 4 ranges
def range_shard(k): return bisect.bisect(bounds, k)
recent = range(90_000, 100_000)                         # the newest 10 000 rows: monotonically growing keys
print("range sharding, newest keys :", dict(sorted(Counter(range_shard(k) for k in recent).items())))
print("hash  sharding, newest keys :", dict(sorted(Counter(mod_shard(k, N) for k in recent).items())))
print("range scan of ids 40000..40099 touches shards:", sorted({range_shard(k) for k in range(40_000, 40_100)}))
print("hash  scan of ids 40000..40099 touches shards:", sorted({mod_shard(k, N) for k in range(40_000, 40_100)}))
```

```text
range sharding, newest keys : {3: 10000}
hash  sharding, newest keys : {0: 2440, 1: 2544, 2: 2549, 3: 2467}
range scan of ids 40000..40099 touches shards: [1]
hash  scan of ids 40000..40099 touches shards: [0, 1, 2, 3]
```

Range sharding sent all new writes to **one** shard (shard 3 got all 10,000): a hotspot, the rest idle. Hash spread the writes almost evenly. On the other hand the range query `40000..40099` went to one shard with range sharding and to all four with hash sharding. The choice depends on the workload: with many range queries — range (with measures against hotspots, for example a "salt" prefix), with point reads and writes — hash.

## Adding a node: `mod N` versus a ring

The scheme `hash(key) mod N` breaks when `N` changes: almost all keys change shard.

```python
# (h, mod_shard, Ring from above)
keys = list(range(100_000))
before = {k: mod_shard(k, 4) for k in keys}
after = {k: mod_shard(k, 5) for k in keys}
print("mod N: keys that change shard when 4 -> 5 nodes:", sum(before[k] != after[k] for k in keys) / len(keys))
r4, r5 = Ring(["n0", "n1", "n2", "n3"]), Ring(["n0", "n1", "n2", "n3", "n4"])
moved = sum(r4.shard(k) != r5.shard(k) for k in keys) / len(keys)
print("ring  : keys that change shard when 4 -> 5 nodes:", round(moved, 3), "(ideal 1/5 = 0.2)")
only_new = all(r5.shard(k) == "n4" for k in keys if r4.shard(k) != r5.shard(k))
print("every moved key went to the new node:", only_new)
```

```text
mod N: keys that change shard when 4 -> 5 nodes: 0.7965
ring  : keys that change shard when 4 -> 5 nodes: 0.194 (ideal 1/5 = 0.2)
every moved key went to the new node: True
```

Going from 4 nodes to 5, **79.7%** of keys move under `mod N` — nearly all the data would have to be reshuffled. **Consistent hashing** places nodes and keys on a ring of hash values: a key belongs to the next node clockwise. The added node takes only neighboring segments: **19.4%** moved (the ideal is 1/5 = 20%), and all the keys went to the new node. The other nodes do not give data to each other.

A plain ring is uneven: one node may get a large share. The solution is **virtual nodes**: each physical node occupies many points on the ring:

```python
# (h, Ring from above)
from collections import Counter
keys = range(100_000)
for vn in (1, 10, 100, 1000):
    ring = Ring([f"n{i}" for i in range(5)], vnodes=vn)
    load = Counter(ring.shard(k) for k in keys)
    print(f"virtual nodes per node: {vn:>4}   max/min load: {max(load.values()) / min(load.values()):.2f}")
```

```text
virtual nodes per node:    1   max/min load: 4.40
virtual nodes per node:   10   max/min load: 1.79
virtual nodes per node:  100   max/min load: 1.36
virtual nodes per node: 1000   max/min load: 1.05
```

The ratio of the most to the least loaded node falls from 4.40 with one point per node to 1.05 with a thousand. The price is more ring metadata. The approach is used by Dynamo and systems based on it.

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

A query without the shard key runs by the **scatter–gather** scheme: the coordinator sends it to all shards and merges the answers. For `ORDER BY ... LIMIT n` each shard returns only its own `n` best rows, and the coordinator picks the final `n` from them:

```python
import heapq, random
random.seed(3)
N_SHARDS = 4
shards = [[] for _ in range(N_SHARDS)]
for uid in range(10_000):
    shards[h(uid) % N_SHARDS].append({"id": uid, "score": random.randint(0, 1_000_000)})

def get_by_id(uid):
    """The shard key is known: one shard is asked."""
    s = h(uid) % N_SHARDS
    return next(r for r in shards[s] if r["id"] == uid), 1

def top_n(n):
    """ORDER BY score DESC LIMIT n has no shard key: scatter to every shard, gather and merge."""
    partial = [heapq.nlargest(n, rows, key=lambda r: r["score"]) for rows in shards]      # each shard returns only n rows
    return heapq.nlargest(n, [r for part in partial for r in part], key=lambda r: r["score"]), N_SHARDS, sum(len(p) for p in partial)
```

```python
# (h, shards, get_by_id, top_n from above)
row, touched = get_by_id(4242)
print("lookup by id: shards asked =", touched)
best, touched, rows_moved = top_n(5)
print("top 5 by score: shards asked =", touched, " rows sent to the coordinator =", rows_moved, "of", sum(len(s) for s in shards))
everything = sorted((r for s in shards for r in s), key=lambda r: -r["score"])[:5]
print("matches the answer of a single database:", best == everything)
```

```text
lookup by id: shards asked = 1
top 5 by score: shards asked = 4  rows sent to the coordinator = 20 of 10000
matches the answer of a single database: True
```

A lookup by `id` asked one shard. The top 5 asked all four, but the coordinator received only 20 rows of 10,000 and the result matched the answer of a single database. The less data shards return, the cheaper the gather: so aggregates and `LIMIT` are pushed down to the shards.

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
