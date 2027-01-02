---
title: "Соединения и подзапросы"
lang: ru
track: mssql
kind: module
doc: overview
slug: 04-joins-and-subqueries
part: 1
levels: [1, 2, 3, 4]
tags: [mssql,join,subquery,apply,cte,recursion]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Соединения и подзапросы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Соединения объединяют таблицы, подзапросы, `APPLY` и CTE строят из простых частей сложные выборки.

## Ключевые идеи

- Тип соединения решает, что делать со строками без пары.
- `ON` и `WHERE` во внешнем соединении различаются.
- `NOT EXISTS` вместо `NOT IN`.
- `APPLY` — правая часть для каждой строки.
- CTE не материализуется.

## Минимальный пример

```sql
SELECT c.name, o.total
FROM customers c
JOIN orders o ON o.customer_id = c.id;
```

## Когда применять, а когда нет

- ✅ Любые выборки по связанным таблицам.
- ❌ Не соединяйте таблицу «многие» только ради проверки существования.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | виды соединений, `EXISTS` |
| [2. Продвинутая теория](advanced.ru.md) | `APPLY`, CTE, рекурсия, множества |
| [3. Экспертная теория](expert.ru.md) | алгоритмы соединений, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql 04 level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [запросы T-SQL](../02-tsql-queries/overview.ru.md)
- Дальше: [индексы](../05-indexes/overview.ru.md)
- Аналог: [PostgreSQL: соединения](../../../postgresql/modules/04-joins-and-subqueries/overview.ru.md)
