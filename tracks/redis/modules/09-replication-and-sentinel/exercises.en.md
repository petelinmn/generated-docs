---
title: "Exercises: replication and Sentinel"
lang: en
track: redis
kind: module
doc: exercises
slug: 09-replication-and-sentinel
part: 2
tags: [redis, replication, sentinel, failover]
status: draft
updated: 2026-12-09
---

# Exercises: replication and Sentinel

🌐 [Русский](exercises.ru.md) · **English**

> The exercises run in throwaway `redis:8` containers in a separate Docker network (see the [track overview](../../overview.en.md)). Try on your own first; hints and solutions are under spoilers. When done, remove the containers and the network (`docker rm -f` and `docker network rm`).

Preparing the network and nodes (names prefixed `learn-`, fixed addresses):

```bash
docker network create --subnet 10.77.0.0/24 learn-redis-net
docker run -d --name learn-redis-m  --network learn-redis-net --ip 10.77.0.10 redis:8 redis-server --save ""
docker run -d --name learn-redis-r1 --network learn-redis-net --ip 10.77.0.11 redis:8 redis-server --save "" --replicaof 10.77.0.10 6379
```

## 1. Check replication

Write a key to the master, read it from the replica, then try to write to the replica. Show the replication offsets on both nodes.

<details><summary>Hint</summary>

`docker exec` with `redis-cli`; `ROLE`, `INFO replication`. See [what you see on the master and the replica](basics.en.md#what-you-see-on-the-master-and-the-replica).

</details>

<details><summary>Solution</summary>

```text
$ docker exec learn-redis-m redis-cli SET k v
OK
$ docker exec learn-redis-r1 redis-cli GET k
"v"
$ docker exec learn-redis-r1 redis-cli SET x 1
(error) READONLY You can't write against a read only replica.
$ docker exec learn-redis-m redis-cli INFO replication | grep master_repl_offset
master_repl_offset:50
$ docker exec learn-redis-r1 redis-cli INFO replication | grep slave_repl_offset
slave_repl_offset:50
```

The first connection takes a few seconds because of `repl-diskless-sync-delay`. Equal offsets mean the replica has caught up.

</details>

## 2. Partial synchronization

Cut the replica's connection to the master and prove from the statistics that the recovery was partial, not full.

<details><summary>Hint</summary>

`CLIENT KILL TYPE replica` on the master, then `INFO stats` (`sync_full`, `sync_partial_ok`). See [full and partial synchronization](basics.en.md#full-and-partial-synchronization).

</details>

<details><summary>Solution</summary>

```text
$ docker exec learn-redis-m redis-cli CLIENT KILL TYPE replica
1
$ docker exec learn-redis-m redis-cli SET after-kill 1
OK
$ docker exec learn-redis-r1 redis-cli GET after-kill
"1"
$ docker exec learn-redis-m redis-cli INFO stats | grep sync_
sync_full:1
sync_partial_ok:1
sync_partial_err:0
```

There is one full synchronization (the first); after the break it was partial.

</details>

## 3. Protection against lost writes

Forbid the master from accepting writes unless there are two replicas, and make sure a write is rejected. Then restore the setting.

<details><summary>Hint</summary>

`CONFIG SET min-replicas-to-write 2`; you have one replica. See [a master that refuses to write without replicas](advanced.en.md#wait-and-protection-against-lost-writes).

</details>

<details><summary>Solution</summary>

```text
$ docker exec learn-redis-m redis-cli CONFIG SET min-replicas-to-write 2
OK
$ docker exec learn-redis-m redis-cli SET z 1
(error) NOREPLICAS Not enough good replicas to write.
$ docker exec learn-redis-m redis-cli CONFIG SET min-replicas-to-write 0
OK
```

</details>

## 4. Promoting a replica

Promote `learn-redis-r1` to master and show that the replication ID changed while the old one was kept.

<details><summary>Hint</summary>

`REPLICAOF NO ONE`, then `INFO replication` (`master_replid`, `master_replid2`). See [chains and promoting a replica](advanced.en.md#chains-and-promoting-a-replica).

</details>

<details><summary>Solution</summary>

```text
$ docker exec learn-redis-r1 redis-cli REPLICAOF NO ONE
OK
$ docker exec learn-redis-r1 redis-cli INFO replication | grep -E "role|replid|second"
role:master
master_replid:61299593ec87403e170c824d48ccd9bb8f718b63
master_replid2:6e8f70269984eaf923a395bc94bd0d48d96b1df1
second_repl_offset:298
```

The new `master_replid` describes the new history, while `master_replid2` and `second_repl_offset` let other replicas continue without a full synchronization. Your IDs will differ.

</details>

## 5. Failover with Sentinel

Start from a clean set: remove the containers of exercises 1–4 and create a master with two replicas (as in the preparation, plus `learn-redis-r2` at `10.77.0.12` with the same parameters). Start a Sentinel for the master with a 3-second unreachability threshold, stop the master and watch Sentinel pick a new one.

<details><summary>Hint</summary>

The configuration is in [configuring Sentinel](advanced.en.md#configuring-sentinel); use IP addresses, not names. The sequence of events is in `docker logs`, the address from `SENTINEL GET-MASTER-ADDR-BY-NAME`.

</details>

<details><summary>Solution</summary>

```bash
docker run -d --name learn-redis-s1 --network learn-redis-net --ip 10.77.0.20 redis:8 sh -c 'cat > /tmp/s.conf <<EOF
port 26379
sentinel monitor mymaster 10.77.0.10 6379 1
sentinel down-after-milliseconds mymaster 3000
sentinel failover-timeout mymaster 10000
EOF
redis-sentinel /tmp/s.conf'
docker stop learn-redis-m
```

```text
$ docker exec learn-redis-s1 redis-cli -p 26379 SENTINEL GET-MASTER-ADDR-BY-NAME mymaster
1) "10.77.0.12"
2) "6379"
```

One of the replicas became the new master (which one is decided by Sentinel from priority and offset; in our run `10.77.0.12`). The Sentinel log (`docker logs learn-redis-s1`) shows `+sdown`, `+odown`, `+elected-leader`, `+promoted-slave` and `+switch-master`.

</details>
