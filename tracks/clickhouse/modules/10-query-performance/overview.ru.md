---
title: "Производительность запросов"
lang: ru
track: clickhouse
kind: module
doc: overview
slug: 10-query-performance
part: 3
levels: [1, 2, 3, 4]
tags: [clickhouse, query-performance, explain, query-log, skipping-index, bloom-filter, prewhere]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# Производительность запросов

🌐 **Русский** · [English](overview.en.md)

## Коротко

Быстрый запрос в ClickHouse — тот, что читает мало: мало гранул, мало колонок, мало байт. Поэтому оптимизация начинается не с настроек, а с измерения. Модуль показывает, где взять факты (`system.query_log`, `EXPLAIN`), как уменьшить объём чтения ключом сортировки, `PREWHERE` и **индексами пропуска данных**, и что делать, когда запросу не хватает памяти.

## Ключевые идеи

- Сначала измерь: сколько строк и байт прочитано и сколько памяти занято.
- Главный рычаг — ключ сортировки, затем предагрегация.
- `PREWHERE` читает сначала колонки условия, а остальные — только где нужно.
- Индекс пропуска не ищет строки, а позволяет не читать гранулы.
- Он полезен, только если значения сгруппированы в данных.
- Лимиты запроса защищают сервер от дорогих ошибок.

## Минимальный пример

```sql
CREATE TABLE logs
(
    ts         DateTime('UTC'),
    service    LowCardinality(String),
    status     UInt16,
    request_id UInt64
)
ENGINE = MergeTree ORDER BY (service, ts);

INSERT INTO logs
SELECT toDateTime('2026-12-01 00:00:00', 'UTC') + number,
       ['api', 'web', 'job', 'db'][number % 4 + 1],
       if(number BETWEEN 500000 AND 500100, 500, 200),
       cityHash64(number)
FROM numbers(1000000);

SELECT sum(rows) AS rows_to_read
FROM (EXPLAIN ESTIMATE SELECT sum(status) FROM logs WHERE service = 'api');

SELECT sum(rows) AS rows_to_read
FROM (EXPLAIN ESTIMATE SELECT sum(status) FROM logs WHERE request_id = cityHash64(toUInt64(42)));
```

```text
┌─rows_to_read─┐
│       253952 │
└──────────────┘
┌─rows_to_read─┐
│      1000000 │
└──────────────┘
```

## Когда применять, а когда нет

- ✅ Запрос стал медленным или дорогим — измерить и сравнить варианты.
- ✅ Редкие значения, сгруппированные во времени (ошибки, инциденты), — индекс пропуска.
- ❌ Добавлять индексы «на всякий случай» на каждую колонку.
- ❌ Крутить настройки, не посмотрев, что читает запрос.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `system.query_log`, `EXPLAIN`, ключ сортировки, лишние колонки |
| [2. Продвинутая теория](advanced.ru.md) | `PREWHERE`, индексы пропуска, память, лимиты, кеши |
| [3. Экспертная теория](expert.ru.md) | внутреннее устройство, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn clickhouse 10-query-performance level 5` |
| 6. Тесты | ещё не создан — `/learn clickhouse 10-query-performance level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [первичный ключ](../03-mergetree-and-primary-key/overview.ru.md), [запросы и агрегации](../04-queries-and-aggregations/overview.ru.md)
- Дальше: [11 · Репликация и шардирование](../11-replication-and-sharding/overview.ru.md)
- [EXPLAIN в PostgreSQL](../../../postgresql/modules/09-performance-explain/overview.ru.md)
- [Вероятностные структуры](../../../algorithms/modules/15-probabilistic-structures/overview.ru.md) — фильтр Блума
- [Рецепт: аналитика логов в ClickHouse](../../recipes/log-analytics/overview.ru.md)
