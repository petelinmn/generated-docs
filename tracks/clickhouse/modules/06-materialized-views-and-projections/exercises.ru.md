---
title: "Упражнения: материализованные представления и проекции"
lang: ru
track: clickhouse
kind: module
doc: exercises
slug: 06-materialized-views-and-projections
part: 2
tags: [clickhouse, materialized-view, projections, aggregatingmergetree, pre-aggregation, backfill]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Упражнения: материализованные представления и проекции

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Счётчик ошибок

**Задача:** Есть таблица `logs (ts DateTime, level String)`. Построй представление, которое ведёт число ошибок по дням, и проверь на двух вставках.

**Ожидаемый результат:**

```text
┌────────day─┬─errors─┐
│ 2026-12-08 │      2 │
│ 2026-12-09 │      1 │
└────────────┴────────┘
```

<details><summary>Подсказка</summary>

`WHERE level = 'error'` внутри представления и `SummingMergeTree` в приёмнике.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE logs (ts DateTime('UTC'), level LowCardinality(String))
ENGINE = MergeTree ORDER BY ts;
CREATE TABLE errors (day Date, n UInt64) ENGINE = SummingMergeTree ORDER BY day;
CREATE MATERIALIZED VIEW errors_mv TO errors AS
SELECT toDate(ts) AS day, count() AS n FROM logs WHERE level = 'error' GROUP BY day;

INSERT INTO logs VALUES ('2026-12-08 10:00:00', 'error'), ('2026-12-08 10:01:00', 'info');
INSERT INTO logs VALUES ('2026-12-08 11:00:00', 'error'), ('2026-12-09 09:00:00', 'error');

SELECT day, sum(n) AS errors FROM errors GROUP BY day ORDER BY day;
```

```text
┌────────day─┬─errors─┐
│ 2026-12-08 │      2 │
│ 2026-12-09 │      1 │
└────────────┴────────┘
```

Фильтр в представлении уменьшает приёмник: информационные строки в него не попадают.

</details>

## 2. 🟡 Среднее без искажений

**Задача:** Построй предагрегат среднего времени ответа по сайтам так, чтобы он оставался верным при вставках разного размера.

**Ожидаемый результат:**

```text
┌─site─┬─average─┐
│ shop │    32.5 │
└──────┴─────────┘
```

<details><summary>Подсказка</summary>

`AggregateFunction(avg, UInt32)`, `avgState` при записи и `avgMerge` при чтении.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE requests (site String, ms UInt32) ENGINE = MergeTree ORDER BY site;
CREATE TABLE latency (site String, ms AggregateFunction(avg, UInt32))
ENGINE = AggregatingMergeTree ORDER BY site;
CREATE MATERIALIZED VIEW latency_mv TO latency AS
SELECT site, avgState(ms) AS ms FROM requests GROUP BY site;

INSERT INTO requests VALUES ('shop', 100);
INSERT INTO requests VALUES ('shop', 10), ('shop', 10), ('shop', 10);

SELECT site, avgMerge(ms) AS average FROM latency GROUP BY site;
```

```text
┌─site─┬─average─┐
│ shop │    32.5 │
└──────┴─────────┘
```

Верное среднее 32.5. Усреднение средних двух вставок дало бы 55.

</details>

## 3. 🔴 Проекция для фильтра

**Задача:** Таблица событий отсортирована по `id`, а ищут по `user_id`. Добавь проекцию и убедись по `EXPLAIN ESTIMATE`, что поиск пользователя читает меньше десятой части строк.

**Ожидаемый результат:**

```text
┌─reads_less_than_a_tenth─┐
│                       1 │
└─────────────────────────┘
```

<details><summary>Подсказка</summary>

Не забудь `MATERIALIZE PROJECTION … SETTINGS mutations_sync = 2`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE ev (id UInt64, user_id UInt32) ENGINE = MergeTree ORDER BY id;
INSERT INTO ev SELECT number, cityHash64(number) % 10000 FROM numbers(1000000);

ALTER TABLE ev ADD PROJECTION by_user (SELECT * ORDER BY user_id);
ALTER TABLE ev MATERIALIZE PROJECTION by_user SETTINGS mutations_sync = 2;

SELECT sum(rows) < 100000 AS reads_less_than_a_tenth
FROM (EXPLAIN ESTIMATE SELECT count(id) FROM ev WHERE user_id = 42);
```

```text
┌─reads_less_than_a_tenth─┐
│                       1 │
└─────────────────────────┘
```

Без проекции запрос прочитал бы весь миллион: `user_id` не входит в ключ таблицы.

</details>
