---
title: "Другие индексные структуры: продвинутая теория"
lang: ru
track: databases-internals
kind: module
doc: advanced
slug: 14-other-index-structures
part: 3
tags: [hash-index, gin, gist, brin, bitmap-index, inverted-index, full-text-search, r-tree, trigram, exclusion-constraint, bloom-filter]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Другие индексные структуры: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## GIN: быстрый поиск ценой медленной вставки

Одна строка может породить много записей в индексе (по одной на каждый термин), поэтому вставки в GIN дороже. PostgreSQL откладывает часть работы: новые записи сначала попадают в **очередь ожидания** (pending list), а в основную структуру переносятся позже — при `VACUUM` или когда очередь переполнится (параметр `fastupdate`, лимит `gin_pending_list_limit`).

```sql
SELECT n_pending_pages, n_pending_tuples FROM gin_metapage_info(get_raw_page('di14.posts_tags_gin', 0));
INSERT INTO posts (tags, body) SELECT ARRAY['new','tag'], 'x' FROM generate_series(1, 50);
SELECT n_pending_pages, n_pending_tuples FROM gin_metapage_info(get_raw_page('di14.posts_tags_gin', 0));
VACUUM posts;
SELECT n_pending_pages, n_pending_tuples FROM gin_metapage_info(get_raw_page('di14.posts_tags_gin', 0));
```

```text
 n_pending_pages | n_pending_tuples
-----------------+------------------
               0 |                0
(1 row)

 n_pending_pages | n_pending_tuples
-----------------+------------------
               1 |               50
(1 row)

 n_pending_pages | n_pending_tuples
-----------------+------------------
               0 |                0
(1 row)
```

Сразу после вставки 50 строк в очереди 1 страница и 50 записей; после `VACUUM` очередь пуста. Поиск при непустой очереди тоже просматривает очередь (⚠️ по документации), поэтому слишком длинная очередь замедляет запросы.

## Триграммы: `LIKE '%…%'` с индексом

B-дерево не помогает при `LIKE '%7alph%'`: шаблон начинается с подстановки. Расширение `pg_trgm` разбивает строку на **триграммы** (последовательности из трёх символов), а GIN по триграммам находит кандидатов:

```sql
CREATE TABLE words AS SELECT 'word' || g || (ARRAY['alpha','beta','gamma'])[1 + g % 3] AS w FROM generate_series(1, 50000) g;
SELECT show_trgm('cat');
EXPLAIN (COSTS OFF) SELECT count(*) FROM words WHERE w LIKE '%7alph%';
CREATE INDEX words_trgm ON words USING gin (w gin_trgm_ops);
ANALYZE words;
EXPLAIN (COSTS OFF) SELECT count(*) FROM words WHERE w LIKE '%7alph%';
SELECT count(*) FROM words WHERE w LIKE '%7alph%';
```

```text
        show_trgm
-------------------------
 {"  c"," ca","at ",cat}
(1 row)

               QUERY PLAN
----------------------------------------
 Aggregate
   ->  Seq Scan on words
         Filter: (w ~~ '%7alph%'::text)
(3 rows)

                    QUERY PLAN
--------------------------------------------------
 Aggregate
   ->  Bitmap Heap Scan on words
         Recheck Cond: (w ~~ '%7alph%'::text)
         ->  Bitmap Index Scan on words_trgm
               Index Cond: (w ~~ '%7alph%'::text)
(5 rows)

 count
-------
  1666
(1 row)
```

Без индекса — `Seq Scan`; с `gin_trgm_ops` — `Bitmap Index Scan on words_trgm`. `show_trgm('cat')` показывает, как слово `cat` дополняется пробелами и разбивается: `"  c"`, `" ca"`, `at `, `cat`. Условие перепроверяется по таблице (`Recheck Cond`), потому что совпадение триграмм — необходимое, но не достаточное условие.

## GiST: дерево для «обобщённых» запросов

**GiST** (Generalized Search Tree) — каркас сбалансированного дерева, в котором тип данных сам определяет, как объединять значения в «ограничивающую область» узла и как проверять пересечение. Так индексируются диапазоны, геометрия, ближайшие соседи. Классический пример — **R-дерево** (R-tree): узлы хранят ограничивающие прямоугольники дочерних узлов, а запрос заходит только в те поддеревья, чей прямоугольник пересекает запрос. Упрощённая модель — равномерная сетка:

```python
import random
random.seed(2)
points = [(random.uniform(0, 1000), random.uniform(0, 1000)) for _ in range(100_000)]

class Grid:
    """A uniform grid: a very simple spatial index. A query visits only the cells that overlap the rectangle."""
    def __init__(self, points, cell=50):
        self.cell, self.cells = cell, {}
        for p in points:
            self.cells.setdefault((int(p[0] // cell), int(p[1] // cell)), []).append(p)

    def query(self, x1, y1, x2, y2):
        c, found, visited = self.cell, [], 0
        for cx in range(int(x1 // c), int(x2 // c) + 1):
            for cy in range(int(y1 // c), int(y2 // c) + 1):
                for p in self.cells.get((cx, cy), []):
                    visited += 1
                    if x1 <= p[0] <= x2 and y1 <= p[1] <= y2:
                        found.append(p)
        return found, visited
```

```python
# (points, Grid from above)
grid = Grid(points)
found, visited = grid.query(100, 100, 150, 150)
scan = [p for p in points if 100 <= p[0] <= 150 and 100 <= p[1] <= 150]
print("grid : points returned =", len(found), " points examined =", visited)
print("scan : points returned =", len(scan), " points examined =", len(points))
print("same answer:", sorted(found) == sorted(scan))
```

```text
grid : points returned = 272  points examined = 981
scan : points returned = 272  points examined = 100000
same answer: True
```

Запрос по области 50×50 просмотрел 981 из 100 000 точек и вернул те же 272, что и полный перебор. R-дерево делает то же с адаптивными, вложенными прямоугольниками, поэтому не страдает от неравномерных данных. В PostgreSQL:

```sql
CREATE TABLE places (id int, p point);
INSERT INTO places SELECT g, point((g::bigint * 7919) % 1000, (g::bigint * 104729) % 1000) FROM generate_series(1, 100000) g;
CREATE INDEX places_gist ON places USING gist (p);
ANALYZE places;
EXPLAIN (COSTS OFF) SELECT count(*) FROM places WHERE p <@ box '((100,100),(150,150))';
SELECT count(*) FROM places WHERE p <@ box '((100,100),(150,150))';
EXPLAIN (COSTS OFF) SELECT id FROM places ORDER BY p <-> point '(500,500)' LIMIT 3;
```

```text
                         QUERY PLAN
-------------------------------------------------------------
 Aggregate
   ->  Bitmap Heap Scan on places
         Recheck Cond: (p <@ '(150,150),(100,100)'::box)
         ->  Bitmap Index Scan on places_gist
               Index Cond: (p <@ '(150,150),(100,100)'::box)
(5 rows)

 count
-------
   100
(1 row)

                  QUERY PLAN
----------------------------------------------
 Limit
   ->  Index Scan using places_gist on places
         Order By: (p <-> '(500,500)'::point)
(3 rows)
```

Область найдена через `places_gist`; запрос ближайших соседей `ORDER BY p <-> point` тоже использует индекс (`Order By` в плане): B-дерево так не умеет. Размеры:

```sql
SELECT pg_size_pretty(pg_relation_size('di14.places_gist')) AS gist_size, pg_size_pretty(pg_relation_size('di14.places')) AS table_size;
```

```text
 gist_size | table_size
-----------+------------
 7224 kB   | 5096 kB
(1 row)
```

Индекс GiST по 100 000 точек (7224 kB) больше самой таблицы (5096 kB).

### Ограничение исключения (exclusion constraint)

GiST позволяет объявить ограничение «никакие две строки не пересекаются» — то, что `UNIQUE` выразить не может:

```sql
CREATE TABLE booking (room int, during tstzrange);
ALTER TABLE booking ADD CONSTRAINT no_overlap EXCLUDE USING gist (room WITH =, during WITH &&);
INSERT INTO booking VALUES (1, '[2025-01-01 10:00, 2025-01-01 12:00)');
INSERT INTO booking VALUES (1, '[2025-01-01 12:00, 2025-01-01 14:00)');
INSERT INTO booking VALUES (2, '[2025-01-01 11:00, 2025-01-01 13:00)');
INSERT INTO booking VALUES (1, '[2025-01-01 11:30, 2025-01-01 12:30)');
SELECT room, during FROM booking ORDER BY room, during;
```

```text
ERROR:  conflicting key value violates exclusion constraint "no_overlap"
DETAIL:  Key (room, during)=(1, ["2025-01-01 11:30:00+00","2025-01-01 12:30:00+00")) conflicts with existing key (room, during)=(1, ["2025-01-01 10:00:00+00","2025-01-01 12:00:00+00")).
 room |                       during
------+-----------------------------------------------------
    1 | ["2025-01-01 10:00:00+00","2025-01-01 12:00:00+00")
    1 | ["2025-01-01 12:00:00+00","2025-01-01 14:00:00+00")
    2 | ["2025-01-01 11:00:00+00","2025-01-01 13:00:00+00")
(3 rows)
```

Брони одной комнаты `[10:00, 12:00)` и `[12:00, 14:00)` не пересекаются и вставлены; бронь `[11:30, 12:30)` пересекает первую и отклонена. Бронь на другую комнату принята.

## BRIN: индекс размером в крошку

**BRIN** (Block Range Index) хранит для каждого диапазона страниц таблицы только **минимум и максимум** столбца. Работает, если значения **коррелируют с физическим порядком** строк (например, время добавления в журнал):

```sql
CREATE TABLE logs (id bigserial, ts timestamptz, msg text);
INSERT INTO logs (ts, msg) SELECT TIMESTAMPTZ '2025-01-01' + g * interval '1 second', 'm' || g FROM generate_series(1, 500000) g;
CREATE INDEX logs_btree ON logs (ts);
CREATE INDEX logs_brin ON logs USING brin (ts) WITH (pages_per_range = 32);
ANALYZE logs;
SELECT c.relname, pg_size_pretty(pg_relation_size(c.oid)) AS size FROM pg_class c
WHERE c.relnamespace = 'di14'::regnamespace AND c.relname IN ('logs_btree', 'logs_brin', 'logs') ORDER BY c.relname;
```

```text
  relname   | size
------------+-------
 logs       | 25 MB
 logs_brin  | 24 kB
 logs_btree | 11 MB
(3 rows)
```

B-дерево по 500 000 меток времени занимает 11 MB, BRIN — 24 kB (в ~450 раз меньше). Запрос по узкому диапазону:

```sql
DROP INDEX logs_btree;
EXPLAIN (COSTS OFF) SELECT count(*) FROM logs WHERE ts >= '2025-01-03' AND ts < '2025-01-03 00:10';
SELECT count(*) FROM logs WHERE ts >= '2025-01-03' AND ts < '2025-01-03 00:10';
```

```text
                                                                      QUERY PLAN
------------------------------------------------------------------------------------------------------------------------------------------------------
 Aggregate
   ->  Bitmap Heap Scan on logs
         Recheck Cond: ((ts >= '2025-01-03 00:00:00+00'::timestamp with time zone) AND (ts < '2025-01-03 00:10:00+00'::timestamp with time zone))
         ->  Bitmap Index Scan on logs_brin
               Index Cond: ((ts >= '2025-01-03 00:00:00+00'::timestamp with time zone) AND (ts < '2025-01-03 00:10:00+00'::timestamp with time zone))
(5 rows)

 count
-------
   600
(1 row)
```

План — `Bitmap Index Scan on logs_brin` и `Bitmap Heap Scan`. Индекс неточный: он называет диапазоны страниц, где значение **может** быть. Поэтому в плане с `ANALYZE`:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT count(*) FROM logs WHERE ts >= '2025-01-03' AND ts < '2025-01-03 00:10';
```

```text
                                                                      QUERY PLAN
------------------------------------------------------------------------------------------------------------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   ->  Bitmap Heap Scan on logs (actual rows=600 loops=1)
         Recheck Cond: ((ts >= '2025-01-03 00:00:00+00'::timestamp with time zone) AND (ts < '2025-01-03 00:10:00+00'::timestamp with time zone))
         Rows Removed by Index Recheck: 4424
         Heap Blocks: lossy=32
         ->  Bitmap Index Scan on logs_brin (actual rows=320 loops=1)
               Index Cond: ((ts >= '2025-01-03 00:00:00+00'::timestamp with time zone) AND (ts < '2025-01-03 00:10:00+00'::timestamp with time zone))
(7 rows)
```

`Heap Blocks: lossy=32` — прочитан один диапазон из 32 страниц, а `Rows Removed by Index Recheck` — строки из этого диапазона, не подошедшие под условие. Если же порядок строк перемешан, у каждого диапазона широкие минимум и максимум, и индекс бесполезен:

```sql
CREATE TABLE shuffled AS SELECT * FROM logs ORDER BY random();
CREATE INDEX shuffled_brin ON shuffled USING brin (ts) WITH (pages_per_range = 32);
ANALYZE shuffled;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT count(*) FROM shuffled WHERE ts >= '2025-01-03' AND ts < '2025-01-03 00:10';
```

```text
                                                                       QUERY PLAN
--------------------------------------------------------------------------------------------------------------------------------------------------------
 Finalize Aggregate (actual rows=1 loops=1)
   ->  Gather (actual rows=3 loops=1)
         Workers Planned: 2
         Workers Launched: 2
         ->  Partial Aggregate (actual rows=1 loops=3)
               ->  Parallel Seq Scan on shuffled (actual rows=200 loops=3)
                     Filter: ((ts >= '2025-01-03 00:00:00+00'::timestamp with time zone) AND (ts < '2025-01-03 00:10:00+00'::timestamp with time zone))
                     Rows Removed by Filter: 166467
(8 rows)
```

Для перемешанной копии таблицы планировщик выбрал параллельное последовательное чтение: BRIN здесь ничего не отсекает.

## Bloom: много столбцов в одном индексе

Расширение `bloom` строит индекс на **фильтре Блума** для запросов по произвольным подмножествам столбцов с проверкой на равенство:

```sql
CREATE TABLE wide (a int, b int, c int, d int, e int);
INSERT INTO wide SELECT (random()*1000)::int, (random()*1000)::int, (random()*1000)::int, (random()*1000)::int, (random()*1000)::int FROM generate_series(1, 200000);
CREATE INDEX wide_bloom ON wide USING bloom (a, b, c, d, e);
ANALYZE wide;
SET enable_seqscan = off;
EXPLAIN (COSTS OFF) SELECT count(*) FROM wide WHERE c = 5 AND e = 7;
RESET enable_seqscan;
SELECT pg_size_pretty(pg_relation_size('di14.wide_bloom')) AS bloom_size, pg_size_pretty(pg_relation_size('di14.wide')) AS table_size;
```

```text
                   QUERY PLAN
-------------------------------------------------
 Aggregate
   ->  Bitmap Heap Scan on wide
         Recheck Cond: ((c = 5) AND (e = 7))
         ->  Bitmap Index Scan on wide_bloom
               Index Cond: ((c = 5) AND (e = 7))
(5 rows)

 bloom_size | table_size
------------+------------
 3152 kB    | 10192 kB
(1 row)
```

Один индекс по пяти столбцам обслужил запрос по двум (`c` и `e`), а B-дереву для этого нужен отдельный индекс на каждую комбинацию. Размер — 3152 kB против 10192 kB у таблицы. Фильтр Блума даёт ложноположительные срабатывания, поэтому план содержит `Recheck Cond`.

## Какие методы доступа есть

```sql
SELECT amname FROM pg_am WHERE amtype = 'i' ORDER BY amname;
```

```text
 amname
--------
 bloom
 brin
 btree
 gin
 gist
 hash
 spgist
(7 rows)
```

Это методы доступа PostgreSQL 17.5 без расширений: `btree`, `hash`, `gist`, `gin`, `spgist`, `brin` (bloom добавляется расширением).

## Как выбрать

| Задача | Метод |
|---|---|
| равенство и диапазоны, сортировка | B-дерево |
| только равенство, длинные ключи | hash (редко лучше B-дерева) |
| массивы, `jsonb`, полнотекстовый поиск | GIN |
| `LIKE '%…%'`, нечёткий поиск | GIN или GiST с `pg_trgm` |
| диапазоны, геометрия, ближайшие соседи, исключающие ограничения | GiST |
| огромные таблицы с естественным порядком (время) | BRIN |
| равенство по произвольным подмножествам столбцов | bloom |

## Чек-лист эксплуатации

- Индекс нужен не «на всё», а под конкретные запросы: проверяйте `EXPLAIN`.
- Для GIN смотрите на стоимость записи и на очередь `fastupdate`.
- BRIN применяйте, только если данные физически упорядочены; проверяйте корреляцию.
- Для `LIKE '%…%'` используйте триграммы, а не B-дерево.
- Перепроверка (`Recheck Cond`) — норма для неточных индексов, но большое число `Rows Removed by Index Recheck` — сигнал неудачного индекса.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Index Types](https://www.postgresql.org/docs/17/indexes-types.html)
- [PostgreSQL 17: GIN Indexes](https://www.postgresql.org/docs/17/gin.html)
- [PostgreSQL 17: GiST Indexes](https://www.postgresql.org/docs/17/gist.html)
- [PostgreSQL 17: BRIN Indexes](https://www.postgresql.org/docs/17/brin.html)
- [PostgreSQL 17: Hash Indexes](https://www.postgresql.org/docs/17/hash-index.html)
- [PostgreSQL 17: Full Text Search](https://www.postgresql.org/docs/17/textsearch.html)
- [PostgreSQL 17: pg_trgm](https://www.postgresql.org/docs/17/pgtrgm.html)
- [PostgreSQL 17: bloom](https://www.postgresql.org/docs/17/bloom.html)
- Guttman. R-Trees: A Dynamic Index Structure for Spatial Searching, SIGMOD 1984
- Petrov. Database Internals, part I
