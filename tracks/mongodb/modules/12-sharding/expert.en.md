---
title: "Sharding: expert theory"
lang: en
track: mongodb
kind: module
doc: expert
slug: 12-sharding
part: 3
tags: [mongodb, sharding, shard-key, mongos, balancer]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Sharding: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Ranges and the balancer

The key space is split into ranges (chunks, 128 MiB by default). The balancer moves ranges when the difference of data volume between shards exceeds a threshold. Migration runs in the background and creates load; a window is set for it.

## Changing the key

`reshardCollection` rebuilds a collection by a new key (since 5.0); `refineCollectionShardKey` adds a suffix. The key is costly to change, so it is chosen in advance.

## When to shard

When one replica set cannot cope with volume, working set memory or writes. Before that: indexes, the model, vertical scaling.

## Reference

| Command | Action |
|---|---|
| `sh.addShard` | add a shard |
| `sh.shardCollection` | choose a key (`1` range, `"hashed"`) |
| `sh.status()` | cluster state |
| `db.coll.getShardDistribution()` | distribution |
| `sh.startBalancer`, `sh.stopBalancer` | the balancer |
| `reshardCollection` | a new key |
| zones (`sh.addShardToZone`) | pinning data to regions |

## Gotchas

### Gotcha 1. Low cardinality of the key

Ranges cannot be split, jumbo chunks appear.

### Gotcha 2. Queries without the key

Each goes to all shards: the cluster does not scale such reads.

### Gotcha 3. Connecting to a shard directly

Bypasses `mongos` and metadata; orphaned documents may be seen.

## Code review checklist

- [ ] The key is in frequent queries
- [ ] Not monotonic and of high cardinality
- [ ] Unique indexes start with the key
- [ ] The application goes through `mongos`
- [ ] The balancer window is considered
- [ ] Sharding is really needed

## Interview questions

**1. What does `mongos` do?**

<details><summary>Answer</summary>

Routes queries by metadata.

</details>

**2. What is a shard key?**

<details><summary>Answer</summary>

The field(s) by which data is split.

</details>

**3. Hashed against range?**

<details><summary>Answer</summary>

Evenness against efficient range queries.

</details>

**4. What is scatter-gather?**

<details><summary>Answer</summary>

A query to all shards.

</details>

**5. Why is a monotonic key bad?**

<details><summary>Answer</summary>

All writes go into one range.

</details>

**6. Trick: can the key be changed?**

<details><summary>Answer</summary>

Yes, resharding, but it is costly.

</details>

**7. What is a jumbo chunk?**

<details><summary>Answer</summary>

A range that cannot be split and moved in the usual way.

</details>

**8. Where is the metadata?**

<details><summary>Answer</summary>

On config servers.

</details>

**9. The uniqueness restriction?**

<details><summary>Answer</summary>

The key must be a prefix of the unique index.

</details>

**10. When not to shard?**

<details><summary>Answer</summary>

While one replica set is enough.

</details>

## Cheat sheet

```text
mongos -> shards (replica sets) + config servers
key: high cardinality, even, not monotonic, used in queries
hashed = spread writes; range = targeted range scans
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [MongoDB Manual: Sharding](https://www.mongodb.com/docs/manual/sharding/)
- [MongoDB Manual: Shard keys](https://www.mongodb.com/docs/manual/core/sharding-shard-key/)
- [MongoDB Manual: Choose a shard key](https://www.mongodb.com/docs/manual/core/sharding-choose-a-shard-key/)
- [MongoDB Manual: Balancer](https://www.mongodb.com/docs/manual/core/sharding-balancer-administration/)
- [MongoDB Manual: Resharding](https://www.mongodb.com/docs/manual/core/sharding-reshard-a-collection/)
