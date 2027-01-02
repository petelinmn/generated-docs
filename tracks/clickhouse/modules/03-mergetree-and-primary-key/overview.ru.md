---
title: "MergeTree и первичный ключ"
lang: ru
track: clickhouse
kind: module
doc: overview
slug: 03-mergetree-and-primary-key
part: 1
levels: [1, 2, 3, 4]
tags: [clickhouse, mergetree, primary-key, sparse-index, partitioning, lsm-tree]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2027-01-02
---

# MergeTree и первичный ключ

🌐 **Русский** · [English](overview.en.md)

## Коротко

`MergeTree` — основной движок ClickHouse. Каждая вставка создаёт неизменяемую часть, строки в которой отсортированы по ключу `ORDER BY`; фоновые слияния объединяют части. Первичный индекс разреженный: в нём не каждая строка, а начало каждой гранулы из 8192 строк, поэтому он мал и помогает пропускать диапазоны. Выбор ключа определяет скорость запросов сильнее почти всего остального.

## Ключевые идеи

- Данные лежат частями; части неизменяемы и сливаются в фоне.
- Единица чтения — гранула, по умолчанию 8192 строки.
- Фильтр по префиксу ключа пропускает почти всё лишнее.
- В ключ ставят колонки из частых фильтров, от менее разнообразных к более разнообразным.
- Партиции нужны для управления данными, а не для ускорения всего подряд.

## Минимальный пример

```sql
CREATE TABLE by_site (site String, user_id UInt32, v UInt32)
ENGINE = MergeTree ORDER BY (site, user_id);

CREATE TABLE by_user (site String, user_id UInt32, v UInt32)
ENGINE = MergeTree ORDER BY (user_id, site);

INSERT INTO by_site
SELECT ['shop', 'blog', 'docs', 'news'][number % 4 + 1], intDiv(number, 4) % 50000, 1
FROM numbers(1000000);
INSERT INTO by_user SELECT * FROM by_site;

OPTIMIZE TABLE by_site FINAL;
OPTIMIZE TABLE by_user FINAL;

SELECT table, parts, rows, marks
FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM by_site WHERE site = 'shop' AND user_id = 7);
```

```text
┌─table───┬─parts─┬─rows─┬─marks─┐
│ by_site │     1 │ 8192 │     1 │
└─────────┴───────┴──────┴───────┘
```

## Когда применять, а когда нет

- ✅ Проектировать ключ от запросов: что фильтруют чаще всего.
- ✅ Партиционировать по месяцу, если данные удаляют или архивируют по времени.
- ❌ Ставить в начало ключа уникальный идентификатор, по которому не ищут.
- ❌ Партиционировать по пользователю или по часу.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | части, `ORDER BY`, гранулы, `EXPLAIN` |
| [2. Продвинутая теория](advanced.ru.md) | порядок колонок в ключе, партиции, слияния, много частей |
| [3. Экспертная теория](expert.ru.md) | файлы и метки, настройки, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn clickhouse 03-mergetree-and-primary-key level 5` |
| 6. Тесты | ещё не создан — `/learn clickhouse 03-mergetree-and-primary-key level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [основы ClickHouse](../01-clickhouse-basics/overview.ru.md), [типы данных](../02-data-types-and-schema/overview.ru.md)
- Дальше: [04 · Запросы и агрегации](../04-queries-and-aggregations/overview.ru.md)
- [Индексы PostgreSQL](../../../postgresql/modules/05-indexes/overview.ru.md) — плотный B-дерево против разреженного индекса
- [Двоичный поиск](../../../algorithms/modules/04-recursion-and-binary-search/overview.ru.md) — так ищут по меткам
- [Рецепт: аналитика логов в ClickHouse](../../recipes/log-analytics/overview.ru.md)
