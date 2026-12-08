---
title: "Основы ClickHouse: продвинутая теория"
lang: ru
track: clickhouse
kind: module
doc: advanced
slug: 01-clickhouse-basics
part: 1
tags: [clickhouse, olap, columnar-storage, sql, async-insert, aggregations]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Основы ClickHouse: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Тестовые данные

Табличная функция `numbers(n)` отдаёт числа от 0 до `n − 1`. Из них удобно строить воспроизводимые данные любого объёма:

```sql
CREATE TABLE events
(
    ts      DateTime('UTC'),
    user_id UInt32,
    action  LowCardinality(String),
    ms      UInt32
)
ENGINE = MergeTree
ORDER BY (action, ts);

INSERT INTO events
SELECT toDateTime('2026-12-01 00:00:00', 'UTC') + number,
       number % 1000,
       ['view', 'click', 'buy'][if(number % 20 = 0, 3, if(number % 4 = 0, 2, 1))],
       number % 500
FROM numbers(1000000);

SELECT count() AS rows, min(ts) AS first, max(ts) AS last FROM events;
```

```text
┌────rows─┬───────────────first─┬────────────────last─┐
│ 1000000 │ 2026-12-01 00:00:00 │ 2026-12-12 13:46:39 │
└─────────┴─────────────────────┴─────────────────────┘
```

Отчёт по часам — функция округления времени и группировка:

```sql
SELECT toStartOfHour(ts) AS hour,
       countIf(action = 'buy') AS purchases,
       round(100 * purchases / count(), 2) AS buy_percent
FROM events
GROUP BY hour
ORDER BY hour
LIMIT 3;
```

```text
┌────────────────hour─┬─purchases─┬─buy_percent─┐
│ 2026-12-01 00:00:00 │       180 │           5 │
│ 2026-12-01 01:00:00 │       180 │           5 │
│ 2026-12-01 02:00:00 │       180 │           5 │
└─────────────────────┴───────────┴─────────────┘
```

Псевдоним `purchases` использован в том же `SELECT` — ClickHouse это разрешает.

## Сколько места и что читается

Системные таблицы в базе `system` описывают сам сервер. `system.columns` показывает размер каждой колонки:

```sql
OPTIMIZE TABLE events FINAL;

SELECT name,
       formatReadableSize(data_uncompressed_bytes) AS raw,
       formatReadableSize(data_compressed_bytes) AS compressed
FROM system.columns
WHERE database = currentDatabase() AND table = 'events'
ORDER BY position;
```

```text
┌─name────┬─raw────────┬─compressed─┐
│ ts      │ 3.81 MiB   │ 3.83 MiB   │
│ user_id │ 3.81 MiB   │ 165.38 KiB │
│ action  │ 978.52 KiB │ 4.70 KiB   │
│ ms      │ 3.81 MiB   │ 91.75 KiB  │
└─────────┴────────────┴────────────┘
```

Колонка `action`, по которой отсортирована таблица, почти ничего не занимает. `OPTIMIZE … FINAL` здесь нужен только чтобы измерить одну слитую часть; в обычной работе его не вызывают без причины.

## Параметры запроса

Значения не склеивают в строку запроса, а передают параметрами вида `{name:Type}`: так тип проверяется сервером и нет внедрения SQL.

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
result = client.query(
    "SELECT number FROM numbers(100) WHERE number % {divisor:UInt8} = 0 "
    "AND number > {low:UInt32} ORDER BY number LIMIT 3",
    parameters={"divisor": 7, "low": 10})
print([row[0] for row in result.result_rows])

result = client.query("SELECT {name:String} AS value", parameters={"name": "x' OR '1'='1"})
print(result.result_rows[0][0])
```

```text
[14, 21, 28]
x' OR '1'='1
```

## Пакеты и асинхронные вставки

Каждый вставленный пакет в `MergeTree` становится отдельной **частью** на диске, а части потом сливаются в фоне. Тысячи крошечных вставок создают части быстрее, чем сервер успевает их сливать. Поэтому правило — вставлять крупными пакетами.

С версии 26.3 по умолчанию включены **асинхронные вставки** (`async_insert = 1`): мелкие вставки накапливаются в буфере сервера и записываются одной частью. При `wait_for_async_insert = 1` (по умолчанию) клиент получает ответ только после записи, поэтому ошибки не теряются.

```sql
SELECT name, value
FROM system.settings
WHERE name IN ('async_insert', 'wait_for_async_insert', 'async_insert_max_data_size')
ORDER BY name;
```

```text
┌─name───────────────────────┬─value────┐
│ async_insert               │ 1        │
│ async_insert_max_data_size │ 10485760 │
│ wait_for_async_insert      │ 1        │
└────────────────────────────┴──────────┘
```

Это смягчает проблему, но не отменяет пакеты: один клиент, вставляющий по строке и ждущий ответа, всё равно получит по части на каждый сброс буфера.

## Запросы к файлам без сервера

Утилита `clickhouse-local` выполняет тот же SQL прямо над файлами — удобно для разовой обработки CSV и логов:

```bash
printf 'city,total\nOslo,60\nRiga,40\nOslo,70\n' > orders.csv
clickhouse-local -q "SELECT city, sum(total) FROM file('orders.csv', CSVWithNames) GROUP BY city ORDER BY city"
```

## Лучшие практики

- Читать только нужные колонки.
- Вставлять пакетами в тысячи строк и больше.
- Передавать значения параметрами.
- Задавать часовой пояс колонкам времени явно.
- Смотреть в `system.parts` и `system.columns`, прежде чем гадать о размерах.

## Частые ошибки

- Отключить `wait_for_async_insert` и не узнать, что вставки падают.
- Регулярно вызывать `OPTIMIZE … FINAL`: это дорогое переписывание данных.
- Склеивать SQL из пользовательского ввода.
- Измерять скорость на пустой или крошечной таблице.

## Сравнение с другими треками

| | ClickHouse | PostgreSQL | OpenSearch |
|---|---|---|---|
| Хранение | по колонкам | по строкам | инвертированный индекс и колонки doc values |
| Язык | SQL | SQL | Query DSL |
| Сильная сторона | агрегации по миллиардам строк | транзакции и целостность | полнотекстовый поиск |

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [MergeTree и первичный ключ](../03-mergetree-and-primary-key/overview.ru.md)

## Источники

- [ClickHouse: Asynchronous inserts](https://clickhouse.com/docs/optimize/asynchronous-inserts)
- [ClickHouse: Release 26.3](https://clickhouse.com/blog/clickhouse-release-26-03)
- [ClickHouse: HTTP interface](https://clickhouse.com/docs/interfaces/http)
- [ClickHouse: Python client](https://clickhouse.com/docs/integrations/python)
- [ClickHouse: SELECT](https://clickhouse.com/docs/sql-reference/statements/select)
