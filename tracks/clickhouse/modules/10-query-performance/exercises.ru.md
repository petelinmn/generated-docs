---
title: "Упражнения: производительность запросов"
lang: ru
track: clickhouse
kind: module
doc: exercises
slug: 10-query-performance
part: 3
tags: [clickhouse, query-performance, explain, query-log, skipping-index, bloom-filter, prewhere]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Упражнения: производительность запросов

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Измерить фильтр

**Задача:** Создай таблицу событий с `ORDER BY (tenant, id)` и сравни объём чтения для фильтра по `tenant` и по `id`.

**Ожидаемый результат:**

```text
┌─tenant_is_cheap─┐
│               1 │
└─────────────────┘
┌─id_reads_everything─┐
│                   1 │
└─────────────────────┘
```

<details><summary>Подсказка</summary>

`EXPLAIN ESTIMATE` и `sum(rows)`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE ev (tenant UInt32, id UInt64) ENGINE = MergeTree ORDER BY (tenant, id);
INSERT INTO ev SELECT number % 1000, number FROM numbers(1000000);

SELECT sum(rows) < 20000 AS tenant_is_cheap
FROM (EXPLAIN ESTIMATE SELECT sum(id) FROM ev WHERE tenant = 7);

SELECT sum(rows) = 1000000 AS id_reads_everything
FROM (EXPLAIN ESTIMATE SELECT sum(tenant) FROM ev WHERE id = 7);
```

```text
┌─tenant_is_cheap─┐
│               1 │
└─────────────────┘
┌─id_reads_everything─┐
│                   1 │
└─────────────────────┘
```

Вторая колонка ключа помогает слабо, когда у первой много значений.

</details>

## 2. 🟡 Индекс для редких ошибок

**Задача:** Добавь индекс, чтобы поиск редких ошибок, случившихся за короткий период, читал меньше 5% строк.

**Ожидаемый результат:**

```text
┌─reads_under_5_percent─┐
│                     1 │
└───────────────────────┘
```

<details><summary>Подсказка</summary>

`set` или `minmax` по коду, затем `MATERIALIZE INDEX`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE app (id UInt64, code UInt16) ENGINE = MergeTree ORDER BY id;
INSERT INTO app SELECT number, if(number BETWEEN 700000 AND 700200, 503, 200) FROM numbers(1000000);

ALTER TABLE app ADD INDEX code_set code TYPE set(10) GRANULARITY 1;
ALTER TABLE app MATERIALIZE INDEX code_set SETTINGS mutations_sync = 2;

SELECT sum(rows) < 50000 AS reads_under_5_percent
FROM (EXPLAIN ESTIMATE SELECT sum(id) FROM app WHERE code = 503);
```

```text
┌─reads_under_5_percent─┐
│                     1 │
└───────────────────────┘
```

Индекс сработал, потому что ошибки идут подряд по ключу сортировки.

</details>

## 3. 🔴 Дешёвый подсчёт уникальных

**Задача:** Сравни память точного и приближённого подсчёта уникальных значений.

**Ожидаемый результат:**

```text
┌─exact_needs_10x_more─┐
│                    1 │
└──────────────────────┘
```

<details><summary>Подсказка</summary>

`uniqExact` против `uniq`, `memory_usage` из `query_log`.

</details>

<details><summary>Решение</summary>

```sql
SELECT uniqExact(number) FROM numbers(5000000) FORMAT Null SETTINGS log_comment = 'exact';
SELECT uniq(number) FROM numbers(5000000) FORMAT Null SETTINGS log_comment = 'approx';
SYSTEM FLUSH LOGS;

SELECT maxIf(memory_usage, log_comment = 'exact')
       > 10 * maxIf(memory_usage, log_comment = 'approx') AS exact_needs_10x_more
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = currentDatabase()
  AND log_comment IN ('exact', 'approx') AND event_time > now() - INTERVAL 1 MINUTE;
```

```text
┌─exact_needs_10x_more─┐
│                    1 │
└──────────────────────┘
```

`uniq` ошибается на доли процента, зато память почти не растёт с числом значений.

</details>
