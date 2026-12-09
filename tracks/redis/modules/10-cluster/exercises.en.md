---
title: "Exercises: Redis Cluster"
lang: en
track: redis
kind: module
doc: exercises
slug: 10-cluster
part: 2
tags: [redis, cluster, sharding, hash-slots]
status: draft
updated: 2026-12-09
---

# Exercises: Redis Cluster

🌐 [Русский](exercises.ru.md) · **English**

> The exercises run in throwaway `redis:8` containers in a separate Docker network (see the [track overview](../../overview.en.md)). Try on your own first; hints and solutions are under spoilers. When done, remove the containers and the network (`docker rm -f` and `docker network rm`).

Preparation: six nodes and a cluster (three masters, three replicas):

```bash
docker network create --subnet 10.77.0.0/24 learn-redis-net
for i in 1 2 3 4 5 6; do
  docker run -d --name learn-redis-c$i --network learn-redis-net --ip 10.77.0.2$i redis:8 \
    redis-server --cluster-enabled yes --cluster-node-timeout 3000 --save "" --appendonly no \
    --cluster-bus-port-protected-mode no
done
docker exec learn-redis-c1 redis-cli --cluster create 10.77.0.21:6379 10.77.0.22:6379 10.77.0.23:6379 \
  10.77.0.24:6379 10.77.0.25:6379 10.77.0.26:6379 --cluster-replicas 1 --cluster-yes
```

## 1. Slots

Find the slots of the keys `foo`, `bar` and `{user:1}.name` and determine who owns each.

<details><summary>Hint</summary>

`CLUSTER KEYSLOT`, `CLUSTER NODES`. See [slots and keys](basics.en.md#slots-and-keys).

</details>

<details><summary>Solution</summary>

```text
$ docker exec learn-redis-c1 redis-cli CLUSTER KEYSLOT foo
(integer) 12182
$ docker exec learn-redis-c1 redis-cli CLUSTER KEYSLOT bar
(integer) 5061
$ docker exec learn-redis-c1 redis-cli CLUSTER KEYSLOT "{user:1}.name"
(integer) 10778
```

With the standard split the slots divide into `0–5460`, `5461–10922` and `10923–16383`: `foo` (12182) goes to the third master, `bar` (5061) to the first, `{user:1}.name` (10778) to the second. Verify with `CLUSTER NODES`.

</details>

## 2. Redirect

Write `foo` without cluster mode and with it. What does each call return?

<details><summary>Hint</summary>

`redis-cli` without `-c` and with `-c`. See [the `MOVED` redirect](basics.en.md#the-moved-redirect).

</details>

<details><summary>Solution</summary>

```text
$ docker exec learn-redis-c1 redis-cli SET foo 1
MOVED 12182 10.77.0.23:6379
$ docker exec learn-redis-c1 redis-cli -c SET foo 1
OK
```

Node `c1` does not own slot 12182 and points to the owner; with `-c`, `redis-cli` follows the pointer itself.

</details>

## 3. Hash tags

Write two keys with one command so that it works in the cluster. Show that without a shared tag it fails.

<details><summary>Hint</summary>

`MSET a 1 b 2` and `MSET {u}.a 1 {u}.b 2`. See [several keys and hash tags](basics.en.md#several-keys-and-hash-tags).

</details>

<details><summary>Solution</summary>

```text
$ docker exec learn-redis-c1 redis-cli -c MSET a 1 b 2
CROSSSLOT Keys in request don't hash to the same slot
$ docker exec learn-redis-c1 redis-cli -c MSET "{u}.a" 1 "{u}.b" 2
OK
$ docker exec learn-redis-c1 redis-cli -c MGET "{u}.a" "{u}.b"
1) "1"
2) "2"
```

</details>

## 4. A master's failure

Stop the container of the second shard's master and watch in `CLUSTER NODES` how its replica becomes the master. Note the time.

<details><summary>Hint</summary>

The master of slots `5461–10922` is `learn-redis-c2`. Poll `CLUSTER NODES` every second. See [fault tolerance](basics.en.md#fault-tolerance).

</details>

<details><summary>Solution</summary>

```bash
docker stop learn-redis-c2
for i in 1 2 3 4 5 6 7 8; do sleep 1; docker exec learn-redis-c1 redis-cli CLUSTER NODES | grep -E '10.77.0.2[26]' | awk '{print $2, $3}'; done
```

```text
t=3s: ... master,fail?
t=4s: ... master,fail
t=5s: 10.77.0.26:6379 master ...
```

The replica `10.77.0.26` became the master about five seconds after the stop (with `cluster-node-timeout 3000`). Bring the node back with `docker start learn-redis-c2`: it returns as a replica.

</details>

## 5. Adding a node and rebalancing

Add a seventh node and spread the slots evenly. How many slots does each master have?

<details><summary>Hint</summary>

`redis-cli --cluster add-node`, then `rebalance --cluster-use-empty-masters`. See [adding a node and rebalancing](advanced.en.md#adding-a-node-and-rebalancing).

</details>

<details><summary>Solution</summary>

```bash
docker run -d --name learn-redis-c7 --network learn-redis-net --ip 10.77.0.27 redis:8 \
  redis-server --cluster-enabled yes --cluster-node-timeout 3000 --save "" --appendonly no \
  --cluster-bus-port-protected-mode no
docker exec learn-redis-c1 redis-cli --cluster add-node 10.77.0.27:6379 10.77.0.21:6379
docker exec learn-redis-c1 redis-cli --cluster rebalance 10.77.0.21:6379 --cluster-use-empty-masters --cluster-yes
docker exec learn-redis-c1 redis-cli --cluster check 10.77.0.21:6379
```

```text
10.77.0.21:6379 -> 8 keys | 4096 slots | 1 slaves.
10.77.0.26:6379 -> 8 keys | 4096 slots | 1 slaves.
10.77.0.23:6379 -> 7 keys | 4096 slots | 1 slaves.
10.77.0.27:6379 -> 15 keys | 4096 slots | 0 slaves.
```

Each of the four masters has 4096 slots (16384 / 4). The new master has no replica yet.

</details>

## 6. A cluster client in Python

Connect through `RedisCluster`, print the slot and node for several keys, and show that `mset` over unrelated keys is rejected already on the client.

<details><summary>Hint</summary>

`from redis.cluster import RedisCluster, ClusterNode`; `rc.keyslot`, `rc.get_node_from_key`. See [the redis-py client](advanced.en.md#the-redis-py-client).

</details>

<details><summary>Solution</summary>

```python
from redis.cluster import RedisCluster, ClusterNode

rc = RedisCluster(startup_nodes=[ClusterNode("10.77.0.21", 6379)], decode_responses=True)
for k in ["foo", "bar", "user:1", "{user:1}.name"]:
    print(k, "slot", rc.keyslot(k), "->", rc.get_node_from_key(k).name)
try:
    rc.mset({"a": 1, "b": 2})
except Exception as e:
    print("mset cross-slot:", type(e).__name__, e)
```

```text
foo slot 12182 -> 10.77.0.23:6379
bar slot 5061 -> 10.77.0.26:6379
user:1 slot 10778 -> 10.77.0.26:6379
{user:1}.name slot 10778 -> 10.77.0.26:6379
mset cross-slot: RedisClusterException MSET - all keys must map to the same key slot
```

Run the code in a container on the same network (for example `python:3.13-slim` with `pip install redis`); the node names in the output depend on where slots sit after your moves.

</details>
