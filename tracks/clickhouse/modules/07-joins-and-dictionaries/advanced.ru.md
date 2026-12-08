---
title: "Соединения и словари: продвинутая теория"
lang: ru
track: clickhouse
kind: module
doc: advanced
slug: 07-joins-and-dictionaries
part: 2
tags: [clickhouse, joins, asof-join, dictionaries, denormalization, hash-join]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Соединения и словари: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## ASOF JOIN

`ASOF` ищет для каждой строки слева **одну ближайшую** справа: сначала по равенству ключей, затем по неравенству (обычно времени). Неравенство должно идти последним.

```sql
CREATE TABLE rates (cur LowCardinality(String), ts DateTime('UTC'), rate Decimal(8, 2))
ENGINE = MergeTree ORDER BY (cur, ts);
CREATE TABLE payments (id UInt32, cur LowCardinality(String), ts DateTime('UTC'))
ENGINE = MergeTree ORDER BY id;

INSERT INTO rates VALUES
    ('EUR', '2026-12-08 10:00:00', 1.10), ('EUR', '2026-12-08 12:00:00', 1.20);
INSERT INTO payments VALUES
    (1, 'EUR', '2026-12-08 09:00:00'), (2, 'EUR', '2026-12-08 11:00:00'),
    (3, 'EUR', '2026-12-08 13:00:00');

SELECT p.id, p.ts, r.rate
FROM payments AS p
ASOF LEFT JOIN rates AS r ON p.cur = r.cur AND p.ts >= r.ts
ORDER BY p.id;
```

```text
┌─id─┬──────────────────ts─┬─rate─┐
│  1 │ 2026-12-08 09:00:00 │    0 │
│  2 │ 2026-12-08 11:00:00 │  1.1 │
│  3 │ 2026-12-08 13:00:00 │  1.2 │
└────┴─────────────────────┴──────┘
```

Платёж 1 произошёл раньше первого курса и получил 0 — снова значение по умолчанию.

## Что происходит с памятью

При хеш-соединении правая сторона загружается в память целиком. Оптимизатор в 26.8 умеет сам менять стороны (`query_plan_join_swap_table = auto`) и переставлять таблицы, но полагаться на это не стоит: пиши меньшую таблицу справа и фильтруй её. Ниже перестановка отключена, чтобы показать разницу:

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
limits = {"max_memory_usage": 50_000_000, "join_algorithm": "hash",
          "query_plan_join_swap_table": "false"}

for left, right in [(10, 5_000_000), (5_000_000, 10)]:
    query = (f"SELECT count() FROM numbers({left}) AS a "
             f"INNER JOIN numbers({right}) AS b USING (number)")
    try:
        print(left, right, client.query(query, settings=limits).result_rows[0][0])
    except Exception as error:
        print(left, right, re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
10 5000000 MEMORY_LIMIT_EXCEEDED
5000000 10 10
```

## Алгоритмы соединения

`join_algorithm` задаёт, что разрешено использовать. По умолчанию в 26.8: `direct,parallel_hash,hash,ie_join`.

| Алгоритм | Идея | Когда |
|---|---|---|
| `hash` | одна хеш-таблица из правой стороны | небольшая правая таблица |
| `parallel_hash` | несколько хеш-таблиц параллельно | быстрее, но больше памяти |
| `grace_hash` | хеш по порциям со сбросом на диск | правая не помещается в память |
| `full_sorting_merge` | сортировка обеих сторон и слияние | большие таблицы, особенно уже отсортированные по ключу |
| `partial_merge` | сортируется правая сторона, мало памяти | экономия памяти ценой скорости |
| `direct` | поиск по ключу в словаре или `Join`-таблице | справа структура «ключ → значение» |

```sql
SELECT count() FROM numbers(1000000) AS a
INNER JOIN numbers(500000) AS b USING (number)
SETTINGS join_algorithm = 'grace_hash';

SELECT count() FROM numbers(1000000) AS a
INNER JOIN numbers(500000) AS b USING (number)
SETTINGS join_algorithm = 'full_sorting_merge';
```

```text
┌─count()─┐
│  500000 │
└─────────┘
┌─count()─┐
│  500000 │
└─────────┘
```

Результат один и тот же — меняются только память и время. Сравнивать их следует по `system.query_log` (колонки `memory_usage`, `query_duration_ms`).

## Виды словарей и обновление

| `LAYOUT` | Ключ | Особенность |
|---|---|---|
| `FLAT` | `UInt64`, небольшие значения | массив, самый быстрый |
| `HASHED` | `UInt64` | хеш-таблица |
| `COMPLEX_KEY_HASHED` | несколько колонок или строка | составной ключ |
| `CACHE` | `UInt64` | в памяти только запрошенные ключи |
| `RANGE_HASHED` | ключ + диапазон дат | значения, действующие в период |
| `IP_TRIE` | IP-префиксы | поиск по подсетям |
| `DIRECT` | любой | без кеша, запрос в источник |

Источником может быть таблица ClickHouse, PostgreSQL, MySQL, файл, HTTP и другое. Пока `LIFETIME` не истёк, словарь отдаёт старые данные; принудительно перечитать его можно командой:

```sql
CREATE TABLE cities (id UInt64, name String) ENGINE = MergeTree ORDER BY id;
INSERT INTO cities VALUES (1, 'Oslo');

CREATE DICTIONARY city_dict (id UInt64, name String DEFAULT 'unknown')
PRIMARY KEY id
SOURCE(CLICKHOUSE(TABLE 'cities'))
LAYOUT(FLAT())
LIFETIME(0);

SELECT dictGet('city_dict', 'name', 1) AS first;
INSERT INTO cities VALUES (2, 'Rome');
SELECT dictGet('city_dict', 'name', 2) AS before_reload;
SYSTEM RELOAD DICTIONARY city_dict;
SELECT dictGet('city_dict', 'name', 2) AS after_reload;
SELECT dictHas('city_dict', 9) AS has, dictGetOrDefault('city_dict', 'name', 9, '-') AS other;
```

```text
┌─first─┐
│ Oslo  │
└───────┘
┌─before_reload─┐
│ unknown       │
└───────────────┘
┌─after_reload─┐
│ Rome         │
└──────────────┘
┌─has─┬─other─┐
│   0 │ -     │
└─────┴───────┘
```

`LIFETIME(0)` отключает периодическое обновление. Состояние и ошибки загрузки — в `system.dictionaries`.

## Денормализация

Колоночное хранение делает повторяющиеся значения дешёвыми: имя клиента в каждой строке заказа сжимается почти до нуля, особенно с `LowCardinality`. Поэтому атрибуты, нужные во многих запросах, часто пишут прямо в таблицу фактов — приложением, `INSERT SELECT` или материализованным представлением с `dictGet`.

Цена — историчность: переименованный клиент останется под старым именем в старых строках. Это плюс, если нужно значение на момент события, и минус, если нужно актуальное: тогда оставляют ключ и берут имя из словаря.

## Лучшие практики

- Фильтруй и агрегируй каждую сторону в подзапросе до соединения.
- Меньшую таблицу пиши справа.
- Для проверки существования используй `IN` или `SEMI JOIN`.
- Следи за уникальностью ключа справа или используй `ANY`.
- Типы ключей с обеих сторон делай одинаковыми.
- Небольшие справочники держи в словарях.

## Частые ошибки

- Соединять сырые таблицы фактов, а фильтровать после.
- Использовать `ANY`, ожидая конкретную строку из нескольких.
- Словарь на сотни миллионов ключей без оценки памяти.
- Переносить в ClickHouse нормализованную OLTP-схему как есть.

## Сравнение с другими треками

| | `JOIN` | Словарь | Денормализация |
|---|---|---|---|
| Свежесть | на момент запроса | до `LIFETIME` | на момент вставки |
| Цена запроса | построение хеш-таблицы | поиск в памяти | только чтение колонки |
| Память | на каждый запрос | постоянно | нет |
| Изменение справочника | бесплатно | перезагрузка | перезапись строк |

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Материализованные представления](../06-materialized-views-and-projections/advanced.ru.md) — обогащение при вставке

## Источники

- [ClickHouse: JOIN clause](https://clickhouse.com/docs/sql-reference/statements/select/join)
- [ClickHouse: Minimize and optimize JOINs](https://clickhouse.com/docs/best-practices/minimize-optimize-joins)
- [ClickHouse: Dictionaries](https://clickhouse.com/docs/dictionary)
- [ClickHouse: CREATE DICTIONARY](https://clickhouse.com/docs/sql-reference/statements/create/dictionary)
- [ClickHouse: Denormalizing data](https://clickhouse.com/docs/data-modeling/denormalization)
