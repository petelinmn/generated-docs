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
updated: 2026-12-08
---

# Материализованные представления и проекции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [MergeTree](../03-mergetree-and-primary-key/basics.ru.md), [агрегации](../04-queries-and-aggregations/basics.ru.md) · **Время:** ~1 ч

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

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [MergeTree и первичный ключ](../03-mergetree-and-primary-key/basics.ru.md)

## Источники

- [ClickHouse: Incremental materialized views](https://clickhouse.com/docs/materialized-view/incremental-materialized-view)
- [ClickHouse: CREATE VIEW](https://clickhouse.com/docs/sql-reference/statements/create/view)
