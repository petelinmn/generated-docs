---
title: "Репликация и шардирование"
lang: ru
track: clickhouse
kind: module
doc: overview
slug: 11-replication-and-sharding
part: 3
levels: [1, 2, 3, 4]
tags: [clickhouse, replication, sharding, clickhouse-keeper, distributed-table, quorum]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# Репликация и шардирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

Один сервер ClickHouse умеет многое, но не переживает собственный отказ и однажды упирается в объём. **Репликация** (`ReplicatedMergeTree`) держит копии таблицы на нескольких серверах; согласование идёт через **ClickHouse Keeper**. **Шардирование** делит строки между серверами, а таблица с движком `Distributed` позволяет обращаться к ним как к одной. Модуль строит кластер из двух узлов в Docker и показывает оба механизма вживую.

## Ключевые идеи

- Реплики — одни и те же данные; шарды — разные данные.
- Репликация настраивается на уровне таблиц и принимает вставки на любой реплике.
- Keeper хранит метаданные и журнал действий, а не сами данные.
- Репликация асинхронна: подтверждение вставки не означает, что копия уже есть.
- `Distributed` не хранит строк, а раздаёт запросы и вставки по шардам.
- Шардировать стоит, когда одного сервера действительно не хватает.

## Минимальный пример

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;

CREATE TABLE shop.events ON CLUSTER learn_replicas (id UInt32, v String)
ENGINE = ReplicatedMergeTree ORDER BY id;

INSERT INTO shop.events VALUES (1, 'hello');
SYSTEM SYNC REPLICA ON CLUSTER learn_replicas shop.events;

SELECT * FROM remote('learn-ch2', shop.events);
```

```text
┌─id─┬─v─────┐
│  1 │ hello │
└────┴───────┘
```

## Когда применять, а когда нет

- ✅ Нужна доступность при отказе узла — минимум две реплики и три узла Keeper.
- ✅ Данные или нагрузка не помещаются на сервер — шарды.
- ❌ Шардировать сто гигабайт «на вырост».
- ❌ Считать репликацию резервной копией: `DROP` и порча данных реплицируются.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | стенд из двух узлов, реплицируемая таблица, `ON CLUSTER`, `Distributed` |
| [2. Продвинутая теория](advanced.ru.md) | Keeper, отставание и кворум, ключ шардирования, распределённые соединения |
| [3. Экспертная теория](expert.ru.md) | внутреннее устройство, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn clickhouse 11-replication-and-sharding level 5` |
| 6. Тесты | ещё не создан — `/learn clickhouse 11-replication-and-sharding level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [MergeTree](../03-mergetree-and-primary-key/overview.ru.md), [загрузка данных](../05-inserting-data/overview.ru.md)
- Дальше: [12 · Эксплуатация и безопасность](../12-operations-and-security/overview.ru.md)
- [Репликация в PostgreSQL](../../../postgresql/modules/11-replication/overview.ru.md)
- [Репликация и доступность в Kafka](../../../kafka/modules/07-replication-and-availability/overview.ru.md)
