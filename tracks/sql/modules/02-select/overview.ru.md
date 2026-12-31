---
title: "SELECT"
lang: ru
track: sql
kind: module
doc: overview
slug: 02-select
part: 1
levels: [1, 2, 3, 4]
tags: [select, where, order-by, limit, offset, keyset-pagination, distinct, like, expressions, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# SELECT

🌐 **Русский** · [English](overview.en.md)

## Коротко

`SELECT` — основа SQL: выбрать столбцы и выражения, отфильтровать строки (`WHERE`), упорядочить (`ORDER BY`), ограничить (`LIMIT`). Важно знать логический порядок выполнения: `FROM` → `WHERE` → `SELECT` → `ORDER BY` → `LIMIT`; из него следуют правила про псевдонимы, `NULL` и постраничную выдачу.

## Ключевые идеи

- Выражения в списке выбора вычисляются для каждой строки; псевдоним задаётся `AS`.
- `WHERE` фильтрует строки до вычисления списка выбора, поэтому не видит его псевдонимов.
- `ORDER BY` выполняется после `SELECT` и видит псевдонимы; порядок без него не гарантирован.
- `LIMIT/OFFSET` просты, но `OFFSET` читает и отбрасывает строки; для больших страниц — keyset.
- Операторы: `BETWEEN`, `IN`, `LIKE`/`ILIKE`, `IS NULL`; с `NULL` — трёхзначная логика.
- `DISTINCT` убирает дубликаты строк результата; `SELECT *` в коде приложений нежелателен.
- Типы важны: `7 / 2` — целочисленное деление.

## Минимальный пример

```sql
SELECT name, price FROM products WHERE price < 20 ORDER BY price;
```

```text
    name    | price
------------+-------
 Cable HDMI |  9.90
 Mouse      | 19.50
(2 rows)
```

## Когда применять, а когда нет

- ✅ Любое чтение данных: отчёты, поиск, выборки для приложения.
- ✅ Простые преобразования на лету: выражения, `CASE`, приведение типов.
- ❌ `SELECT *` в production-запросах: ломается при изменении схемы.
- ❌ `OFFSET` для глубоких страниц на больших таблицах.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | список выбора, `WHERE`, `ORDER BY`, `LIMIT` |
| [2. Продвинутая](advanced.ru.md) | выражения, типы, `CASE`, дата и строки, keyset-пагинация |
| [3. Экспертная](expert.ru.md) | логический порядок, `WITH TIES`, подвохи |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: реляционная модель](../01-relational-model/overview.ru.md)
- [Следующий модуль: соединения](../03-joins/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
- [04 · Выбор и фильтрация (pandas)](../../../pandas/modules/04-selecting-and-filtering/overview.ru.md)
