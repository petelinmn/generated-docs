---
title: "Типы данных и схема: экспертная теория"
lang: ru
track: clickhouse
kind: module
doc: expert
slug: 02-data-types-and-schema
part: 1
tags: [clickhouse, data-types, low-cardinality, nullable, json, compression-codecs, schema-design]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# Типы данных и схема: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Каждая колонка части хранится сжатыми блоками. Числовые типы лежат плотным массивом фиксированной ширины, поэтому обрабатываются векторными инструкциями. `String` — это байты и смещения, `Array` — элементы и смещения в отдельных файлах, `Nullable` — значения и отдельная маска, `LowCardinality` — словарь и номера.

`JSON` хранит часто встречающиеся пути как динамические подколонки (по умолчанию до 1024), а остальные — вместе в общей структуре, чтение из которой дороже.

## Справочник

### Семейства типов

| Семейство | Типы |
|---|---|
| Целые | `Int8`–`Int256`, `UInt8`–`UInt256`, `Bool` |
| Дробные | `Float32`, `Float64`, `BFloat16`, `Decimal(P, S)` |
| Строки | `String`, `FixedString(N)`, `Enum8`, `Enum16`, `UUID`, `IPv4`, `IPv6` |
| Время | `Date`, `Date32`, `DateTime`, `DateTime64`, `Time`, `Time64` |
| Составные | `Array`, `Tuple`, `Map`, `Nested`, `JSON`, `Variant`, `Dynamic` |
| Модификаторы | `Nullable`, `LowCardinality` |
| Агрегатные состояния | `AggregateFunction`, `SimpleAggregateFunction` |

### Преобразования

| Функция | При неверном входе |
|---|---|
| `toUInt8(x)` | ошибка разбора строки; число вне диапазона обрезается |
| `toUInt8OrNull(x)` | `NULL` (для строк) |
| `toUInt8OrZero(x)` | `0` (для строк) |
| `accurateCast(x, 'UInt8')` | ошибка и при выходе за диапазон |
| `accurateCastOrNull(x, 'UInt8')` | `NULL` |

### Кодеки

| Кодек | Подходит для |
|---|---|
| `LZ4` (по умолчанию), `LZ4HC` | универсально, быстрое чтение |
| `ZSTD(level)` | сильнее сжатие, дороже процессор |
| `Delta` | монотонные ряды |
| `DoubleDelta` | ровные временные ряды |
| `Gorilla`, `FPC` | медленно меняющиеся числа с плавающей точкой |
| `T64` | целые с небольшим реальным диапазоном |

## Подвохи

### Числовое преобразование не проверяет диапазон

```sql
SELECT toUInt8(300) AS wrapped,
       toUInt8OrZero('abc') AS or_zero,
       toUInt8OrNull('abc') AS or_null,
       accurateCastOrNull(300, 'UInt8') AS checked;
```

```text
┌─wrapped─┬─or_zero─┬─or_null─┬─checked─┐
│      44 │       0 │    ᴺᵁᴸᴸ │    ᴺᵁᴸᴸ │
└─────────┴─────────┴─────────┴─────────┘
```

Когда выход за диапазон должен быть виден, используй `accurateCast` или `accurateCastOrNull`.

### Даты прижимаются к границам

```sql
SELECT toDate('1960-05-01') AS date,
       toDate32('1960-05-01') AS date32,
       toDate('2200-01-01') AS far,
       toDateTime('2200-01-01 00:00:00', 'UTC') AS far_time;
```

```text
┌───────date─┬─────date32─┬────────far─┬────────────far_time─┐
│ 1970-01-01 │ 1960-05-01 │ 2149-06-06 │ 2106-02-07 06:28:15 │
└────────────┴────────────┴────────────┴─────────────────────┘
```

Вместо ошибки получается крайнее значение типа. Дата рождения в `Date` — классический способ получить толпу родившихся 1 января 1970 года.

### FixedString дополняется нулями

```sql
WITH toFixedString('ab', 4) AS value
SELECT length(value) AS length,
       hex(value) AS bytes,
       value = 'ab' AS equals,
       length(toString(value)) AS as_string;
```

```text
┌─length─┬─bytes────┬─equals─┬─as_string─┐
│      4 │ 61620000 │      1 │         2 │
└────────┴──────────┴────────┴───────────┘
```

Длина всегда `N` байт, хотя сравнение со строкой хвостовые нули не учитывает. Для строк переменной длины бери `String`.

### Enum отклоняет неизвестное значение

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_enum (s Enum8('new' = 1, 'done' = 2)) "
               "ENGINE = MergeTree ORDER BY s")
try:
    client.command("INSERT INTO demo_enum VALUES ('lost')")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
UNKNOWN_ELEMENT_OF_ENUM
```

Новое значение требует `ALTER TABLE … MODIFY COLUMN`. Если набор значений часто меняется, удобнее `LowCardinality(String)`.

### Nullable нельзя положить в ключ

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
try:
    client.command("CREATE OR REPLACE TABLE demo_key (x Nullable(Int32)) "
                   "ENGINE = MergeTree ORDER BY x")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
ILLEGAL_COLUMN
```

Это можно разрешить настройкой `allow_nullable_key`, но обычно правильнее убрать `Nullable`.

### Сумма Float зависит от порядка

```sql
SELECT (1e16 + 1) - 1e16 AS float,
       toDecimal128('10000000000000000', 2) + 1 - toDecimal128('10000000000000000', 2) AS decimal;
```

```text
┌─float─┬─decimal─┐
│     0 │       1 │
└───────┴─────────┘
```

Параллельная агрегация складывает части в разном порядке, поэтому суммы `Float` могут чуть отличаться между запусками. Для денег и сверок — `Decimal` или целые копейки.

## Компромиссы и альтернативы

- Узкий тип экономит место, но переполнение происходит молча.
- `ZSTD` уменьшает объём ценой процессорного времени, особенно при вставке.
- `JSON` даёт гибкость, но типизированные колонки быстрее и защищают от мусора.
- `Enum` проверяет значения, `LowCardinality` не требует менять схему.

## Вопросы с собеседований

**1. Чем `LowCardinality` отличается от `Enum`?**

<details><summary>Ответ</summary>

`Enum` задаёт набор значений в схеме и отклоняет прочие; `LowCardinality` строит словарь по данным и принимает любые.

</details>

**2. Почему не стоит делать все колонки `Nullable`?**

<details><summary>Ответ</summary>

Лишняя маска занимает место и замедляет вычисления, такая колонка не годится в ключ, а смысл `NULL` часто не нужен.

</details>

**3. Что хранится в `DateTime` с часовым поясом?**

<details><summary>Ответ</summary>

Момент времени в секундах; пояс влияет на разбор и вывод.

</details>

**4. Что произойдёт при вставке 1960 года в `Date`?**

<details><summary>Ответ</summary>

Значение прижмётся к нижней границе 1970-01-01; нужен `Date32`.

</details>

**5. Когда помогает `DoubleDelta`?**

<details><summary>Ответ</summary>

Когда разности соседних значений почти постоянны: ровные временные метки, счётчики.

</details>

**6. Чем `MATERIALIZED` отличается от `ALIAS`?**

<details><summary>Ответ</summary>

`MATERIALIZED` вычисляется при вставке и хранится, `ALIAS` — при чтении и не занимает места.

</details>

**7. Как `JSON` отличается от строки с JSON внутри?**

<details><summary>Ответ</summary>

Пути хранятся отдельными подколонками: читается только нужное. Строку пришлось бы разбирать целиком в каждом запросе.

</details>

**8. Почему тип суммы двух `UInt8` — `UInt16`?**

<details><summary>Ответ</summary>

Результат арифметики расширяется, чтобы вместить сумму двух максимальных значений.

</details>

**9. Что вернёт обращение к отсутствующему ключу `Map`?**

<details><summary>Ответ</summary>

Значение по умолчанию типа значения, например пустую строку.

</details>

**10. Как узнать, помог ли кодек?**

<details><summary>Ответ</summary>

Загрузить настоящие данные и сравнить `data_compressed_bytes` в `system.columns`, а также время запросов и вставки.

</details>

## Шпаргалка

| Данные | Тип |
|---|---|
| Идентификатор | `UInt64`, `UUID` |
| Деньги | `Decimal(P, 2)` |
| Статус, страна, уровень лога | `LowCardinality(String)` |
| Время события | `DateTime('UTC')` или `DateTime64(3, 'UTC')` с `CODEC(DoubleDelta, ZSTD)` для ровных рядов |
| Метки | `Array(LowCardinality(String))` |
| Произвольные атрибуты | `JSON` или `Map` |

## Связанные материалы

- [Представление данных](../../../computer-architecture/modules/01-data-representation/expert.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [ClickHouse: Data types](https://clickhouse.com/docs/sql-reference/data-types)
- [ClickHouse: Integers](https://clickhouse.com/docs/sql-reference/data-types/int-uint)
- [ClickHouse: DateTime](https://clickhouse.com/docs/sql-reference/data-types/datetime)
- [ClickHouse: JSON](https://clickhouse.com/docs/sql-reference/data-types/newjson)
- [ClickHouse: CREATE TABLE and codecs](https://clickhouse.com/docs/sql-reference/statements/create/table)
