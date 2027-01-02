---
title: "Материализованные представления и проекции"
lang: ru
track: clickhouse
kind: module
doc: overview
slug: 06-materialized-views-and-projections
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse, materialized-view, projections, aggregatingmergetree, pre-aggregation, backfill]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# Материализованные представления и проекции

🌐 **Русский** · [English](overview.en.md)

## Коротко

Чтобы отчёты не пересчитывали миллиарды строк каждый раз, ClickHouse предлагает два инструмента. **Материализованное представление** — это триггер на вставку: оно преобразует каждый новый блок и пишет результат в другую таблицу. **Проекция** — скрытая копия данных внутри самой таблицы с другим порядком или предагрегацией, которую оптимизатор выбирает сам. Модуль показывает, как их строить и где они расходятся с ожиданиями из PostgreSQL.

## Ключевые идеи

- Инкрементальное представление видит только вставляемый блок, а не всю таблицу.
- Результат хранится в обычной таблице, часто `AggregatingMergeTree`.
- Удаления и изменения источника в представление не попадают.
- Обновляемое по расписанию представление пересчитывает запрос целиком.
- Проекция прозрачна для запросов, но занимает место и дорожает при вставке.

## Минимальный пример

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

INSERT INTO hits VALUES
    ('2026-12-08 10:00:00', 'shop', 1), ('2026-12-08 11:00:00', 'shop', 2);
INSERT INTO hits VALUES
    ('2026-12-08 12:00:00', 'shop', 1), ('2026-12-08 12:30:00', 'blog', 3);

SELECT site, day, sum(views) AS views, uniqMerge(users) AS users
FROM daily
GROUP BY site, day
ORDER BY site;
```

```text
┌─site─┬────────day─┬─views─┬─users─┐
│ blog │ 2026-12-08 │     1 │     1 │
│ shop │ 2026-12-08 │     3 │     2 │
└──────┴────────────┴───────┴───────┘
```

## Когда применять, а когда нет

- ✅ Частые отчёты по предсказуемым разрезам — предагрегация представлением.
- ✅ Второй порядок поиска по тем же строкам — проекция.
- ❌ Представление с соединением как «всегда актуальная витрина».
- ❌ Десятки представлений на одной горячей таблице: каждое замедляет вставку.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | что такое представление, таблица-приёмник, суммирование |
| [2. Продвинутая теория](advanced.ru.md) | состояния агрегатов, заполнение истории, обновляемые представления, проекции |
| [3. Экспертная теория](expert.ru.md) | внутреннее устройство, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn clickhouse 06-materialized-views-and-projections level 5` |
| 6. Тесты | ещё не создан — `/learn clickhouse 06-materialized-views-and-projections level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [запросы и агрегации](../04-queries-and-aggregations/overview.ru.md), [загрузка данных](../05-inserting-data/overview.ru.md)
- Дальше: [07 · Соединения и словари](../07-joins-and-dictionaries/overview.ru.md)
- [Представления в PostgreSQL](../../../postgresql/modules/07-views-functions/overview.ru.md) — обновление по команде
- [Event sourcing и CQRS](../../../system-design/modules/13-event-sourcing-and-cqrs/overview.ru.md) — модели чтения из потока событий
- [Рецепт: аналитика логов в ClickHouse](../../recipes/log-analytics/overview.ru.md)
- [Рецепт: продуктовая аналитика в ClickHouse](../../recipes/product-analytics/overview.ru.md)
