---
title: "Упражнения: репликация и Sentinel"
lang: ru
track: redis
kind: module
doc: exercises
slug: 09-replication-and-sentinel
part: 2
tags: [redis, replication, sentinel, failover]
status: draft
updated: 2026-12-09
---

# Упражнения: репликация и Sentinel

🌐 **Русский** · [English](exercises.en.md)

> Упражнения запускаются в одноразовых контейнерах `redis:8` в отдельной сети Docker (см. [обзор трека](../../overview.ru.md)). Сначала попробуйте сами; подсказки и решения — под спойлерами. После работы удалите контейнеры и сеть (`docker rm -f` и `docker network rm`).

Подготовка сети и узлов (имена с префиксом `learn-`, адреса фиксированные):

```bash
docker network create --subnet 10.77.0.0/24 learn-redis-net
docker run -d --name learn-redis-m  --network learn-redis-net --ip 10.77.0.10 redis:8 redis-server --save ""
docker run -d --name learn-redis-r1 --network learn-redis-net --ip 10.77.0.11 redis:8 redis-server --save "" --replicaof 10.77.0.10 6379
```

## 1. Проверить репликацию

Запишите ключ на мастер, прочитайте его с реплики, затем попробуйте записать на реплику. Покажите смещения репликации на обоих узлах.

<details><summary>Подсказка</summary>

`docker exec` с `redis-cli`; `ROLE`, `INFO replication`. См. [что видно на мастере и реплике](basics.ru.md#что-видно-на-мастере-и-реплике).

</details>

<details><summary>Решение</summary>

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

Первое подключение занимает несколько секунд из-за `repl-diskless-sync-delay`. Равные смещения значат, что реплика догнала мастера.

</details>

## 2. Частичная синхронизация

Оборвите соединение реплики с мастера и докажите по статистике, что восстановление было частичным, а не полным.

<details><summary>Подсказка</summary>

`CLIENT KILL TYPE replica` на мастере, затем `INFO stats` (`sync_full`, `sync_partial_ok`). См. [полная и частичная синхронизация](basics.ru.md#полная-и-частичная-синхронизация).

</details>

<details><summary>Решение</summary>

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

Полная синхронизация одна (первая), после разрыва — частичная.

</details>

## 3. Защита от потери записей

Запретите мастеру принимать записи, если нет двух реплик, и убедитесь, что запись отвергается. Затем верните настройку.

<details><summary>Подсказка</summary>

`CONFIG SET min-replicas-to-write 2`; реплика у вас одна. См. [мастер, отказывающийся писать без реплик](advanced.ru.md#wait-и-защита-от-потери-записей).

</details>

<details><summary>Решение</summary>

```text
$ docker exec learn-redis-m redis-cli CONFIG SET min-replicas-to-write 2
OK
$ docker exec learn-redis-m redis-cli SET z 1
(error) NOREPLICAS Not enough good replicas to write.
$ docker exec learn-redis-m redis-cli CONFIG SET min-replicas-to-write 0
OK
```

</details>

## 4. Продвижение реплики

Продвиньте `learn-redis-r1` в мастера и покажите, что идентификатор репликации изменился, а прежний сохранён.

<details><summary>Подсказка</summary>

`REPLICAOF NO ONE`, затем `INFO replication` (`master_replid`, `master_replid2`). См. [цепочки и продвижение реплики](advanced.ru.md#цепочки-и-продвижение-реплики).

</details>

<details><summary>Решение</summary>

```text
$ docker exec learn-redis-r1 redis-cli REPLICAOF NO ONE
OK
$ docker exec learn-redis-r1 redis-cli INFO replication | grep -E "role|replid|second"
role:master
master_replid:61299593ec87403e170c824d48ccd9bb8f718b63
master_replid2:6e8f70269984eaf923a395bc94bd0d48d96b1df1
second_repl_offset:298
```

Новый `master_replid` описывает новую историю, а `master_replid2` и `second_repl_offset` позволяют другим репликам продолжить без полной синхронизации. Идентификаторы у вас будут другими.

</details>

## 5. Failover с Sentinel

Начните с чистого набора: удалите контейнеры упражнений 1–4 и создайте мастера с двумя репликами (как в подготовке, плюс `learn-redis-r2` с адресом `10.77.0.12` и теми же параметрами). Запустите Sentinel для мастера с порогом недоступности 3 секунды, остановите мастер и проследите, как Sentinel выбирает новый.

<details><summary>Подсказка</summary>

Конфигурация — в [настройке Sentinel](advanced.ru.md#настройка-sentinel); используйте IP-адреса, а не имена. Ход событий — в `docker logs`, адрес — `SENTINEL GET-MASTER-ADDR-BY-NAME`.

</details>

<details><summary>Решение</summary>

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

Новым мастером стала одна из реплик (какая — решает Sentinel по приоритету и смещению; в нашем запуске `10.77.0.12`). В журнале Sentinel (`docker logs learn-redis-s1`) видны `+sdown`, `+odown`, `+elected-leader`, `+promoted-slave` и `+switch-master`.

</details>
