---
title: "Репликация и шардирование: экспертная теория"
lang: ru
track: clickhouse
kind: module
doc: expert
slug: 11-replication-and-sharding
part: 3
tags: [clickhouse, replication, sharding, clickhouse-keeper, distributed-table, quorum]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Репликация и шардирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Вставка в реплицируемую таблицу: реплика записывает часть на диск, затем одной транзакцией в Keeper регистрирует часть, хеш блока и запись в журнале. Остальные реплики читают журнал, ставят задачу в свою очередь и скачивают часть. Слияния назначает одна из реплик (leader — им могут быть все), а выполняет каждая самостоятельно, получая побайтно одинаковый результат, или скачивает готовую часть.

Распределённый запрос: узел-инициатор переписывает запрос на локальные таблицы, шарды выполняют фильтрацию и частичную агрегацию и возвращают **состояния** агрегатных функций, инициатор объединяет их. Поэтому `uniqExact` или `avg` по кластеру дают верный результат, но `uniqExact` пересылает по сети все значения.

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;

CREATE TABLE shop.clicks ON CLUSTER learn_shards (user_id UInt32, n UInt32)
ENGINE = MergeTree ORDER BY user_id;

CREATE TABLE shop.clicks_all ON CLUSTER learn_shards AS shop.clicks
ENGINE = Distributed(learn_shards, shop, clicks, user_id);

INSERT INTO shop.clicks_all SELECT number, 1 FROM numbers(10)
SETTINGS distributed_foreground_insert = 1;

SELECT * FROM (EXPLAIN SELECT count() FROM shop.clicks_all) FORMAT TSVRaw;
```

```text
Output: count()

MergingAggregated
│  Keys:
│  Aggregates: count()
│  Mode: memory-efficient
└──Union
   ├──MergingAggregated
   │  │  Keys:
   │  │  Aggregates: count()
   │  └──ReadFromPreparedSource (Optimized trivial count)
   └──ReadFromRemote (Read from remote replica)
```

`ON CLUSTER` кладёт задачу в очередь в Keeper; каждый узел выполняет её и отмечает статус. Клиент ждёт до `distributed_ddl_task_timeout` (180 с); задача при этом не отменяется и выполнится на отставшем узле позже.

## Справочник

### Движки и объекты

| Объект | Смысл |
|---|---|
| `ReplicatedMergeTree('путь', 'реплика')` | реплицируемая таблица; аргументы можно опустить |
| `Replicated*MergeTree` | реплицируемые варианты всех движков семейства |
| `Distributed(cluster, db, table[, key[, policy]])` | «зонтик» над шардами |
| `CREATE DATABASE … ENGINE = Replicated(…)` | база, реплицирующая DDL сама |
| `remote()`, `cluster()`, `clusterAllReplicas()` | обращение к узлам без таблицы |
| `{shard}`, `{replica}`, `{uuid}` | макросы в путях |

### Настройки

| Настройка | По умолчанию | Смысл |
|---|---|---|
| `insert_quorum` | 0 | сколько реплик должны подтвердить |
| `insert_quorum_parallel` | 1 | разрешить параллельные кворумные вставки |
| `select_sequential_consistency` | 0 | читать только подтверждённое кворумом |
| `insert_deduplicate` | 1 | дедупликация блоков |
| `replicated_deduplication_window` | 10000 | сколько хешей блоков помнить |
| `distributed_foreground_insert` | 0 | синхронная вставка в `Distributed` |
| `optimize_skip_unused_shards` | 0 | не опрашивать лишние шарды |
| `skip_unavailable_shards` | 0 | не падать из-за недоступного шарда |
| `distributed_product_mode` | `deny` | распределённые подзапросы |
| `prefer_localhost_replica` | 1 | предпочитать локальную реплику |
| `load_balancing` | `random` | выбор реплики |

`select_sequential_consistency` не действует вместе с параллельным кворумом: сначала выключают `insert_quorum_parallel`.

### Команды обслуживания

| Команда | Смысл |
|---|---|
| `SYSTEM SYNC REPLICA t` | дождаться разбора очереди |
| `SYSTEM RESTART REPLICA t` | перечитать состояние из Keeper |
| `SYSTEM RESTORE REPLICA t` | восстановить метаданные в Keeper |
| `SYSTEM DROP REPLICA 'имя' FROM TABLE t` | убрать метаданные мёртвой реплики |
| `SYSTEM STOP/START FETCHES, MERGES` | приостановить фоновые действия |
| `SYSTEM FLUSH DISTRIBUTED t` | отправить очередь |

Системные таблицы: `system.replicas`, `system.replication_queue`, `system.clusters`, `system.macros`, `system.zookeeper`, `system.distributed_ddl_queue`, `system.distribution_queue`.

### Поведение при отказе узла

Проверено на учебном стенде с остановленным вторым контейнером (`docker stop learn-ch2`):

| Действие на первом узле | Результат |
|---|---|
| обычная вставка в реплицируемую таблицу | успех, копия появится после возврата узла |
| вставка с `insert_quorum = 2` | `TOO_FEW_LIVE_REPLICAS` |
| `SELECT` из `Distributed` по двум шардам | `ALL_CONNECTION_TRIES_FAILED` |
| то же с `skip_unavailable_shards = 1` | успех, но результат неполный |

## Подвохи

### Локальный подзапрос видит только свой шард

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;

CREATE TABLE shop.clicks ON CLUSTER learn_shards (user_id UInt32, n UInt32)
ENGINE = MergeTree ORDER BY user_id;

CREATE TABLE shop.clicks_all ON CLUSTER learn_shards AS shop.clicks
ENGINE = Distributed(learn_shards, shop, clicks, user_id);

INSERT INTO shop.clicks_all SELECT number, 1 FROM numbers(10)
SETTINGS distributed_foreground_insert = 1;

CREATE TABLE shop.vip ON CLUSTER learn_shards (user_id UInt32) ENGINE = MergeTree ORDER BY user_id;
INSERT INTO shop.vip VALUES (1), (2), (3);

SELECT count() AS wrong FROM shop.clicks_all
WHERE user_id IN (SELECT user_id FROM shop.vip);

SELECT count() AS right FROM shop.clicks_all
WHERE user_id GLOBAL IN (SELECT user_id FROM shop.vip);
```

```text
┌─wrong─┐
│     1 │
└───────┘
┌─right─┐
│     3 │
└───────┘
```

Список `vip` записан только на первый узел. Обычный `IN` выполняется на каждом шарде со своей локальной таблицей, и второй шард не нашёл никого — без всякой ошибки. Локальный подзапрос верен, только когда данные расположены совместно.

### Прямая вставка обходит шардирование

```sql
INSERT INTO shop.clicks VALUES (1, 1);

SELECT _shard_num AS shard, countIf(user_id = 1) AS copies_of_user_1
FROM shop.clicks_all
GROUP BY shard
ORDER BY shard;

SELECT count() AS found FROM shop.clicks_all WHERE user_id = 1
SETTINGS optimize_skip_unused_shards = 1;
```

```text
┌─shard─┬─copies_of_user_1─┐
│     1 │                1 │
│     2 │                1 │
└───────┴──────────────────┘
┌─found─┐
│     1 │
└───────┘
```

Строка пользователя 1 легла на первый шард, хотя по ключу ему место на втором. Запрос с пропуском лишних шардов эту строку не видит: ответ 1 вместо 2.

### Мутации через Distributed не работают

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_local (x UInt8) ENGINE = MergeTree ORDER BY x")
client.command("CREATE OR REPLACE TABLE demo_dist AS demo_local "
               "ENGINE = Distributed(learn_shards, default, demo_local)")
try:
    client.command("ALTER TABLE demo_dist DELETE WHERE x = 1")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
NOT_IMPLEMENTED
```

Мутацию выполняют на локальных таблицах: `ALTER TABLE db.local ON CLUSTER … DELETE`.

### `ON CLUSTER` не реплицирует данные

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;

CREATE TABLE shop.plain ON CLUSTER learn_replicas (x UInt8) ENGINE = MergeTree ORDER BY x;
INSERT INTO shop.plain VALUES (1);

SELECT count() AS first FROM shop.plain;
SELECT count() AS second FROM remote('learn-ch2', shop.plain);
```

```text
┌─first─┐
│     1 │
└───────┘
┌─second─┐
│      0 │
└────────┘
```

Одинаковые таблицы появились на обоих узлах, но копирует строки только движок `Replicated…`.

## Компромиссы и альтернативы

- Кворумная запись надёжнее и медленнее, и при отказах чаще отвечает ошибкой.
- `skip_unavailable_shards` сохраняет доступность ценой неполных чисел.
- Каждый шард добавляет сеть, эксплуатацию и ограничения на соединения.
- Управляемые облачные варианты разделяют хранение и вычисления и убирают ручное шардирование, но это другая модель и другая цена.

## Вопросы с собеседований

**1. Чем реплика отличается от шарда?**

<details><summary>Ответ</summary>

Реплика — копия тех же данных, шард — другая часть данных.

</details>

**2. Что хранится в Keeper?**

<details><summary>Ответ</summary>

Метаданные реплик, журнал и очереди действий, хеши вставленных блоков, задачи DDL. Не сами данные.

</details>

**3. Репликация синхронная?**

<details><summary>Ответ</summary>

Нет; `insert_quorum` позволяет дождаться нескольких реплик.

</details>

**4. Что будет без Keeper?**

<details><summary>Ответ</summary>

Чтение работает, вставки и изменения реплицируемых таблиц невозможны — режим только для чтения.

</details>

**5. Что делать, если вставка вернула `UNKNOWN_STATUS_OF_INSERT`?**

<details><summary>Ответ</summary>

Повторить тот же блок: дедупликация защитит от дублей.

</details>

**6. Зачем `internal_replication`?**

<details><summary>Ответ</summary>

Чтобы `Distributed` писал в одну реплику шарда и не расходился с механизмом репликации.

</details>

**7. Как выбрать ключ шардирования?**

<details><summary>Ответ</summary>

Равномерное распределение и совместное расположение данных, которые соединяют и группируют.

</details>

**8. Когда нужен `GLOBAL`?**

<details><summary>Ответ</summary>

Когда правая часть `IN` или `JOIN` не расположена на шардах совместно с левой.

</details>

**9. Что произойдёт при добавлении шарда?**

<details><summary>Ответ</summary>

Новые вставки пойдут и туда, старые данные останутся на месте; перераспределять придётся самому.

</details>

**10. Заменяет ли репликация резервную копию?**

<details><summary>Ответ</summary>

Нет: ошибочное удаление или порча распространятся на все реплики.

</details>

## Шпаргалка

| Хочу | Как |
|---|---|
| Копии таблицы | `ENGINE = ReplicatedMergeTree` + `ON CLUSTER` |
| Состояние реплик | `system.replicas` |
| Догнать реплику | `SYSTEM SYNC REPLICA` |
| Гарантия двух копий | `insert_quorum = 2` |
| Все шарды как одна таблица | `Distributed(cluster, db, table, key)` |
| Подзапрос по всем данным | `GLOBAL IN` / `GLOBAL JOIN` |
| Очередь отправки | `system.distribution_queue` |

## Связанные материалы

- [Кворумы в Kafka](../../../kafka/modules/07-replication-and-availability/expert.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [ClickHouse: Data replication](https://clickhouse.com/docs/engines/table-engines/mergetree-family/replication)
- [ClickHouse: Distributed table engine](https://clickhouse.com/docs/engines/table-engines/special/distributed)
- [ClickHouse: ClickHouse Keeper](https://clickhouse.com/docs/guides/sre/keeper/clickhouse-keeper)
- [ClickHouse: Distributed DDL (ON CLUSTER)](https://clickhouse.com/docs/sql-reference/distributed-ddl)
- [ClickHouse: Replicated database engine](https://clickhouse.com/docs/engines/database-engines/replicated)
