---
title: "Practicum: replication and Sentinel"
lang: en
track: redis
kind: module
doc: practice
slug: 09-replication-and-sentinel
part: 2
tags: [redis, replication, replica, sentinel, failover, wait]
versions: "Redis 8.12.2"
status: draft
updated: 2026-12-28
---

# Practicum: replication and Sentinel

🌐 [Русский](practice.ru.md) · **English**

A master, two replicas and three Sentinels - reading from a replica, waiting for replication, a master failure and automatic failover. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation: a master and replicas

```bash
export MSYS_NO_PATHCONV=1
docker network create redis-practice-net > /dev/null
docker run -d --name redis-practice-m --network redis-practice-net redis:8 > /dev/null
IP=$(docker inspect -f '{{range .NetworkSettings.Networks}}{{.IPAddress}}{{end}}' redis-practice-m)
for n in 1 2; do docker run -d --name redis-practice-r$n --network redis-practice-net redis:8 redis-server --replicaof $IP 6379 > /dev/null; done
c() { n=$1; shift; docker exec -i redis-practice-$n redis-cli --no-raw "$@"; }
sleep 3; c m ROLE
```

```text
1) "master"
2) (integer) 0
3) (empty array)
```

Replicas get the master address as an IP: once the container stops, its name no longer resolves, the slow lookup stalls the replica and Sentinel finds no suitable candidate.

## Part 1. Replication

```bash
c m SET x 1
c r1 GET x
c r1 SET y 2                               # replicas are read-only
c m SET a 1; c m WAIT 2 500                # how many replicas confirmed the write
```

```text
OK
"1"
(error) READONLY You can't write against a read only replica.
OK
(integer) 2
```

## Part 2. Sentinel

```bash
for n in 1 2 3; do docker run -d --name redis-practice-s$n --network redis-practice-net redis:8 sh -c "printf 'port 26379\nprotected-mode no\nsentinel monitor mymaster $IP 6379 2\nsentinel down-after-milliseconds mymaster 2000\nsentinel failover-timeout mymaster 10000\n' > /tmp/sentinel.conf && exec redis-sentinel /tmp/sentinel.conf" > /dev/null; done
sleep 5
c s1 -p 26379 SENTINEL GET-MASTER-ADDR-BY-NAME mymaster
c s1 -p 26379 SENTINEL CKQUORUM mymaster
```

```text
1) "172.22.0.2"
2) "6379"
OK 3 usable Sentinels. Quorum and failover authorization can be reached
```

## Part 3. The master fails

```bash
docker stop -t 1 redis-practice-m > /dev/null; sleep 20
c s1 -p 26379 SENTINEL GET-MASTER-ADDR-BY-NAME mymaster
for n in r1 r2; do echo "$n: $(c $n ROLE | head -1)"; done
```

```text
1) "172.22.0.4"
2) "6379"
r1: 1) "slave"
r2: 1) "master"
```

**Check:** one of the replicas became the master and Sentinel reports a new address.

## Part 4. The old master comes back

```bash
docker start redis-practice-m > /dev/null; sleep 15
c m ROLE | head -3
c m GET a
```

```text
1) "slave"
2) "172.22.0.4"
3) (integer) 6379
"1"
```

## Cleaning up

```bash
docker rm -f -v redis-practice-m redis-practice-r1 redis-practice-r2 redis-practice-s1 redis-practice-s2 redis-practice-s3
docker network rm redis-practice-net
```

```text
redis-practice-m
redis-practice-r1
redis-practice-r2
redis-practice-s1
redis-practice-s2
redis-practice-s3
redis-practice-net
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
