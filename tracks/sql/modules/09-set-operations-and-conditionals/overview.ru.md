---
title: "Операции над множествами и условные выражения"
lang: ru
track: sql
kind: module
doc: overview
slug: 09-set-operations-and-conditionals
part: 2
levels: [1, 2, 3, 4]
tags: [union, intersect, except, case, coalesce, nullif, set-operations, conditional-expressions, null]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Операции над множествами и условные выражения

🌐 **Русский** · [English](overview.en.md)

## Коротко

`UNION`, `INTERSECT` и `EXCEPT` объединяют результаты запросов как множества (с версиями `ALL`, учитывающими повторы). `CASE`, `COALESCE`, `NULLIF`, `greatest`/`least` позволяют выражать логику внутри запроса. И здесь главный источник ошибок — `NULL`: он попадает в `ELSE`, не равен себе в `WHERE`, но «одинаков» при сравнении наборов.

## Ключевые идеи

- `UNION` убирает дубли, `UNION ALL` — нет и быстрее.
- `INTERSECT`/`EXCEPT` сравнивают наборы строк; `NULL` считаются равными.
- Наборы должны совпадать по числу и совместимости типов столбцов.
- `INTERSECT` приоритетнее `UNION`; скобки меняют смысл.
- `CASE` — выражение; без `ELSE` даёт `NULL`, условие с `NULL` идёт в `ELSE`.
- `COALESCE` подставляет значение вместо `NULL`, `NULLIF` создаёт `NULL`.
- `IS DISTINCT FROM` — сравнение, безопасное к `NULL`.

## Минимальный пример

```sql
SELECT v FROM a UNION SELECT v FROM b ORDER BY v;
```

```text
 v
---
 1
 2
 3
 4

(5 rows)
```

## Когда применять, а когда нет

- ✅ Склейка однотипных выборок (разные таблицы, периоды): `UNION ALL`.
- ✅ «Что есть в A и нет в B»: `EXCEPT` или `NOT EXISTS`.
- ❌ `UNION` там, где дублей быть не может: лишняя сортировка/хеш.
- ❌ `CASE` с условием на столбец, допускающий `NULL`, без продуманного `ELSE`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | `UNION`/`INTERSECT`/`EXCEPT` и их `ALL`-формы, правила типов |
| [2. Продвинутая](advanced.ru.md) | `CASE`, `COALESCE`, `NULLIF`, `greatest`/`least` |
| [3. Экспертная](expert.ru.md) | приоритеты, `NULL`-подвохи, планы |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: оконные функции](../08-window-functions/overview.ru.md)
- [Следующий модуль: индексы](../10-indexes/overview.ru.md)
- [Реляционная модель и NULL](../01-relational-model/overview.ru.md)
- [Диалекты SQL](../15-dialects/overview.ru.md)
- [Подзапросы и CTE](../07-subqueries-and-cte/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
