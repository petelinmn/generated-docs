---
title: "Репликация и шардирование: базовая теория"
lang: ru
track: clickhouse
kind: module
doc: basics
slug: 11-replication-and-sharding
part: 3
tags: [clickhouse, replication, sharding, clickhouse-keeper, distributed-table, quorum]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Репликация и шардирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [MergeTree](../03-mergetree-and-primary-key/basics.ru.md), Docker · **Время:** ~1 ч

## Две оси масштабирования

```mermaid
flowchart LR
  subgraph S1[shard 1]
    A[replica 1] --- B[replica 2]
  end
  subgraph S2[shard 2]
    C[replica 1] --- D[replica 2]
  end
  K[(Keeper)] -.- S1
  K -.- S2
```

Внутри шарда реплики одинаковы — это отказоустойчивость и распределение чтения. Между шардами данные разные — это объём и скорость.

## Учебный стенд

Два сервера в одной сети Docker. Первый запускает и Keeper (встроенный). Описаны два «кластера» — это просто именованные списки узлов: `learn_shards` (два шарда по одной реплике) и `learn_replicas` (один шард из двух реплик). Для учёбы этого достаточно; в production Keeper — это три отдельных узла.

Файл `cluster.xml` — на обоих узлах:

```xml
<clickhouse>
  <listen_host>0.0.0.0</listen_host>
  <zookeeper>
    <node><host>learn-ch</host><port>9181</port></node>
  </zookeeper>
  <distributed_ddl><path>/clickhouse/task_queue/ddl</path></distributed_ddl>
  <remote_servers>
    <learn_shards>
      <shard><replica><host>learn-ch</host><port>9000</port></replica></shard>
      <shard><replica><host>learn-ch2</host><port>9000</port></replica></shard>
    </learn_shards>
    <learn_replicas>
      <shard>
        <internal_replication>true</internal_replication>
        <replica><host>learn-ch</host><port>9000</port></replica>
        <replica><host>learn-ch2</host><port>9000</port></replica>
      </shard>
    </learn_replicas>
  </remote_servers>
</clickhouse>
```

`keeper.xml` — только на первом узле:

```xml
<clickhouse>
  <keeper_server>
    <tcp_port>9181</tcp_port>
    <server_id>1</server_id>
    <log_storage_path>/var/lib/clickhouse/coordination/log</log_storage_path>
    <snapshot_storage_path>/var/lib/clickhouse/coordination/snapshots</snapshot_storage_path>
    <raft_configuration>
      <server><id>1</id><hostname>learn-ch</hostname><port>9234</port></server>
    </raft_configuration>
  </keeper_server>
</clickhouse>
```

`macros1.xml` и `macros2.xml` задают, кто есть кто; они подставляются в пути репликации:

```xml
<clickhouse><macros><shard>01</shard><replica>ch1</replica></macros></clickhouse>
```

```xml
<clickhouse><macros><shard>01</shard><replica>ch2</replica></macros></clickhouse>
```

```bash
docker network create learn-net
docker run -d --name learn-ch  --hostname learn-ch  --network learn-net \
  -p 127.0.0.1:8123:8123 -e CLICKHOUSE_SKIP_USER_SETUP=1 clickhouse:26.8
docker run -d --name learn-ch2 --hostname learn-ch2 --network learn-net \
  -e CLICKHOUSE_SKIP_USER_SETUP=1 clickhouse:26.8

docker cp cluster.xml learn-ch:/etc/clickhouse-server/config.d/
docker cp cluster.xml learn-ch2:/etc/clickhouse-server/config.d/
docker cp keeper.xml  learn-ch:/etc/clickhouse-server/config.d/
docker cp macros1.xml learn-ch:/etc/clickhouse-server/config.d/macros.xml
docker cp macros2.xml learn-ch2:/etc/clickhouse-server/config.d/macros.xml
docker restart learn-ch learn-ch2
```

Пустой пароль и открытый доступ внутри сети (`CLICKHOUSE_SKIP_USER_SETUP`) допустимы только на одноразовом стенде.

## Реплицируемая таблица

`ON CLUSTER` выполняет DDL на всех узлах списка. `ReplicatedMergeTree` без аргументов берёт путь в Keeper и имя реплики из настроек по умолчанию. `SET distributed_ddl_output_mode = 'none'` лишь убирает таблицу статусов по узлам из вывода.

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;

CREATE TABLE shop.events ON CLUSTER learn_replicas (id UInt32, v String)
ENGINE = ReplicatedMergeTree ORDER BY id;

INSERT INTO shop.events VALUES (1, 'a');
INSERT INTO shop.events VALUES (1, 'a');
SYSTEM SYNC REPLICA ON CLUSTER learn_replicas shop.events;

SELECT count() AS on_first FROM shop.events;
SELECT count() AS on_second FROM remote('learn-ch2', shop.events);

SELECT replica_name, total_replicas, active_replicas, queue_size
FROM system.replicas
WHERE database = 'shop' AND table = 'events';
```

```text
┌─on_first─┐
│        1 │
└──────────┘
┌─on_second─┐
│         1 │
└───────────┘
┌─replica_name─┬─total_replicas─┬─active_replicas─┬─queue_size─┐
│ ch1          │              2 │               2 │          0 │
└──────────────┴────────────────┴─────────────────┴────────────┘
```

Обе реплики получили строку, а повторная одинаковая вставка отброшена: реплицируемые таблицы дедуплицируют блоки. Функция `remote` читает таблицу на другом узле.

## Шарды и Distributed

На каждом шарде создаётся обычная локальная таблица, а поверх — таблица `Distributed(кластер, база, таблица, ключ_шардирования)`.

```sql
SET distributed_ddl_output_mode = 'none';

CREATE TABLE shop.clicks ON CLUSTER learn_shards (user_id UInt32, n UInt32)
ENGINE = MergeTree ORDER BY user_id;

CREATE TABLE shop.clicks_all ON CLUSTER learn_shards AS shop.clicks
ENGINE = Distributed(learn_shards, shop, clicks, user_id);

INSERT INTO shop.clicks_all SELECT number, 1 FROM numbers(10)
SETTINGS distributed_foreground_insert = 1;

SELECT count() AS local_rows FROM shop.clicks;
SELECT count() AS all_rows FROM shop.clicks_all;

SELECT _shard_num AS shard, groupArraySorted(10)(user_id) AS users
FROM shop.clicks_all
GROUP BY shard
ORDER BY shard;
```

```text
┌─local_rows─┐
│          5 │
└────────────┘
┌─all_rows─┐
│       10 │
└──────────┘
┌─shard─┬─users───────┐
│     1 │ [0,2,4,6,8] │
│     2 │ [1,3,5,7,9] │
└───────┴─────────────┘
```

Строки разложены по остатку от `user_id`: чётные на первом шарде, нечётные на втором.

## Ошибки новичка

- Создать таблицу без `ON CLUSTER` и удивиться, что на втором узле её нет.
- Путать локальную таблицу и `Distributed`: первая видит только свой шард.
- Использовать `MergeTree` вместо `ReplicatedMergeTree` и ждать копий.
- Запускать один Keeper в production.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Docker-сети](../../../docker/modules/05-networking/basics.ru.md)

## Источники

- [ClickHouse: Data replication](https://clickhouse.com/docs/engines/table-engines/mergetree-family/replication)
- [ClickHouse: Distributed table engine](https://clickhouse.com/docs/engines/table-engines/special/distributed)
- [ClickHouse: Distributed DDL (ON CLUSTER)](https://clickhouse.com/docs/sql-reference/distributed-ddl)
