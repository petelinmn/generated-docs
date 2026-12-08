---
title: "Репликация и шардирование: продвинутая теория"
lang: ru
track: clickhouse
kind: module
doc: advanced
slug: 11-replication-and-sharding
part: 3
tags: [clickhouse, replication, sharding, clickhouse-keeper, distributed-table, quorum]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Репликация и шардирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Что делает Keeper

**ClickHouse Keeper** — служба согласования на алгоритме Raft, совместимая по протоколу с ZooKeeper. В нём лежат список реплик, журнал «вставлена часть», «слить части», «выполнить мутацию», хеши блоков для дедупликации и очередь `ON CLUSTER`. Сами данные реплики скачивают друг у друга напрямую.

Нужен кворум: из трёх узлов должны работать два. Без Keeper реплицируемые таблицы переходят в режим только для чтения.

## Отставание реплики

Репликация асинхронна. Здесь первая реплика временно перестаёт скачивать части, а вставка идёт на вторую:

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;

CREATE TABLE shop.events ON CLUSTER learn_replicas (id UInt32, v String)
ENGINE = ReplicatedMergeTree ORDER BY id;

SYSTEM STOP FETCHES shop.events;
INSERT INTO FUNCTION remote('learn-ch2', shop.events) VALUES (4, 'd');
SELECT sleep(2) FORMAT Null;

SELECT count() AS visible_here FROM shop.events;
SELECT queue_size > 0 AS has_queue, absolute_delay > 0 AS is_late
FROM system.replicas
WHERE database = 'shop' AND table = 'events';

SYSTEM START FETCHES shop.events;
SYSTEM SYNC REPLICA shop.events;
SELECT count() AS visible_here FROM shop.events;
```

```text
┌─visible_here─┐
│            0 │
└──────────────┘
┌─has_queue─┬─is_late─┐
│         1 │       1 │
└───────────┴─────────┘
┌─visible_here─┐
│            1 │
└──────────────┘
```

Отставание наблюдают по `system.replicas` (`queue_size`, `absolute_delay`, `is_readonly`). `Distributed` по умолчанию не отправляет запрос на реплику, отставшую больше чем на `max_replica_delay_for_distributed_queries` (300 с), пока есть более свежая.

## Кворумная вставка

`insert_quorum = 2` подтверждает вставку, только когда часть есть на двух репликах. Если за `insert_quorum_timeout` это не подтверждено, клиент получает «статус неизвестен», хотя строки на первой реплике уже есть:

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("DROP TABLE IF EXISTS default.demo_quorum ON CLUSTER learn_replicas SYNC")
client.command("CREATE TABLE default.demo_quorum ON CLUSTER learn_replicas (x UInt8) "
               "ENGINE = ReplicatedMergeTree ORDER BY x")
client.command("SYSTEM STOP FETCHES ON CLUSTER learn_replicas default.demo_quorum")
try:
    client.command("INSERT INTO default.demo_quorum VALUES (1)",
                   settings={"insert_quorum": 2, "insert_quorum_timeout": 2000})
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
print("rows on the first replica:", client.command("SELECT count() FROM default.demo_quorum"))
client.command("SYSTEM START FETCHES ON CLUSTER learn_replicas default.demo_quorum")
```

```text
UNKNOWN_STATUS_OF_INSERT
rows on the first replica: 1
```

Правильная реакция — повторить ту же вставку: дедупликация не даст задвоить строки. Если живых реплик меньше кворума изначально, вставка сразу отклоняется с `TOO_FEW_LIVE_REPLICAS`.

## Вставка через Distributed

По умолчанию вставка в `Distributed` асинхронна (`distributed_foreground_insert = 0`): часть для чужого шарда складывается в очередь на диске узла и отправляется в фоне.

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;

CREATE TABLE shop.visits ON CLUSTER learn_shards (id UInt32) ENGINE = MergeTree ORDER BY id;
CREATE TABLE shop.visits_all ON CLUSTER learn_shards AS shop.visits
ENGINE = Distributed(learn_shards, shop, visits, id);

SYSTEM STOP DISTRIBUTED SENDS shop.visits_all;
INSERT INTO shop.visits_all SELECT number FROM numbers(10);
SELECT count() AS visible FROM shop.visits_all;

SYSTEM START DISTRIBUTED SENDS shop.visits_all;
SYSTEM FLUSH DISTRIBUTED shop.visits_all;
SELECT count() AS visible FROM shop.visits_all;
```

```text
┌─visible─┐
│       5 │
└─────────┘
┌─visible─┐
│      10 │
└─────────┘
```

Клиент получил успех, а половина строк лежала в очереди. Очередь видна в `system.distribution_queue`. Надёжнее вставлять прямо в локальные таблицы нужных шардов или включать `distributed_foreground_insert = 1`. Для реплицированных шардов в описании кластера ставят `internal_replication = true`: `Distributed` пишет в одну реплику, а копирует сама репликация.

## Ключ шардирования

- Равномерность: `rand()` или хеш от колонки с большим числом значений, например `cityHash64(user_id)`.
- Совместное расположение: если соединяют и группируют по `user_id`, шардируй обе таблицы по нему.
- Перекосы: один гигантский клиент, оказавшийся на одном шарде, нагрузит его одного.
- Изменить ключ потом означает переложить данные: решардинг не происходит сам.

С `optimize_skip_unused_shards = 1` запрос с условием по ключу уходит только на нужный шард.

## Распределённые подзапросы и соединения

Подзапрос к `Distributed` внутри распределённого запроса заставил бы каждый шард опрашивать все остальные, поэтому по умолчанию он запрещён (`distributed_product_mode = deny`). `GLOBAL IN` и `GLOBAL JOIN` вычисляют правую часть один раз и рассылают шардам.

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
for name in ["demo_t", "demo_t_all"]:
    client.command(f"DROP TABLE IF EXISTS default.{name} ON CLUSTER learn_shards SYNC")
client.command("CREATE TABLE default.demo_t ON CLUSTER learn_shards (id UInt32) "
               "ENGINE = MergeTree ORDER BY id")
client.command("CREATE TABLE default.demo_t_all ON CLUSTER learn_shards AS default.demo_t "
               "ENGINE = Distributed(learn_shards, default, demo_t, id)")
client.command("INSERT INTO default.demo_t_all SELECT number FROM numbers(10)",
               settings={"distributed_foreground_insert": 1})

for word in ["IN", "GLOBAL IN"]:
    query = (f"SELECT count() FROM default.demo_t_all WHERE id {word} "
             "(SELECT id FROM default.demo_t_all WHERE id < 4)")
    try:
        print(word, client.query(query).result_rows[0][0])
    except Exception as error:
        print(word, re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
IN DISTRIBUTED_IN_JOIN_SUBQUERY_DENIED
GLOBAL IN 4
```

## Лучшие практики

- Три узла Keeper на отдельных машинах с быстрыми дисками.
- Не меньше двух реплик каждого шарда в разных зонах отказа.
- DDL — всегда `ON CLUSTER` или через базу `Replicated`.
- Вставлять крупными блоками и повторять при ошибке тот же блок.
- Следить за `is_readonly`, `queue_size`, отставанием и очередью `Distributed`.
- Сначала вертикально увеличить сервер, потом шардировать.

## Частые ошибки

- Одна реплика без Keeper-кворума в «отказоустойчивом» кластере.
- Читать сразу после записи с другой реплики и ожидать свою строку.
- `internal_replication = false` с реплицируемыми таблицами.
- Шардирование по времени: вся запись идёт на один шард.

## Сравнение с другими треками

| | Реплики | Шарды |
|---|---|---|
| Данные | одинаковые | разные |
| Что даёт | отказоустойчивость, чтение | объём, параллелизм |
| Кто поддерживает | `ReplicatedMergeTree` + Keeper | `Distributed` или приложение |
| Добавить узел | данные скопируются сами | старые строки не переедут |

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Репликация и партиционирование в проектировании систем](../../../system-design/modules/06-replication-and-partitioning/advanced.ru.md)

## Источники

- [ClickHouse: Data replication](https://clickhouse.com/docs/engines/table-engines/mergetree-family/replication)
- [ClickHouse: ClickHouse Keeper](https://clickhouse.com/docs/guides/sre/keeper/clickhouse-keeper)
- [ClickHouse: Distributed table engine](https://clickhouse.com/docs/engines/table-engines/special/distributed)
- [ClickHouse: IN operators, distributed subqueries](https://clickhouse.com/docs/sql-reference/operators/in)
- [ClickHouse: Replication and scaling examples](https://clickhouse.com/docs/architecture/introduction)
