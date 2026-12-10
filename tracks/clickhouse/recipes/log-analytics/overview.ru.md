---
title: "Аналитика логов"
lang: ru
track: clickhouse
kind: recipe
doc: overview
slug: log-analytics
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse, log-analytics, mergetree, ttl, observability]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# Аналитика логов

🌐 **Русский** · [English](overview.en.md)

> Хранение и анализ логов приложений в ClickHouse: схема, загрузка, графики ошибок, поиск по тексту, сводки для дашбордов и сроки хранения.

## Коротко

Логи — поток событий, который только дописывают, агрегируют по времени и удаляют целыми днями. ClickHouse подходит для этого хорошо: колоночное хранение сжимает логи в 10–20 раз, а агрегаты по миллиардам строк считаются за секунды. Рецепт строит решение от минимальной таблицы до схемы для продакшена с кодеками, полнотекстовым индексом, `JSON`-контекстом, материализованными сводками и TTL. Все запросы выполнены на ClickHouse 26.8.

## Ключевые идеи

- Ключ сортировки — поля фильтров, затем время: `(service, level, ts)`.
- Партиция на день; старое удаляют `TTL` или `DROP PARTITION`, а не `DELETE`.
- Перцентили времени ответа полезнее среднего.
- Поиск слов — индекс `text` и `hasToken`.
- Дашборды читают сводную таблицу, а не сырые логи.
- Вставки — пакетами; асинхронные вставки страхуют от мелких пакетов.

## Минимальный пример

```sql
CREATE TABLE logs (ts DateTime, service LowCardinality(String), status UInt16)
ENGINE = MergeTree PARTITION BY toDate(ts) ORDER BY (service, ts);

INSERT INTO logs
SELECT toDateTime('2026-12-07 10:00:00') + number, 'orders',
       if(number BETWEEN 1800 AND 2399 AND number % 12 = 0, 500, 200)
FROM numbers(3600);

SELECT toStartOfInterval(ts, INTERVAL 20 MINUTE) AS t, count() AS total, countIf(status >= 500) AS errors
FROM logs
WHERE service = 'orders'
GROUP BY t
ORDER BY t;
```

```text
┌───────────────────t─┬─total─┬─errors─┐
│ 2026-12-07 10:00:00 │  1200 │      0 │
│ 2026-12-07 10:20:00 │  1200 │     50 │
│ 2026-12-07 10:40:00 │  1200 │      0 │
└─────────────────────┴───────┴────────┘
```

## Когда использовать и когда нет

| Нужно | Чем решать |
|---|---|
| Графики ошибок и задержек, аналитика по логам, долгое хранение | ClickHouse |
| Полнотекстовый поиск с релевантностью | [OpenSearch](../../../opensearch/recipes/log-analytics/overview.ru.md) |
| Дешёвое хранение с поиском по меткам | Grafana Loki |
| Числовые метрики и алерты | Prometheus и подобные |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | таблица, загрузка, ошибки по времени, перцентили, поиск, хранение |
| [2. Продвинутая теория](advanced.ru.md) | кодеки, индекс `text`, `JSON`-контекст, сводная таблица, сроки хранения по уровню, приём данных |
| [3. Экспертная теория](expert.ru.md) | справочник решений, как запрос находит строки, подвохи, оценка объёмов, альтернативы, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | [квиз](quiz.ru.md) и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn clickhouse log-analytics level 5` |
| 6. Тесты | пока не создан — `/learn clickhouse log-analytics level 6` |

## Связанные материалы

- [03 · MergeTree и первичный ключ](../../modules/03-mergetree-and-primary-key/overview.ru.md); [06 · Материализованные представления и проекции](../../modules/06-materialized-views-and-projections/overview.ru.md); [09 · Партиционирование, TTL и хранение](../../modules/09-partitioning-ttl-and-storage/overview.ru.md); [10 · Производительность запросов](../../modules/10-query-performance/overview.ru.md).
- Рядом: [продуктовая аналитика](../product-analytics/overview.ru.md); [clickhouse-client](../../tools/clickhouse-client/overview.ru.md).
- Тот же рецепт в OpenSearch: [аналитика логов](../../../opensearch/recipes/log-analytics/overview.ru.md).
