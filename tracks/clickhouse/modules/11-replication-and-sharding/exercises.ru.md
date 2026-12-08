---
title: "Упражнения: репликация и шардирование"
lang: ru
track: clickhouse
kind: module
doc: exercises
slug: 11-replication-and-sharding
part: 3
tags: [clickhouse, replication, sharding, clickhouse-keeper, distributed-table, quorum]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Упражнения: репликация и шардирование

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Проверить репликацию в обе стороны

**Задача:** Создай реплицируемую таблицу, вставь строку на каждый узел и убедись, что обе реплики видят обе строки.

**Ожидаемый результат:**

```text
┌─first─┐
│ [1,2] │
└───────┘
┌─second─┐
│ [1,2]  │
└────────┘
```

<details><summary>Подсказка</summary>

`INSERT INTO FUNCTION remote(…)` и `SYSTEM SYNC REPLICA ON CLUSTER`.

</details>

<details><summary>Решение</summary>

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;

CREATE TABLE shop.both ON CLUSTER learn_replicas (id UInt8) ENGINE = ReplicatedMergeTree ORDER BY id;
INSERT INTO shop.both VALUES (1);
INSERT INTO FUNCTION remote('learn-ch2', shop.both) VALUES (2);
SYSTEM SYNC REPLICA ON CLUSTER learn_replicas shop.both;

SELECT groupArraySorted(10)(id) AS first FROM shop.both;
SELECT groupArraySorted(10)(id) AS second FROM remote('learn-ch2', shop.both);
```

```text
┌─first─┐
│ [1,2] │
└───────┘
┌─second─┐
│ [1,2]  │
└────────┘
```

Лидера для записи нет: обе реплики равноправны.

</details>

## 2. 🟡 Равномерность ключа

**Задача:** Распредели 10 000 событий по двум шардам хешем пользователя и проверь, что перекос меньше 10%.

**Ожидаемый результат:**

```text
┌─shards─┬─balanced─┐
│      2 │        1 │
└────────┴──────────┘
```

<details><summary>Подсказка</summary>

Ключ `cityHash64(user_id)`, подсчёт по `_shard_num`.

</details>

<details><summary>Решение</summary>

```sql
SET distributed_ddl_output_mode = 'none';
CREATE TABLE shop.h ON CLUSTER learn_shards (user_id UInt32) ENGINE = MergeTree ORDER BY user_id;
CREATE TABLE shop.h_all ON CLUSTER learn_shards AS shop.h
ENGINE = Distributed(learn_shards, shop, h, cityHash64(user_id));

INSERT INTO shop.h_all SELECT number FROM numbers(10000) SETTINGS distributed_foreground_insert = 1;

SELECT count() AS shards, max(c) - min(c) < 1000 AS balanced
FROM (SELECT _shard_num, count() AS c FROM shop.h_all GROUP BY _shard_num);
```

```text
┌─shards─┬─balanced─┐
│      2 │        1 │
└────────┴──────────┘
```

Равномерность по числу пользователей не гарантирует равномерности по объёму: один крупный пользователь всё равно окажется на одном шарде.

</details>

## 3. 🔴 Найти отстающую реплику

**Задача:** Напиши запрос, который по всему кластеру показывает состояние реплик одной таблицы.

**Ожидаемый результат:**

```text
┌─replica_name─┬─is_readonly─┬─queue_size─┬─active_replicas─┐
│ ch1          │           0 │          0 │               2 │
│ ch2          │           0 │          0 │               2 │
└──────────────┴─────────────┴────────────┴─────────────────┘
```

<details><summary>Подсказка</summary>

`clusterAllReplicas('learn_replicas', system.replicas)`.

</details>

<details><summary>Решение</summary>

```sql
SET distributed_ddl_output_mode = 'none';
SYSTEM SYNC REPLICA ON CLUSTER learn_replicas shop.both;

SELECT replica_name, is_readonly, queue_size, active_replicas
FROM clusterAllReplicas('learn_replicas', system.replicas)
WHERE database = 'shop' AND table = 'both'
ORDER BY replica_name;
```

```text
┌─replica_name─┬─is_readonly─┬─queue_size─┬─active_replicas─┐
│ ch1          │           0 │          0 │               2 │
│ ch2          │           0 │          0 │               2 │
└──────────────┴─────────────┴────────────┴─────────────────┘
```

В мониторинге тревожатся о `is_readonly = 1`, растущей очереди и `active_replicas` меньше `total_replicas`.

</details>
