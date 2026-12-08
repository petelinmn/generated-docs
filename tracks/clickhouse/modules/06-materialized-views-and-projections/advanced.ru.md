---
title: "Материализованные представления и проекции: продвинутая теория"
lang: ru
track: clickhouse
kind: module
doc: advanced
slug: 06-materialized-views-and-projections
part: 2
tags: [clickhouse, materialized-view, projections, aggregatingmergetree, pre-aggregation, backfill]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Материализованные представления и проекции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Состояния агрегатов

Суммы можно складывать, а средние и число уникальных — нет. Для них в приёмнике хранят **состояния**: пишут функциями `…State`, читают `…Merge`. Для простых функций (`sum`, `max`) есть `SimpleAggregateFunction`, хранящий само значение.

```sql
CREATE TABLE hits (ts DateTime('UTC'), site LowCardinality(String), user_id UInt32)
ENGINE = MergeTree ORDER BY (site, ts);

CREATE TABLE daily
(
    day   Date,
    site  LowCardinality(String),
    views SimpleAggregateFunction(sum, UInt64),
    users AggregateFunction(uniq, UInt32)
)
ENGINE = AggregatingMergeTree ORDER BY (site, day);

CREATE MATERIALIZED VIEW daily_mv TO daily AS
SELECT toDate(ts) AS day, site, count() AS views, uniqState(user_id) AS users
FROM hits
GROUP BY day, site;

INSERT INTO hits
SELECT toDateTime('2026-12-01 00:00:00', 'UTC') + number * 10,
       ['shop', 'blog'][number % 2 + 1],
       number % 500
FROM numbers(20000);

SELECT site, sum(views) AS views, uniqMerge(users) AS users
FROM daily
GROUP BY site
ORDER BY site;
```

```text
┌─site─┬─views─┬─users─┐
│ blog │ 10000 │   250 │
│ shop │ 10000 │   250 │
└──────┴───────┴───────┘
```

Результат совпадает с расчётом по исходным строкам, а читается намного меньше:

```sql
SELECT site, count() AS views, uniq(user_id) AS users
FROM hits
GROUP BY site
ORDER BY site;

SELECT table, sum(rows) AS rows
FROM system.parts
WHERE database = currentDatabase() AND active AND table IN ('hits', 'daily')
GROUP BY table
ORDER BY table;
```

```text
┌─site─┬─views─┬─users─┐
│ blog │ 10000 │   250 │
│ shop │ 10000 │   250 │
└──────┴───────┴───────┘
┌─table─┬──rows─┐
│ daily │     6 │
│ hits  │ 20000 │
└───────┴───────┘
```

## Заполнение истории

Надёжный порядок: выбрать границу в будущем, создать представление с условием `WHERE ts >= граница`, дождаться её и долить старые данные запросом `INSERT INTO приёмник SELECT … WHERE ts < граница`. Так ни одна строка не посчитается дважды и не потеряется.

```sql
CREATE TABLE log (ts DateTime('UTC'), v UInt32) ENGINE = MergeTree ORDER BY ts;
INSERT INTO log VALUES ('2026-12-01 10:00:00', 1), ('2026-12-02 10:00:00', 2);

CREATE TABLE log_total (day Date, total UInt64) ENGINE = SummingMergeTree ORDER BY day;

CREATE MATERIALIZED VIEW log_mv TO log_total AS
SELECT toDate(ts) AS day, sum(v) AS total
FROM log
WHERE ts >= '2026-12-08 00:00:00'
GROUP BY day;

INSERT INTO log VALUES ('2026-12-08 09:00:00', 10);

INSERT INTO log_total
SELECT toDate(ts) AS day, sum(v) AS total
FROM log
WHERE ts < '2026-12-08 00:00:00'
GROUP BY day;

SELECT day, sum(total) AS total FROM log_total GROUP BY day ORDER BY day;
```

```text
┌────────day─┬─total─┐
│ 2026-12-01 │     1 │
│ 2026-12-02 │     2 │
│ 2026-12-08 │    10 │
└────────────┴───────┘
```

Модификатор `POPULATE` обрабатывает старые строки при создании, но документация его не рекомендует: строки, вставленные в это время, могут потеряться.

## Обновляемые представления

`REFRESH EVERY …` или `AFTER …` выполняет запрос целиком по расписанию и подменяет результат. Это подходит для соединений и сложных расчётов, где свежесть в минуты или часы достаточна. С `APPEND` результат дописывается, а не заменяет прежний.

```sql
CREATE TABLE items (id UInt32) ENGINE = MergeTree ORDER BY id;
INSERT INTO items VALUES (1), (2);

CREATE MATERIALIZED VIEW item_count
REFRESH EVERY 1 HOUR
ENGINE = MergeTree ORDER BY c
AS SELECT count() AS c FROM items;

SYSTEM WAIT VIEW item_count;
SELECT c AS after_creation FROM item_count;

INSERT INTO items VALUES (3);
SELECT c AS before_refresh FROM item_count;

SYSTEM REFRESH VIEW item_count;
SYSTEM WAIT VIEW item_count;
SELECT c AS after_refresh FROM item_count;
```

```text
┌─after_creation─┐
│              2 │
└────────────────┘
┌─before_refresh─┐
│              2 │
└────────────────┘
┌─after_refresh─┐
│             3 │
└───────────────┘
```

Состояние и ошибки обновлений — в `system.view_refreshes`.

## Проекции

Проекция хранится внутри частей таблицы и поддерживается автоматически. Бывает двух видов: с другим `ORDER BY` (ускоряет фильтры) и с `GROUP BY` (хранит предагрегат). Запрос пишется к самой таблице.

```sql
CREATE TABLE visits (id UInt32, city LowCardinality(String), ms UInt32)
ENGINE = MergeTree ORDER BY id;

INSERT INTO visits
SELECT number, ['a', 'b', 'c', 'd'][number % 4 + 1], number FROM numbers(1000000);

ALTER TABLE visits ADD PROJECTION by_ms (SELECT * ORDER BY ms);
ALTER TABLE visits MATERIALIZE PROJECTION by_ms SETTINGS mutations_sync = 2;

SELECT * FROM (EXPLAIN indexes = 1 SELECT id FROM visits WHERE ms = 500000)
FORMAT TSVRaw;
```

```text
Output: id

ReadFromMergeTree (by_ms)
   Read type: Default
   Parts: 1 | Granules: 1
   Output: ms, id
   Prewhere filter
   Prewhere filter column:  ms = 500000
   Indexes:
     PrimaryKey
       Keys:
         ms
       Condition: (ms in [500000, 500000])
       Parts: 1/1
       Granules: 1/122
       Search Algorithm: binary search
     Ranges: 1
```

`ADD PROJECTION` действует на новые части; для имеющихся нужен `MATERIALIZE PROJECTION`. Агрегирующая проекция:

```sql
ALTER TABLE visits ADD PROJECTION by_city (SELECT city, sum(ms) GROUP BY city);
ALTER TABLE visits MATERIALIZE PROJECTION by_city SETTINGS mutations_sync = 2;

SELECT name, sum(rows) AS rows
FROM system.projection_parts
WHERE database = currentDatabase() AND table = 'visits' AND active
GROUP BY name
ORDER BY name;
```

```text
┌─name────┬────rows─┐
│ by_city │       4 │
│ by_ms   │ 1000000 │
└─────────┴─────────┘
```

Проекция с полной пересортировкой почти удваивает объём таблицы; агрегирующая здесь — четыре строки.

## Лучшие практики

- Всегда использовать `TO` с явной таблицей-приёмником.
- `ORDER BY` приёмника — ровно измерения группировки.
- Читать приёмник с агрегацией.
- Заполнять историю с явной границей.
- Проверять `EXPLAIN`, что проекция действительно используется.

## Частые ошибки

- Считать уникальных в приёмнике суммой готовых чисел.
- Ожидать, что удаление в источнике исправит агрегат.
- Забыть `MATERIALIZE PROJECTION` и не увидеть эффекта.
- Перенести привычку `REFRESH MATERIALIZED VIEW` на инкрементальные представления.

## Сравнение с другими треками

| | Инкрементальное представление | Обновляемое представление | Проекция | PostgreSQL matview |
|---|---|---|---|---|
| Когда считается | при вставке | по расписанию | при вставке и слиянии | по `REFRESH` |
| Видит | новый блок | всю таблицу | свою часть | всю таблицу |
| Запрос к | приёмнику | представлению | исходной таблице | представлению |

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Представления в PostgreSQL](../../../postgresql/modules/07-views-functions/advanced.ru.md)

## Источники

- [ClickHouse: Incremental materialized views](https://clickhouse.com/docs/materialized-view/incremental-materialized-view)
- [ClickHouse: Refreshable materialized views](https://clickhouse.com/docs/materialized-view/refreshable-materialized-view)
- [ClickHouse: AggregatingMergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/aggregatingmergetree)
- [ClickHouse: Backfilling data](https://clickhouse.com/docs/data-modeling/backfilling)
- [ClickHouse: Projections](https://clickhouse.com/docs/data-modeling/projections)
