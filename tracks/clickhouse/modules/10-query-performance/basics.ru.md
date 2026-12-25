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
updated: 2026-12-24
---

# Производительность запросов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [первичный ключ и гранулы](../03-mergetree-and-primary-key/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В [модуле 03](../03-mergetree-and-primary-key/basics.ru.md) индекс отсекал гранулы по ключу, а [модуль 09](../09-partitioning-ttl-and-storage/basics.ru.md) показал, что партиции запросы не ускоряют. Теперь разбирается, как измерить запрос и ускорить его. К концу модуля читатель умеет:

- читать `system.query_log` и находить тяжёлые запросы;
- проверять использование индекса через `EXPLAIN`;
- ускорять запрос выбором столбцов, формой условия и пропускающим индексом.

## Модель: стоимость запроса — прочитанные гранулы

Время запроса в ClickHouse определяется в основном тем, **сколько данных пришлось прочитать**: гранул (по 8192 строки) и столбцов. Аналогия — поиск слова в энциклопедии: быстро, если известно, на какой том смотреть, медленно, если перелистывать все. Диагностика строится на измерении: `system.query_log` хранит для каждого запроса прочитанные строки и байты и пиковую память, `EXPLAIN` показывает, сколько гранул отбросит каждый индекс. **Пропускающий индекс** (data skipping index) хранит краткую сводку по группе гранул (например, фильтр Блума), чтобы пропустить те, где искомого значения нет.

```mermaid
flowchart LR
  Q["query"] --> K["primary key: cuts granules"]
  K --> S["skipping index: cuts more granules"]
  S --> R["read only the needed columns of the remaining granules"]
```

## Подготовка

Нужен сервер ClickHouse 26.8 и `clickhouse-client` из [обзора трека](../../overview.ru.md). Примеры выполняются в отдельной базе, блоки одного документа идут по порядку и используют ранее созданные таблицы.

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

## Сценарий: от полного чтения к одной грануле

Таблица `logs` на миллион строк с ключом `ts`. Четыре запроса сравниваются по числу прочитанных строк из `system.query_log`: диапазон по ключу, условие с функцией над ключом, поиск по столбцу вне ключа и тот же поиск после добавления пропускающего индекса `bloom_filter`.

```sql
CREATE TABLE logs (ts DateTime, service LowCardinality(String), request_id UInt64, ms UInt32)
ENGINE = MergeTree ORDER BY ts;

INSERT INTO logs SELECT toDateTime('2026-12-01 00:00:00') + number, ['api', 'web', 'job', 'db'][number % 4 + 1], cityHash64(number), number % 500 FROM numbers(1000000);

SELECT count() FROM logs WHERE ts >= '2026-12-02 00:00:00' AND ts < '2026-12-02 01:00:00' SETTINGS log_comment = 'range';

SELECT count() FROM logs WHERE toUInt32(ts) % 86400 < 3600 SETTINGS log_comment = 'wrapped';

SELECT count() FROM logs WHERE request_id = cityHash64(777777) SETTINGS log_comment = 'id_no_index';

ALTER TABLE logs ADD INDEX idx_request request_id TYPE bloom_filter(0.01) GRANULARITY 1;

ALTER TABLE logs MATERIALIZE INDEX idx_request SETTINGS mutations_sync = 2;

SELECT count() FROM logs WHERE request_id = cityHash64(777777) SETTINGS log_comment = 'id_with_index';

SYSTEM FLUSH LOGS;

SELECT log_comment AS query, read_rows, formatReadableSize(read_bytes) AS read
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = 'learn10' AND log_comment IN ('range', 'wrapped', 'id_no_index', 'id_with_index')
ORDER BY read_rows DESC
LIMIT 1 BY log_comment;
```

```text
CREATE TABLE logs (ts DateTime, service LowCardinality(String), request_id UInt64, ms UInt32)
ENGINE = MergeTree ORDER BY ts;

INSERT INTO logs SELECT toDateTime('2026-12-01 00:00:00') + number, ['api', 'web', 'job', 'db'][number % 4 + 1], cityHash64(number), number % 500 FROM numbers(1000000);

SELECT count() FROM logs WHERE ts >= '2026-12-02 00:00:00' AND ts < '2026-12-02 01:00:00' SETTINGS log_comment = 'range';
   ┌─count()─┐
1. │    3600 │
   └─────────┘

SELECT count() FROM logs WHERE toUInt32(ts) % 86400 < 3600 SETTINGS log_comment = 'wrapped';
   ┌─count()─┐
1. │   43200 │
   └─────────┘

SELECT count() FROM logs WHERE request_id = cityHash64(777777) SETTINGS log_comment = 'id_no_index';
   ┌─count()─┐
1. │       1 │
   └─────────┘

ALTER TABLE logs ADD INDEX idx_request request_id TYPE bloom_filter(0.01) GRANULARITY 1;

ALTER TABLE logs MATERIALIZE INDEX idx_request SETTINGS mutations_sync = 2;

SELECT count() FROM logs WHERE request_id = cityHash64(777777) SETTINGS log_comment = 'id_with_index';
   ┌─count()─┐
1. │       1 │
   └─────────┘

SYSTEM FLUSH LOGS;

SELECT log_comment AS query, read_rows, formatReadableSize(read_bytes) AS read
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = 'learn10' AND log_comment IN ('range', 'wrapped', 'id_no_index', 'id_with_index')
ORDER BY read_rows DESC
LIMIT 1 BY log_comment;
   ┌─query─────────┬─read_rows─┬─read───────┐
1. │ wrapped       │   1000000 │ 3.81 MiB   │
2. │ id_no_index   │   1000000 │ 7.63 MiB   │
3. │ id_with_index │     16384 │ 128.00 KiB │
4. │ range         │      8192 │ 32.00 KiB  │
   └───────────────┴───────────┴────────────┘
```

### Разбор

- Запрос по диапазону `ts` читает 8192 строки — одну гранулу из 123: условие совпадает с началом ключа, и индекс отсекает остальное.
- Условие `toUInt32(ts) % 86400 < 3600` ключ использовать не может: сервер не знает, какие диапазоны `ts` ему соответствуют, и читает все 1 000 000 строк (3,81 MiB). Функция над столбцом ключа ломает использование индекса, если она не монотонна.
- Поиск по `request_id` вне ключа читает весь миллион строк (7,63 MiB) — и результат даёт одну строку.
- После `ADD INDEX … TYPE bloom_filter` и `MATERIALIZE INDEX` тот же запрос читает 16 384 строки (две гранулы из 123): фильтр Блума по гранулам отбросил остальные. Пропускающий индекс не указывает на строку, он только исключает гранулы, где значения заведомо нет.

## Когда что использовать

| Задача | Решение | Не подходит, лучше |
|---|---|---|
| запрос по диапазону времени | ключ с `ts` | функция над `ts`, не сохраняющая порядок |
| поиск по идентификатору вне ключа | пропускающий индекс `bloom_filter` | полное чтение |
| частый запрос по другому порядку | проекция (модуль 06) | множество пропускающих индексов |
| отчёт по нескольким столбцам | перечислить столбцы | `SELECT *` |
| поиск медленного запроса | `system.query_log` по `normalized_query_hash` | догадки по времени одного запуска |

Сравнение с аналогами: В [PostgreSQL](../../../postgresql/overview.ru.md) планировщик строит план на основе статистики и `EXPLAIN ANALYZE` выполняет запрос; в ClickHouse `EXPLAIN` показывает оценку чтения без выполнения, а фактическое чтение берут из `system.query_log`. Пропускающий индекс отличается от B-дерева PostgreSQL: он не находит строку, а только отсекает гранулы. Проверка плана подробно разобрана для SQL в [треке PostgreSQL](../../../postgresql/overview.ru.md).

## Попробуйте сами

1. Почему условие `toUInt32(ts) % 86400 < 3600` читает весь миллион строк?
2. Что хранит индекс `bloom_filter`?
3. Какое поле `system.query_log` помогает отличить чтение с индексом от полного чтения?

<details>
<summary>Ответы</summary>

1. Функция над ключом немонотонна: сервер не может сопоставить условие диапазонам ключа (сценарий).
2. Сводку по группе гранул: значение либо точно отсутствует, либо возможно присутствует; индекс исключает гранулы (сценарий).
3. `read_rows` (и `read_bytes`): 16 384 против 1 000 000 в сценарии.

</details>

## Итоги

- Скорость запроса определяется объёмом прочитанных гранул и столбцов.
- `system.query_log` и `log_comment` позволяют измерить любой запрос.
- `EXPLAIN ESTIMATE` и `EXPLAIN indexes = 1` показывают чтение без выполнения запроса.
- Условие должно использовать начало ключа без немонотонных функций.
- Пропускающий индекс и проекция помогают искать вне ключа.

**Дальше:** как данные разносят по нескольким серверам — в [модуле 11](../11-replication-and-sharding/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Первичный ключ](../03-mergetree-and-primary-key/basics.ru.md)

## Источники

- [ClickHouse: system.query_log](https://clickhouse.com/docs/operations/system-tables/query_log)
- [ClickHouse: EXPLAIN](https://clickhouse.com/docs/sql-reference/statements/explain)
- [ClickHouse: Query optimization guide](https://clickhouse.com/docs/optimize/query-optimization)
