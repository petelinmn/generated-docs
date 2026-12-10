---
title: "Аналитика логов: продвинутая теория"
lang: ru
track: clickhouse
kind: recipe
doc: advanced
slug: log-analytics
part: 2
tags: [clickhouse, log-analytics, codecs, text-index, materialized-view, ttl, json]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# Аналитика логов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md); [06 · Материализованные представления и проекции](../../modules/06-materialized-views-and-projections/overview.ru.md); [09 · Партиционирование, TTL и хранение](../../modules/09-partitioning-ttl-and-storage/overview.ru.md) · **Время:** ~1,5 ч

Решение для продакшена: кодеки сжатия, полнотекстовый индекс, произвольный контекст в `JSON`, сводная таблица для дашбордов и разные сроки хранения по уровню. Запросы выполнены на ClickHouse 26.8 в отдельной базе.

## Таблица для продакшена

```sql
CREATE TABLE logs
(
    ts      DateTime64(3, 'UTC') CODEC(Delta, ZSTD(1)),
    service LowCardinality(String),
    level   LowCardinality(String),
    status  UInt16,
    ms      UInt32 CODEC(T64, ZSTD(1)),
    path    LowCardinality(String),
    message String CODEC(ZSTD(3)),
    context JSON(max_dynamic_paths = 64),
    INDEX message_text message TYPE text(tokenizer = splitByNonAlpha)
)
ENGINE = MergeTree
PARTITION BY toDate(ts)
ORDER BY (service, level, ts);
```

Отличия от [базовой схемы](basics.ru.md#таблица):

- **Кодеки.** `Delta` хранит разницу между соседними метками времени — почти одинаковые маленькие числа, которые `ZSTD` сжимает в разы лучше. `T64` упаковывает целые в минимум бит. Текст сообщений сжимается сильнее на уровне `ZSTD(3)`.
- **`level` в ключе сортировки.** Запросы «ошибки сервиса за час» читают меньше гранул, а строки одного уровня лежат рядом и сжимаются лучше.
- **Полнотекстовый индекс** `text` по `message` — для `hasToken` и поиска слов.
- **`context JSON`** — произвольные поля запроса (пользователь, регион, версия) без изменения схемы; каждый путь хранится отдельной колонкой.
- **Сроки хранения** по уровню добавлены ниже, в разделе [«Разные сроки хранения»](#разные-сроки-хранения): у примеров фиксированные даты, и TTL в `CREATE TABLE` со временем удалял бы их сразу после вставки.

Сутки логов, одно событие в секунду, инцидент у `orders` с 10:30 до 10:40:

```sql
INSERT INTO logs
SELECT
    addSeconds(toDateTime64('2026-12-07 00:00:00', 3, 'UTC'), number) AS ts,
    ['orders', 'catalog', 'auth'][number % 3 + 1] AS service,
    multiIf(failing, 'error', number % 97 = 0, 'warn', 'info') AS level,
    multiIf(failing, 500, number % 97 = 0, 404, 200) AS status,
    if(failing, 900 + number % 100, 20 + number % 50) AS ms,
    ['/api/orders', '/api/items', '/login'][number % 3 + 1] AS path,
    multiIf(failing, 'db timeout after 900 ms on orders-db',
            number % 97 = 0, concat('not found: item ', toString(number)), 'ok') AS message,
    concat('{"user":{"id":', toString(number % 500), '},"region":"', ['eu', 'us', 'asia'][number % 7 % 3 + 1],
           '","version":"1.', toString(number % 4), '"}') AS context
FROM numbers(86400)
ARRAY JOIN [number BETWEEN 37800 AND 38399 AND number % 12 = 0] AS failing;

SELECT count(), countIf(level = 'error') AS errors FROM logs;
```

```text
┌─count()─┬─errors─┐
│   86400 │     50 │
└─────────┴────────┘
```

## Кодеки: сколько места занимают логи

```sql
SELECT
    part_type,
    sum(rows) AS rows,
    formatReadableSize(sum(data_compressed_bytes)) AS on_disk,
    formatReadableSize(sum(data_uncompressed_bytes)) AS raw,
    round(sum(data_uncompressed_bytes) / sum(data_compressed_bytes), 1) AS ratio
FROM system.parts
WHERE database = currentDatabase() AND table = 'logs' AND active
GROUP BY part_type;
```

```text
┌─part_type─┬──rows─┬─on_disk────┬─raw──────┬─ratio─┐
│ Compact   │ 86400 │ 219.21 KiB │ 9.95 MiB │  46.5 │
└───────────┴───────┴────────────┴──────────┴───────┘
```

Сутки логов сжались в десятки раз: метки времени после `Delta` и повторяющиеся сообщения почти ничего не занимают. Реальные логи разнообразнее, и коэффициент у них ниже — обычно в 10–20 раз меньше исходного объёма. Маленькие части хранятся в формате `Compact` — все колонки в одном файле; размеры отдельных колонок в `system.columns` появляются у частей `Wide`, в которые сервер переходит на больших объёмах (`min_bytes_for_wide_part`, по умолчанию 10 МиБ).

## Индекс для поиска по тексту

Полнотекстовый индекс разбивает `message` на слова и для каждого слова хранит, в каких гранулах оно встречается. Запрос с `hasToken` читает только эти гранулы:

```sql
SELECT max(ms) FROM logs WHERE hasToken(message, 'timeout');

SELECT trim(explain) AS line
FROM (EXPLAIN indexes = 1 SELECT max(ms) FROM logs WHERE hasToken(message, 'timeout'))
WHERE line LIKE 'Granules:%';
```

```text
┌─max(ms)─┐
│     996 │
└─────────┘
┌─line────────────┐
│ Granules: 11/11 │
│ Granules: 11/11 │
│ Granules: 11/11 │
│ Granules: 1/11  │
└─────────────────┘
```

Первые три строки — индексы MinMax, партиций и первичный ключ: они не помогли, все 11 гранул остались. Последняя — индекс `message_text`: читать нужно 1 гранулу из 11. А `count()` с таким условием сервер посчитает по одному индексу, не читая колонку вообще. Индекс работает с `hasToken`, `hasAnyTokens`, `hasAllTokens` и `=`. На `LIKE` не рассчитывайте: ищите слова функциями выше и проверяйте через `EXPLAIN indexes = 1`, помог ли индекс.

## Контекст в JSON

```sql
SELECT
    context.region::String AS region,
    count() AS errors,
    uniqExact(context.user.id::UInt32) AS users
FROM logs
WHERE level = 'error'
GROUP BY region
ORDER BY errors DESC, region;
```

```text
┌─region─┬─errors─┬─users─┐
│ eu     │     22 │    22 │
│ asia   │     14 │    14 │
│ us     │     14 │    14 │
└────────┴────────┴───────┘
```

Путь `context.user.id` читается как отдельная колонка, без разбора всего JSON. Тип пути выводится при вставке, а сам путь имеет тип `Dynamic` — для `GROUP BY` и сравнений его приводят к конкретному типу (`::String`), иначе сервер откажется группировать; `max_dynamic_paths` ограничивает число путей, хранимых отдельными колонками, остальные уходят в общее хранилище и читаются медленнее.

## Сводная таблица для дашбордов

Дашборд с графиком за неделю не должен каждый раз сканировать сырые логи. Материализованное представление при каждой вставке складывает строки в поминутные агрегаты:

```sql
CREATE TABLE logs_1m
(
    minute  DateTime,
    service LowCardinality(String),
    total   AggregateFunction(count),
    errors  AggregateFunction(countIf, UInt8),
    latency AggregateFunction(quantiles(0.5, 0.95), UInt32)
)
ENGINE = AggregatingMergeTree
ORDER BY (service, minute);

CREATE MATERIALIZED VIEW logs_1m_mv TO logs_1m AS
SELECT
    toStartOfMinute(ts) AS minute,
    service,
    countState() AS total,
    countIfState(status >= 500) AS errors,
    quantilesState(0.5, 0.95)(ms) AS latency
FROM logs
GROUP BY minute, service;

INSERT INTO logs_1m
SELECT toStartOfMinute(ts), service, countState(), countIfState(status >= 500), quantilesState(0.5, 0.95)(ms)
FROM logs
GROUP BY 1, 2;

SELECT
    toStartOfInterval(minute, INTERVAL 10 MINUTE) AS t,
    countMerge(total) AS total,
    countIfMerge(errors) AS errors,
    arrayMap(x -> round(x), quantilesMerge(0.5, 0.95)(latency)) AS p50_p95
FROM logs_1m
WHERE service = 'orders' AND minute >= '2026-12-07 10:20:00' AND minute < '2026-12-07 10:50:00'
GROUP BY t
ORDER BY t;
```

```text
┌───────────────────t─┬─total─┬─errors─┬─p50_p95──┐
│ 2026-12-07 10:20:00 │   200 │      0 │ [44,67]  │
│ 2026-12-07 10:30:00 │   200 │     50 │ [53,976] │
│ 2026-12-07 10:40:00 │   200 │      0 │ [44,67]  │
└─────────────────────┴───────┴────────┴──────────┘
```

Представление обрабатывает только **новые** вставки, поэтому уже загруженные данные перенесены в `logs_1m` отдельным `INSERT ... SELECT`. Состояния `-State` хранят промежуточный результат (для квантилей — выборку), а `-Merge` объединяет их при чтении: из поминутных агрегатов можно получить десятиминутные, часовые и суточные.

## Разные сроки хранения

Правил TTL может быть несколько, у каждого — своё условие. `info` и `debug` храним 7 дней, всё остальное — 30:

```sql
ALTER TABLE logs MODIFY TTL
    toDateTime(ts) + INTERVAL 7 DAY DELETE WHERE level IN ('debug', 'info'),
    toDateTime(ts) + INTERVAL 30 DAY
SETTINGS materialize_ttl_after_modify = 0;
```

`materialize_ttl_after_modify = 0` не пересчитывает TTL для уже записанных частей сразу — иначе изменение запустило бы мутацию по всей таблице. Проверим правила на строках, записанных 20 дней назад:

```sql
INSERT INTO logs (ts, service, level, status, ms, path, message)
VALUES (now() - INTERVAL 20 DAY, 'billing', 'info', 200, 25, '/api/pay', 'ok'),
       (now() - INTERVAL 20 DAY, 'billing', 'error', 500, 950, '/api/pay', 'db timeout');

OPTIMIZE TABLE logs FINAL;

SELECT level, count() FROM logs WHERE service = 'billing' GROUP BY level;
```

```text
┌─level─┬─count()─┐
│ error │       1 │
└───────┴─────────┘
```

Строка `info` старше 7 дней удалена, ошибка моложе 30 дней осталась. TTL срабатывает при слияниях: для только что вставленной части с просроченными строками сервер назначает слияние почти сразу, а повторные слияния ради TTL — не чаще раза в 4 часа (`merge_with_ttl_timeout`). `OPTIMIZE ... FINAL` здесь только делает пример детерминированным — в продакшене его ради TTL не запускают.

## Приём данных

- **Агенты сбора** (Vector, Fluent Bit, OpenTelemetry Collector) читают файлы или stdout контейнеров и пишут в ClickHouse пакетами по HTTP. Это основной путь.
- **Асинхронные вставки** в ClickHouse 26.8 включены по умолчанию (`async_insert = 1`): если агентов много и пакеты мелкие, сервер сам склеит их в крупные части ([05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md)).
- **Через Kafka**: агент пишет в топик, таблица на движке `Kafka` и материализованное представление переносят сообщения в `logs` ([13 · Интеграции](../../modules/13-integrations/overview.ru.md)). Kafka сглаживает пики и переживает недоступность ClickHouse.

## Частые ошибки

- ❌ Каждое поле контекста — отдельная колонка в схеме → ✅ `JSON` для произвольных полей, отдельные колонки — для тех, по которым фильтруют постоянно.
- ❌ Дашборд строится по сырым логам → ✅ сводная таблица через материализованное представление.
- ❌ Ждать, что материализованное представление обработает старые данные → ✅ перенести их `INSERT ... SELECT`.
- ❌ `OPTIMIZE ... FINAL` по расписанию «чтобы сработал TTL» → ✅ TTL срабатывает при обычных слияниях; есть `ttl_only_drop_parts` для удаления партиций целиком.
- ❌ Поиск `LIKE '%...%'` по большой таблице без индекса → ✅ индекс `text` и `hasToken`.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [06 · Материализованные представления и проекции](../../modules/06-materialized-views-and-projections/overview.ru.md); [09 · Партиционирование, TTL и хранение](../../modules/09-partitioning-ttl-and-storage/overview.ru.md); [10 · Производительность запросов](../../modules/10-query-performance/overview.ru.md).
- [OpenSearch: аналитика логов](../../../opensearch/recipes/log-analytics/overview.ru.md).

## Источники

- [Column compression codecs](https://clickhouse.com/docs/sql-reference/statements/create/table#column_compression_codec)
- [Full-text search with text indexes](https://clickhouse.com/docs/engines/table-engines/mergetree-family/invertedindexes)
- [JSON data type](https://clickhouse.com/docs/sql-reference/data-types/newjson)
- [TTL for columns and tables](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree#table_engine-mergetree-ttl)
- [AggregatingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/aggregatingmergetree)
