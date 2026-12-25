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
updated: 2026-12-24
---

# Соединения и словари: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [запросы](../04-queries-and-aggregations/basics.ru.md), `JOIN` в любой SQL-базе · **Время:** ~1 ч

## О чём этот модуль

Запросы [модуля 04](../04-queries-and-aggregations/basics.ru.md) читали одну таблицу. Теперь данные из нескольких таблиц объединяются. К концу модуля читатель умеет:

- писать `INNER`, `LEFT`, `SEMI`, `ANTI` соединения и знать, чем они отличаются от привычного SQL;
- избегать размножения строк на неуникальном справочнике;
- заменять `JOIN` по справочнику словарём и вызовом `dictGet`.

## Модель: правая таблица загружается в память

**Соединение** (`JOIN`) подбирает для строк левой таблицы строки правой по условию. В ClickHouse по умолчанию правая таблица читается целиком и превращается в хэш-таблицу в памяти, затем по ней проходит левая. Аналогия — телефонный справочник: правую часть сначала раскладывают по алфавиту у себя на столе, потом ищут по ней имена из списка. **Словарь** (dictionary) — такой справочник «ключ → атрибуты», который сервер держит в памяти постоянно и обновляет по расписанию; вместо соединения вызывается функция `dictGet`. Строгость (`ANY`, `SEMI`, `ANTI`) задаёт, сколько совпадений возвращать.

```mermaid
flowchart LR
  R["right table (small)"] --> H["hash table in memory"]
  L["left table (big): streamed"] --> J["JOIN"]
  H --> J
  D["dictionary users_dict"] -.->|"dictGet instead of JOIN"| L
```

## Подготовка

Нужен сервер ClickHouse 26.8 и `clickhouse-client` из [обзора трека](../../overview.ru.md). Примеры выполняются в отдельной базе, блоки одного документа идут по порядку и используют ранее созданные таблицы.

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

## Сценарий: присоединение справочника пользователей

Миллион просмотров `views` нужно разложить по странам пользователей `users` (50 000 строк). Сравниваются `JOIN`, справочник `dictGet` и случай, когда справочная таблица содержит дубликаты (`users_dup`).

```sql
CREATE TABLE users (id UInt32, country LowCardinality(String)) ENGINE = MergeTree ORDER BY id;

CREATE TABLE users_dup (id UInt32, country LowCardinality(String)) ENGINE = MergeTree ORDER BY id;

CREATE TABLE views (user_id UInt32, ms UInt32) ENGINE = MergeTree ORDER BY user_id;

INSERT INTO users SELECT number, ['DE', 'FR', 'PL', 'ES', 'IT'][number % 5 + 1] FROM numbers(50000);

INSERT INTO users_dup SELECT number % 50000, ['DE', 'FR', 'PL', 'ES', 'IT'][number % 5 + 1] FROM numbers(100000);

INSERT INTO views SELECT cityHash64(number) % 50000, 100 FROM numbers(1000000);

SELECT count() AS views, sum(ms) AS total_ms FROM views;

SELECT u.country, count() AS views
FROM views AS v
INNER JOIN users AS u ON u.id = v.user_id
GROUP BY u.country
ORDER BY u.country;

SELECT count() AS views_after_join_with_duplicates
FROM views AS v
INNER JOIN users_dup AS u ON u.id = v.user_id;

SELECT count() AS views_after_any_left_join
FROM views AS v
ANY LEFT JOIN users_dup AS u ON u.id = v.user_id;

CREATE DICTIONARY users_dict
(
    id      UInt64,
    country String DEFAULT 'unknown'
)
PRIMARY KEY id
SOURCE(CLICKHOUSE(TABLE 'users' DB 'learn07'))
LAYOUT(FLAT())
LIFETIME(MIN 60 MAX 120);

SELECT dictGet('users_dict', 'country', toUInt64(user_id)) AS country, count() AS views
FROM views
GROUP BY country
ORDER BY country;

SELECT name, status, element_count, formatReadableSize(bytes_allocated) AS memory
FROM system.dictionaries
WHERE database = 'learn07';
```

```text
CREATE TABLE users (id UInt32, country LowCardinality(String)) ENGINE = MergeTree ORDER BY id;

CREATE TABLE users_dup (id UInt32, country LowCardinality(String)) ENGINE = MergeTree ORDER BY id;

CREATE TABLE views (user_id UInt32, ms UInt32) ENGINE = MergeTree ORDER BY user_id;

INSERT INTO users SELECT number, ['DE', 'FR', 'PL', 'ES', 'IT'][number % 5 + 1] FROM numbers(50000);

INSERT INTO users_dup SELECT number % 50000, ['DE', 'FR', 'PL', 'ES', 'IT'][number % 5 + 1] FROM numbers(100000);

INSERT INTO views SELECT cityHash64(number) % 50000, 100 FROM numbers(1000000);

SELECT count() AS views, sum(ms) AS total_ms FROM views;
   ┌───views─┬──total_ms─┐
1. │ 1000000 │ 100000000 │ -- 100.00 million
   └─────────┴───────────┘

SELECT u.country, count() AS views
FROM views AS v
INNER JOIN users AS u ON u.id = v.user_id
GROUP BY u.country
ORDER BY u.country;
   ┌─country─┬──views─┐
1. │ DE      │ 200269 │
2. │ ES      │ 200467 │
3. │ FR      │ 200032 │
4. │ IT      │ 199457 │
5. │ PL      │ 199775 │
   └─────────┴────────┘

SELECT count() AS views_after_join_with_duplicates
FROM views AS v
INNER JOIN users_dup AS u ON u.id = v.user_id;
   ┌─views_after_join_with_duplicates─┐
1. │                          2000000 │ -- 2.00 million
   └──────────────────────────────────┘

SELECT count() AS views_after_any_left_join
FROM views AS v
ANY LEFT JOIN users_dup AS u ON u.id = v.user_id;
   ┌─views_after_any_left_join─┐
1. │                   1000000 │
   └───────────────────────────┘

CREATE DICTIONARY users_dict
(
    id      UInt64,
    country String DEFAULT 'unknown'
)
PRIMARY KEY id
SOURCE(CLICKHOUSE(TABLE 'users' DB 'learn07'))
LAYOUT(FLAT())
LIFETIME(MIN 60 MAX 120);

SELECT dictGet('users_dict', 'country', toUInt64(user_id)) AS country, count() AS views
FROM views
GROUP BY country
ORDER BY country;
   ┌─country─┬──views─┐
1. │ DE      │ 200269 │
2. │ ES      │ 200467 │
3. │ FR      │ 200032 │
4. │ IT      │ 199457 │
5. │ PL      │ 199775 │
   └─────────┴────────┘

SELECT name, status, element_count, formatReadableSize(bytes_allocated) AS memory
FROM system.dictionaries
WHERE database = 'learn07';
   ┌─name───────┬─status─┬─element_count─┬─memory───┐
1. │ users_dict │ LOADED │         50000 │ 1.12 MiB │
   └────────────┴────────┴───────────────┴──────────┘
```

### Разбор

- `INNER JOIN` с таблицей `users` и `dictGet` по словарю `users_dict` дали одинаковые числа по странам: по 200 тысяч просмотров. Словарь хранит 50 000 элементов в памяти (`system.dictionaries`: статус `LOADED`, около 1 MiB), а запрос не строит хэш-таблицу правой части на каждый запуск.
- В `users_dup` каждый `id` встречается дважды, поэтому `JOIN` вернул 2 000 000 строк вместо миллиона: каждый просмотр размножился на две строки справочника, суммы и счётчики удвоились.
- `ANY LEFT JOIN` берёт не больше одной строки справа и возвращает 1 000 000 строк. Справочник должен быть уникален по ключу, иначе приходится явно выбирать `ANY`.
- Правая таблица загружается в память целиком: поэтому справа ставят меньшую таблицу или словарь.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| добавить название или страну из небольшого справочника | `dictGet` по словарю | `JOIN` по каждому запросу |
| соединить две большие таблицы | `JOIN` с меньшей таблицей справа | большая справа: не хватит памяти |
| найти строки с совпадением или без | `SEMI`/`ANTI` | `IN` или `NOT IN` тоже работают |
| справочник с дубликатами ключа | `ANY LEFT JOIN` | обычный `JOIN`: размножит строки |
| часто нужны атрибуты в запросах | денормализовать в таблицу при вставке | `JOIN` в горячем запросе |

Сравнение с аналогами: В [PostgreSQL](../../../postgresql/overview.ru.md) планировщик выбирает метод соединения сам (вложенные циклы, хэш, слияние) и объединения — основной приём; в ClickHouse запросы обычно строят на широкой таблице, а справочники заменяют словарями. Не найденное соединение возвращает значения по умолчанию, а не `NULL`, пока `join_use_nulls = 0`. Альтернатива `JOIN` — денормализация: хранить страну пользователя прямо в таблице событий, как в [MongoDB](../../../mongodb/overview.ru.md) встраивают документы.

## Попробуйте сами

1. Что вернёт `LEFT JOIN` для строки без совпадения при `join_use_nulls = 0`?
2. Почему `JOIN` с `users_dup` дал 2 000 000 строк?
3. Какую таблицу ставят справа?

<details>
<summary>Ответы</summary>

1. Значения по умолчанию типа: пустую строку или 0, а не `NULL` (раздел «Пустые значения вместо NULL»).
2. Каждый `id` в `users_dup` встречается дважды, и каждая строка слева совпала с двумя правыми (сценарий).
3. Меньшую: правая таблица загружается в память целиком (сценарий).

</details>

## Итоги

- Правая таблица `JOIN` загружается в память: ставьте справа меньшую.
- Не найденное соединение даёт значения по умолчанию, пока не включён `join_use_nulls`.
- `ANY`, `SEMI`, `ANTI` задают строгость и защищают от размножения строк.
- Словарь с `dictGet` заменяет `JOIN` по справочнику.
- Словарь обновляется по `LIFETIME`, а не мгновенно.

**Дальше:** как менять и удалять данные в таблицах, где части неизменяемы, — в [модуле 08](../08-updates-deletes-and-engines/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Типы данных и NULL](../02-data-types-and-schema/basics.ru.md)

## Источники

- [ClickHouse: JOIN clause](https://clickhouse.com/docs/sql-reference/statements/select/join)
- [ClickHouse: CREATE DICTIONARY](https://clickhouse.com/docs/sql-reference/statements/create/dictionary)
