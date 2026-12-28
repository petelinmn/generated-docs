---
title: "Колоночное хранение: базовая теория"
lang: ru
track: databases-internals
kind: module
doc: basics
slug: 10-columnar-storage
part: 2
tags: [columnar-storage, row-store, column-store, compression, run-length-encoding, dictionary-encoding, late-materialization, olap, oltp, delta-encoding]
versions: "PostgreSQL 17.5"
status: draft
updated: 2026-12-28
---

# Колоночное хранение: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Хранение и страницы](../01-storage-and-pages/basics.ru.md), [Выполнение запросов](../05-query-execution/basics.ru.md) · **Время:** ~2 ч

Всё, что мы разбирали до сих пор, — **строчное хранение** (row store): значения одной строки лежат рядом, строки — друг за другом на страницах ([модуль 01](../01-storage-and-pages/basics.ru.md)). Это удобно для транзакционных запросов («достать заказ целиком», «обновить одну строку»), но неэффективно для аналитики («сумма по одному столбцу от миллиарда строк»). **Колоночное хранение** (column store) хранит каждый столбец отдельно. Модуль показывает разницу расчётом и на реальных страницах PostgreSQL 17.5.

## Две раскладки

| | Строчное | Колоночное |
|---|---|---|
| Порядок | `(id₁, a₁, b₁), (id₂, a₂, b₂), …` | `id₁, id₂, …`, затем `a₁, a₂, …`, затем `b₁, b₂, …` |
| Прочитать строку целиком | одно место | по одному значению из каждого столбца |
| Просуммировать один столбец | читаются все столбцы | читается один столбец |
| Сжатие | значения разных типов подряд — хуже | однотипные значения подряд — лучше |
| Вставка строки | одна запись | запись в каждый столбец |

```mermaid
flowchart TB
    subgraph ROW["Строчная раскладка"]
        direction LR
        r1["1, 10, x"] --- r2["2, 20, y"] --- r3["3, 30, z"]
    end
    subgraph COL["Колоночная раскладка"]
        direction LR
        c1["1, 2, 3"] --- c2["10, 20, 30"] --- c3["x, y, z"]
    end
```

Расчёт для 1 000 000 строк по 8 столбцов, каждое значение 8 байт:

| Запрос | Колоночная читает | Строчная читает |
|---|---|---|
| `SELECT sum(c3)` (1 столбец, все строки) | 8 000 000 байт, один непрерывный массив | 64 000 000 байт |
| `SELECT * WHERE id = 42` (все столбцы, 1 строка) | 64 байта в 8 разных местах | 64 байта в одном месте |

Для суммы по столбцу строчная раскладка проходит по всем миллиону кортежей и берёт из каждого одно значение: читать приходится в 8 раз больше нужного. Выигрыш колоночной растёт вместе с числом столбцов.

Обратная ситуация — достать целую строку по ключу: в колоночной раскладке для этого нужно обратиться к восьми разным массивам, и это дороже, чем один непрерывный кортеж. Поэтому OLTP-системы хранят строки, а аналитические (OLAP) — столбцы.


## Строчное хранение читает лишнее

В PostgreSQL ([модуль 01](../01-storage-and-pages/basics.ru.md)) таблица `wide` имеет 8 столбцов, а `narrow` — только нужный нам `c3` (по 300 000 строк):

```sql
SELECT relname, relpages, pg_size_pretty(pg_relation_size(oid)) AS size FROM pg_class WHERE relname IN ('wide', 'narrow') AND relnamespace = 'di10'::regnamespace ORDER BY relname;
```

```text
 relname | relpages | size
---------+----------+-------
 narrow  |     1328 | 10 MB
 wide    |     3410 | 27 MB
(2 rows)
```

Запрос `SELECT sum(c3)` к обеим таблицам:

```sql
SET max_parallel_workers_per_gather = 0;
EXPLAIN (ANALYZE, BUFFERS, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT sum(c3) FROM wide;
EXPLAIN (ANALYZE, BUFFERS, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT sum(c3) FROM narrow;
```

```text
                     QUERY PLAN
-----------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   Buffers: shared hit=3410
   ->  Seq Scan on wide (actual rows=300000 loops=1)
         Buffers: shared hit=3410
 Planning:
   Buffers: shared hit=30
(6 rows)

                      QUERY PLAN
-------------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   Buffers: shared hit=1328
   ->  Seq Scan on narrow (actual rows=300000 loops=1)
         Buffers: shared hit=1328
 Planning:
   Buffers: shared hit=4
(6 rows)
```

Из `wide` пришлось прочитать все 3410 страниц таблицы, хотя нужен один столбец; из `narrow` — 1328. Строчное хранение читает страницу целиком, а в ней столбцы лежат рядом. Размер строки:

```sql
SELECT lp_len AS row_bytes, t_hoff AS header_bytes, lp_len - t_hoff AS data_bytes FROM heap_page_items(get_raw_page('wide', 0)) LIMIT 1;
SELECT 4 + 4 + 7 * 8 AS id_padding_and_seven_bigints;
```

```text
 row_bytes | header_bytes | data_bytes
-----------+--------------+------------
        88 |           24 |         64
(1 row)

 id_padding_and_seven_bigints
------------------------------
                           64
(1 row)
```

Строка занимает 88 байт: заголовок 24 байта, а данные — 64 (4 байта `id`, 4 байта выравнивания и 7 значений `bigint` по 8). Заголовок и выравнивание — накладные расходы строчной раскладки: при узких строках они сравнимы с самими данными.

## Индекс как «столбец»

Если создать индекс по `c3`, то запросу хватит индекса без обращения к таблице (`Index Only Scan`):

```sql
CREATE INDEX wide_c3 ON wide (c3);
VACUUM wide;
SET max_parallel_workers_per_gather = 0;
EXPLAIN (ANALYZE, BUFFERS, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT sum(c3) FROM wide;
SELECT pg_size_pretty(pg_relation_size('wide_c3')) AS index_size, pg_size_pretty(pg_relation_size('wide')) AS table_size;
```

```text
                                QUERY PLAN
--------------------------------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   Buffers: shared hit=1 read=252
   ->  Index Only Scan using wide_c3 on wide (actual rows=300000 loops=1)
         Heap Fetches: 0
         Buffers: shared hit=1 read=252
 Planning:
   Buffers: shared hit=21
(7 rows)

 index_size | table_size
------------+------------
 2032 kB    | 27 MB
(1 row)
```

Теперь прочитано 253 страницы (1 + 252), а не 3410, индекс занимает 2032 кБ при таблице в 27 МБ. По сути индекс — это узкая копия одного столбца, упорядоченная по значению. Колоночное хранилище делает то же самое для **каждого** столбца, но без накладных расходов дерева.

## Что запомнить

- Строчное хранение: строка рядом — хорошо для OLTP, но запрос по одному столбцу читает всю таблицу (3410 страниц против 1328 для узкой).
- Колоночное: столбец рядом — читается только нужное, но сборка строки дороже.
- Строка PostgreSQL: 24 байта заголовка + данные + выравнивание.
- Покрывающий индекс (`Index Only Scan`) частично даёт то же, что колоночная раскладка.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Database Page Layout](https://www.postgresql.org/docs/17/storage-page-layout.html)
- [PostgreSQL 17: Index-Only Scans and Covering Indexes](https://www.postgresql.org/docs/17/indexes-index-only-scans.html)
- [ClickHouse: MergeTree table engine](https://clickhouse.com/docs/engines/table-engines/mergetree-family/mergetree)
- [Apache Parquet: File Format (documentation)](https://parquet.apache.org/docs/file-format/)
- [Apache Parquet: Encodings](https://parquet.apache.org/docs/file-format/data-pages/encodings/)
- Abadi, Madden, Hachem. Column-Stores vs. Row-Stores: How Different Are They Really?, SIGMOD 2008
- Stonebraker et al. C-Store: A Column-oriented DBMS, VLDB 2005
- Alex Petrov. Database Internals, chapter 1 (O'Reilly)
