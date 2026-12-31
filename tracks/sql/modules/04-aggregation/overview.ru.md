---
title: "Агрегация"
lang: ru
track: sql
kind: module
doc: overview
slug: 04-aggregation
part: 1
levels: [1, 2, 3, 4]
tags: [aggregation, group-by, having, filter, distinct, grouping-sets, rollup, cube, string-agg, percentile]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Агрегация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Агрегатные функции сворачивают много строк в одно значение: `count`, `sum`, `avg`, `min`, `max`. `GROUP BY` делает это по группам, `HAVING` фильтрует группы, `FILTER` задаёт условие внутри агрегата, а `ROLLUP`/`CUBE`/`GROUPING SETS` считают несколько уровней итогов за один проход. Главное — понимать поведение с `NULL` и порядок `WHERE` → `GROUP BY` → `HAVING`.

## Ключевые идеи

- Агрегаты игнорируют `NULL`, кроме `count(*)`.
- `GROUP BY` делит строки на группы; в списке выбора — только столбцы группировки и агрегаты.
- `WHERE` фильтрует строки до группировки, `HAVING` — группы после.
- `FILTER (WHERE ...)` — условный агрегат; заменяет громоздкий `CASE`.
- Без `GROUP BY` агрегат всегда возвращает одну строку, даже по пустому набору.
- `ROLLUP`, `CUBE`, `GROUPING SETS` дают итоги и подитоги.
- `string_agg`, `array_agg`, `percentile_cont` собирают значения и считают статистику.

## Минимальный пример

```sql
SELECT region, count(*) AS n FROM sales GROUP BY region ORDER BY region;
```

```text
 region | n
--------+---
 east   | 2
 north  | 3
 south  | 3
(3 rows)
```

## Когда применять, а когда нет

- ✅ Отчёты: суммы, счётчики, средние по измерениям (регион, месяц).
- ✅ Сводные таблицы через `FILTER` и итоги через `ROLLUP`.
- ❌ Агрегировать на стороне приложения то, что считает база.
- ❌ `avg` по столбцу с `NULL`, не подумав, что они пропущены.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | агрегаты, `GROUP BY`, `HAVING` |
| [2. Продвинутая](advanced.ru.md) | `FILTER`, `DISTINCT`, `NULL`, `string_agg` |
| [3. Экспертная](expert.ru.md) | `ROLLUP`/`CUBE`/`GROUPING SETS`, статистика, подвохи |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: соединения](../03-joins/overview.ru.md)
- [Следующий модуль: изменение данных](../05-data-modification/overview.ru.md)
- [Оконные функции](../08-window-functions/overview.ru.md)
- [ClickHouse: агрегации](../../../clickhouse/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [06 · Группировки (pandas)](../../../pandas/modules/06-groupby/overview.ru.md)
