---
title: "Партиционирование и шардирование"
lang: ru
track: databases-internals
kind: module
doc: overview
slug: 12-partitioning-and-sharding
part: 3
levels: [1, 2, 3, 4]
tags: [partitioning, sharding, partition-pruning, consistent-hashing, hash-partitioning, range-partitioning, shard-key, scatter-gather, postgres-fdw, hotspot]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Партиционирование и шардирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

Данные делят на части: партиционирование — внутри одной базы (отсечение партиций, быстрое удаление периодов), шардирование — между серверами. Стратегии: диапазон (порядок, но горячие точки), хеш (ровная нагрузка), согласованное хеширование с виртуальными узлами (при добавлении узла переезжает ~1/N ключей вместо ~80%). Запрос без ключа шардирования идёт по схеме «разослать–собрать».

## Ключевые идеи

- Партиционирование: отсечение читает одну партицию из четырёх.
- Уникальный ключ партиционированной таблицы включает столбцы разбиения.
- `DETACH PARTITION` — быстрое удаление периода вместо `DELETE`.
- Диапазонное шардирование: горячая точка (10 000 записей в один шард); хеш — ровно.
- `hash mod N` при 4→5 узлах перемещает 79,7% ключей; кольцо — 19,4%.
- Виртуальные узлы выравнивают нагрузку: 4,40 → 1,05.
- Запрос по ключу — один шард, без ключа — все (разослать–собрать).

## Минимальный пример

```sql
CREATE TABLE events (id bigint, ts date NOT NULL) PARTITION BY RANGE (ts);
CREATE TABLE events_2024_01 PARTITION OF events FOR VALUES FROM ('2024-01-01') TO ('2024-02-01');
EXPLAIN (COSTS OFF) SELECT count(*) FROM events WHERE ts = '2024-01-10';
```

```text
                QUERY PLAN
-------------------------------------------
 Aggregate
   ->  Seq Scan on events_2024_01 events
         Filter: (ts = '2024-01-10'::date)
(3 rows)
```

## Когда применять, а когда нет

- ✅ Чтобы разбить большую таблицу, быстро удалять старые периоды и ускорять запросы по ключу.
- ✅ При выборе ключа шардирования и стратегии размещения данных.
- ❌ Как руководство по Citus, Vitess или Cassandra: они даны по документации и помечены.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | партиции PostgreSQL (диапазон, хеш, по умолчанию), отсечение, `ATTACH`/`DETACH`, ограничения |
| [2. Продвинутая](advanced.ru.md) | стратегии шардирования, горячие точки, согласованное хеширование, виртуальные узлы, `postgres_fdw`, разослать–собрать |
| [3. Экспертная](expert.ru.md) | партиционные соединения и агрегаты, вторичные индексы, перебалансировка, сравнение систем, код-ревью, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: репликация](../11-replication/overview.ru.md)
- [Следующий модуль: распределённые транзакции](../13-distributed-transactions/overview.ru.md)
- [B-дерево](../02-btree/overview.ru.md)
- [Колоночное хранение](../10-columnar-storage/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)
- [Kafka (партиции топиков)](../../../kafka/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [Секционирование и хеширование](../../../distributed-systems/modules/12-partitioning-and-hashing/overview.ru.md)
- [Oracle: секционирование](../../../oracle/modules/08-partitioning/overview.ru.md)
