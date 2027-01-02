---
title: "Практикум: Репликация и шардирование"
lang: ru
track: clickhouse
kind: module
doc: practice
slug: 11-replication-and-sharding
part: 3
tags: [clickhouse, replication, sharding, clickhouse-keeper, distributed-table, quorum]
versions: "ClickHouse 26.8, ClickHouse Keeper"
status: draft
updated: 2027-01-02
---

# Практикум: Репликация и шардирование

🌐 **Русский** · [English](practice.en.md)

Два сервера сначала хранят копии одних данных, затем делят данные между собой. Один сервер останавливается, и видно, что при этом работает, а что нет.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker. Серверы `ch-one` и `ch-two` находятся в отдельной сети. Координатор Keeper встроен в первый; в рабочей системе его запускают на трёх отдельных узлах.

```bash
mkdir -p /tmp/ch11 && cd /tmp/ch11
cat > cluster.xml <<'EOT'
<clickhouse>
  <listen_host>0.0.0.0</listen_host>
  <zookeeper><node><host>ch-one</host><port>9181</port></node></zookeeper>
  <distributed_ddl><path>/clickhouse/task_queue/ddl</path></distributed_ddl>
  <remote_servers>
    <shards>
      <shard><replica><host>ch-one</host><port>9000</port></replica></shard>
      <shard><replica><host>ch-two</host><port>9000</port></replica></shard>
    </shards>
    <replicas>
      <shard>
        <internal_replication>true</internal_replication>
        <replica><host>ch-one</host><port>9000</port></replica>
        <replica><host>ch-two</host><port>9000</port></replica>
      </shard>
    </replicas>
  </remote_servers>
</clickhouse>
EOT
cat > keeper.xml <<'EOT'
<clickhouse>
  <keeper_server>
    <tcp_port>9181</tcp_port>
    <server_id>1</server_id>
    <log_storage_path>/var/lib/clickhouse/coordination/log</log_storage_path>
    <snapshot_storage_path>/var/lib/clickhouse/coordination/snapshots</snapshot_storage_path>
    <raft_configuration><server><id>1</id><hostname>localhost</hostname><port>9234</port></server></raft_configuration>
  </keeper_server>
</clickhouse>
EOT
echo '<clickhouse><macros><shard>01</shard><replica>one</replica></macros></clickhouse>' > macros1.xml
echo '<clickhouse><macros><shard>01</shard><replica>two</replica></macros></clickhouse>' > macros2.xml
ls
```

```text
cluster.xml
keeper.xml
macros1.xml
macros2.xml
```

```bash
docker network create ch-net >/dev/null
for n in ch-one ch-two; do docker create --name $n --hostname $n --network ch-net -e CLICKHOUSE_SKIP_USER_SETUP=1 clickhouse/clickhouse-server:26.8 >/dev/null; docker cp -q cluster.xml $n:/etc/clickhouse-server/config.d/cluster.xml; done
docker cp -q keeper.xml ch-one:/etc/clickhouse-server/config.d/keeper.xml
docker cp -q macros1.xml ch-one:/etc/clickhouse-server/config.d/macros.xml
docker cp -q macros2.xml ch-two:/etc/clickhouse-server/config.d/macros.xml
docker start ch-one ch-two >/dev/null
on() { n=$1; shift; docker exec -i $n clickhouse-client --default_format PrettyCompactMonoBlock --distributed_ddl_output_mode none "$@"; }
for n in ch-one ch-two; do until on $n -q "SELECT 1 FROM system.zookeeper WHERE path = '/' LIMIT 1" >/dev/null 2>&1; do sleep 1; done; done
on ch-one -q "SELECT cluster, shard_num, replica_num FROM system.clusters WHERE cluster IN ('shards', 'replicas') ORDER BY cluster, shard_num, replica_num"
```

```text
   ┌─cluster──┬─shard_num─┬─replica_num─┐
1. │ replicas │         1 │           1 │
2. │ replicas │         1 │           2 │
3. │ shards   │         1 │           1 │
4. │ shards   │         2 │           1 │
   └──────────┴───────────┴─────────────┘
```

## Часть 1. Реплики

```bash
on ch-one <<'SQL'
CREATE DATABASE shop ON CLUSTER shards;
CREATE TABLE shop.events ON CLUSTER replicas (id UInt32, v String) ENGINE = ReplicatedMergeTree ORDER BY id;
INSERT INTO shop.events VALUES (1, 'written on one');
SQL
on ch-two -q "INSERT INTO shop.events VALUES (2, 'written on two')"
on ch-two -q "SYSTEM SYNC REPLICA shop.events"; on ch-one -q "SYSTEM SYNC REPLICA shop.events"
on ch-one -q "SELECT * FROM shop.events ORDER BY id"
on ch-two -q "SELECT replica_name, total_replicas, active_replicas, queue_size FROM system.replicas WHERE table = 'events'"
```

```text
   ┌─id─┬─v──────────────┐
1. │  1 │ written on one │
2. │  2 │ written on two │
   └────┴────────────────┘
   ┌─replica_name─┬─total_replicas─┬─active_replicas─┬─queue_size─┐
1. │ two          │              2 │               2 │          0 │
   └──────────────┴────────────────┴─────────────────┴────────────┘
```

**Проверка:** писать можно в любую реплику, обе строки видны на каждой.

## Часть 2. Отказ реплики

```bash
docker stop ch-two >/dev/null
on ch-one -q "INSERT INTO shop.events VALUES (3, 'two was down')"
on ch-one -q "SELECT count() AS rows FROM shop.events"
docker start ch-two >/dev/null
until on ch-two -q "SYSTEM SYNC REPLICA shop.events" >/dev/null 2>&1; do sleep 1; done
on ch-two -q "SELECT * FROM shop.events ORDER BY id"
```

```text
   ┌─rows─┐
1. │    3 │
   └──────┘
   ┌─id─┬─v──────────────┐
1. │  1 │ written on one │
2. │  2 │ written on two │
3. │  3 │ two was down   │
   └────┴────────────────┘
```

**Проверка:** первый сервер продолжал работать, а второй после возвращения сам догнал пропущенное.

## Часть 3. Шарды

Теперь у каждого сервера своя половина данных, а таблица `Distributed` собирает их вместе.

```bash
on ch-one <<'SQL'
CREATE TABLE shop.clicks ON CLUSTER shards (user_id UInt32, n UInt32) ENGINE = MergeTree ORDER BY user_id;
CREATE TABLE shop.clicks_all ON CLUSTER shards AS shop.clicks ENGINE = Distributed(shards, shop, clicks, intHash64(user_id));
INSERT INTO shop.clicks_all SELECT number % 1000, 1 FROM numbers(100000) SETTINGS distributed_foreground_insert = 1;
SELECT count() AS on_this_server FROM shop.clicks;
SELECT _shard_num AS shard, count() AS rows, uniqExact(user_id) AS users FROM shop.clicks_all GROUP BY shard ORDER BY shard;
SELECT count() AS rows, uniqExact(user_id) AS users FROM shop.clicks_all;
SQL
```

```text
   ┌─on_this_server─┐
1. │          49200 │
   └────────────────┘
   ┌─shard─┬──rows─┬─users─┐
1. │     1 │ 49200 │   492 │
2. │     2 │ 50800 │   508 │
   └───────┴───────┴───────┘
   ┌───rows─┬─users─┐
1. │ 100000 │  1000 │
   └────────┴───────┘
```

**Проверка:** сумма пользователей по шардам равна общему числу: ключ отправляет все строки одного пользователя на один сервер.

## Часть 4. Отказ шарда

```bash
docker stop ch-two >/dev/null
on ch-one -q "SELECT count() FROM shop.clicks_all" 2>&1 | grep -oE 'ALL_CONNECTION_TRIES_FAILED|DNS_ERROR|NO_REMOTE_SHARD_AVAILABLE' | head -1
on ch-one -q "SELECT count() AS partial_rows FROM shop.clicks_all SETTINGS skip_unavailable_shards = 1"
```

```text
ALL_CONNECTION_TRIES_FAILED
   ┌─partial_rows─┐
1. │        49200 │
   └──────────────┘
```

**Проверка:** без шарда запрос падает. С `skip_unavailable_shards` ответ приходит, но он неполный, и сервер об этом не предупреждает.

Шардирование увеличивает ёмкость, репликация — надёжность; в рабочем кластере у каждого шарда есть реплики.

## Убрать за собой

```bash
docker rm -f -v ch-one ch-two
docker network rm ch-net
cd ~ && rm -rf /tmp/ch11
```

```text
ch-one
ch-two
ch-net
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
