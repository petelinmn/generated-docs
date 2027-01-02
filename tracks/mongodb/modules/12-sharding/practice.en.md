---
title: "Practicum: Sharding"
lang: en
track: mongodb
kind: module
doc: practice
slug: 12-sharding
part: 3
tags: [mongodb, sharding, shard-key, mongos, balancer]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Practicum: Sharding

🌐 [Русский](practice.ru.md) · **English**

A cluster of two shards is assembled, and it shows how the key spreads documents and which queries go to all shards at once.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker, a bash terminal and about 2 GB of memory are needed. `cfg` keeps the cluster map, `sh1` and `sh2` the data, `router` accepts queries.

```bash
docker network create shard-net >/dev/null
docker run -d --name cfg --network shard-net mongo:8 mongod --configsvr --replSet cfg --port 27019 --bind_ip_all >/dev/null
for n in sh1 sh2; do docker run -d --name $n --network shard-net mongo:8 mongod --shardsvr --replSet $n --port 27018 --bind_ip_all --wiredTigerCacheSizeGB 0.25 >/dev/null; done
init() { until docker exec $1 mongosh --quiet --port $2 --eval "rs.initiate({ _id: '$1', members: [{ _id: 0, host: '$1:$2' }] }).ok" 2>/dev/null; do sleep 1; done; }
init cfg 27019; init sh1 27018; init sh2 27018
docker run -d --name router --network shard-net mongo:8 mongos --configdb cfg/cfg:27019 --bind_ip_all >/dev/null
m() { docker exec -i router mongosh --quiet shop | sed -E 's/^(([a-z0-9]* ?\[[^]]*\] )?[a-z]+> |\.\.\. ?|\| )+//' | sed '/^$/d'; }
until docker exec router mongosh --quiet --eval 1 2>/dev/null; do sleep 1; done
m <<'EOT'
sh.addShard("sh1/sh1:27018").ok
sh.addShard("sh2/sh2:27018").ok
EOT
```

```text
1
1
1
1
1
1
```

## Part 1. A hashed key

```bash
m <<'EOT'
sh.shardCollection("shop.orders", { customer: "hashed" }).ok
db.orders.insertMany(Array.from({ length: 20000 }, (_, i) => ({ _id: i, customer: i % 1000, total: i % 50 }))).acknowledged
db.orders.aggregate([{ $collStats: { storageStats: {} } }, { $project: { _id: 0, shard: 1, n: "$storageStats.count" } }, { $sort: { shard: 1 } }])
EOT
```

```text
1
true
[ { shard: 'sh1', n: 10420 }, { shard: 'sh2', n: 9580 } ]
```

**Check:** the documents are split roughly in half.

## Part 2. One shard or all

```bash
m <<'EOT'
plan = f => { const p = db.orders.find(f).explain().queryPlanner.winningPlan; return p.stage + " " + p.shards.map(s => s.shardName) }; plan({ customer: 7 })
plan({ total: 7 })
plan({ customer: { $gt: 5, $lt: 8 } })
EOT
```

```text
SINGLE_SHARD sh1
SHARD_MERGE sh1,sh2
SHARD_MERGE sh1,sh2
```

**Check:** a query with the key goes to one shard. Without the key, and with a range over a hashed key, all shards are asked.

## Part 3. A growing key

```bash
m <<'EOT'
sh.shardCollection("shop.events", { ts: 1 }).ok
db.events.insertMany(Array.from({ length: 20000 }, (_, i) => ({ ts: i }))).acknowledged
db.events.aggregate([{ $collStats: { storageStats: {} } }, { $project: { _id: 0, shard: 1, n: "$storageStats.count" } }])
EOT
```

```text
1
true
[ { shard: 'sh1', n: 20000 } ]
```

**Check:** all documents are on one shard: new values are always larger than the earlier ones and go to the last range.

## Part 4. Splitting and moving by hand

```bash
m <<'EOT'
sh.splitAt("shop.events", { ts: 10000 }).ok
from = db.getSiblingDB("config").chunks.findOne({ uuid: db.getSiblingDB("config").collections.findOne({ _id: "shop.events" }).uuid, "min.ts": 10000 }).shard; to = from === "sh1" ? "sh2" : "sh1"; "moving to another shard"
db.adminCommand({ moveChunk: "shop.events", find: { ts: 15000 }, to, _waitForDelete: true }).ok
db.events.aggregate([{ $collStats: { storageStats: {} } }, { $project: { _id: 0, n: "$storageStats.count" } }])
db.events.find({ ts: { $gte: 15000 } }).explain().queryPlanner.winningPlan.stage
EOT
```

```text
1
moving to another shard
1
[ { n: 10000 }, { n: 10000 } ]
SINGLE_SHARD
```

**Check:** a range key keeps the order, so a range query needed only one shard.

## Part 5. Uniqueness

```bash
m <<'EOT'
try { db.orders.createIndex({ email: 1 }, { unique: true }) } catch (e) { e.codeName }
db.events.createIndex({ ts: 1, n: 1 }, { unique: true })
EOT
```

```text
CannotCreateIndex
ts_1_n_1
```

**Check:** a unique index must start with the shard key: shards do not compare values with each other.

## Part 6. Changing the key

```bash
m <<'EOT'
db.adminCommand({ refineCollectionShardKey: "shop.events", key: { ts: 1, n: 1 } }).ok
db.getSiblingDB("config").collections.findOne({ _id: "shop.events" }).key
EOT
```

```text
1
{ ts: 1, n: 1 }
```

A completely different key is set with `reshardCollection`: it rewrites the collection and needs free space.

## Part 7. A stopped shard

```bash
docker stop sh2 >/dev/null
m <<'EOT' | cut -c1-120
ok = 0; for (let c = 0; c < 6; c++) { try { db.orders.find({ customer: c }).maxTimeMS(1500).itcount(); ok++ } catch (e) {} }; ok + " of 6 customers answered"
EOT
docker start sh2 >/dev/null
```

```text
5 of 6 customers answered
```

**Check:** some customers are available and some are not. That is why in a working cluster every shard is a set of three nodes.

## Cleaning up

```bash
docker rm -f -v router sh1 sh2 cfg
docker network rm shard-net
```

```text
router
sh1
sh2
cfg
shard-net
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
