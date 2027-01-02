---
title: "Практикум: Типы данных и схема"
lang: ru
track: clickhouse
kind: module
doc: practice
slug: 02-data-types-and-schema
part: 1
tags: [clickhouse, data-types, low-cardinality, nullable, json, compression-codecs, schema-design]
versions: "ClickHouse 26.8"
status: draft
updated: 2027-01-02
---

# Практикум: Типы данных и схема

🌐 **Русский** · [English](practice.en.md)

Один и тот же миллион строк хранится в двух схемах — с «удобными» типами и с подходящими. Разница видна в мегабайтах.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker. Сервер работает в отдельном контейнере `ch-practice` без открытых портов. Функция `q` передаёт SQL из терминала в `clickhouse-client` внутри контейнера.

```bash
docker run -d --name ch-practice --ulimit nofile=262144:262144 clickhouse/clickhouse-server:26.8 >/dev/null
until docker exec ch-practice clickhouse-client -q "SELECT 1" >/dev/null 2>&1; do sleep 1; done
q() { docker exec -i ch-practice clickhouse-client --default_format PrettyCompactMonoBlock "$@"; }
q -q "SELECT version()"
```

```text
   ┌─version()─┐
1. │ 26.8.76.5 │
   └───────────┘
```

## Часть 1. Числа и деньги

```bash
q <<'SQL'
SELECT 0.1 + 0.2 AS float, toDecimal64('0.1', 2) + toDecimal64('0.2', 2) AS decimal;
SELECT toUInt8(300) AS overflow, toUInt8OrNull('300') AS checked, toTypeName(toUInt8(200) + toUInt8(100)) AS sum_type;
SQL
```

```text
   ┌───────────────float─┬─decimal─┐
1. │ 0.30000000000000004 │     0.3 │
   └─────────────────────┴─────────┘
   ┌─overflow─┬─checked─┬─sum_type─┐
1. │       44 │    ᴺᵁᴸᴸ │ UInt16   │
   └──────────┴─────────┴──────────┘
```

**Проверка:** `Float64` неточен, `toUInt8(300)` молча обрезал значение, проверка `OrNull` вернула NULL.

## Часть 2. Две схемы

```bash
q <<'SQL'
CREATE TABLE wide (id Int64, status String, country String, price Nullable(Float64), ts String)
ENGINE = MergeTree ORDER BY id;
CREATE TABLE tight (id UInt32, status Enum8('new' = 1, 'paid' = 2, 'sent' = 3), country LowCardinality(String), price Decimal(10, 2), ts DateTime)
ENGINE = MergeTree ORDER BY id;
INSERT INTO wide SELECT number, ['new','paid','sent'][1 + number % 3], ['Norway','Latvia','Spain'][1 + cityHash64(number) % 3], number % 1000 / 10, toString(toDateTime('2026-12-01 00:00:00') + number) FROM numbers(1000000);
INSERT INTO tight SELECT id, status, country, price, ts FROM wide;
OPTIMIZE TABLE wide FINAL; OPTIMIZE TABLE tight FINAL;
SELECT table, sum(rows) AS rows, formatReadableSize(sum(data_uncompressed_bytes)) AS in_memory, formatReadableSize(sum(data_compressed_bytes)) AS on_disk
FROM system.parts WHERE active AND table IN ('wide', 'tight') GROUP BY table ORDER BY table;
SELECT table, name, formatReadableSize(data_compressed_bytes) AS on_disk
FROM system.columns WHERE table IN ('wide', 'tight') AND name IN ('status', 'country', 'ts') ORDER BY name, table;
SQL
```

```text
   ┌─table─┬────rows─┬─in_memory─┬─on_disk───┐
1. │ tight │ 1000000 │ 17.17 MiB │ 8.69 MiB  │
2. │ wide  │ 1000000 │ 66.12 MiB │ 11.52 MiB │
   └───────┴─────────┴───────────┴───────────┘
   ┌─table─┬─name────┬─on_disk────┐
1. │ tight │ country │ 535.21 KiB │
2. │ wide  │ country │ 3.05 MiB   │
3. │ tight │ status  │ 4.41 KiB   │
4. │ wide  │ status  │ 52.43 KiB  │
5. │ tight │ ts      │ 3.83 MiB   │
6. │ wide  │ ts      │ 4.09 MiB   │
   └───────┴─────────┴────────────┘
```

**Проверка:** в `tight` те же строки занимают заметно меньше места: на диске сильнее всего выиграл `country`. В памяти разница почти четырёхкратная, и её платит каждый запрос.

## Часть 3. Защита от неверных данных

```bash
q -q "INSERT INTO tight VALUES (1, 'lost', 'Norway', 1, '2026-12-01 00:00:00')" 2>&1 | grep -oE "Unknown element 'lost' for enum|UNKNOWN_ELEMENT_OF_ENUM" | sort -u
q <<'SQL'
ALTER TABLE tight MODIFY COLUMN status Enum8('new' = 1, 'paid' = 2, 'sent' = 3, 'lost' = 4);
INSERT INTO tight VALUES (1000001, 'lost', 'Norway', 1, '2026-12-01 00:00:00');
SELECT status, count() AS rows FROM tight GROUP BY status ORDER BY status;
SQL
```

```text
UNKNOWN_ELEMENT_OF_ENUM
Unknown element 'lost' for enum
   ┌─status─┬───rows─┐
1. │ new    │ 333334 │
2. │ paid   │ 333333 │
3. │ sent   │ 333333 │
4. │ lost   │      1 │
   └────────┴────────┘
```

## Часть 4. Время и часовые пояса

Хранится один момент, пояс влияет только на показ.

```bash
q <<'SQL'
SELECT toDateTime('2026-12-08 22:30:00', 'UTC') AS utc, toTimeZone(utc, 'Asia/Tokyo') AS tokyo,
       toDate(utc) AS day_utc, toDate(tokyo) AS day_tokyo, utc = tokyo AS same_moment;
SQL
```

```text
   ┌─────────────────utc─┬───────────────tokyo─┬────day_utc─┬──day_tokyo─┬─same_moment─┐
1. │ 2026-12-08 22:30:00 │ 2026-12-09 07:30:00 │ 2026-12-08 │ 2026-12-09 │           1 │
   └─────────────────────┴─────────────────────┴────────────┴────────────┴─────────────┘
```

**Проверка:** день в двух поясах разный, хотя момент один: отчёт «по дням» зависит от пояса.

## Часть 5. Значения по умолчанию

```bash
q <<'SQL'
ALTER TABLE tight ADD COLUMN year UInt16 MATERIALIZED toYear(ts), ADD COLUMN gross Decimal(10, 2) ALIAS price * 2;
INSERT INTO tight (id, ts) VALUES (1000002, '2027-01-01 00:00:00');
SELECT id, status, country = '' AS empty_country, price, year, gross FROM tight WHERE id > 1000000 ORDER BY id;
SQL
```

```text
   ┌──────id─┬─status─┬─empty_country─┬─price─┬─year─┬─gross─┐
1. │ 1000001 │ lost   │             0 │     1 │ 2026 │     2 │
2. │ 1000002 │ new    │             1 │     0 │ 2027 │     0 │
   └─────────┴────────┴───────────────┴───────┴──────┴───────┘
```

**Проверка:** пропущенные столбцы получили значения по умолчанию типа, а не NULL: у `Enum8` — первый элемент.

## Убрать за собой

```bash
docker rm -f -v ch-practice
```

```text
ch-practice
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
