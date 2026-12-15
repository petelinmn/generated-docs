---
title: "Партиционирование и шардирование: базовая теория"
lang: ru
track: databases-internals
kind: module
doc: basics
slug: 12-partitioning-and-sharding
part: 3
tags: [partitioning, sharding, partition-pruning, consistent-hashing, hash-partitioning, range-partitioning, shard-key, scatter-gather, postgres-fdw, hotspot]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Партиционирование и шардирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Хранение и страницы](../01-storage-and-pages/basics.ru.md), [Репликация](../11-replication/basics.ru.md) · **Время:** ~2 ч

Репликация ([модуль 11](../11-replication/basics.ru.md)) хранит **копии** одних и тех же данных. Когда данных больше, чем помещается на одном сервере, или одной машине не хватает пропускной способности, данные **делят**: каждый фрагмент хранится отдельно. Если фрагменты лежат в одной базе — это **партиционирование** (partitioning); если на разных серверах — **шардирование** (sharding). Модуль показывает оба на PostgreSQL 17.5 и разбирает стратегии разбиения на Python 3.14. Вывод скопирован из запуска.

## Партиции в PostgreSQL

Объявим таблицу событий, разделённую по диапазонам дат (по месяцам), с партицией по умолчанию для остального:

```sql
CREATE TABLE events (id bigint, ts date NOT NULL, payload text) PARTITION BY RANGE (ts);
CREATE TABLE events_2024_01 PARTITION OF events FOR VALUES FROM ('2024-01-01') TO ('2024-02-01');
CREATE TABLE events_2024_02 PARTITION OF events FOR VALUES FROM ('2024-02-01') TO ('2024-03-01');
CREATE TABLE events_2024_03 PARTITION OF events FOR VALUES FROM ('2024-03-01') TO ('2024-04-01');
CREATE TABLE events_default PARTITION OF events DEFAULT;
INSERT INTO events SELECT g, DATE '2024-01-01' + (g % 95), 'x' FROM generate_series(1, 30000) g;
ANALYZE events;
SELECT tableoid::regclass AS partition, count(*) FROM events GROUP BY 1 ORDER BY 1;
```

```text
   partition    | count
----------------+-------
 events_2024_01 |  9795
 events_2024_02 |  9164
 events_2024_03 |  9781
 events_default |  1260
(4 rows)
```

Таблица `events` — только «оболочка»: строки лежат в партициях. `tableoid::regclass` показывает, в какой партиции каждая строка. Строки с датами после марта попали в `events_default`. Главная выгода — **отсечение партиций** (partition pruning): если условие содержит ключ разбиения, планировщик не трогает лишние партиции.

```sql
EXPLAIN (COSTS OFF) SELECT count(*) FROM events WHERE ts = '2024-02-10';
EXPLAIN (COSTS OFF) SELECT count(*) FROM events WHERE payload = 'x';
```

```text
                QUERY PLAN
-------------------------------------------
 Aggregate
   ->  Seq Scan on events_2024_02 events
         Filter: (ts = '2024-02-10'::date)
(3 rows)

                   QUERY PLAN
-------------------------------------------------
 Aggregate
   ->  Append
         ->  Seq Scan on events_2024_01 events_1
               Filter: (payload = 'x'::text)
         ->  Seq Scan on events_2024_02 events_2
               Filter: (payload = 'x'::text)
         ->  Seq Scan on events_2024_03 events_3
               Filter: (payload = 'x'::text)
         ->  Seq Scan on events_default events_4
               Filter: (payload = 'x'::text)
(10 rows)
```

Запрос по дате читает одну партицию `events_2024_02`; запрос по `payload` (не ключ разбиения) — все четыре. Поэтому ключ разбиения выбирают по условиям, которые чаще всего встречаются в запросах.

## Ограничения

Уникальность проверяется внутри каждой партиции, поэтому уникальный ключ обязан включать столбцы разбиения:

```sql
CREATE TABLE bad (id bigint PRIMARY KEY, ts date NOT NULL) PARTITION BY RANGE (ts);
```

```text
ERROR:  unique constraint on partitioned table must include all partitioning columns
DETAIL:  PRIMARY KEY constraint on table "bad" lacks column "ts" which is part of the partition key.
```

PostgreSQL не позволит создать первичный ключ `id` без `ts`: иначе пришлось бы проверять уникальность во всех партициях сразу.

## Присоединение и отсоединение

Партиции можно добавлять и убирать без блокировки основной массы данных. Это удобный способ удалять старые данные: отсоединить партицию и удалить как отдельную таблицу, не выполняя дорогой `DELETE` с последующим `VACUUM`:

```sql
CREATE TABLE events_2023 (LIKE events);
INSERT INTO events_2023 SELECT g, DATE '2023-12-15', 'old' FROM generate_series(1, 5) g;
ALTER TABLE events ATTACH PARTITION events_2023 FOR VALUES FROM ('2023-12-01') TO ('2024-01-01');
SELECT tableoid::regclass AS partition, count(*) FROM events GROUP BY 1 ORDER BY 1;
ALTER TABLE events DETACH PARTITION events_2023;
SELECT count(*) AS rows_after_detach FROM events;
SELECT count(*) AS detached_table_rows FROM events_2023;
```

```text
   partition    | count
----------------+-------
 events_2024_01 |  9795
 events_2024_02 |  9164
 events_2024_03 |  9781
 events_default |  1260
 events_2023    |     5
(5 rows)

 rows_after_detach
-------------------
             30000
(1 row)

 detached_table_rows
---------------------
                   5
(1 row)
```

Партиция `events_2023` присоединена с диапазоном декабря 2023 и затем отсоединена: в `events` вернулись 30 000 строк, а отсоединённая таблица осталась самостоятельной (5 строк). Строка, не подходящая ни под один диапазон, без партиции по умолчанию вызвала бы ошибку; с ней — попадает в `events_default`:

```sql
INSERT INTO events VALUES (1, '2030-01-01', 'far future');
SELECT tableoid::regclass AS partition, count(*) FROM events WHERE ts >= '2030-01-01' GROUP BY 1;
SHOW enable_partition_pruning;
```

```text
   partition    | count
----------------+-------
 events_default |     1
(1 row)

 enable_partition_pruning
--------------------------
 on
(1 row)
```

## Хеш-партиционирование

Когда естественного диапазона нет, ключ хешируют и берут остаток от деления:

```sql
CREATE TABLE users_h (id int, name text) PARTITION BY HASH (id);
CREATE TABLE users_h0 PARTITION OF users_h FOR VALUES WITH (MODULUS 4, REMAINDER 0);
CREATE TABLE users_h1 PARTITION OF users_h FOR VALUES WITH (MODULUS 4, REMAINDER 1);
CREATE TABLE users_h2 PARTITION OF users_h FOR VALUES WITH (MODULUS 4, REMAINDER 2);
CREATE TABLE users_h3 PARTITION OF users_h FOR VALUES WITH (MODULUS 4, REMAINDER 3);
INSERT INTO users_h SELECT g, 'u' || g FROM generate_series(1, 40000) g;
SELECT tableoid::regclass AS partition, count(*) FROM users_h GROUP BY 1 ORDER BY 1;
```

```text
 partition | count
-----------+-------
 users_h0  | 10034
 users_h1  | 10067
 users_h2  | 10031
 users_h3  |  9868
(4 rows)
```

40 000 строк разошлись по четырём партициям почти поровну (9868–10067). Хеш выравнивает нагрузку, но теряет порядок: диапазонный запрос по `id` читает все партиции.

## Что запомнить

- Партиционирование делит таблицу внутри одной базы, шардирование — между серверами.
- Отсечение партиций работает, если в условии есть ключ разбиения; иначе читаются все.
- Уникальный ключ партиционированной таблицы включает столбцы разбиения.
- `ATTACH`/`DETACH` позволяют быстро добавлять и удалять целые периоды.
- Диапазон сохраняет порядок, хеш выравнивает нагрузку.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Table Partitioning](https://www.postgresql.org/docs/17/ddl-partitioning.html)
- [PostgreSQL 17: postgres_fdw](https://www.postgresql.org/docs/17/postgres-fdw.html)
- [PostgreSQL 17: CREATE TABLE (PARTITION BY, PARTITION OF)](https://www.postgresql.org/docs/17/sql-createtable.html)
- Karger et al. Consistent Hashing and Random Trees, STOC 1997
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 6 (O'Reilly)
- Alex Petrov. Database Internals, part II (O'Reilly)
