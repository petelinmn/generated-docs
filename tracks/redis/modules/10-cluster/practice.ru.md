---
title: "Практикум: Redis Cluster"
lang: ru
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

# Практикум: Redis Cluster

🌐 **Русский** · [English](practice.en.md)

Три мастера, 16384 слота, перенаправления, хеш-теги и отказ узла. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка: три узла

Redis 8.12 не запускает узел кластера без TLS на шине, пока `cluster-bus-port-protected-mode` не отключён явно; это допустимо только в закрытой сети.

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

## Часть 1. Слоты и перенаправление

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

## Часть 2. Несколько ключей и хеш-теги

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

## Часть 3. Отказ узла без реплик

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

**Проверка:** без реплик потеря одного мастера делает недоступным весь кластер (`cluster_state:fail`).

## Убрать за собой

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

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
