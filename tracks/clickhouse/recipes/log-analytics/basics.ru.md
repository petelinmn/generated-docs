---
title: "Аналитика логов: базовая теория"
lang: ru
track: clickhouse
kind: recipe
doc: basics
slug: log-analytics
part: 2
tags: [clickhouse, log-analytics, mergetree, ttl, observability]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# Аналитика логов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · MergeTree и первичный ключ](../../modules/03-mergetree-and-primary-key/overview.ru.md); [04 · Запросы и агрегации](../../modules/04-queries-and-aggregations/overview.ru.md) · **Время:** ~40 мин

Минимальное рабочее решение: таблица для логов, загрузка, графики ошибок по времени, поиск по тексту и автоматическое удаление старого. Все запросы выполнены в `clickhouse-client` на ClickHouse 26.8 (контейнер из [обзора трека](../../overview.ru.md)) в отдельной базе.

## Таблица

```sql
CREATE TABLE logs
(
    ts      DateTime64(3, 'UTC'),
    service LowCardinality(String),
    level   LowCardinality(String),
    status  UInt16,
    ms      UInt32,
    path    String,
    message String
)
ENGINE = MergeTree
PARTITION BY toDate(ts)
ORDER BY (service, ts);
```

Три решения, на которых держится всё остальное:

- **`ORDER BY (service, ts)`** — запросы почти всегда фильтруют по сервису и интервалу времени; первичный индекс по этому ключу отсекает лишние гранулы.
- **`PARTITION BY toDate(ts)`** — партиция на день: старые дни удаляются целиком, а запрос за последний час не трогает остальные дни.
- **`LowCardinality(String)`** для полей с малым числом значений (`service`, `level`) — словарное кодирование экономит место и ускоряет группировку.

Четвёртое — срок хранения — добавим в конце, в разделе [«Хранение»](#хранение).

## Загрузка

В реальной системе строки приходят от агента сбора логов (Vector, Fluent Bit, OpenTelemetry Collector) пакетами. Здесь час логов генерируется запросом — одно событие в секунду, а с 10:30 до 10:40 у сервиса `orders` идёт инцидент:

```sql
INSERT INTO logs
SELECT
    addSeconds(toDateTime64('2026-12-07 10:00:00', 3, 'UTC'), number) AS ts,
    ['orders', 'catalog', 'auth'][number % 3 + 1] AS service,
    multiIf(failing, 'error', number % 97 = 0, 'warn', 'info') AS level,
    multiIf(failing, 500, number % 97 = 0, 404, 200) AS status,
    if(failing, 900 + number % 100, 20 + number % 50) AS ms,
    ['/api/orders', '/api/items', '/login'][number % 3 + 1] AS path,
    multiIf(failing, 'db timeout after 900 ms on orders-db',
            number % 97 = 0, concat('not found: item ', toString(number)), 'ok') AS message
FROM numbers(3600)
ARRAY JOIN [number BETWEEN 1800 AND 2399 AND number % 12 = 0] AS failing;

SELECT count(), min(ts), max(ts), countIf(level = 'error') AS errors FROM logs;
```

```text
┌─count()─┬─────────────────min(ts)─┬─────────────────max(ts)─┬─errors─┐
│    3600 │ 2026-12-07 10:00:00.000 │ 2026-12-07 10:59:59.000 │     50 │
└─────────┴─────────────────────────┴─────────────────────────┴────────┘
```

`ARRAY JOIN` с массивом из одного элемента здесь — просто способ дать выражению имя `failing` и использовать его в нескольких колонках.

## Ошибки по времени

Главный запрос логовой аналитики — число ошибок по интервалам времени: из него строят график и алерты.

```sql
SELECT
    toStartOfInterval(ts, INTERVAL 10 MINUTE) AS t,
    count() AS total,
    countIf(status >= 500) AS errors,
    round(100 * errors / total, 1) AS error_pct
FROM logs
GROUP BY t
ORDER BY t;
```

```text
┌───────────────────t─┬─total─┬─errors─┬─error_pct─┐
│ 2026-12-07 10:00:00 │   600 │      0 │         0 │
│ 2026-12-07 10:10:00 │   600 │      0 │         0 │
│ 2026-12-07 10:20:00 │   600 │      0 │         0 │
│ 2026-12-07 10:30:00 │   600 │     50 │       8.3 │
│ 2026-12-07 10:40:00 │   600 │      0 │         0 │
│ 2026-12-07 10:50:00 │   600 │      0 │         0 │
└─────────────────────┴───────┴────────┴───────────┘
```

Всплеск с 10:30 до 10:40 виден сразу. `countIf` считает строки по условию в том же проходе, что и `count()`, — без подзапросов.

## Где болит

```sql
SELECT
    service,
    path,
    countIf(status >= 500) AS errors,
    round(quantile(0.95)(ms)) AS p95_ms,
    max(ms) AS max_ms
FROM logs
WHERE ts >= '2026-12-07 10:20:00' AND ts < '2026-12-07 10:50:00'
GROUP BY service, path
ORDER BY errors DESC, p95_ms DESC, service;
```

```text
┌─service─┬─path────────┬─errors─┬─p95_ms─┬─max_ms─┐
│ orders  │ /api/orders │     50 │    936 │    996 │
│ auth    │ /login      │      0 │     67 │     69 │
│ catalog │ /api/items  │      0 │     67 │     69 │
└─────────┴─────────────┴────────┴────────┴────────┘
```

95-й перцентиль показывает «хвост» медленных запросов, который не видно в среднем значении. Фильтр по `ts` отсекает партиции и гранулы, которые не попадают в интервал.

## Поиск по тексту

```sql
SELECT ts, service, message
FROM logs
WHERE hasToken(message, 'timeout')
ORDER BY ts
LIMIT 3;

SELECT count() FROM logs WHERE message ILIKE '%NOT FOUND%';
```

```text
┌──────────────────────ts─┬─service─┬─message──────────────────────────────┐
│ 2026-12-07 10:30:00.000 │ orders  │ db timeout after 900 ms on orders-db │
│ 2026-12-07 10:30:12.000 │ orders  │ db timeout after 900 ms on orders-db │
│ 2026-12-07 10:30:24.000 │ orders  │ db timeout after 900 ms on orders-db │
└─────────────────────────┴─────────┴──────────────────────────────────────┘
┌─count()─┐
│      37 │
└─────────┘
```

`hasToken` ищет целое слово — последовательность букв и цифр, отделённую другими символами. `LIKE`/`ILIKE` ищет подстроку. Без индекса оба читают колонку `message` целиком; как ускорить поиск, разобрано в [продвинутой теории](advanced.ru.md#индекс-для-поиска-по-тексту).

## Хранение

```sql
SELECT partition, sum(rows) AS rows, formatReadableSize(sum(data_compressed_bytes)) AS on_disk
FROM system.parts
WHERE database = currentDatabase() AND table = 'logs' AND active
GROUP BY partition;
```

```text
┌─partition──┬─rows─┬─on_disk───┐
│ 2026-12-07 │ 3600 │ 19.41 KiB │
└────────────┴──────┴───────────┘
```

Логи нужны не вечно. Срок хранения задаёт TTL — выражение, после которого строка удаляется:

```sql
ALTER TABLE logs MODIFY TTL toDateTime(ts) + INTERVAL 30 DAY;
```

Сервер удаляет просроченные строки сам, фоновыми слияниями; строки, просроченные уже в момент вставки, исчезают почти сразу после неё. Обычно TTL пишут прямо в `CREATE TABLE`; здесь он добавлен в конце, потому что примеры используют фиксированные даты декабря 2026 года, и позже TTL удалил бы их сразу после вставки.

Удалить день сразу можно и вручную: `ALTER TABLE logs DROP PARTITION '2026-12-07'` — это мгновенная операция над файлами, а не построчное удаление.

## Частые ошибки

- ❌ `ORDER BY ts` при запросах «по сервису за час» → ✅ сначала поле фильтра с малым числом значений: `(service, ts)`.
- ❌ Партиция на час или на сервис → ✅ на день или месяц: тысячи партиций замедляют вставку и слияния.
- ❌ Вставка каждой строки отдельным `INSERT` → ✅ пакеты от агента сбора или `async_insert`.
- ❌ Удаление старых логов через `DELETE` → ✅ `TTL` или `DROP PARTITION`.
- ❌ Среднее время ответа как главная метрика → ✅ перцентили (`quantile(0.95)`).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — кодеки, индекс для текста, материализованные представления, JSON-контекст, приём данных.
- [09 · Партиционирование, TTL и хранение](../../modules/09-partitioning-ttl-and-storage/overview.ru.md); [04 · Запросы и агрегации](../../modules/04-queries-and-aggregations/overview.ru.md).
- Тот же рецепт в другом треке: [OpenSearch: аналитика логов](../../../opensearch/recipes/log-analytics/overview.ru.md).
