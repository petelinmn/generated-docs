---
title: "Хранение и страницы: продвинутая теория"
lang: ru
track: databases-internals
kind: module
doc: advanced
slug: 01-storage-and-pages
part: 1
tags: [storage-engine, page, slotted-page, heap-file, buffer-pool, tuple, fillfactor, toast, clock-sweep]
versions: "PostgreSQL 17.5, SQLite 3.50.4"
status: draft
updated: 2026-12-28
---

# Хранение и страницы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Fillfactor: резерв на странице

По умолчанию PostgreSQL заполняет страницы таблицы на 100%. Параметр `fillfactor` оставляет на странице резерв для будущих обновлений, чтобы новая версия строки поместилась на той же странице (это основа HOT-обновлений, подробнее в модуле про [MVCC](../07-mvcc/advanced.ru.md)). Две таблицы с одинаковыми данными:

```sql
CREATE TABLE ff100 (id int, pad text) WITH (fillfactor = 100);
CREATE TABLE ff50  (id int, pad text) WITH (fillfactor = 50);
INSERT INTO ff100 SELECT g, repeat('x', 100) FROM generate_series(1, 10000) g;
INSERT INTO ff50  SELECT g, repeat('x', 100) FROM generate_series(1, 10000) g;
ANALYZE ff100; ANALYZE ff50;
SELECT relname, relpages FROM pg_class WHERE relname IN ('ff100', 'ff50') ORDER BY relname;
```

```text
 relname | relpages
---------+----------
 ff100   |      173
 ff50    |      345
(2 rows)
```

```sql
SELECT relname, pg_relation_size(oid) / 8192 AS pages_real, reloptions FROM pg_class WHERE relname IN ('ff100', 'ff50') ORDER BY relname;
```

```text
 relname | pages_real |    reloptions
---------+------------+------------------
 ff100   |        173 | {fillfactor=100}
 ff50    |        345 | {fillfactor=50}
(2 rows)
```

Таблица с `fillfactor = 50` занимает вдвое больше страниц: каждая заполнена наполовину. Цена резерва — вдвое больше чтений при сканировании; выгода — быстрые обновления без переноса версий. `relpages` обновляется `ANALYZE`, а реальный размер всегда показывает `pg_relation_size`:

```sql
CREATE TABLE stale (id int, pad text);
INSERT INTO stale SELECT g, repeat('x', 100) FROM generate_series(1, 5000) g;
SELECT relpages AS relpages_before, pg_relation_size('stale') / 8192 AS real_pages FROM pg_class WHERE relname = 'stale';
ANALYZE stale;
SELECT relpages AS relpages_after, pg_relation_size('stale') / 8192 AS real_pages FROM pg_class WHERE relname = 'stale';
```

```text
 relpages_before | real_pages
-----------------+------------
               0 |         87
(1 row)

 relpages_after | real_pages
----------------+------------
             87 |         87
(1 row)
```

## Длинные значения: TOAST

Строка в PostgreSQL должна поместиться в страницу, поэтому длинные значения хранятся отдельно — в **TOAST-таблице**. Если строка длиннее порога (около 2 КБ), PostgreSQL сначала пытается сжать значение, затем выносит его в TOAST по кускам. В основной таблице остаётся короткий указатель.

```sql
CREATE TABLE docs (id int, body text);
INSERT INTO docs SELECT g, (SELECT string_agg(md5(random()::text || s), '') FROM generate_series(1, 400) s) FROM generate_series(1, 200) g;
SELECT pg_relation_size('docs') AS heap_bytes, pg_relation_size(reltoastrelid) AS toast_bytes, avg(pg_column_size(body))::int AS avg_stored FROM pg_class, docs WHERE relname = 'docs' GROUP BY reltoastrelid;
```

```text
 heap_bytes | toast_bytes | avg_stored
------------+-------------+------------
      16384 |     2736128 |      12800
(1 row)
```

Значения — случайный hex-текст по 12 800 символов: он не сжимается (`stored_bytes` равен числу символов), поэтому вынесен в TOAST-таблицу целиком. Основная таблица занимает две страницы с указателями, а данные лежат в `toast_bytes`. Стратегия хранения столбца — `attstorage`:

```sql
SELECT length(body) AS chars, pg_column_size(body) AS stored_bytes FROM docs WHERE id = 1;
SELECT attname, attstorage FROM pg_attribute WHERE attrelid = 'docs'::regclass AND attnum > 0 ORDER BY attnum;
```

```text
 chars | stored_bytes
-------+--------------
 12800 |        12800
(1 row)

 attname | attstorage
---------+------------
 id      | p
 body    | x
(2 rows)
```

`x` (extended) значит «сжимать и выносить», `p` (plain) — хранить только внутри. Хорошо сжимаемые данные занимают ещё меньше:

```sql
CREATE TABLE docs_c (id int, body text);
INSERT INTO docs_c SELECT g, repeat('abcdefghij', 4000) FROM generate_series(1, 200) g;
SELECT pg_relation_size('docs_c') AS heap_bytes, pg_relation_size(reltoastrelid) AS toast_bytes, avg(pg_column_size(body))::int AS avg_stored FROM pg_class, docs_c WHERE relname = 'docs_c' GROUP BY reltoastrelid;
```

```text
 heap_bytes | toast_bytes | avg_stored
------------+-------------+------------
     114688 |           0 |        479
(1 row)
```

Повторяющийся текст в 40 000 символов сжался до 479 байт и поместился прямо в строку: TOAST-таблица осталась пустой (`toast_bytes = 0`). Практический вывод: `SELECT *` по таблице с длинными столбцами читает TOAST только когда столбец действительно нужен, поэтому выбирайте нужные столбцы.

## Вытеснение в PostgreSQL: clock-sweep

Чистый LRU требует перестановки списка при каждом обращении — это дорого при тысячах одновременных запросов. PostgreSQL использует приближение — **clock-sweep**: у каждого кадра счётчик обращений (до 5), «стрелка» ходит по кругу, уменьшает счётчики и вытесняет первый кадр с нулём.

```mermaid
flowchart TD
    M["промах: нужен кадр"] --> H["кадр под стрелкой"]
    H --> Z{"счётчик = 0?"}
    Z -->|нет| D["уменьшить счётчик, сдвинуть стрелку"]
    D --> H
    Z -->|да| V["вытеснить, загрузить страницу со счётчиком 1, сдвинуть стрелку"]
```

На той же нагрузке, что в базовой теории (пул 200 кадров, прогрев горячими страницами, сканирование 300 страниц, затем 5000 горячих чтений):

| Политика | Чтений с диска после сканирования |
|---|---|
| LRU | 100 |
| clock-sweep | 0 |

Горячие страницы с высоким счётчиком пережили сканирование. Страницы сканирования приходят со счётчиком 1 и первыми уходят. У clock-sweep есть предел: если сканирование длиннее, чем несколько оборотов стрелки, горячие страницы тоже вытесняются.


## Защита от сканирования: кольцевой буфер

PostgreSQL защищается и отдельно: большое последовательное сканирование читает таблицу через небольшое **кольцо буферов** (ring buffer) вместо всего пула. Проверим на таблице больше `shared_buffers`:

                  ?column?
--------------------------------------------
 92 MB, 11765 pages, shared_buffers = 128MB
(1 row)

Перезапускаем сервер (пул пуст), читаем всю таблицу и считаем её страницы в буферном кеше через `pg_buffercache`:

```sql
SELECT count(*) AS big_in_cache FROM pg_buffercache WHERE relfilenode = pg_relation_filenode('big');
SELECT count(*) FROM big;
SELECT count(*) AS big_in_cache FROM pg_buffercache WHERE relfilenode = pg_relation_filenode('big');
```

```text
 big_in_cache
--------------
            0
(1 row)

 count
--------
 400000
(1 row)

 big_in_cache
--------------
           32
(1 row)
```

Сканирование прочитало 11 765 страниц, а в кеше осталось 32 буфера — 256 КБ, размер кольца: остальные страницы проходили через него и сразу вытеснялись.

## Контрольные суммы и размеры

Страница пишется в файл целиком, а диск может записать её частично (torn page). Для обнаружения порчи у страницы есть контрольная сумма, если кластер создан с ней. В этом кластере она выключена (`off`), а размеры страницы и сегмента такие:

```sql
SHOW data_checksums;
SELECT (SELECT setting FROM pg_settings WHERE name='block_size') AS block_size, (SELECT setting FROM pg_settings WHERE name='wal_block_size') AS wal_block_size, (SELECT setting FROM pg_settings WHERE name='segment_size') AS segment_blocks;
```

```text
 data_checksums
----------------
 off
(1 row)

 block_size | wal_block_size | segment_blocks
------------+----------------+----------------
 8192       | 8192           | 131072
(1 row)
```

В PostgreSQL контрольные суммы включаются при инициализации кластера (`initdb --data-checksums`) или утилитой `pg_checksums` для остановленного кластера. Размеры страницы данных и WAL задаются при сборке сервера.

## Сравнение: SQLite

SQLite хранит всю базу в одном файле, который тоже состоит из страниц, но их размер по умолчанию — 4 КБ (SQLite 3.50.4):

```sql
CREATE TABLE t (id INTEGER PRIMARY KEY, s TEXT);
INSERT INTO t (s)
WITH RECURSIVE n(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM n WHERE i < 1000)
SELECT substr(replace(hex(zeroblob(100)), '00', 'x'), 1, 100) FROM n;   -- 1000 rows of 100 characters
PRAGMA page_size;
PRAGMA page_count;
```

```text
4096
30
```

30 страниц по 4096 байт ≈ 120 КБ для тысячи строк: страница меньше, строк в ней меньше, число страниц больше. Размер страницы — компромисс: большая страница лучше для последовательного чтения и сжатия, маленькая — для точечных обновлений и меньшего объёма записи.


## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Database Page Layout](https://www.postgresql.org/docs/17/storage-page-layout.html)
- [PostgreSQL 17: TOAST](https://www.postgresql.org/docs/17/storage-toast.html)
- [PostgreSQL 17: pageinspect](https://www.postgresql.org/docs/17/pageinspect.html)
- [PostgreSQL 17: pg_buffercache](https://www.postgresql.org/docs/17/pgbuffercache.html)
- [PostgreSQL 17: Storage Parameters (fillfactor)](https://www.postgresql.org/docs/17/sql-createtable.html#RELOPTION-FILLFACTOR)
- [SQLite: PRAGMA page_size](https://www.sqlite.org/pragma.html#pragma_page_size)
- [SQLite: Database file format](https://www.sqlite.org/fileformat2.html)
- Alex Petrov. Database Internals, part I (O'Reilly)
