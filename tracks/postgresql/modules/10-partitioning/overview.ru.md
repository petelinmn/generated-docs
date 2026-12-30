---
title: "Секционирование"
lang: ru
track: postgresql
kind: module
doc: overview
slug: 10-partitioning
part: 3
levels: [1, 2, 3, 4]
tags: [partitioning, partition-pruning, retention, ddl]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-30
---

# Секционирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

Секционирование делит одну логическую таблицу на несколько физических на одном сервере. Приложение работает с родителем, PostgreSQL направляет строки в секции и пропускает те, что запросу не нужны. Главная польза — на очень больших таблицах: отсечение секций и дешёвое удаление старых данных.

## Ключевые идеи

- Способы деления: `RANGE`, `LIST`, `HASH`; у диапазона `FROM` включается, `TO` исключается.
- Без подходящей секции вставка падает, поэтому секции создают заранее.
- Отсечение работает по условиям на сам ключ секционирования.
- `PRIMARY KEY` и `UNIQUE` обязаны включать ключ секционирования.
- Старые данные удаляют целой секцией: `DROP` или `DETACH`.
- Блокировки у операций разные: `ATTACH` и `DETACH CONCURRENTLY` мягче к нагрузке.
- `ANALYZE` родителя autovacuum не делает.

## Минимальный пример

```sql
CREATE TABLE logs (at date NOT NULL, msg text) PARTITION BY RANGE (at);
CREATE TABLE logs_2026 PARTITION OF logs FOR VALUES FROM ('2026-01-01') TO ('2027-01-01');
INSERT INTO logs VALUES ('2026-06-01', 'hello');
SELECT tableoid::regclass AS partition, msg FROM logs;
```

```text
 partition | msg
-----------+-------
 logs_2026 | hello
```

## Когда применять, а когда нет

- ✅ Очень большая таблица, данные по времени, удаление порциями.
- ✅ Запросы почти всегда фильтруют по ключу.
- ❌ Небольшая таблица, которой хватает индекса.
- ❌ Нужна уникальность по столбцам без ключа секционирования.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | первая секционированная таблица, отсечение, ключи, удаление данных |
| [2. Продвинутая теория](advanced.ru.md) | `LIST`, `HASH`, `DEFAULT`, `ATTACH`, `DETACH`, индексы, статистика |
| [3. Экспертная теория](expert.ru.md) | справочник, блокировки, наследование, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn postgresql 10-partitioning level 5` |
| 6. Тесты | ещё не созданы — `/learn postgresql 10-partitioning level 6` |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [03 · DDL](../03-data-modeling-ddl/overview.ru.md), [05 · Индексы](../05-indexes/overview.ru.md), [09 · EXPLAIN](../09-performance-explain/overview.ru.md)
- Дальше: следующий модуль [дорожной карты PostgreSQL](../../overview.ru.md)
- То же в других треках: [репликация и шардирование](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md), [топики Kafka и retention](../../../kafka/modules/04-topics-and-retention/overview.ru.md), [шарды OpenSearch](../../../opensearch/modules/07-cluster-and-shards/overview.ru.md)
- [MSSQL: секционирование](../../../mssql/modules/10-partitioning/overview.ru.md)
- Партиции и TTL в ClickHouse: [Партиции, TTL и хранение](../../../clickhouse/modules/09-partitioning-ttl-and-storage/overview.ru.md)
- [Oracle: секционирование](../../../oracle/modules/08-partitioning/overview.ru.md)
