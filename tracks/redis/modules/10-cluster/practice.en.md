---
title: "Practicum: Redis Cluster"
lang: en
track: redis
kind: module
doc: practice
slug: 10-cluster
part: 2
tags: [redis, cluster, sharding, hash-slots, hash-tags, moved, crossslot]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Practicum: Redis Cluster

🌐 [Русский](practice.ru.md) · **English**

Three masters, 16384 slots, redirections, hash tags and a node failure. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation: three nodes

Redis 8.12 does not start a cluster node without TLS on the bus until `cluster-bus-port-protected-mode` is disabled explicitly; this is acceptable only in a closed network.

```bash
export MSYS_NO_PATHCONV=1
docker network create redis-practice-net > /dev/null
for n in 1 2 3; do docker run -d --name redis-practice-$n --network redis-practice-net redis:8 redis-server --cluster-enabled yes --cluster-node-timeout 3000 --cluster-bus-port-protected-mode no > /dev/null; done
c() { n=$1; shift; docker exec -i redis-practice-$n redis-cli --no-raw "$@"; }
ADDR=$(for n in 1 2 3; do docker inspect -f '{{range .NetworkSettings.Networks}}{{.IPAddress}}{{end}}:6379' redis-practice-$n; done)
sleep 2; c 1 --cluster create $ADDR --cluster-replicas 0 --cluster-yes | grep -E 'slots|All 16384' | tail -4
sleep 3; c 1 CLUSTER INFO | head -3
```

```text
[OK] All nodes agree about slots configuration.
>>> Check for open slots...
>>> Check slots coverage...
[OK] All 16384 slots covered.
cluster_state:ok
cluster_slots_assigned:16384
cluster_slots_ok:16384
```

## Part 1. Slots and redirection

```bash
c 1 CLUSTER KEYSLOT foo
c 1 CLUSTER KEYSLOT bar
c 1 SET foo 1                      # the slot belongs to another node
c 1 -c SET foo 1                   # -c follows the redirection
c 1 -c GET foo
```

```text
(integer) 12182
(integer) 5061
(error) MOVED 12182 172.22.0.4:6379
OK
"1"
```

## Part 2. Several keys and hash tags

```bash
c 1 MSET a 1 b 2                   # keys in different slots
c 1 CLUSTER KEYSLOT '{user:1}.name'
c 1 CLUSTER KEYSLOT '{user:1}.email'
c 1 -c MSET '{u}.a' 1 '{u}.b' 2
c 1 -c MGET '{u}.a' '{u}.b'
c 1 SELECT 1
```

```text
(error) CROSSSLOT Keys in request don't hash to the same slot
(integer) 10778
(integer) 10778
OK
1) "1"
2) "2"
(error) ERR SELECT is not allowed in cluster mode
```

## Part 3. A node fails with no replicas

```bash
docker stop -t 1 redis-practice-3 > /dev/null; sleep 8
c 1 CLUSTER INFO | head -3
c 1 -c GET foo
docker start redis-practice-3 > /dev/null; sleep 8
c 1 CLUSTER INFO | head -1
```

```text
cluster_state:fail
cluster_slots_assigned:16384
cluster_slots_ok:10923
(error) CLUSTERDOWN The cluster is down
cluster_state:ok
```

**Check:** without replicas, losing one master makes the whole cluster unavailable (`cluster_state:fail`).

## Cleaning up

```bash
docker rm -f -v redis-practice-1 redis-practice-2 redis-practice-3
docker network rm redis-practice-net
```

```text
redis-practice-1
redis-practice-2
redis-practice-3
redis-practice-net
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
