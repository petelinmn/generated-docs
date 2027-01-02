---
title: "Соединения и словари"
lang: ru
track: clickhouse
kind: module
doc: overview
slug: 07-joins-and-dictionaries
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse, joins, asof-join, dictionaries, denormalization, hash-join]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# Соединения и словари

🌐 **Русский** · [English](overview.en.md)

## Коротко

ClickHouse поддерживает все привычные соединения и несколько своих: `ANY`, `ASOF`, `SEMI`, `ANTI`. Но соединение здесь обходится дороже, чем в строчной СУБД с индексами: чаще всего правая таблица целиком строится в памяти в хеш-таблицу. Модуль показывает, как писать `JOIN` без сюрпризов, как выбирать алгоритм и чем соединение заменить: денормализацией и **словарями** — справочниками, загруженными в память сервера.

## Ключевые идеи

- Меньшую таблицу выгодно держать справа: из неё строится хеш-таблица.
- Строка без пары получает значения по умолчанию, а не `NULL` (`join_use_nulls = 0`).
- Фильтруй и агрегируй обе стороны до соединения.
- `ASOF JOIN` находит ближайшее по времени значение.
- Словарь заменяет соединение с небольшим справочником функцией `dictGet`.
- Если соединение нужно в каждом запросе, часто лучше денормализовать при загрузке.

## Минимальный пример

```sql
CREATE TABLE customers (id UInt32, name String) ENGINE = MergeTree ORDER BY id;
CREATE TABLE orders (id UInt32, customer_id UInt32, total UInt32) ENGINE = MergeTree ORDER BY id;

INSERT INTO customers VALUES (1, 'Ann'), (2, 'Bob');
INSERT INTO orders VALUES (10, 1, 5), (11, 1, 7), (12, 3, 9);

SELECT o.id, c.name, o.total
FROM orders AS o
LEFT JOIN customers AS c ON c.id = o.customer_id
ORDER BY o.id;
```

```text
┌─id─┬─name─┬─total─┐
│ 10 │ Ann  │     5 │
│ 11 │ Ann  │     7 │
│ 12 │      │     9 │
└────┴──────┴───────┘
```

## Когда применять, а когда нет

- ✅ Обогащение фактов небольшим справочником — `JOIN` или словарь.
- ✅ Курс, цена или конфигурация «на момент события» — `ASOF JOIN`.
- ❌ Нормализованная схема из десятка таблиц, соединяемых в каждом запросе.
- ❌ Соединение двух огромных таблиц без фильтра на пути пользовательского запроса.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | виды соединений, значения по умолчанию, порядок таблиц, первый словарь |
| [2. Продвинутая теория](advanced.ru.md) | `ASOF`, алгоритмы и память, виды словарей, денормализация |
| [3. Экспертная теория](expert.ru.md) | внутреннее устройство, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn clickhouse 07-joins-and-dictionaries level 5` |
| 6. Тесты | ещё не создан — `/learn clickhouse 07-joins-and-dictionaries level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [запросы и агрегации](../04-queries-and-aggregations/overview.ru.md)
- Дальше: [08 · Изменение данных и движки семейства MergeTree](../08-updates-deletes-and-engines/overview.ru.md)
- [Соединения и подзапросы в PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.ru.md)
- [Хеш-таблицы](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.ru.md) — основа hash join
- [Рецепт: продуктовая аналитика в ClickHouse](../../recipes/product-analytics/overview.ru.md)
