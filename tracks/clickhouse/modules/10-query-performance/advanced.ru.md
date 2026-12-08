---
title: "Производительность запросов: продвинутая теория"
lang: ru
track: clickhouse
kind: module
doc: advanced
slug: 10-query-performance
part: 3
tags: [clickhouse, query-performance, explain, query-log, skipping-index, bloom-filter, prewhere]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Производительность запросов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## PREWHERE

`PREWHERE` — условие, проверяемое до чтения остальных колонок. Оптимизатор переносит туда подходящие условия из `WHERE` сам (`optimize_move_to_prewhere = 1`). Эффект виден, когда подходящих строк мало, а остальные колонки тяжёлые:

```sql
CREATE TABLE docs (id UInt64, flag UInt8, body String) ENGINE = MergeTree ORDER BY id;
INSERT INTO docs SELECT number, number = 150000, repeat('x', 500) FROM numbers(200000);

SELECT sum(cityHash64(body)) FROM docs WHERE flag = 1 FORMAT Null
SETTINGS use_query_condition_cache = 0, log_comment = 'prewhere';

SELECT sum(cityHash64(body)) FROM docs WHERE flag = 1 FORMAT Null
SETTINGS use_query_condition_cache = 0, optimize_move_to_prewhere = 0,
         log_comment = 'where';

SYSTEM FLUSH LOGS;

SELECT log_comment, read_rows, formatReadableSize(read_bytes) AS read
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = currentDatabase()
  AND log_comment IN ('prewhere', 'where')
ORDER BY event_time_microseconds DESC
LIMIT 2;
```

```text
┌─log_comment─┬─read_rows─┬─read──────┐
│ where       │    200000 │ 96.13 MiB │
│ prewhere    │    200000 │ 1.22 MiB  │
└─────────────┴───────────┴───────────┘
```

Строк прочитано одинаково, а байт — в десятки раз меньше: `body` прочитана только там, где `flag = 1`.

## Индексы пропуска данных

**Индекс пропуска (data skipping index)** хранит по каждому блоку из `GRANULARITY` гранул краткое описание значений: минимум и максимум, множество или фильтр Блума. Если описание гарантирует, что нужного нет, блок не читается.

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

ALTER TABLE logs ADD INDEX status_set status TYPE set(100) GRANULARITY 4;
ALTER TABLE logs ADD INDEX request_bf request_id TYPE bloom_filter(0.01) GRANULARITY 1;
ALTER TABLE logs MATERIALIZE INDEX status_set SETTINGS mutations_sync = 2;
ALTER TABLE logs MATERIALIZE INDEX request_bf SETTINGS mutations_sync = 2;

SELECT * FROM (
    EXPLAIN indexes = 1 SELECT sum(request_id) FROM logs WHERE status = 500
) FORMAT TSVRaw;

SELECT count() AS errors FROM logs WHERE status = 500;
```

```text
Output: sum(request_id)

Aggregating
│  Keys:
│  Aggregates: sum(request_id)
│  Skip merging: 0
└──ReadFromMergeTree (learn.logs)
      Read type: Default
      Parts: 1 | Granules: 16
      Output: request_id
      Prewhere filter
      Prewhere filter column:  status = 500
      Indexes:
        PrimaryKey
          Condition: true
          Parts: 1/1
          Granules: 123/123
        Skip
          Name: status_set
          Description: set GRANULARITY 4
          Condition: (status in [500, 500])
          Parts: 1/1
          Granules: 16/123
        Ranges: 4
┌─errors─┐
│    101 │
└────────┘
```

Новый индекс действует на новые части; `MATERIALIZE INDEX` строит его для существующих.

| Тип | Хранит | Для условий |
|---|---|---|
| `minmax` | минимум и максимум | диапазоны по колонке, связанной с порядком |
| `set(N)` | до N разных значений | равенство, мало значений на блок |
| `bloom_filter(p)` | фильтр Блума | `=`, `IN`, `has` по многим значениям |
| `tokenbf_v1`, `ngrambf_v1` | фильтр Блума токенов или n-грамм | поиск в строках (старый способ) |
| `text(tokenizer = …)` | инвертированный индекс | полнотекстовый поиск |

## Память запроса

Память тратят прежде всего `GROUP BY` с множеством ключей, сортировка и правая сторона `JOIN`. При превышении лимита запрос прерывается; агрегацию и сортировку можно заставить сбрасывать данные на диск. По умолчанию в 26.8 это происходит, когда запрос приближается к половине доступной памяти (`max_bytes_ratio_before_external_group_by = 0.5`).

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
query = ("SELECT count() FROM "
         "(SELECT number, count() FROM numbers(10000000) GROUP BY number)")
base = {"max_memory_usage": 200_000_000, "max_threads": 2,
        "max_bytes_ratio_before_external_group_by": 0}

for spill_after in [0, 50_000_000]:
    settings = {**base, "max_bytes_before_external_group_by": spill_after}
    try:
        print(spill_after, client.query(query, settings=settings).result_rows[0][0])
    except Exception as error:
        print(spill_after, re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
0 MEMORY_LIMIT_EXCEEDED
50000000 10000000
```

## Ограничения запроса

Лимиты стоит задавать в профиле пользователей, которые пишут запросы руками: `max_execution_time`, `max_rows_to_read`, `max_bytes_to_read`, `max_memory_usage`. По умолчанию они не ограничены.

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
try:
    client.query("SELECT count() FROM numbers(10000000)", settings={"max_rows_to_read": 1000})
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
TOO_MANY_ROWS
```

## Кеши

Кроме кеша страниц ОС есть **кеш условий** (`use_query_condition_cache = 1`): сервер запоминает, в каких гранулах условие не нашло ничего. И **кеш результатов** — он выключен и включается на запрос; результат может быть устаревшим до `query_cache_ttl` (60 секунд).

```sql
SYSTEM DROP QUERY CACHE;

SELECT sum(number) FROM numbers(1000000) FORMAT Null
SETTINGS use_query_cache = 1, log_comment = 'cache';
SELECT sum(number) FROM numbers(1000000) FORMAT Null
SETTINGS use_query_cache = 1, log_comment = 'cache';
SYSTEM FLUSH LOGS;

SELECT query_cache_usage, read_rows
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = currentDatabase() AND log_comment = 'cache'
ORDER BY event_time_microseconds DESC
LIMIT 2;
```

```text
┌─query_cache_usage─┬─read_rows─┐
│ Read              │         1 │
│ Write             │   1000000 │
└───────────────────┴───────────┘
```

Нижняя строка — первый запуск (запись в кеш), верхняя — второй, не прочитавший исходные строки. Для проверки производительности кеш результатов не включай.

## Лучшие практики

- Сначала `query_log` и `EXPLAIN`, потом изменения; сравнивать по `read_rows`, `read_bytes`, памяти и нескольким запускам.
- Фильтры дашбордов должны попадать в префикс ключа сортировки.
- Каждый индекс пропуска проверять: отсеивает ли он гранулы на реальных данных.
- Повторяющиеся тяжёлые агрегаты — в материализованные представления или проекции.
- Задавать лимиты для интерактивных пользователей.

## Частые ошибки

- Индекс `set` на колонке, где значения равномерно перемешаны: он ничего не отсеивает.
- Поднимать `max_threads` и память вместо уменьшения чтения.
- Писать `FINAL` и `SELECT *` в горячем запросе.
- Сравнивать варианты с включённым кешем результатов.

## Сравнение с другими треками

| Приём | Что ускоряет | Цена |
|---|---|---|
| Ключ сортировки | фильтры по префиксу | выбирается один раз |
| Проекция | второй порядок или агрегат | место и вставка |
| Материализованное представление | фиксированный отчёт | отдельная таблица |
| Индекс пропуска | редкие значения вне ключа | мало места; помогает не всегда |
| Кеш результатов | одинаковые запросы | устаревание |

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Проекции](../06-materialized-views-and-projections/advanced.ru.md), [алгоритмы соединения](../07-joins-and-dictionaries/advanced.ru.md)

## Источники

- [ClickHouse: Query optimization guide](https://clickhouse.com/docs/optimize/query-optimization)
- [ClickHouse: PREWHERE](https://clickhouse.com/docs/sql-reference/statements/select/prewhere)
- [ClickHouse: Data skipping indexes](https://clickhouse.com/docs/optimize/skipping-indexes)
- [ClickHouse: GROUP BY in external memory](https://clickhouse.com/docs/sql-reference/statements/select/group-by)
- [ClickHouse: Query cache](https://clickhouse.com/docs/operations/query-cache)
