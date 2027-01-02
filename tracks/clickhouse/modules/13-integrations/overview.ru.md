---
title: "Интеграции"
lang: ru
track: clickhouse
kind: module
doc: overview
slug: 13-integrations
part: 3
levels: [1, 2, 3, 4]
tags: [clickhouse, kafka, postgresql, s3, table-functions, named-collections, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14; Kafka 4.3.1; PostgreSQL 17"
status: draft
updated: 2027-01-02
---

# Интеграции

🌐 **Русский** · [English](overview.en.md)

## Коротко

ClickHouse редко является единственным хранилищем: заказы лежат в PostgreSQL, события идут через Kafka, архивы — в объектном хранилище S3. Модуль разбирает три способа работать с внешними данными: **табличные функции** (прочитать на месте одним запросом), **интеграционные движки таблиц** (постоянная «ссылка» на источник) и **конвейеры загрузки** (движок Kafka или S3Queue вместе с материализованным представлением переносят данные в `MergeTree`). Примеры рассчитаны на стенд лаборатории: `python labs/lab.py up clickhouse 13` поднимает ClickHouse, PostgreSQL, Kafka и S3-совместимое хранилище в одной сети Docker, поэтому в запросах стоят имена `learn-postgres`, `learn-kafka` и `learn-s3`. Ключи и пароли учебные.

## Ключевые идеи

- Табличная функция читает источник там, где он лежит, без загрузки.
- Движок `Kafka` и `S3Queue` — это потребители, а не хранилища: данные из них забирает материализованное представление.
- Доставка из Kafka допускает повторы: целевая таблица должна их переносить.
- К PostgreSQL уходит только часть условий; агрегация и соединения идут в ClickHouse.
- Адреса и секреты выносят в именованные коллекции.
- Для повторяющихся чтений данные лучше перенести к себе.

## Минимальный пример

```sql
SELECT city, count() AS customers
FROM postgresql('learn-postgres:5432', 'learn', 'ch_customers', 'postgres', 'learn')
GROUP BY city
ORDER BY city NULLS LAST;
```

```text
┌─city─┬─customers─┐
│ Oslo │         1 │
│ Rome │         1 │
│ ᴺᵁᴸᴸ │         1 │
└──────┴───────────┘
```

## Когда применять, а когда нет

- ✅ Разовая выгрузка, сверка или миграция — табличная функция.
- ✅ Постоянный поток событий или файлов — конвейер с представлением.
- ❌ Дашборд, каждый запрос которого читает PostgreSQL по сети.
- ❌ Движок Kafka как место, где данные «можно посмотреть».

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | табличные функции, чтение из S3 и PostgreSQL, первый конвейер из Kafka |
| [2. Продвинутая теория](advanced.ru.md) | что уходит в PostgreSQL, словари и именованные коллекции, ошибки Kafka, S3Queue |
| [3. Экспертная теория](expert.ru.md) | внутреннее устройство, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn clickhouse 13-integrations level 5` |
| 6. Тесты | ещё не создан — `/learn clickhouse 13-integrations level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [материализованные представления](../06-materialized-views-and-projections/overview.ru.md), [вставка данных](../05-inserting-data/overview.ru.md)
- Дальше: [дорожная карта трека](../../overview.ru.md)
- [Основы Kafka](../../../kafka/modules/01-kafka-basics/overview.ru.md)
- [Основы PostgreSQL](../../../postgresql/modules/01-postgresql-basics/overview.ru.md)
- [clickhouse-client — консольный клиент ClickHouse](../../tools/clickhouse-client/overview.ru.md)
- [ClickHouse.Driver — клиент ClickHouse для .NET](../../libraries/clickhouse-driver-dotnet/overview.ru.md)
- [clickhouse-connect — клиент ClickHouse для Python](../../libraries/clickhouse-connect/overview.ru.md)
