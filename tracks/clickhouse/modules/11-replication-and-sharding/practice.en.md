---
title: "Practicum: Replication and sharding"
lang: en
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

# Practicum: Replication and sharding

🌐 [Русский](practice.ru.md) · **English**

Two servers first keep copies of the same data, then split data between them. One server is stopped to show what keeps working and what does not.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker is needed. The servers `ch-one` and `ch-two` share a separate network. The Keeper coordinator is built into the first one; a working system runs it on three separate nodes.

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

## Part 1. Replicas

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

**Check:** writes go to either replica, and both rows are visible on each.

## Part 2. A replica fails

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

**Check:** the first server kept working, and the second caught up by itself after coming back.

## Part 3. Shards

Now each server has its own half of the data, and a `Distributed` table puts them together.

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

**Check:** the users of the shards add up to the total: the key sends all rows of one user to one server.

## Part 4. A shard fails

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

**Check:** without the shard the query fails. With `skip_unavailable_shards` an answer comes, but it is partial, and the server does not warn about it.

Sharding adds capacity and replication adds reliability; in a working cluster every shard has replicas.

## Cleaning up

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

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
