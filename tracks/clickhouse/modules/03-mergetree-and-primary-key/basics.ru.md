---
title: "MergeTree и первичный ключ: базовая теория"
lang: ru
track: clickhouse
kind: module
doc: basics
slug: 03-mergetree-and-primary-key
part: 1
tags: [clickhouse, mergetree, primary-key, sparse-index, partitioning, lsm-tree]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-08
---

# MergeTree и первичный ключ: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы ClickHouse](../01-clickhouse-basics/basics.ru.md) · **Время:** ~1 ч

## Части

Вставленный пакет записывается на диск отдельной **частью** (part). Часть не изменяется: фоновое слияние читает несколько частей и пишет одну новую. Список частей — в `system.parts`.

Чтобы увидеть это наглядно, на время остановим слияния:

```sql
CREATE TABLE hits (id UInt32, url String) ENGINE = MergeTree ORDER BY id;
SYSTEM STOP MERGES hits;

INSERT INTO hits VALUES (3, '/c'), (1, '/a');
INSERT INTO hits VALUES (2, '/b');

SELECT name, rows, level
FROM system.parts
WHERE database = currentDatabase() AND table = 'hits' AND active
ORDER BY name;
```

```text
┌─name──────┬─rows─┬─level─┐
│ all_1_1_0 │    2 │     0 │
│ all_2_2_0 │    1 │     0 │
└───────────┴──────┴───────┘
```

Имя `all_1_1_0` читается так: партиция `all` (партиционирования нет), номера первого и последнего блока вставки, уровень слияния. После слияния получается одна часть, покрывающая оба блока:

```sql
SYSTEM START MERGES hits;
OPTIMIZE TABLE hits FINAL;

SELECT name, rows, level
FROM system.parts
WHERE database = currentDatabase() AND table = 'hits' AND active
ORDER BY name;
```

```text
┌─name──────┬─rows─┬─level─┐
│ all_1_2_1 │    3 │     1 │
└───────────┴──────┴───────┘
```

## ORDER BY и разреженный индекс

`ORDER BY` определяет порядок строк внутри части. Если отдельный `PRIMARY KEY` не задан, он равен этому ключу. Строки делятся на **гранулы** по 8192; индекс хранит значения ключа только для начала каждой гранулы. Найти нужные гранулы можно двоичным поиском, а внутри гранулы читается всё.

```sql
CREATE TABLE numbers_table (k UInt32, v UInt32) ENGINE = MergeTree ORDER BY k;
INSERT INTO numbers_table SELECT number, 1 FROM numbers(1000000);
OPTIMIZE TABLE numbers_table FINAL;

SELECT table, parts, rows, marks
FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM numbers_table WHERE k = 500000);

SELECT table, parts, rows, marks
FROM (EXPLAIN ESTIMATE SELECT sum(v) FROM numbers_table WHERE v = 1);
```

```text
┌─table─────────┬─parts─┬─rows─┬─marks─┐
│ numbers_table │     1 │ 8192 │     1 │
└───────────────┴───────┴──────┴───────┘
┌─table─────────┬─parts─┬────rows─┬─marks─┐
│ numbers_table │     1 │ 1000000 │   122 │
└───────────────┴───────┴─────────┴───────┘
```

`EXPLAIN ESTIMATE` показывает, сколько будет прочитано: по ключу — одна гранула (8192 строки) из миллиона, по колонке вне ключа — всё.

## Подробный план

`EXPLAIN indexes = 1` показывает, какие индексы применены и сколько частей и гранул они оставили:

```sql
SELECT * FROM (EXPLAIN indexes = 1 SELECT sum(v) FROM numbers_table WHERE k = 500000)
FORMAT TSVRaw;
```

```text
Output: sum(v)

Aggregating
│  Keys:
│  Aggregates: sum(v)
│  Skip merging: 0
└──ReadFromMergeTree (learn.numbers_table)
      Read type: Default
      Parts: 1 | Granules: 1
      Output: v
      Prewhere filter
      Prewhere filter column:  k = 500000
      Indexes:
        PrimaryKey
          Keys:
            k
          Condition: (k in [500000, 500000])
          Parts: 1/1
          Granules: 1/122
          Search Algorithm: binary search
        Ranges: 1
```

## Ошибки новичка

- Считать первичный ключ уникальным.
- Не указать полезный ключ (`ORDER BY tuple()`) у большой таблицы.
- Ждать, что поиск одной строки прочитает одну строку: читается гранула.
- Оставить `SYSTEM STOP MERGES` включённым после опыта.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Типы данных и схема](../02-data-types-and-schema/basics.ru.md)

## Источники

- [ClickHouse: MergeTree](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [ClickHouse: Sparse primary indexes](https://clickhouse.com/docs/guides/best-practices/sparse-primary-indexes)
- [ClickHouse: system.parts](https://clickhouse.com/docs/operations/system-tables/parts)
- [ClickHouse: EXPLAIN](https://clickhouse.com/docs/sql-reference/statements/explain)
