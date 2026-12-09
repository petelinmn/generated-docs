---
title: "Упражнения: Redis Cluster"
lang: ru
track: redis
kind: module
doc: exercises
slug: 10-cluster
part: 2
tags: [redis, cluster, sharding, hash-slots]
status: draft
updated: 2026-12-09
---

# Упражнения: Redis Cluster

🌐 **Русский** · [English](exercises.en.md)

> Упражнения запускаются в одноразовых контейнерах `redis:8` в отдельной сети Docker (см. [обзор трека](../../overview.ru.md)). Сначала попробуйте сами; подсказки и решения — под спойлерами. После работы удалите контейнеры и сеть (`docker rm -f` и `docker network rm`).

Подготовка: шесть узлов и кластер (три мастера, три реплики):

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

## 1. Слоты

Найдите слоты ключей `foo`, `bar` и `{user:1}.name` и определите, кому принадлежит каждый.

<details><summary>Подсказка</summary>

`CLUSTER KEYSLOT`, `CLUSTER NODES`. См. [слоты и ключи](basics.ru.md#слоты-и-ключи).

</details>

<details><summary>Решение</summary>

```text
$ docker exec learn-redis-c1 redis-cli CLUSTER KEYSLOT foo
(integer) 12182
$ docker exec learn-redis-c1 redis-cli CLUSTER KEYSLOT bar
(integer) 5061
$ docker exec learn-redis-c1 redis-cli CLUSTER KEYSLOT "{user:1}.name"
(integer) 10778
```

При стандартном разбиении слоты делятся на `0–5460`, `5461–10922` и `10923–16383`: `foo` (12182) попадёт к третьему мастеру, `bar` (5061) к первому, `{user:1}.name` (10778) ко второму. Сверьте с `CLUSTER NODES`.

</details>

## 2. Редирект

Запишите `foo` без режима кластера и с ним. Что вернёт каждый вызов?

<details><summary>Подсказка</summary>

`redis-cli` без `-c` и с `-c`. См. [редирект `MOVED`](basics.ru.md#редирект-moved).

</details>

<details><summary>Решение</summary>

```text
$ docker exec learn-redis-c1 redis-cli SET foo 1
MOVED 12182 10.77.0.23:6379
$ docker exec learn-redis-c1 redis-cli -c SET foo 1
OK
```

Узел `c1` не владеет слотом 12182 и подсказывает владельца; с `-c` `redis-cli` идёт по подсказке сам.

</details>

## 3. Хеш-теги

Запишите два ключа одной командой так, чтобы она сработала в кластере. Покажите, что без общего тега она падает.

<details><summary>Подсказка</summary>

`MSET a 1 b 2` и `MSET {u}.a 1 {u}.b 2`. См. [несколько ключей и хеш-теги](basics.ru.md#несколько-ключей-и-хеш-теги).

</details>

<details><summary>Решение</summary>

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

## 4. Отказ мастера

Остановите контейнер мастера второго шарда и проследите по `CLUSTER NODES`, как его реплика становится мастером. Запомните время.

<details><summary>Подсказка</summary>

Мастер слотов `5461–10922` — `learn-redis-c2`. Опрашивайте `CLUSTER NODES` каждую секунду. См. [отказоустойчивость](basics.ru.md#отказоустойчивость).

</details>

<details><summary>Решение</summary>

```bash
docker stop learn-redis-c2
for i in 1 2 3 4 5 6 7 8; do sleep 1; docker exec learn-redis-c1 redis-cli CLUSTER NODES | grep -E '10.77.0.2[26]' | awk '{print $2, $3}'; done
```

```text
t=3s: ... master,fail?
t=4s: ... master,fail
t=5s: 10.77.0.26:6379 master ...
```

Реплика `10.77.0.26` стала мастером примерно через пять секунд после остановки (при `cluster-node-timeout 3000`). Верните узел командой `docker start learn-redis-c2`: он вернётся репликой.

</details>

## 5. Добавление узла и ребалансировка

Добавьте седьмой узел и распределите слоты поровну. Сколько слотов у каждого мастера?

<details><summary>Подсказка</summary>

`redis-cli --cluster add-node`, затем `rebalance --cluster-use-empty-masters`. См. [добавление узла и ребалансировка](advanced.ru.md#добавление-узла-и-ребалансировка).

</details>

<details><summary>Решение</summary>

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

У каждого из четырёх мастеров по 4096 слотов (16384 / 4). У нового мастера пока нет реплики.

</details>

## 6. Клиент кластера на Python

Подключитесь через `RedisCluster`, выведите слот и узел для нескольких ключей и покажите, что `mset` по несвязанным ключам отвергается ещё на клиенте.

<details><summary>Подсказка</summary>

`from redis.cluster import RedisCluster, ClusterNode`; `rc.keyslot`, `rc.get_node_from_key`. См. [клиент redis-py](advanced.ru.md#клиент-redis-py).

</details>

<details><summary>Решение</summary>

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

Код запускается в контейнере в той же сети (например, `python:3.13-slim` с `pip install redis`); имена узлов в выводе зависят от расположения слотов после ваших переносов.

</details>
