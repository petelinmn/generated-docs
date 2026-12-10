---
title: "Exercises: log analytics"
lang: en
track: clickhouse
kind: recipe
doc: exercises
slug: log-analytics
part: 2
tags: [clickhouse, log-analytics]
status: draft
updated: 2026-12-10
---

# Exercises: log analytics

🌐 [Русский](exercises.ru.md) · **English**

> The exercises run in `clickhouse-client` against the server from the [track overview](../../overview.en.md), in a separate database. Hints and solutions are under spoilers.

Starter code — the table and the hour of logs from the [basics](basics.en.md):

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

## 1. Errors per minute

Print the number of errors (`status >= 500`) in the `orders` service per minute from 10:30 to 10:35 (excluding 10:35).

<details><summary>Hint</summary>

`toStartOfMinute(ts)` and `countIf`. See [errors over time](basics.en.md#errors-over-time).

</details>

<details><summary>Solution</summary>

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

## 2. Incident duration

For each service that had 5xx errors, find the time of the first and last error and the incident duration in seconds.

<details><summary>Hint</summary>

`min`, `max` and `dateDiff('second', …)` with a status filter.

</details>

<details><summary>Solution</summary>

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

## 3. Hourly error summary

Create an `errors_1h` table (hour, service, number of errors) on `SummingMergeTree` and a materialized view that fills it from `logs`. Insert five more `catalog` errors at 11:00 and print the summary.

<details><summary>Hint</summary>

`SummingMergeTree` sums numeric columns of rows with the same key during merges, so reading still needs `sum` and `GROUP BY`. See [the summary table](advanced.en.md#summary-table-for-dashboards).

</details>

<details><summary>Solution</summary>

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

## 4. Search with an index

Add a full-text index on `message` to `logs`, build it for already written data, and find the number of messages with the word `timeout` and with both words `not` and `found`.

<details><summary>Hint</summary>

`ALTER TABLE ... ADD INDEX ... TYPE text(tokenizer = splitByNonAlpha)`, then `MATERIALIZE INDEX`; `hasToken` and `hasAllTokens`. See [the search index](advanced.en.md#index-for-text-search).

</details>

<details><summary>Solution</summary>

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

## 5. Retention per level

Make `info` rows live 7 days and the rest 30. Make sure the rule was applied to the table.

<details><summary>Hint</summary>

`ALTER TABLE ... MODIFY TTL` with `DELETE WHERE`. See [different retention periods](advanced.en.md#different-retention-periods).

</details>

<details><summary>Solution</summary>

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

The server stores the rule without the word `DELETE`: it is the default TTL action.

</details>
