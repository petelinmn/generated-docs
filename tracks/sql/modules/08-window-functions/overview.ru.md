---
title: "Оконные функции"
lang: ru
track: sql
kind: module
doc: overview
slug: 08-window-functions
part: 2
levels: [1, 2, 3, 4]
tags: [window-functions, over, partition-by, rank, lag, lead, frame, running-total, row-number]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Оконные функции

🌐 **Русский** · [English](overview.en.md)

## Коротко

Оконная функция считает значение по набору связанных строк (окну), не схлопывая их. Это нарастающие итоги, ранги, top-N на группу, сравнение с предыдущей строкой, скользящие средние и доли от итога — без самосоединений и коррелированных подзапросов. Главное, что нужно понимать, — разбиение (`PARTITION BY`), порядок (`ORDER BY`) и рамка окна.

## Ключевые идеи

- `OVER (...)` превращает функцию в оконную; строки не схлопываются.
- `PARTITION BY` делит на независимые группы, `ORDER BY` задаёт порядок внутри.
- `row_number`, `rank`, `dense_rank` различаются обработкой ничьих.
- `lag`/`lead` смотрят на соседние строки.
- Рамка по умолчанию с `ORDER BY` — `RANGE ... CURRENT ROW`: равные ключи считаются вместе.
- В `WHERE` оконные функции нельзя: оборачивайте в подзапрос.
- `FILTER` и `DISTINCT ON` — удобные дополнения PostgreSQL.

## Минимальный пример

```sql
SELECT day, amount, sum(amount) OVER (ORDER BY day) AS running FROM sales WHERE region = 'EU' ORDER BY day;
```

```text
    day     | amount | running
------------+--------+---------
 2026-01-01 |    100 |     100
 2026-01-02 |    200 |     300
 2026-01-03 |    200 |     500
 2026-01-04 |     50 |     550
(4 rows)
```

## Когда применять, а когда нет

- ✅ Нарастающие итоги, ранги, top-N на группу, разности с предыдущей строкой.
- ✅ Когда нужны и детали, и агрегат в одной строке.
- ❌ Когда достаточно `GROUP BY`: окно дороже.
- ❌ Для фильтра «первая строка группы» на огромных таблицах без индекса под сортировку.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | `OVER`, `PARTITION BY`, ранги, `lag`/`lead`, нарастающий итог |
| [2. Продвинутая](advanced.ru.md) | рамки `ROWS`/`RANGE`/`GROUPS`, `last_value`, скользящие окна, `FILTER` |
| [3. Экспертная](expert.ru.md) | `DISTINCT ON`, план `WindowAgg`, отсутствие `QUALIFY` |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: подзапросы и CTE](../07-subqueries-and-cte/overview.ru.md)
- [Следующий модуль: операции над множествами и условные выражения](../09-set-operations-and-conditionals/overview.ru.md)
- [Агрегация](../04-aggregation/overview.ru.md)
- [Продвинутые запросы](../14-advanced-queries/overview.ru.md)
- [ClickHouse](../../../clickhouse/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
