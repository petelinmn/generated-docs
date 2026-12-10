---
title: "Упражнения: аналитика логов"
lang: ru
track: clickhouse
kind: recipe
doc: exercises
slug: log-analytics
part: 2
tags: [clickhouse, log-analytics]
status: draft
updated: 2026-12-10
---

# Упражнения: аналитика логов

🌐 **Русский** · [English](exercises.en.md)

> Упражнения выполняются в `clickhouse-client` на сервере из [обзора трека](../../overview.ru.md), в отдельной базе. Подсказки и решения — под спойлерами.

Заготовка — таблица и час логов из [базовой теории](basics.ru.md):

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
```

## 1. Ошибки по минутам

Выведите число ошибок (`status >= 500`) сервиса `orders` по минутам с 10:30 до 10:35 (не включая 10:35).

<details><summary>Подсказка</summary>

`toStartOfMinute(ts)` и `countIf`. См. [ошибки по времени](basics.ru.md#ошибки-по-времени).

</details>

<details><summary>Решение</summary>

```sql
SELECT toStartOfMinute(ts) AS minute, countIf(status >= 500) AS errors
FROM logs
WHERE service = 'orders' AND ts >= '2026-12-07 10:30:00' AND ts < '2026-12-07 10:35:00'
GROUP BY minute
ORDER BY minute;
```

```text
┌──────────────minute─┬─errors─┐
│ 2026-12-07 10:30:00 │      5 │
│ 2026-12-07 10:31:00 │      5 │
│ 2026-12-07 10:32:00 │      5 │
│ 2026-12-07 10:33:00 │      5 │
│ 2026-12-07 10:34:00 │      5 │
└─────────────────────┴────────┘
```

</details>

## 2. Длительность инцидента

Для каждого сервиса, у которого были ошибки 5xx, найдите время первой и последней ошибки и длительность инцидента в секундах.

<details><summary>Подсказка</summary>

`min`, `max` и `dateDiff('second', …)` с фильтром по статусу.

</details>

<details><summary>Решение</summary>

```sql
SELECT
    service,
    min(ts) AS first_error,
    max(ts) AS last_error,
    dateDiff('second', first_error, last_error) AS duration_s,
    count() AS errors
FROM logs
WHERE status >= 500
GROUP BY service;
```

```text
┌─service─┬─────────────first_error─┬──────────────last_error─┬─duration_s─┬─errors─┐
│ orders  │ 2026-12-07 10:30:00.000 │ 2026-12-07 10:39:48.000 │        588 │     50 │
└─────────┴─────────────────────────┴─────────────────────────┴────────────┴────────┘
```

</details>

## 3. Почасовая сводка ошибок

Создайте таблицу `errors_1h` (час, сервис, число ошибок) на `SummingMergeTree` и материализованное представление, которое заполняет её из `logs`. Вставьте ещё пять ошибок `catalog` в 11:00 и выведите сводку.

<details><summary>Подсказка</summary>

`SummingMergeTree` суммирует числовые колонки строк с одинаковым ключом при слияниях, поэтому при чтении всё равно нужен `sum` и `GROUP BY`. См. [сводную таблицу](advanced.ru.md#сводная-таблица-для-дашбордов).

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE errors_1h (hour DateTime, service LowCardinality(String), errors UInt64)
ENGINE = SummingMergeTree
ORDER BY (service, hour);

CREATE MATERIALIZED VIEW errors_1h_mv TO errors_1h AS
SELECT toStartOfHour(ts) AS hour, service, count() AS errors
FROM logs
WHERE status >= 500
GROUP BY hour, service;

INSERT INTO errors_1h SELECT toStartOfHour(ts), service, count() FROM logs WHERE status >= 500 GROUP BY 1, 2;

INSERT INTO logs (ts, service, level, status, ms, path, message)
SELECT addSeconds(toDateTime64('2026-12-07 11:00:00', 3, 'UTC'), number), 'catalog', 'error', 503, 1200, '/api/items', 'upstream unavailable'
FROM numbers(5);

SELECT hour, service, sum(errors) AS errors FROM errors_1h GROUP BY hour, service ORDER BY hour, service;
```

```text
┌────────────────hour─┬─service─┬─errors─┐
│ 2026-12-07 10:00:00 │ orders  │     50 │
│ 2026-12-07 11:00:00 │ catalog │      5 │
└─────────────────────┴─────────┴────────┘
```

</details>

## 4. Поиск с индексом

Добавьте в `logs` полнотекстовый индекс по `message`, постройте его для уже записанных данных и найдите количество сообщений со словом `timeout` и со словами `not` и `found` одновременно.

<details><summary>Подсказка</summary>

`ALTER TABLE ... ADD INDEX ... TYPE text(tokenizer = splitByNonAlpha)`, затем `MATERIALIZE INDEX`; `hasToken` и `hasAllTokens`. См. [индекс для поиска](advanced.ru.md#индекс-для-поиска-по-тексту).

</details>

<details><summary>Решение</summary>

```sql
ALTER TABLE logs ADD INDEX message_text message TYPE text(tokenizer = splitByNonAlpha);
ALTER TABLE logs MATERIALIZE INDEX message_text SETTINGS mutations_sync = 1;

SELECT
    countIf(hasToken(message, 'timeout')) AS timeouts,
    countIf(hasAllTokens(message, ['not', 'found'])) AS not_found
FROM logs;
```

```text
┌─timeouts─┬─not_found─┐
│       50 │        37 │
└──────────┴───────────┘
```

</details>

## 5. Срок хранения по уровню

Сделайте так, чтобы строки `info` хранились 7 дней, а остальные — 30. Убедитесь, что правило применилось к таблице.

<details><summary>Подсказка</summary>

`ALTER TABLE ... MODIFY TTL` с `DELETE WHERE`. См. [разные сроки хранения](advanced.ru.md#разные-сроки-хранения).

</details>

<details><summary>Решение</summary>

```sql
ALTER TABLE logs MODIFY TTL
    toDateTime(ts) + INTERVAL 7 DAY DELETE WHERE level = 'info',
    toDateTime(ts) + INTERVAL 30 DAY;

SELECT replaceRegexpOne(extract(create_table_query, 'TTL .*'), ' SETTINGS .*', '') AS ttl
FROM system.tables
WHERE database = currentDatabase() AND name = 'logs';
```

```text
┌─ttl────────────────────────────────────────────────────────────────────────────────────────────┐
│ TTL toDateTime(ts) + toIntervalDay(7) WHERE level = 'info', toDateTime(ts) + toIntervalDay(30) │
└────────────────────────────────────────────────────────────────────────────────────────────────┘
```

Сервер хранит правило без слова `DELETE`: это действие TTL по умолчанию.

</details>
