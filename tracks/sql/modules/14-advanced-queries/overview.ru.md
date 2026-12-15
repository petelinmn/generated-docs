---
title: "Продвинутые запросы"
lang: ru
track: sql
kind: module
doc: overview
slug: 14-advanced-queries
part: 3
levels: [1, 2, 3, 4]
tags: [gaps-and-islands, top-n-per-group, pivot, sessionization, deduplication, recursive-cte, window-functions, json-aggregation, percentile, generate-series]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Продвинутые запросы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Набор шаблонов, которые решают типовые аналитические задачи одним запросом: top-N на группу, серии и пропуски (gaps and islands), сессии по неактивности, сводные таблицы, дедупликация, заполнение календаря, медиана, обход графа и сборка JSON. Почти все строятся из оконных функций, CTE, `LATERAL` и условной агрегации.

## Ключевые идеи

- Top-N на группу: `row_number() OVER (PARTITION BY ...)` или `LATERAL ... LIMIT`.
- Gaps and islands: разность даты и номера строки постоянна внутри серии.
- Сессии: `lag` + `CASE` помечает начало, накопительная сумма нумерует.
- Pivot: `sum(...) FILTER (WHERE ...)`; unpivot: `LATERAL (VALUES ...)`.
- Дубликаты: нумерация `row_number()` и удаление `rn > 1`.
- Пропуски во времени: `generate_series` + `LEFT JOIN`.
- Графы: рекурсивный CTE с накоплением пути и стоимости — только для небольших ациклических данных.

## Минимальный пример

```sql
SELECT user_id, min(day) AS from_day, max(day) AS to_day, count(*) AS days
FROM (SELECT user_id, day, day - (row_number() OVER (PARTITION BY user_id ORDER BY day))::int AS grp FROM logins) s
GROUP BY user_id, grp ORDER BY user_id, from_day;
```

```text
 user_id |  from_day  |   to_day   | days
---------+------------+------------+------
       1 | 2026-03-01 | 2026-03-03 |    3
       1 | 2026-03-05 | 2026-03-06 |    2
       1 | 2026-03-09 | 2026-03-09 |    1
       2 | 2026-03-01 | 2026-03-01 |    1
       2 | 2026-03-03 | 2026-03-04 |    2
(5 rows)
```

## Когда применять, а когда нет

- ✅ Отчёты и аналитика: когда логику выгоднее выполнить рядом с данными.
- ✅ Разовые выгрузки и проверки качества данных (дубликаты, пропуски).
- ❌ Сложная бизнес-логика в одном нечитаемом запросе: разбивайте на CTE.
- ❌ Обход больших графов рекурсией по всем путям.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | top-N, лидер группы, pivot/unpivot, дубликаты, медиана |
| [2. Продвинутая](advanced.ru.md) | gaps and islands, сессии, пропуски во времени |
| [3. Экспертная](expert.ru.md) | пути в графе, агрегация в JSON, пары и соседи |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: проектирование схемы](../13-schema-design/overview.ru.md)
- [Следующий модуль: диалекты SQL](../15-dialects/overview.ru.md)
- [Оконные функции](../08-window-functions/overview.ru.md)
- [Подзапросы и CTE](../07-subqueries-and-cte/overview.ru.md)
- [Алгоритмы: графы](../../../algorithms/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
