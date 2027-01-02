---
title: "Типы данных и схема"
lang: ru
track: clickhouse
kind: module
doc: overview
slug: 02-data-types-and-schema
part: 1
levels: [1, 2, 3, 4]
tags: [clickhouse, data-types, low-cardinality, nullable, json, compression-codecs, schema-design]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2027-01-02
---

# Типы данных и схема

🌐 **Русский** · [English](overview.en.md)

## Коротко

Тип колонки в ClickHouse определяет не только допустимые значения, но и размер на диске, скорость чтения и поведение при ошибках входных данных. Модуль разбирает числа, строки, даты, словарное кодирование `LowCardinality`, `Nullable`, составные типы и `JSON`, вычисляемые колонки и кодеки сжатия. Отдельно — где ClickHouse молча меняет значение вместо ошибки.

## Ключевые идеи

- Бери самый узкий тип, в который значения точно помещаются.
- `LowCardinality(String)` — для строк с небольшим числом различных значений.
- `Nullable` стоит дополнительного места и времени и не подходит для ключа.
- Деньги — `Decimal`, а не `Float`.
- Кодеки вроде `Delta` и `DoubleDelta` сильно сжимают монотонные ряды.

## Минимальный пример

```sql
CREATE TABLE payments
(
    ts       DateTime('UTC') CODEC(DoubleDelta, ZSTD),
    id       UInt64,
    country  LowCardinality(String),
    amount   Decimal(12, 2),
    tags     Array(String),
    day      Date MATERIALIZED toDate(ts)
)
ENGINE = MergeTree
ORDER BY (country, ts);

INSERT INTO payments VALUES
    ('2026-12-08 10:00:00', 1, 'NO', 19.90, ['web']),
    ('2026-12-08 11:30:00', 2, 'LV', 5.05, []);

SELECT *, day FROM payments ORDER BY id;
```

```text
┌──────────────────ts─┬─id─┬─country─┬─amount─┬─tags────┬────────day─┐
│ 2026-12-08 10:00:00 │  1 │ NO      │   19.9 │ ['web'] │ 2026-12-08 │
│ 2026-12-08 11:30:00 │  2 │ LV      │   5.05 │ []      │ 2026-12-08 │
└─────────────────────┴────┴─────────┴────────┴─────────┴────────────┘
```

## Когда применять, а когда нет

- ✅ Продумать типы до загрузки: потом их смена переписывает данные.
- ✅ Использовать `JSON` для действительно меняющейся части события.
- ❌ Объявлять всё как `String` и `Nullable` «на всякий случай».
- ❌ Складывать в `JSON` поля, которые известны заранее и участвуют в фильтрах и ключе.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | числа, строки, даты, `Decimal`, значения по умолчанию |
| [2. Продвинутая теория](advanced.ru.md) | `LowCardinality`, `Nullable`, массивы, `Map`, `JSON`, кодеки |
| [3. Экспертная теория](expert.ru.md) | хранение типов, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn clickhouse 02-data-types-and-schema level 5` |
| 6. Тесты | ещё не создан — `/learn clickhouse 02-data-types-and-schema level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [основы ClickHouse](../01-clickhouse-basics/overview.ru.md)
- Дальше: [03 · MergeTree и первичный ключ](../03-mergetree-and-primary-key/overview.ru.md)
- [Представление данных](../../../computer-architecture/modules/01-data-representation/overview.ru.md) — целые, переполнение, IEEE 754
- [Моделирование данных в PostgreSQL](../../../postgresql/modules/03-data-modeling-ddl/overview.ru.md)
- [clickhouse-connect — клиент ClickHouse для Python](../../libraries/clickhouse-connect/overview.ru.md)
