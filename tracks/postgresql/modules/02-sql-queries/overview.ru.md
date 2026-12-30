---
title: "SQL-запросы"
lang: ru
track: postgresql
kind: module
doc: overview
slug: 02-sql-queries
part: 1
levels: [1, 2, 3, 4]
tags: [sql, select, where, group-by, having, order-by, limit, aggregates]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-30
---

# SQL-запросы

🌐 **Русский** · [English](overview.en.md)

## Коротко

`SELECT` читает строки и вычисляет выражения: `FROM` выбирает источник, `WHERE` отбирает строки, `GROUP BY` объединяет их, `HAVING` фильтрует группы, `ORDER BY` задаёт порядок, `LIMIT` ограничивает вывод. Запрос описывает, какой результат нужен, а способ его получения выбирает планировщик. Большинство сюрпризов связано с тремя вещами: `NULL`, логическим порядком обработки и рамкой оконных функций.

## Ключевые идеи

- Без `ORDER BY` порядок строк не гарантирован.
- `NULL` означает «неизвестно»: проверяется через `IS NULL`.
- `WHERE` работает до агрегации, `HAVING` — после.
- Агрегаты пропускают `NULL`; `sum` пустого набора — `NULL`.
- Оконная функция вычисляет по группе, не сворачивая строки.
- `UNION`, `INTERSECT`, `EXCEPT` без `ALL` убирают повторы.
- Keyset-пагинация не пересчитывает пропущенные страницы.

## Минимальный пример

```sql
CREATE TABLE orders (id integer, customer text, amount numeric);
INSERT INTO orders VALUES (1, 'Ada', 25), (2, 'Ada', 40), (3, 'Linus', 10);

SELECT customer, sum(amount) AS total
FROM orders
GROUP BY customer
HAVING sum(amount) >= 30
ORDER BY total DESC;
```

```text
 customer | total
----------+-------
 Ada      |    65
```

## Когда применять

- ✅ Отбор, агрегация и ранжирование данных рядом с тем местом, где они лежат.
- ❌ Не выгружайте таблицу целиком, чтобы фильтровать и суммировать её в коде приложения.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | SELECT, WHERE, ORDER BY, агрегаты, HAVING, пагинация |
| [2. Продвинутая теория](advanced.ru.md) | NULL, DISTINCT ON, CASE, FILTER, наборы, окна |
| [3. Экспертная теория](expert.ru.md) | порядок обработки, справочник, рамки окон, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn postgresql 02-sql-queries level 5` |
| 6. Тесты | ещё не создан — `/learn postgresql 02-sql-queries level 6` |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [01 · Основы PostgreSQL](../01-postgresql-basics/overview.ru.md).
- Дальше: [03 · Проектирование схемы](../03-data-modeling-ddl/overview.ru.md).
- [System design: выбор хранилища](../../../system-design/modules/04-data-storage/overview.ru.md)
- [04 · Соединения и подзапросы](../04-joins-and-subqueries/overview.ru.md)
- [05 · Индексы](../05-indexes/overview.ru.md)
- [06 · Транзакции](../06-transactions/overview.ru.md)
- [psycopg: драйвер Python](../../libraries/psycopg/overview.ru.md)
- [SQL Server: запросы T-SQL](../../../mssql/modules/02-tsql-queries/overview.ru.md)
- Аналитические расширения SQL в ClickHouse: [Запросы и агрегации](../../../clickhouse/modules/04-queries-and-aggregations/overview.ru.md)

## Источники

- [PostgreSQL 17: SELECT](https://www.postgresql.org/docs/17/sql-select.html)
- [PostgreSQL 17: queries](https://www.postgresql.org/docs/17/queries.html)
- [PostgreSQL 17: aggregate functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
