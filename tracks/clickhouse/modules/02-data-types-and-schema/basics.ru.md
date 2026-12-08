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
updated: 2026-12-08
---

# Типы данных и схема: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы ClickHouse](../01-clickhouse-basics/basics.ru.md) · **Время:** ~1 ч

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

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [MergeTree и первичный ключ](../03-mergetree-and-primary-key/basics.ru.md)

## Источники

- [ClickHouse: Data types](https://clickhouse.com/docs/sql-reference/data-types)
- [ClickHouse: Integers](https://clickhouse.com/docs/sql-reference/data-types/int-uint)
- [ClickHouse: Decimal](https://clickhouse.com/docs/sql-reference/data-types/decimal)
- [ClickHouse: DateTime](https://clickhouse.com/docs/sql-reference/data-types/datetime)
- [ClickHouse: CREATE TABLE and codecs](https://clickhouse.com/docs/sql-reference/statements/create/table)
