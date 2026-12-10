---
title: "Продуктовая аналитика"
lang: ru
track: clickhouse
kind: recipe
doc: overview
slug: product-analytics
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse, product-analytics, funnel, retention, dau]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# Продуктовая аналитика

🌐 **Русский** · [English](overview.en.md)

> События пользователей в ClickHouse: активные пользователи, воронки, удержание по когортам, сессии и сводки для дашбордов.

## Коротко

Продуктовая аналитика отвечает на вопросы «сколько людей пользуются продуктом», «где они отваливаются» и «возвращаются ли они». Всё это считается по таблице событий «кто, что, когда». В ClickHouse для этого есть специальные агрегатные функции: `windowFunnel` для воронок, `retention` для удержания, `sequenceMatch` для последовательностей, приближённые `uniq` для уникальных пользователей. Рецепт строит решение от таблицы событий до когорт, сессий и сводных таблиц. Все запросы выполнены на ClickHouse 26.8.

## Ключевые идеи

- События и пользователи — разные метрики: `count()` против `uniqExact(user_id)`.
- Воронка — `windowFunnel` по пользователю, без `JOIN`.
- Удержание считается по когорте; первое условие `retention` задаёт когорту целиком.
- Уникальные не складываются: WAU ≠ сумма DAU; сводные таблицы хранят состояния `uniqState`.
- Сессии вычисляют оконными функциями по паузе между событиями.
- На больших объёмах — приближённые `uniq`/`uniqCombined`.

## Минимальный пример

```sql
CREATE TABLE events (ts DateTime, user_id UInt32, event LowCardinality(String))
ENGINE = MergeTree ORDER BY (event, ts);

INSERT INTO events VALUES
    ('2026-12-01 10:00:00', 1, 'view_item'), ('2026-12-01 10:01:00', 1, 'add_to_cart'), ('2026-12-01 10:03:00', 1, 'purchase'),
    ('2026-12-01 11:00:00', 2, 'view_item'), ('2026-12-01 11:02:00', 2, 'add_to_cart'),
    ('2026-12-01 12:00:00', 3, 'view_item');

SELECT
    countIf(level >= 1) AS viewed,
    countIf(level >= 2) AS carted,
    countIf(level >= 3) AS purchased
FROM
(
    SELECT user_id, windowFunnel(3600)(ts, event = 'view_item', event = 'add_to_cart', event = 'purchase') AS level
    FROM events
    GROUP BY user_id
);
```

```text
┌─viewed─┬─carted─┬─purchased─┐
│      3 │      2 │         1 │
└────────┴────────┴───────────┘
```

## Когда использовать и когда нет

| Нужно | Чем решать |
|---|---|
| Свои метрики по сырым событиям, большие объёмы, связь с другими данными | ClickHouse |
| Готовые отчёты без разработки | PostHog, Amplitude, Mixpanel |
| Транзакционные данные заказов и пользователей | OLTP-база (например, [PostgreSQL](../../../postgresql/overview.ru.md)) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | таблица событий, DAU, воронка, удержание, конверсия и выручка |
| [2. Продвинутая теория](advanced.ru.md) | когорты, сессии, приближённые уникальные, сводная таблица, последовательности, разрезы воронки |
| [3. Экспертная теория](expert.ru.md) | справочник функций, внутреннее устройство, подвохи, альтернативы, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | [квиз](quiz.ru.md) и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn clickhouse product-analytics level 5` |
| 6. Тесты | пока не создан — `/learn clickhouse product-analytics level 6` |

## Связанные материалы

- [04 · Запросы и агрегации](../../modules/04-queries-and-aggregations/overview.ru.md); [06 · Материализованные представления и проекции](../../modules/06-materialized-views-and-projections/overview.ru.md); [07 · JOIN и словари](../../modules/07-joins-and-dictionaries/overview.ru.md).
- Рядом: [аналитика логов](../log-analytics/overview.ru.md); [clickhouse-connect](../../libraries/clickhouse-connect/overview.ru.md) — отчёты в pandas.
