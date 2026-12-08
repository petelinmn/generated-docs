---
title: "Соединения и словари: базовая теория"
lang: ru
track: clickhouse
kind: module
doc: basics
slug: 07-joins-and-dictionaries
part: 2
tags: [clickhouse, joins, asof-join, dictionaries, denormalization, hash-join]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Соединения и словари: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [запросы](../04-queries-and-aggregations/basics.ru.md), `JOIN` в любой SQL-базе · **Время:** ~1 ч

## INNER и LEFT

Синтаксис привычный. `INNER JOIN` оставляет только пары, `LEFT JOIN` — все строки левой таблицы.

```sql
CREATE TABLE customers (id UInt32, name String) ENGINE = MergeTree ORDER BY id;
CREATE TABLE orders (id UInt32, customer_id UInt32, total UInt32) ENGINE = MergeTree ORDER BY id;

INSERT INTO customers VALUES (1, 'Ann'), (2, 'Bob');
INSERT INTO orders VALUES (10, 1, 5), (11, 1, 7), (12, 3, 9);

SELECT o.id, c.name
FROM orders AS o
INNER JOIN customers AS c ON c.id = o.customer_id
ORDER BY o.id;
```

```text
┌─id─┬─name─┐
│ 10 │ Ann  │
│ 11 │ Ann  │
└────┴──────┘
```

## Пустые значения вместо NULL

Главное отличие от стандартного SQL: колонки строки без пары заполняются **значением по умолчанию типа** — пустой строкой, нулём. Настройка `join_use_nulls = 1` возвращает стандартное поведение.

```sql
SELECT o.id, c.name, c.id AS customer
FROM orders AS o
LEFT JOIN customers AS c ON c.id = o.customer_id
ORDER BY o.id;

SELECT o.id, c.name, c.id AS customer
FROM orders AS o
LEFT JOIN customers AS c ON c.id = o.customer_id
ORDER BY o.id
SETTINGS join_use_nulls = 1;
```

```text
┌─id─┬─name─┬─customer─┐
│ 10 │ Ann  │        1 │
│ 11 │ Ann  │        1 │
│ 12 │      │        0 │
└────┴──────┴──────────┘
┌─id─┬─name─┬─customer─┐
│ 10 │ Ann  │        1 │
│ 11 │ Ann  │        1 │
│ 12 │ ᴺᵁᴸᴸ │     ᴺᵁᴸᴸ │
└────┴──────┴──────────┘
```

## ANY, SEMI, ANTI

Уточнение перед `JOIN` называется строгостью (strictness). По умолчанию `ALL` — все совпадения. `ANY` берёт не больше одной строки правой таблицы на строку левой. `SEMI` оставляет строки, у которых пара есть, `ANTI` — у которых нет.

```sql
SELECT c.name FROM customers AS c
LEFT SEMI JOIN orders AS o ON o.customer_id = c.id;

SELECT c.name FROM customers AS c
LEFT ANTI JOIN orders AS o ON o.customer_id = c.id;
```

```text
┌─name─┐
│ Ann  │
└──────┘
┌─name─┐
│ Bob  │
└──────┘
```

У Ann два заказа, но `SEMI` возвращает Ann один раз.

## Первый словарь

**Словарь (dictionary)** — справочник «ключ → атрибуты», который сервер держит в памяти. Вместо соединения вызывается функция `dictGet`.

```sql
CREATE DICTIONARY customer_dict
(
    id   UInt64,
    name String DEFAULT 'unknown'
)
PRIMARY KEY id
SOURCE(CLICKHOUSE(TABLE 'customers'))
LAYOUT(HASHED())
LIFETIME(MIN 60 MAX 120);

SELECT id, dictGet('customer_dict', 'name', customer_id) AS name, total
FROM orders
ORDER BY id;
```

```text
┌─id─┬─name────┬─total─┐
│ 10 │ Ann     │     5 │
│ 11 │ Ann     │     7 │
│ 12 │ unknown │     9 │
└────┴─────────┴───────┘
```

`LIFETIME` задаёт, как часто перечитывать источник: случайный момент между 60 и 120 секундами. Для отсутствующего ключа возвращается `DEFAULT` атрибута.

## Ошибки новичка

- Проверять отсутствие пары через `IS NULL` при `join_use_nulls = 0`: условие никогда не выполнится.
- Соединять с неуникальным справочником и получить размноженные строки и суммы.
- Ставить большую таблицу справа и упираться в память.
- Считать, что словарь видит изменения источника мгновенно.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Типы данных и NULL](../02-data-types-and-schema/basics.ru.md)

## Источники

- [ClickHouse: JOIN clause](https://clickhouse.com/docs/sql-reference/statements/select/join)
- [ClickHouse: CREATE DICTIONARY](https://clickhouse.com/docs/sql-reference/statements/create/dictionary)
