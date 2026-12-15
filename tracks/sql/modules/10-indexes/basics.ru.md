---
title: "Индексы: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 10-indexes
part: 2
tags: [index, b-tree, composite-index, covering-index, partial-index, gin, brin, explain, selectivity]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Индексы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [DDL и ограничения](../06-ddl-and-constraints/basics.ru.md) · **Время:** ~2 ч

PostgreSQL 17.5, вывод скопирован из запуска. Таблица `users` на 100 000 строк (`id` — первичный ключ, `email`, `country` из 5 значений, `age` 18–77, `created`, `active` — у 90% истина, `tags text[]`) и таблица `logs` на 200 000 строк с монотонным `ts`. Данные детерминированы (без `random()`), после загрузки выполнен `VACUUM ANALYZE`. Планы получены командой `EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)`: оценки стоимости и время убраны, потому что они зависят от машины; строки и узлы плана — те же, что вы увидите.

**Индекс** — отдельная структура, ускоряющая поиск по столбцам ценой места и замедления записи. Без индекса база читает всю таблицу.

## Без индекса и с индексом

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE email = 'u50000@x.com';
```

```text
                QUERY PLAN
-------------------------------------------
 Seq Scan on users (actual rows=1 loops=1)
   Filter: (email = 'u50000@x.com'::text)
   Rows Removed by Filter: 99999
(3 rows)
```

`Seq Scan` — последовательное чтение всей таблицы: 99 999 строк прочитаны и отброшены ради одной. Создадим индекс:

```sql
CREATE INDEX users_email_idx ON users (email);
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE email = 'u50000@x.com';
```

```text
                            QUERY PLAN
-------------------------------------------------------------------
 Index Scan using users_email_idx on users (actual rows=1 loops=1)
   Index Cond: (email = 'u50000@x.com'::text)
(2 rows)
```

`Index Scan` идёт по дереву к нужной строке. Первичный ключ уже имеет индекс (`users_pkey`), поэтому поиск по `id` сразу индексный:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE id BETWEEN 10 AND 12 ORDER BY id;
```

```text
                          QUERY PLAN
--------------------------------------------------------------
 Index Scan using users_pkey on users (actual rows=3 loops=1)
   Index Cond: ((id >= 10) AND (id <= 12))
(2 rows)
```

## Цена индекса

Индекс занимает место и обновляется при каждой записи:

```sql
SELECT pg_size_pretty(pg_relation_size('users')) AS table_size, pg_size_pretty(pg_relation_size('users_email_idx')) AS email_index, pg_size_pretty(pg_relation_size('users_pkey')) AS pkey_index;
```

```text
 table_size | email_index | pkey_index
------------+-------------+------------
 9096 kB    | 3104 kB     | 2208 kB
(1 row)
```

Индекс по `email` — 3 МБ при таблице 9 МБ. Каждый `INSERT`, а также `UPDATE` проиндексированного столбца обновляют все индексы. Поэтому индексы создают под реальные запросы, а не «на всякий случай».

## Составной индекс

Индекс по нескольким столбцам хранит строки, отсортированные сначала по первому, потом по второму. Запрос по двум столбцам без подходящего индекса — полный перебор:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE age = 33 AND country = 'DE';
```

```text
                    QUERY PLAN
---------------------------------------------------
 Seq Scan on users (actual rows=1667 loops=1)
   Filter: ((age = 33) AND (country = 'DE'::text))
   Rows Removed by Filter: 98333
(3 rows)
```

```sql
CREATE INDEX users_country_age_idx ON users (country, age);
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE country = 'DE' AND age = 33;
```

```text
                                 QUERY PLAN
-----------------------------------------------------------------------------
 Bitmap Heap Scan on users (actual rows=1667 loops=1)
   Recheck Cond: ((country = 'DE'::text) AND (age = 33))
   Heap Blocks: exact=1137
   ->  Bitmap Index Scan on users_country_age_idx (actual rows=1667 loops=1)
         Index Cond: ((country = 'DE'::text) AND (age = 33))
(5 rows)
```

Порядок столбцов важен: правило «левого префикса». Запрос по первому столбцу индекс использует эффективно:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE country = 'DE';
```

```text
                                  QUERY PLAN
------------------------------------------------------------------------------
 Bitmap Heap Scan on users (actual rows=20000 loops=1)
   Recheck Cond: (country = 'DE'::text)
   Heap Blocks: exact=1137
   ->  Bitmap Index Scan on users_country_age_idx (actual rows=20000 loops=1)
         Index Cond: (country = 'DE'::text)
(5 rows)
```

Запрос по одному `age` тоже может использовать этот индекс, но, по документации PostgreSQL, наиболее эффективен индекс при условиях на ведущие (левые) столбцы:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE age = 33;
```

```text
                                 QUERY PLAN
-----------------------------------------------------------------------------
 Bitmap Heap Scan on users (actual rows=1667 loops=1)
   Recheck Cond: (age = 33)
   Heap Blocks: exact=1137
   ->  Bitmap Index Scan on users_country_age_idx (actual rows=1667 loops=1)
         Index Cond: (age = 33)
(5 rows)
```

Впрочем, обратите внимание на `Heap Blocks: exact=1137` в нескольких планах: подходящие строки (каждая 60-я) разбросаны по всем 1137 страницам таблицы, поэтому индекс не уменьшил объём чтения таблицы. Индекс помогает, когда нужная доля строк мала **и** они не размазаны по всем страницам.

## Сортировка

Индекс хранит данные в порядке ключа, поэтому `ORDER BY ... LIMIT` по проиндексированному столбцу не требует сортировки:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id, email FROM users ORDER BY id LIMIT 3;
```

```text
                             QUERY PLAN
--------------------------------------------------------------------
 Limit (actual rows=3 loops=1)
   ->  Index Scan using users_pkey on users (actual rows=3 loops=1)
(2 rows)
```

Без подходящего индекса нужна сортировка (`top-N heapsort` держит только 3 лучшие строки):

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id, age FROM users ORDER BY age, id LIMIT 3;
```

```text
                         QUERY PLAN
------------------------------------------------------------
 Limit (actual rows=3 loops=1)
   ->  Sort (actual rows=3 loops=1)
         Sort Key: age, id
         Sort Method: top-N heapsort  Memory: 25kB
         ->  Seq Scan on users (actual rows=100000 loops=1)
(5 rows)
```

Многоколоночный индекс упорядочивает по `(country, age)`, но `Bitmap Heap Scan` читает таблицу по страницам и теряет порядок, поэтому после него нужен `Sort`:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE country = 'DE' AND age > 70 ORDER BY age;
```

```text
                                    QUERY PLAN
-----------------------------------------------------------------------------------
 Sort (actual rows=1666 loops=1)
   Sort Key: age
   Sort Method: quicksort  Memory: 179kB
   ->  Bitmap Heap Scan on users (actual rows=1666 loops=1)
         Recheck Cond: ((country = 'DE'::text) AND (age > 70))
         Heap Blocks: exact=1136
         ->  Bitmap Index Scan on users_country_age_idx (actual rows=1666 loops=1)
               Index Cond: ((country = 'DE'::text) AND (age > 70))
(8 rows)
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Indexes](https://www.postgresql.org/docs/17/indexes.html)
- [PostgreSQL: Multicolumn Indexes](https://www.postgresql.org/docs/17/indexes-multicolumn.html)
- [PostgreSQL: Index-Only Scans and Covering Indexes](https://www.postgresql.org/docs/17/indexes-index-only-scans.html)
- [PostgreSQL: Partial Indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
- [PostgreSQL: Index Types](https://www.postgresql.org/docs/17/indexes-types.html)
- [PostgreSQL: CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
