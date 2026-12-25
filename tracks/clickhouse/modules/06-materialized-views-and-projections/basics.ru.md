---
title: "Материализованные представления и проекции: базовая теория"
lang: ru
track: clickhouse
kind: module
doc: basics
slug: 06-materialized-views-and-projections
part: 2
tags: [clickhouse, materialized-view, projections, aggregatingmergetree, pre-aggregation, backfill]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-24
---

# Материализованные представления и проекции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [MergeTree](../03-mergetree-and-primary-key/basics.ru.md), [агрегации](../04-queries-and-aggregations/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Отчёты из [модуля 04](../04-queries-and-aggregations/basics.ru.md) читают все строки таблицы, а [модуль 03](../03-mergetree-and-primary-key/basics.ru.md) показал, что быстро ищется только по началу ключа. Модуль объясняет два способа сделать частый запрос быстрым заранее. К концу модуля читатель умеет:

- создавать материализованное представление с целевой таблицей и читать его с агрегацией;
- хранить промежуточные состояния агрегатов (`AggregateFunction`);
- добавлять проекцию с другим порядком и проверять, что она работает.

## Модель: работа при вставке вместо работы при запросе

**Материализованное представление** (materialized view) в ClickHouse — не снимок, а **триггер на вставку**: при каждой вставке блока в источник запрос выполняется над этим блоком, и результат дописывается в **целевую таблицу**. Аналогия — касса, которая в конце каждой продажи сразу увеличивает дневной итог, а не пересчитывает все чеки вечером. **Проекция** (projection) — скрытая копия части таблицы с другим порядком или агрегатами внутри той же таблицы: оптимизатор сам выбирает её, если запрос подходит. Обычное представление `CREATE VIEW` ничего не хранит: это сохранённый запрос.

```mermaid
flowchart LR
  I["INSERT block"] --> S["source table events"]
  S --> V["materialized view query over the block"]
  V --> T["target table daily_users"]
  S --> P["projection by_user (other order)"]
```

## Подготовка

Нужен сервер ClickHouse 26.8 и `clickhouse-client` из [обзора трека](../../overview.ru.md). Примеры выполняются в отдельной базе, блоки одного документа идут по порядку и используют ранее созданные таблицы.

## Триггер на вставку

Инкрементальное материализованное представление состоит из запроса и таблицы-приёмника (`TO`). Каждый раз, когда в источник вставляется блок, запрос выполняется **над этим блоком**, а результат добавляется в приёмник.

```sql
CREATE TABLE orders (day Date, city String, total UInt32)
ENGINE = MergeTree ORDER BY (city, day);

INSERT INTO orders VALUES ('2026-12-01', 'Oslo', 100);

CREATE TABLE revenue (city String, day Date, total UInt64)
ENGINE = SummingMergeTree ORDER BY (city, day);

CREATE MATERIALIZED VIEW revenue_mv TO revenue AS
SELECT city, day, sum(total) AS total
FROM orders
GROUP BY city, day;

INSERT INTO orders VALUES ('2026-12-01', 'Oslo', 10), ('2026-12-01', 'Oslo', 15);
INSERT INTO orders VALUES ('2026-12-01', 'Oslo', 5);

SELECT * FROM revenue ORDER BY total;
```

```text
┌─city─┬────────day─┬─total─┐
│ Oslo │ 2026-12-01 │     5 │
│ Oslo │ 2026-12-01 │    25 │
└──────┴────────────┴───────┘
```

Здесь две особенности. Строки, вставленные **до** создания представления (100), в приёмник не попали. И в приёмнике две строки на один ключ: `SummingMergeTree` складывает их только при слиянии. Поэтому читать приёмник нужно с агрегацией:

```sql
SELECT city, day, sum(total) AS total
FROM revenue
GROUP BY city, day
ORDER BY city;
```

```text
┌─city─┬────────day─┬─total─┐
│ Oslo │ 2026-12-01 │    30 │
└──────┴────────────┴───────┘
```

## Колонки сопоставляются по имени

В отличие от `INSERT SELECT`, представление раскладывает результат по колонкам приёмника **по именам**. Если имя результата не найдено в приёмнике, ClickHouse 26.8 отказывается создавать представление.

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_src (k UInt8, v UInt32) ENGINE = MergeTree ORDER BY k")
client.command("CREATE OR REPLACE TABLE demo_dst (k UInt8, total UInt64) ENGINE = MergeTree ORDER BY k")
client.command("DROP VIEW IF EXISTS demo_bad_mv")
try:
    client.command("CREATE MATERIALIZED VIEW demo_bad_mv TO demo_dst AS "
                   "SELECT k, sum(v) AS s FROM demo_src GROUP BY k")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
THERE_IS_NO_COLUMN
```

## Обычное представление — другое дело

`CREATE VIEW` (без `MATERIALIZED`) ничего не хранит: это сохранённый запрос, который выполняется при каждом обращении.

```sql
CREATE VIEW big_orders AS SELECT * FROM orders WHERE total >= 15;
SELECT count() AS rows, sum(total) AS total FROM big_orders;
```

```text
┌─rows─┬─total─┐
│    2 │   115 │
└──────┴───────┘
```

## Ошибки новичка

- Ждать, что представление само обработает уже имеющиеся строки.
- Читать `SummingMergeTree` без `sum` и `GROUP BY`.
- Не включить в `ORDER BY` приёмника все измерения: слияние «схлопнет» разные группы.
- Создавать представление без `TO` и потом искать, где данные.

## Сценарий: два способа ускорить отчёт

В таблицу `events` вставляется миллион просмотров. Материализованное представление копит дневную статистику (`uniqState`, `count`) в таблице `daily_users`, а проекция `by_user` хранит копию таблицы в другом порядке для поиска по `user_id`. Сравнивается число прочитанных строк по `system.query_log`.

```sql
CREATE TABLE events (ts DateTime, page LowCardinality(String), user_id UInt32) ENGINE = MergeTree ORDER BY (page, ts);

CREATE TABLE daily_users (day Date, page LowCardinality(String), users AggregateFunction(uniq, UInt32), views SimpleAggregateFunction(sum, UInt64))
ENGINE = AggregatingMergeTree ORDER BY (page, day);

CREATE MATERIALIZED VIEW daily_users_mv TO daily_users AS
SELECT toDate(ts) AS day, page, uniqState(user_id) AS users, count() AS views
FROM events
GROUP BY day, page;

INSERT INTO events
SELECT toDateTime('2026-12-01 00:00:00') + number % 259200, ['/home', '/price', '/docs', '/blog'][1 + number % 4], cityHash64(number) % 50000
FROM numbers(1000000);

SELECT day, page, uniqMerge(users) AS users, sum(views) AS views
FROM daily_users
GROUP BY day, page
ORDER BY day, page
LIMIT 4;

SELECT toDate(ts) AS day, page, uniq(user_id) AS users, count() AS views
FROM events
GROUP BY day, page
ORDER BY day, page
LIMIT 4
SETTINGS log_comment = 'from_source';

SELECT day, page, uniqMerge(users) AS users, sum(views) AS views
FROM daily_users
GROUP BY day, page
ORDER BY day, page
LIMIT 4
SETTINGS log_comment = 'from_view';

SYSTEM FLUSH LOGS;

SELECT log_comment AS query, read_rows
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = 'learn06' AND log_comment IN ('from_source', 'from_view')
ORDER BY read_rows DESC
LIMIT 1 BY log_comment;

SELECT count() AS rows_in_view_table FROM daily_users;

SELECT count() AS user_42_events FROM events WHERE user_id = 42 SETTINGS log_comment = 'no_projection';

ALTER TABLE events ADD PROJECTION by_user (SELECT * ORDER BY user_id);

ALTER TABLE events MATERIALIZE PROJECTION by_user SETTINGS mutations_sync = 2;

SELECT count() AS user_42_events FROM events WHERE user_id = 42 SETTINGS log_comment = 'with_projection';

SYSTEM FLUSH LOGS;

SELECT log_comment AS query, read_rows
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = 'learn06' AND log_comment IN ('no_projection', 'with_projection')
ORDER BY read_rows DESC
LIMIT 1 BY log_comment;
```

```text
CREATE TABLE events (ts DateTime, page LowCardinality(String), user_id UInt32) ENGINE = MergeTree ORDER BY (page, ts);

CREATE TABLE daily_users (day Date, page LowCardinality(String), users AggregateFunction(uniq, UInt32), views SimpleAggregateFunction(sum, UInt64))
ENGINE = AggregatingMergeTree ORDER BY (page, day);

CREATE MATERIALIZED VIEW daily_users_mv TO daily_users AS
SELECT toDate(ts) AS day, page, uniqState(user_id) AS users, count() AS views
FROM events
GROUP BY day, page;

INSERT INTO events
SELECT toDateTime('2026-12-01 00:00:00') + number % 259200, ['/home', '/price', '/docs', '/blog'][1 + number % 4], cityHash64(number) % 50000
FROM numbers(1000000);

SELECT day, page, uniqMerge(users) AS users, sum(views) AS views
FROM daily_users
GROUP BY day, page
ORDER BY day, page
LIMIT 4;
   ┌────────day─┬─page───┬─users─┬─views─┐
1. │ 2026-12-01 │ /blog  │ 41212 │ 86400 │
2. │ 2026-12-01 │ /docs  │ 40989 │ 86400 │
3. │ 2026-12-01 │ /home  │ 41115 │ 86400 │
4. │ 2026-12-01 │ /price │ 41087 │ 86400 │
   └────────────┴────────┴───────┴───────┘

SELECT toDate(ts) AS day, page, uniq(user_id) AS users, count() AS views
FROM events
GROUP BY day, page
ORDER BY day, page
LIMIT 4
SETTINGS log_comment = 'from_source';
   ┌────────day─┬─page───┬─users─┬─views─┐
1. │ 2026-12-01 │ /blog  │ 41212 │ 86400 │
2. │ 2026-12-01 │ /docs  │ 40989 │ 86400 │
3. │ 2026-12-01 │ /home  │ 41115 │ 86400 │
4. │ 2026-12-01 │ /price │ 41087 │ 86400 │
   └────────────┴────────┴───────┴───────┘

SELECT day, page, uniqMerge(users) AS users, sum(views) AS views
FROM daily_users
GROUP BY day, page
ORDER BY day, page
LIMIT 4
SETTINGS log_comment = 'from_view';
   ┌────────day─┬─page───┬─users─┬─views─┐
1. │ 2026-12-01 │ /blog  │ 41212 │ 86400 │
2. │ 2026-12-01 │ /docs  │ 40989 │ 86400 │
3. │ 2026-12-01 │ /home  │ 41115 │ 86400 │
4. │ 2026-12-01 │ /price │ 41087 │ 86400 │
   └────────────┴────────┴───────┴───────┘

SYSTEM FLUSH LOGS;

SELECT log_comment AS query, read_rows
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = 'learn06' AND log_comment IN ('from_source', 'from_view')
ORDER BY read_rows DESC
LIMIT 1 BY log_comment;
   ┌─query───────┬─read_rows─┐
1. │ from_source │   1000000 │
2. │ from_view   │        12 │
   └─────────────┴───────────┘

SELECT count() AS rows_in_view_table FROM daily_users;
   ┌─rows_in_view_table─┐
1. │                 12 │
   └────────────────────┘

SELECT count() AS user_42_events FROM events WHERE user_id = 42 SETTINGS log_comment = 'no_projection';
   ┌─user_42_events─┐
1. │             17 │
   └────────────────┘

ALTER TABLE events ADD PROJECTION by_user (SELECT * ORDER BY user_id);

ALTER TABLE events MATERIALIZE PROJECTION by_user SETTINGS mutations_sync = 2;

SELECT count() AS user_42_events FROM events WHERE user_id = 42 SETTINGS log_comment = 'with_projection';
   ┌─user_42_events─┐
1. │             17 │
   └────────────────┘

SYSTEM FLUSH LOGS;

SELECT log_comment AS query, read_rows
FROM system.query_log
WHERE type = 'QueryFinish' AND current_database = 'learn06' AND log_comment IN ('no_projection', 'with_projection')
ORDER BY read_rows DESC
LIMIT 1 BY log_comment;
   ┌─query───────────┬─read_rows─┐
1. │ no_projection   │   1000000 │
2. │ with_projection │      8192 │
   └─────────────────┴───────────┘
```

### Разбор

- Представление создано до вставки, поэтому вставка миллиона строк заполнила `daily_users`: в ней всего 12 строк (3 дня на 4 страницы). Хранилище состояний `AggregateFunction(uniq, UInt32)` сохраняет не число, а промежуточное состояние, которое дочитывается функцией `uniqMerge`.
- Запрос к источнику и запрос к представлению вернули одинаковые числа, но первый прочитал 1 000 000 строк, а второй — 12. Расчёт сделан один раз при вставке, а не при каждом отчёте.
- Без проекции поиск `user_id = 42` в таблице с ключом `(page, ts)` прочитал весь миллион строк (17 совпадений). После `ADD PROJECTION` и `MATERIALIZE PROJECTION` тот же запрос читает 8192 строки: одну гранулу проекции, отсортированной по `user_id`.
- Цена обоих способов — место на диске и работа при вставке: представление и проекция пересчитываются на каждый вставленный блок.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| дневные и почасовые итоги из потока | материализованное представление в `SummingMergeTree`/`AggregatingMergeTree` | пересчёт сырых данных |
| поиск по столбцу вне ключа | проекция с другим `ORDER BY` | второй ключ невозможен: делают проекцию или пропускающий индекс |
| данные, которые часто пересчитывают целиком | обычное представление или запрос | материализованное: его не пересчитать |
| итоги уже существующих данных | заполнение вручную `INSERT … SELECT` | ждать, пока представление «догонит» |
| редкий запрос | сразу сырые данные | материализованное представление: лишняя работа при каждой вставке |

Сравнение с аналогами: В [PostgreSQL](../../../postgresql/overview.ru.md) материализованное представление — снимок, который обновляют командой `REFRESH`; в ClickHouse инкрементальное представление обновляется само на каждой вставке, но обрабатывает только новые блоки, а не пересчитывает всё. Обычный индекс PostgreSQL заменяет проекция: это копия данных, а не отдельная структура указателей. Для сложной обработки потока рядом используют [Kafka](../../../kafka/overview.ru.md) и потоковые вычисления вне базы.

## Попробуйте сами

1. Попадут ли в целевую таблицу строки, вставленные до создания представления?
2. Почему целевую таблицу `SummingMergeTree` читают с `sum` и `GROUP BY`?
3. Чем проекция отличается от материализованного представления?

<details>
<summary>Ответы</summary>

1. Нет: представление работает только на новых вставках, прежние данные заполняют вручную (раздел «Триггер на вставку»).
2. Слияние складывает строки с одним ключом не сразу, поэтому до слияния в таблице может быть несколько строк на ключ (раздел «Триггер на вставку»).
3. Проекция хранится внутри таблицы и подбирается оптимизатором автоматически; представление пишет в отдельную таблицу, к которой обращаются явно (сценарий).

</details>

## Итоги

- Инкрементальное материализованное представление — триггер на вставку блока.
- Столбцы результата сопоставляются с целевой таблицей по имени.
- Состояния агрегатов хранятся как `AggregateFunction` и дочитываются функциями `-Merge`.
- Проекция — копия данных с другим порядком, которую выбирает оптимизатор.
- Оба способа уменьшают число прочитанных строк ценой места и работы при вставке.

**Дальше:** как соединять таблицы и хранить справочники — в [модуле 07](../07-joins-and-dictionaries/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [MergeTree и первичный ключ](../03-mergetree-and-primary-key/basics.ru.md)

## Источники

- [ClickHouse: Incremental materialized views](https://clickhouse.com/docs/materialized-view/incremental-materialized-view)
- [ClickHouse: CREATE VIEW](https://clickhouse.com/docs/sql-reference/statements/create/view)
