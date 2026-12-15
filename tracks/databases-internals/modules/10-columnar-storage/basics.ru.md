---
title: "Колоночное хранение: базовая теория"
lang: ru
track: databases-internals
kind: module
doc: basics
slug: 10-columnar-storage
part: 2
tags: [columnar-storage, row-store, column-store, compression, run-length-encoding, dictionary-encoding, late-materialization, olap, oltp, delta-encoding]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Колоночное хранение: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Хранение и страницы](../01-storage-and-pages/basics.ru.md), [Выполнение запросов](../05-query-execution/basics.ru.md) · **Время:** ~2 ч

Всё, что мы разбирали до сих пор, — **строчное хранение** (row store): значения одной строки лежат рядом, строки — друг за другом на страницах ([модуль 01](../01-storage-and-pages/basics.ru.md)). Это удобно для транзакционных запросов («достать заказ целиком», «обновить одну строку»), но неэффективно для аналитики («сумма по одному столбцу от миллиарда строк»). **Колоночное хранение** (column store) хранит каждый столбец отдельно. Модуль показывает разницу на модели Python 3.14 и на реальных страницах PostgreSQL 17.5. Вывод скопирован из запуска.

## Две раскладки

| | Строчное | Колоночное |
|---|---|---|
| Порядок | `(id₁, a₁, b₁), (id₂, a₂, b₂), …` | `id₁, id₂, …`, затем `a₁, a₂, …`, затем `b₁, b₂, …` |
| Прочитать строку целиком | одно место | по одному значению из каждого столбца |
| Просуммировать один столбец | читаются все столбцы | читается один столбец |
| Сжатие | значения разных типов подряд — хуже | однотипные значения подряд — лучше |
| Вставка строки | одна запись | запись в каждый столбец |

Сравним на модели: 1 000 000 строк по 8 столбцов, запрос `SELECT sum(c3)`:

```python
import time
from array import array

N, COLS = 1_000_000, 8
rows = [tuple(i * (c + 1) for c in range(COLS)) for i in range(N)]            # row store: one tuple per row
cols = [array("q", (i * (c + 1) for i in range(N))) for c in range(COLS)]     # column store: one array per column

def best_of(fn, n=3):
    t = []
    for _ in range(n):
        t0 = time.perf_counter(); r = fn(); t.append(time.perf_counter() - t0)
    return r, min(t)

r1, t_row = best_of(lambda: sum(r[3] for r in rows))        # SELECT sum(col3): walks every row
r2, t_col = best_of(lambda: sum(cols[3]))                   # reads one contiguous array
assert r1 == r2
print("bytes the query needs :", N * 8, " bytes the row layout drags through the cache:", N * COLS * 8)
print(f"row store    : {t_row * 1000:7.1f} ms")
print(f"column store : {t_col * 1000:7.1f} ms   ({t_row / t_col:.0f}x faster)")
```

```python
import time
from array import array

N, COLS = 1_000_000, 8
rows = [tuple(i * (c + 1) for c in range(COLS)) for i in range(N)]            # row store: one tuple per row
cols = [array("q", (i * (c + 1) for i in range(N))) for c in range(COLS)]     # column store: one array per column

def best_of(fn, n=3):
    t = []
    for _ in range(n):
        t0 = time.perf_counter(); r = fn(); t.append(time.perf_counter() - t0)
    return r, min(t)

r1, t_row = best_of(lambda: sum(r[3] for r in rows))        # SELECT sum(col3): walks every row
r2, t_col = best_of(lambda: sum(cols[3]))                   # reads one contiguous array
assert r1 == r2
print("bytes the query needs :", N * 8, " bytes the row layout drags through the cache:", N * COLS * 8)
print(f"row store    : {t_row * 1000:7.1f} ms")
print(f"column store : {t_col * 1000:7.1f} ms   ({t_row / t_col:.0f}x faster)")
```

```text
bytes the query needs : 8000000  bytes the row layout drags through the cache: 64000000
row store    :    29.5 ms
column store :     6.8 ms   (4x faster)
```

В строчной раскладке запрос проходит по всем миллиону кортежей и достаёт из каждого один элемент; в колоночной читает один непрерывный массив. Здесь разница около 4× по времени (число зависит от машины и языка: в базе данных, где значения лежат компактными блоками, выигрыш растёт вместе с числом столбцов). Объём данных, который нужно прочитать, отличается в 8 раз: 8 МБ против 64 МБ.

Обратная ситуация — достать целую строку по ключу:

```python
N, COLS = 1_000_000, 8
queries = {
    "SELECT sum(c3)             (1 column, all rows)": (N * 8,          N * COLS * 8),
    "SELECT * WHERE id = 42     (all columns, 1 row)": (COLS * 8,       COLS * 8),
}
for name, (col_bytes, row_bytes) in queries.items():
    print(f"{name}: column layout reads {col_bytes:>10,} B in {'8 places' if col_bytes == 64 else '1 array'}, row layout reads {row_bytes:>10,} B")
```

```text
SELECT sum(c3)             (1 column, all rows): column layout reads  8,000,000 B in 1 array, row layout reads 64,000,000 B
SELECT * WHERE id = 42     (all columns, 1 row): column layout reads         64 B in 8 places, row layout reads         64 B
```

В колоночной раскладке для этого нужно обратиться к восьми разным массивам, и это дороже, чем один непрерывный кортеж. Поэтому OLTP-системы хранят строки, а аналитические (OLAP) — столбцы.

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
