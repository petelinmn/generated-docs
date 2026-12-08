---
title: "Производительность запросов: базовая теория"
lang: ru
track: clickhouse
kind: module
doc: basics
slug: 10-query-performance
part: 3
tags: [clickhouse, query-performance, explain, query-log, skipping-index, bloom-filter, prewhere]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Производительность запросов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [первичный ключ и гранулы](../03-mergetree-and-primary-key/basics.ru.md) · **Время:** ~1 ч

## Что сделал запрос

Каждый запрос записывается в `system.query_log`: длительность, прочитанные строки и байты, пик памяти. Журнал пишется порциями; `SYSTEM FLUSH LOGS` сбрасывает его сразу. Настройка `log_comment` помогает найти свой запрос.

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

SELECT sum(status) FROM logs WHERE service = 'api' FORMAT Null
SETTINGS log_comment = 'by-service';

SYSTEM FLUSH LOGS;

SELECT read_rows, result_rows, memory_usage > 0 AS used_memory
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = currentDatabase()
  AND log_comment = 'by-service'
ORDER BY event_time_microseconds DESC
LIMIT 1;
```

```text
┌─read_rows─┬─result_rows─┬─used_memory─┐
│    253952 │           1 │           1 │
└───────────┴─────────────┴─────────────┘
```

Самые тяжёлые запросы за час находят так (результат зависит от сервера, поэтому он не показан):

```text
SELECT normalized_query_hash, any(query) AS example, count() AS runs,
       sum(read_bytes) AS bytes, max(memory_usage) AS peak
FROM system.query_log
WHERE type = 'QueryFinish' AND event_time > now() - INTERVAL 1 HOUR
GROUP BY normalized_query_hash
ORDER BY bytes DESC
LIMIT 10;
```

## Что запрос собирается читать

`EXPLAIN ESTIMATE` показывает, сколько частей, строк и засечек будет прочитано; `EXPLAIN indexes = 1` — какие индексы что отсеяли.

```sql
SELECT * FROM (
    EXPLAIN indexes = 1 SELECT sum(status) FROM logs WHERE service = 'api'
) FORMAT TSVRaw;
```

```text
Output: sum(status)

Aggregating
│  Keys:
│  Aggregates: sum(status)
│  Skip merging: 0
└──ReadFromMergeTree (learn.logs)
      Read type: Default
      Parts: 1 | Granules: 31
      Output: status
      Prewhere filter
      Prewhere filter column:  service = 'api'
      Indexes:
        PrimaryKey
          Keys:
            service
          Condition: (service in ['api', 'api'])
          Parts: 1/1
          Granules: 31/123
          Search Algorithm: binary search
        Ranges: 1
```

Строка `Granules: 31/123` значит: из 123 гранул читается 31. Если у фильтра везде `123/123`, ключ ему не помогает.

## Читай меньше колонок

Колонки лежат отдельно, поэтому `SELECT *` читает намного больше, чем нужно отчёту. Перечисляй колонки и храни числа числами, даты датами, повторяющиеся строки — в `LowCardinality`.

```sql
SELECT sum(status) FROM logs FORMAT Null SETTINGS log_comment = 'one';
SELECT * FROM logs FORMAT Null SETTINGS log_comment = 'all';
SYSTEM FLUSH LOGS;

SELECT log_comment, formatReadableSize(read_bytes) AS read
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = currentDatabase()
  AND log_comment IN ('one', 'all')
ORDER BY event_time_microseconds DESC
LIMIT 2;
```

```text
┌─log_comment─┬─read──────┐
│ all         │ 14.31 MiB │
│ one         │ 1.91 MiB  │
└─────────────┴───────────┘
```

## Ошибки новичка

- Мерить один запуск: первый читает с диска, следующие — из кеша ОС.
- Смотреть только на время, а не на прочитанный объём.
- Фильтровать по колонке, обёрнутой в функцию, и удивляться полному чтению.
- Использовать `SELECT *` в дашбордах.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Первичный ключ](../03-mergetree-and-primary-key/basics.ru.md)

## Источники

- [ClickHouse: system.query_log](https://clickhouse.com/docs/operations/system-tables/query_log)
- [ClickHouse: EXPLAIN](https://clickhouse.com/docs/sql-reference/statements/explain)
- [ClickHouse: Query optimization guide](https://clickhouse.com/docs/optimize/query-optimization)
