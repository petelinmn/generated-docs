---
title: "Типы данных и схема: базовая теория"
lang: ru
track: clickhouse
kind: module
doc: basics
slug: 02-data-types-and-schema
part: 1
tags: [clickhouse, data-types, low-cardinality, nullable, json, compression-codecs, schema-design]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-24
---

# Типы данных и схема: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы ClickHouse](../01-clickhouse-basics/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В [модуле 01](../01-clickhouse-basics/basics.ru.md) стало ясно, что запрос платит за прочитанные столбцы, а сжатие зависит от значений. Тип столбца определяет, сколько байт занимает значение и как оно сожмётся. К концу модуля читатель умеет:

- выбирать числовые типы, `Decimal` для денег, строки, даты и время;
- применять `LowCardinality`, `Enum` и кодеки сжатия;
- задавать значения по умолчанию через `DEFAULT`, `MATERIALIZED` и `ALIAS`.

## Модель: тип — это цена хранения

**Тип данных** определяет размер значения, допустимый диапазон и способ сжатия. Аналогия — размер коробки при переезде: книги в коробке «для телевизора» перевозятся, но коробок нужно больше. Три приёма сокращают размер. **`LowCardinality(String)`** — словарное кодирование: уникальные значения хранятся один раз, а в столбце лежат числовые ссылки; подходит, когда различных значений немного (статус, страна). **Кодек** (codec) — способ сжатия столбца: `DoubleDelta` хранит разности разностей и хорош для возрастающего времени, `ZSTD` — универсальный. **`Nullable(T)`** добавляет скрытый столбец флагов `NULL` и стоит места, поэтому без необходимости его не берут.

```mermaid
flowchart LR
  V["value 'paid' repeated 1,000,000 times"] --> D["dictionary: 4 entries"]
  V --> R["column of small references"]
  D --> S["small on disk"]
  R --> S
```

## Подготовка

Нужен сервер ClickHouse 26.8 и `clickhouse-client` из [обзора трека](../../overview.ru.md). Примеры выполняются в отдельной базе, блоки одного документа идут по порядку и используют ранее созданные таблицы.

## Числа

Целые бывают знаковыми и беззнаковыми шириной от 8 до 256 бит: `Int8` … `Int256`, `UInt8` … `UInt256`. Дробные — `Float32`, `Float64` и точные `Decimal(P, S)`: `P` значащих цифр, из них `S` после точки.

| Тип | Байт | Диапазон |
|---|---|---|
| `UInt8` | 1 | 0 … 255 |
| `Int16` | 2 | −32 768 … 32 767 |
| `UInt32` | 4 | 0 … 4 294 967 295 |
| `Int64` | 8 | ±9,2·10¹⁸ |
| `Bool` | 1 | `true` / `false` |

Для денег — `Decimal`: двоичные дроби не представляют `0.1` точно.

```sql
SELECT 0.1 + 0.2 AS float,
       toDecimal64('0.1', 2) + toDecimal64('0.2', 2) AS decimal,
       toTypeName(decimal) AS decimal_type;
```

```text
┌───────────────float─┬─decimal─┬─decimal_type───┐
│ 0.30000000000000004 │     0.3 │ Decimal(18, 2) │
└─────────────────────┴─────────┴────────────────┘
```

Результат арифметики над целыми получает более широкий тип, чтобы поместиться:

```sql
SELECT toUInt8(200) + toUInt8(100) AS sum,
       toTypeName(sum) AS type,
       7 / 2 AS division,
       intDiv(7, 2) AS integer_division;
```

```text
┌─sum─┬─type───┬─division─┬─integer_division─┐
│ 300 │ UInt16 │      3.5 │                3 │
└─────┴────────┴──────────┴──────────────────┘
```

## Строки

`String` — последовательность байтов произвольной длины, без ограничения и без кодировки: `length` считает байты, `lengthUTF8` — символы. `FixedString(N)` — ровно `N` байт, для кодов постоянной длины. `Enum8` и `Enum16` — перечень допустимых значений, хранимых числами.

```sql
SELECT length('héllo') AS bytes, lengthUTF8('héllo') AS characters;
```

```text
┌─bytes─┬─characters─┐
│     6 │          5 │
└───────┴────────────┘
```

## Дата и время

| Тип | Что хранит | Диапазон |
|---|---|---|
| `Date` | день, 2 байта | 1970-01-01 … 2149-06-06 |
| `Date32` | день, 4 байта | 0000-01-01 … 9999-12-31 (в старых версиях диапазон был уже) |
| `DateTime` | секунды, 4 байта | 1970 … 2106 |
| `DateTime64(p)` | доли секунды, `p` знаков | шире, 8 байт |

Часовой пояс — часть типа и влияет на то, как значение показывается и разбирается; хранится при этом момент времени.

```sql
SELECT toDateTime('2026-12-08 10:35:00', 'UTC') AS utc,
       toTimeZone(utc, 'Europe/Moscow') AS moscow,
       toStartOfHour(utc) AS hour,
       toYYYYMM(utc) AS month,
       toDateTime64('2026-12-08 10:35:00.123456', 3, 'UTC') AS millis;
```

```text
┌─────────────────utc─┬──────────────moscow─┬────────────────hour─┬──month─┬──────────────────millis─┐
│ 2026-12-08 10:35:00 │ 2026-12-08 13:35:00 │ 2026-12-08 10:00:00 │ 202612 │ 2026-12-08 10:35:00.123 │
└─────────────────────┴─────────────────────┴─────────────────────┴────────┴─────────────────────────┘
```

## Значения по умолчанию

Если колонку не указать при вставке, она получит значение по умолчанию своего типа (`0`, пустая строка), а не `NULL`. Выражение можно задать явно:

```sql
CREATE TABLE items
(
    id     UInt32,
    qty    UInt16 DEFAULT 1,
    note   String,
    label  String MATERIALIZED concat('item-', toString(id)),
    double UInt32 ALIAS qty * 2
)
ENGINE = MergeTree
ORDER BY id;

INSERT INTO items (id) VALUES (7);

SELECT * FROM items;
SELECT id, label, double FROM items;
```

```text
┌─id─┬─qty─┬─note─┐
│  7 │   1 │      │
└────┴─────┴──────┘
┌─id─┬─label──┬─double─┐
│  7 │ item-7 │      2 │
└────┴────────┴────────┘
```

| Вид | Хранится | Можно вставить | В `SELECT *` |
|---|---|---|---|
| `DEFAULT` | да | да | да |
| `MATERIALIZED` | да | нет | нет |
| `ALIAS` | нет, вычисляется при чтении | нет | нет |

## Ошибки новичка

- Хранить деньги в `Float64`.
- Хранить даты и числа строками.
- Брать `UInt8` для значения, которое когда-нибудь превысит 255.
- Ждать `NULL` в пропущенной колонке.

## Сценарий: одни и те же данные в двух схемах

Миллион заказов хранится дважды: в таблице `t_wide` с «ленивыми» типами (`String`, `Nullable(Float64)`) и в `t_tight` с подобранными (`LowCardinality(String)`, `Decimal(10, 2)`, кодек для времени). Размеры берутся из `system.columns`.

```sql
CREATE TABLE t_wide
(
    id      UInt32,
    status  String,
    country String,
    price   Nullable(Float64),
    ts      DateTime
)
ENGINE = MergeTree ORDER BY id;

CREATE TABLE t_tight
(
    id      UInt32,
    status  LowCardinality(String),
    country LowCardinality(String),
    price   Decimal(10, 2),
    ts      DateTime CODEC(DoubleDelta, ZSTD)
)
ENGINE = MergeTree ORDER BY id;

INSERT INTO t_wide
SELECT number, ['new', 'paid', 'shipped', 'closed'][number % 4 + 1], ['DE', 'FR', 'PL', 'ES', 'IT'][number % 5 + 1], number % 1000 / 10, toDateTime('2026-12-01 00:00:00') + number
FROM numbers(1000000);

INSERT INTO t_tight SELECT id, status, country, price, ts FROM t_wide;

SELECT table, formatReadableSize(sum(data_compressed_bytes)) AS compressed, formatReadableSize(sum(data_uncompressed_bytes)) AS raw
FROM system.columns
WHERE database = 'learn02' AND table IN ('t_wide', 't_tight')
GROUP BY table
ORDER BY table;

SELECT name, type, formatReadableSize(data_compressed_bytes) AS compressed
FROM system.columns
WHERE database = 'learn02' AND table = 't_tight'
ORDER BY name;

SELECT toTypeName(CAST('paid' AS Enum8('new' = 1, 'paid' = 2))) AS enum_type, toUInt8(CAST('paid' AS Enum8('new' = 1, 'paid' = 2))) AS enum_number;

SELECT CAST('closed' AS Enum8('new' = 1, 'paid' = 2));
```

```text
CREATE TABLE t_wide
(
    id      UInt32,
    status  String,
    country String,
    price   Nullable(Float64),
    ts      DateTime
)
ENGINE = MergeTree ORDER BY id;

CREATE TABLE t_tight
(
    id      UInt32,
    status  LowCardinality(String),
    country LowCardinality(String),
    price   Decimal(10, 2),
    ts      DateTime CODEC(DoubleDelta, ZSTD)
)
ENGINE = MergeTree ORDER BY id;

INSERT INTO t_wide
SELECT number, ['new', 'paid', 'shipped', 'closed'][number % 4 + 1], ['DE', 'FR', 'PL', 'ES', 'IT'][number % 5 + 1], number % 1000 / 10, toDateTime('2026-12-01 00:00:00') + number
FROM numbers(1000000);

INSERT INTO t_tight SELECT id, status, country, price, ts FROM t_wide;

SELECT table, formatReadableSize(sum(data_compressed_bytes)) AS compressed, formatReadableSize(sum(data_uncompressed_bytes)) AS raw
FROM system.columns
WHERE database = 'learn02' AND table IN ('t_wide', 't_tight')
GROUP BY table
ORDER BY table;
   ┌─table───┬─compressed─┬─raw───────┐
1. │ t_tight │ 4.35 MiB   │ 17.17 MiB │
2. │ t_wide  │ 8.27 MiB   │ 38.15 MiB │
   └─────────┴────────────┴───────────┘

SELECT name, type, formatReadableSize(data_compressed_bytes) AS compressed
FROM system.columns
WHERE database = 'learn02' AND table = 't_tight'
ORDER BY name;
   ┌─name────┬─type───────────────────┬─compressed─┐
1. │ country │ LowCardinality(String) │ 5.38 KiB   │
2. │ id      │ UInt32                 │ 3.83 MiB   │
3. │ price   │ Decimal(10, 2)         │ 514.25 KiB │
4. │ status  │ LowCardinality(String) │ 4.73 KiB   │
5. │ ts      │ DateTime               │ 4.54 KiB   │
   └─────────┴────────────────────────┴────────────┘

SELECT toTypeName(CAST('paid' AS Enum8('new' = 1, 'paid' = 2))) AS enum_type, toUInt8(CAST('paid' AS Enum8('new' = 1, 'paid' = 2))) AS enum_number;
   ┌─enum_type────────────────────┬─enum_number─┐
1. │ Enum8('new' = 1, 'paid' = 2) │           2 │
   └──────────────────────────────┴─────────────┘

SELECT CAST('closed' AS Enum8('new' = 1, 'paid' = 2));
Code: 691. DB::Exception: Unknown element 'closed' for enum (UNKNOWN_ELEMENT_OF_ENUM)
```

### Разбор

- Тот же миллион строк в `t_tight` занимает заметно меньше места: сравните колонки `compressed` двух таблиц: 8,27 MiB против 4,35 MiB. Выигрыш даёт не одна причина, а сумма: `LowCardinality` хранит словарь значений и числовые ссылки, `Decimal` вместо `Nullable(Float64)` убирает отдельный столбец флагов `NULL`, кодек `DoubleDelta` хранит разности соседних отметок времени.
- Построчный список показывает, где остались байты: `ts` с кодеком `DoubleDelta` занимает 4,54 KiB, потому что соседние отметки отличаются на секунду и разности постоянны; `status` и `country` — 4–5 KiB; самый тяжёлый — `id` (3,83 MiB): возрастающие числа без кодека почти не сжимаются.
- `Enum8` хранит список допустимых значений как числа: `'paid'` это 2, а значение вне списка вызывает ошибку при приведении — в отличие от `String`, который примет что угодно.

## Когда что использовать

| Данные | Тип | Не подходит, лучше |
|---|---|---|
| счётчик, идентификатор | `UInt32`/`UInt64` по диапазону | `String` |
| деньги | `Decimal(P, S)` | `Float64`: ошибки округления |
| статус, страна, категория (десятки значений) | `LowCardinality(String)` или `Enum8` | `String`: больше места |
| миллионы уникальных строк (URL, e-mail) | `String` | `LowCardinality`: словарь разрастается |
| время события | `DateTime` / `DateTime64(3)` | строка с датой |
| поле, значение которого бывает неизвестно | `Nullable(T)` только при необходимости | `Nullable` везде |

Сравнение с аналогами: Типы ClickHouse строже и мельче, чем в [PostgreSQL](../../../postgresql/overview.ru.md): есть `UInt8…UInt256`, нет автоматического `NULL` у столбцов, а `Nullable` — осознанный выбор. `Enum` похож на тип-перечисление PostgreSQL, но хранится как число и сверяется при приведении. `LowCardinality` не имеет прямого аналога в PostgreSQL: там похожей цели достигают нормализацией (справочник и внешний ключ). Дополнительно смотрите описание типов в [документации](https://clickhouse.com/docs/sql-reference/data-types).

## Попробуйте сами

1. Что произойдёт при `CAST('closed' AS Enum8('new' = 1, 'paid' = 2))`?
2. Почему `toUInt8(200) + toUInt8(100)` равно 300, а не 44?
3. Когда `LowCardinality(String)` вреден?

<details>
<summary>Ответы</summary>

1. Ошибка `UNKNOWN_ELEMENT_OF_ENUM`: `Enum` хранит фиксированный список значений (сценарий).
2. Результат арифметики получает более широкий тип (`UInt16`), чтобы значение поместилось (раздел «Числа»).
3. Когда различных значений очень много (миллионы): словарь разрастается и перестаёт экономить место (модель).

</details>

## Итоги

- Тип определяет размер значения и сжатие; выбирайте минимально достаточный.
- Для денег используйте `Decimal`, а не `Float64`.
- `LowCardinality` и `Enum` подходят для столбцов с небольшим числом значений; кодеки — для рядов вроде времени.
- `Nullable` добавляет скрытый столбец флагов; пропущенный столбец получает значение по умолчанию, а не `NULL`.
- `DEFAULT`, `MATERIALIZED`, `ALIAS` отличаются тем, хранятся ли значения и попадают ли они в `SELECT *`.

**Дальше:** как данные размещаются на диске и почему от `ORDER BY` зависит скорость запросов — в [модуле 03](../03-mergetree-and-primary-key/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [MergeTree и первичный ключ](../03-mergetree-and-primary-key/basics.ru.md)

## Источники

- [ClickHouse: Data types](https://clickhouse.com/docs/sql-reference/data-types)
- [ClickHouse: Integers](https://clickhouse.com/docs/sql-reference/data-types/int-uint)
- [ClickHouse: Decimal](https://clickhouse.com/docs/sql-reference/data-types/decimal)
- [ClickHouse: DateTime](https://clickhouse.com/docs/sql-reference/data-types/datetime)
- [ClickHouse: CREATE TABLE and codecs](https://clickhouse.com/docs/sql-reference/statements/create/table)
