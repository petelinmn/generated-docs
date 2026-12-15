---
title: "Подзапросы и CTE"
lang: ru
track: sql
kind: module
doc: overview
slug: 07-subqueries-and-cte
part: 2
levels: [1, 2, 3, 4]
tags: [subquery, cte, recursive-cte, exists, lateral, correlated-subquery, with]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Подзапросы и CTE

🌐 **Русский** · [English](overview.en.md)

## Коротко

Подзапрос — `SELECT` внутри запроса; CTE (`WITH`) даёт подзапросу имя и позволяет писать сложный запрос по шагам. `EXISTS` проверяет наличие строк, коррелированный подзапрос зависит от внешней строки, рекурсивный CTE обходит иерархии и графы, `LATERAL` позволяет подзапросу в `FROM` видеть таблицы слева.

## Ключевые идеи

- Скалярный подзапрос вернёт одно значение; больше строк — ошибка, ноль — `NULL`.
- `EXISTS` / `NOT EXISTS` безопаснее `IN` / `NOT IN` при `NULL`.
- Коррелированный подзапрос ссылается на внешнюю строку.
- CTE читаются сверху вниз; PostgreSQL может встроить их в запрос.
- Рекурсивный CTE = якорь + рекурсивная часть; цикл в данных ломает его без `CYCLE`.
- `LATERAL` — подзапрос, зависящий от строки слева (top-N на группу).
- `WITH ... DELETE ... RETURNING` переносит строки одним оператором.

## Минимальный пример

```sql
SELECT name, salary FROM emps WHERE salary > (SELECT avg(salary) FROM emps) ORDER BY salary DESC;
```

```text
 name | salary
------+--------
 Ann  |    300
 Bob  |    200
 Dee  |    180
(3 rows)
```

## Когда применять, а когда нет

- ✅ Запрос из шагов: CTE делает его читаемым.
- ✅ Иерархии (оргструктура, категории): рекурсивный CTE.
- ❌ `NOT IN` по столбцу, где возможен `NULL`.
- ❌ Глубокие деревья на миллионы строк без индексов.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | Скалярные, списочные, коррелированные подзапросы, `EXISTS`, `ANY`/`ALL` |
| [2. Продвинутая](advanced.ru.md) | `WITH`, рекурсия, `CYCLE`, `MATERIALIZED` |
| [3. Экспертная](expert.ru.md) | `LATERAL`, изменяющие CTE, `generate_series` |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: DDL и ограничения](../06-ddl-and-constraints/overview.ru.md)
- [Следующий модуль: оконные функции](../08-window-functions/overview.ru.md)
- [JOIN](../03-joins/overview.ru.md)
- [Продвинутые запросы](../14-advanced-queries/overview.ru.md)
- [Алгоритмы: графы](../../../algorithms/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
