---
title: "Соединения (JOIN)"
lang: ru
track: sql
kind: module
doc: overview
slug: 03-joins
part: 1
levels: [1, 2, 3, 4]
tags: [join, inner-join, left-join, outer-join, cross-join, self-join, semi-join, anti-join, exists, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Соединения (JOIN)

🌐 **Русский** · [English](overview.en.md)

## Коротко

Соединение объединяет строки двух таблиц по условию. `INNER JOIN` оставляет только совпавшие пары, `LEFT/RIGHT/FULL` сохраняют несовпавшие строки одной или обеих сторон (с `NULL` на месте недостающих), `CROSS JOIN` строит все комбинации. Главные ошибки: условие в `WHERE` вместо `ON` для внешних соединений, размножение строк и путаница с `NULL`.

## Ключевые идеи

- `INNER JOIN` — только совпавшие строки.
- `LEFT JOIN` сохраняет все строки левой таблицы; у несовпавших правые столбцы `NULL`.
- `FULL JOIN` сохраняет несовпавшие с обеих сторон.
- `CROSS JOIN` — декартово произведение: n × m строк.
- Self join соединяет таблицу с самой собой (иерархии, пары).
- Anti-join («нет связанных») — `LEFT JOIN ... IS NULL` или `NOT EXISTS`.
- Условие внешнего соединения живёт в `ON`; фильтр в `WHERE` превращает его во внутреннее.

## Минимальный пример

```sql
SELECT c.name, o.id FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
```

```text
 name  | id
-------+----
 Anna  | 10
 Anna  | 11
 Clara | 12
(3 rows)
```

## Когда применять, а когда нет

- ✅ Данные нормализованы по таблицам, и нужен общий отчёт.
- ✅ Найти строки без связей (клиенты без заказов).
- ❌ `CROSS JOIN` по большим таблицам без причины.
- ❌ Соединять по столбцам без индекса на больших таблицах.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | INNER, LEFT, RIGHT, FULL, CROSS, self join |
| [2. Продвинутая](advanced.ru.md) | `ON` против `WHERE`, размножение строк, anti/semi join |
| [3. Экспертная](expert.ru.md) | алгоритмы соединения, подвохи, чек-лист |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: SELECT](../02-select/overview.ru.md)
- [Следующий модуль: агрегация](../04-aggregation/overview.ru.md)
- [Подзапросы и CTE](../07-subqueries-and-cte/overview.ru.md)
- [Планы запросов](../11-query-plans/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
