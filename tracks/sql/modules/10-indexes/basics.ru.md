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
updated: 2026-12-24
---

# Индексы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [DDL и ограничения](../06-ddl-and-constraints/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 06](../06-ddl-and-constraints/basics.ru.md) первичный ключ создавал индекс неявно, а в [модуле 09](../09-set-operations-and-conditionals/basics.ru.md) запросы стали сложнее. Теперь важно, как быстро они работают на больших таблицах. К концу модуля читатель умеет:

- читать простой план `EXPLAIN` и отличать `Seq Scan` от `Index Scan`;
- создавать одиночные, составные, частичные и индексы по выражению;
- оценивать цену индекса и понимать, когда он не нужен.

## Модель: оглавление книги

**Индекс** (index) — отдельная структура, которая хранит значения столбца в отсортированном виде со ссылками на строки таблицы. Аналогия — оглавление или алфавитный указатель в книге: чтобы найти тему, не нужно листать все страницы. Платой служит место (указатель занимает страницы) и время записи (при каждом изменении указатель обновляется). Основной тип в PostgreSQL — **B-дерево** (B-tree): сбалансированное дерево, где поиск, диапазон и сортировка работают без чтения всей таблицы. Без подходящего индекса остаётся **`Seq Scan`** — последовательное чтение всей таблицы.

```mermaid
flowchart LR
  Q["WHERE email = ..."] --> P{"planner"}
  P -->|"no index"| S["Seq Scan: read all pages"]
  P -->|"index"| I["B-tree lookup"]
  I --> H["fetch the row from the table"]
```

## Подготовка

Модуль работает с двумя таблицами: `users` (100 000 строк: `id`, `email`, `country` из пяти значений, `age` 18–77, `created`, `active` — истина у 90%, `tags text[]`) и `logs` (200 000 строк с монотонно растущим `ts`). Данные детерминированы, после загрузки выполнен `VACUUM ANALYZE`. Планы строятся командой `EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)`: оценки стоимости и время убраны, потому что зависят от машины.

```sql
CREATE TABLE users AS
SELECT g AS id,
       'u' || g || '@x.com' AS email,
       (ARRAY['DE','FR','ES','IT','PL'])[1 + g % 5] AS country,
       18 + g % 60 AS age,
       DATE '2020-01-01' + g % 2000 AS created,
       g % 10 <> 0 AS active,
       ARRAY['t' || (g % 7), 't' || (g % 11)] AS tags
FROM generate_series(1, 100000) AS g;
ALTER TABLE users ADD PRIMARY KEY (id);
CREATE TABLE logs AS
SELECT g AS id, TIMESTAMP '2026-01-01' + g * interval '1 second' AS ts, 'event ' || g % 20 AS msg
FROM generate_series(1, 200000) AS g;
VACUUM ANALYZE users;
VACUUM ANALYZE logs;
```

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
 10 MB      | 3104 kB     | 2208 kB
(1 row)
```

Индекс по `email` — 3 МБ при таблице 10 МБ. Каждый `INSERT`, а также `UPDATE` проиндексированного столбца обновляют все индексы. Поэтому индексы создают под реальные запросы, а не «на всякий случай».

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
   Heap Blocks: exact=1235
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
   Heap Blocks: exact=1235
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
   Heap Blocks: exact=1235
   ->  Bitmap Index Scan on users_country_age_idx (actual rows=1667 loops=1)
         Index Cond: (age = 33)
(5 rows)
```

Впрочем, обратите внимание на `Heap Blocks: exact=1235` в нескольких планах: подходящие строки (каждая 60-я) разбросаны по всем 1235 страницам таблицы, поэтому индекс не уменьшил объём чтения таблицы. Индекс помогает, когда нужная доля строк мала **и** они не размазаны по всем страницам.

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
   Sort Method: quicksort  Memory: 192kB
   ->  Bitmap Heap Scan on users (actual rows=1666 loops=1)
         Recheck Cond: ((country = 'DE'::text) AND (age > 70))
         Heap Blocks: exact=1234
         ->  Bitmap Index Scan on users_country_age_idx (actual rows=1666 loops=1)
               Index Cond: ((country = 'DE'::text) AND (age > 70))
(8 rows)
```

## Сценарий: четыре способа ускорить поиск

Четыре типичные ситуации на таблицах `users` и `logs`: поиск по выражению, запрос, которому хватает индекса, частичный индекс для редкой выборки и диапазон по монотонному столбцу. Параллельные планы отключены, чтобы планы были одинаковыми от запуска к запуску.

```sql
SET max_parallel_workers_per_gather = 0;
-- 1. A function on the column hides it from a plain index
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE lower(email) = 'u7@x.com';
CREATE INDEX users_email_idx ON users (email);
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE lower(email) = 'u7@x.com';
CREATE INDEX users_lower_email_idx ON users (lower(email));
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE lower(email) = 'u7@x.com';

-- 2. A covering query: both columns are in the index, the table is not read
CREATE INDEX users_country_age_idx ON users (country, age);
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT country, age FROM users WHERE country = 'DE' AND age = 33;

-- 3. A partial index: only the rows the query needs
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE NOT active AND created < DATE '2020-03-01';
CREATE INDEX users_inactive_idx ON users (created) WHERE NOT active;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE NOT active AND created < DATE '2020-03-01';
SELECT pg_size_pretty(pg_relation_size('users_inactive_idx')) AS partial_size, pg_size_pretty(pg_relation_size('users_email_idx')) AS full_size;

-- 4. A range over a monotonic column
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT count(*) FROM logs WHERE ts >= '2026-01-02 00:00' AND ts < '2026-01-02 00:01';
CREATE INDEX logs_ts_idx ON logs (ts);
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT count(*) FROM logs WHERE ts >= '2026-01-02 00:00' AND ts < '2026-01-02 00:01';
```

```text
SET max_parallel_workers_per_gather = 0;
SET
-- 1. A function on the column hides it from a plain index
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE lower(email) = 'u7@x.com';
                 QUERY PLAN                  
---------------------------------------------
 Seq Scan on users (actual rows=1 loops=1)
   Filter: (lower(email) = 'u7@x.com'::text)
   Rows Removed by Filter: 99999
(3 rows)

CREATE INDEX users_email_idx ON users (email);
CREATE INDEX
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE lower(email) = 'u7@x.com';
                 QUERY PLAN                  
---------------------------------------------
 Seq Scan on users (actual rows=1 loops=1)
   Filter: (lower(email) = 'u7@x.com'::text)
   Rows Removed by Filter: 99999
(3 rows)

CREATE INDEX users_lower_email_idx ON users (lower(email));
CREATE INDEX
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE lower(email) = 'u7@x.com';
                                QUERY PLAN                                
--------------------------------------------------------------------------
 Bitmap Heap Scan on users (actual rows=1 loops=1)
   Recheck Cond: (lower(email) = 'u7@x.com'::text)
   Heap Blocks: exact=1
   ->  Bitmap Index Scan on users_lower_email_idx (actual rows=1 loops=1)
         Index Cond: (lower(email) = 'u7@x.com'::text)
(5 rows)

-- 2. A covering query: both columns are in the index, the table is not read
CREATE INDEX users_country_age_idx ON users (country, age);
CREATE INDEX
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT country, age FROM users WHERE country = 'DE' AND age = 33;
                                   QUERY PLAN                                    
---------------------------------------------------------------------------------
 Index Only Scan using users_country_age_idx on users (actual rows=1667 loops=1)
   Index Cond: ((country = 'DE'::text) AND (age = 33))
   Heap Fetches: 0
(3 rows)

-- 3. A partial index: only the rows the query needs
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE NOT active AND created < DATE '2020-03-01';
                         QUERY PLAN                          
-------------------------------------------------------------
 Seq Scan on users (actual rows=300 loops=1)
   Filter: ((NOT active) AND (created < '2020-03-01'::date))
   Rows Removed by Filter: 99700
(3 rows)

CREATE INDEX users_inactive_idx ON users (created) WHERE NOT active;
CREATE INDEX
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE NOT active AND created < DATE '2020-03-01';
                               QUERY PLAN                                
-------------------------------------------------------------------------
 Bitmap Heap Scan on users (actual rows=300 loops=1)
   Recheck Cond: ((created < '2020-03-01'::date) AND (NOT active))
   Heap Blocks: exact=81
   ->  Bitmap Index Scan on users_inactive_idx (actual rows=300 loops=1)
         Index Cond: (created < '2020-03-01'::date)
(5 rows)

SELECT pg_size_pretty(pg_relation_size('users_inactive_idx')) AS partial_size, pg_size_pretty(pg_relation_size('users_email_idx')) AS full_size;
 partial_size | full_size 
--------------+-----------
 88 kB        | 3104 kB
(1 row)

-- 4. A range over a monotonic column
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT count(*) FROM logs WHERE ts >= '2026-01-02 00:00' AND ts < '2026-01-02 00:01';
                                                                 QUERY PLAN                                                                 
--------------------------------------------------------------------------------------------------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   ->  Seq Scan on logs (actual rows=60 loops=1)
         Filter: ((ts >= '2026-01-02 00:00:00'::timestamp without time zone) AND (ts < '2026-01-02 00:01:00'::timestamp without time zone))
         Rows Removed by Filter: 199940
(4 rows)

CREATE INDEX logs_ts_idx ON logs (ts);
CREATE INDEX
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT count(*) FROM logs WHERE ts >= '2026-01-02 00:00' AND ts < '2026-01-02 00:01';
                                                                   QUERY PLAN                                                                   
------------------------------------------------------------------------------------------------------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   ->  Index Only Scan using logs_ts_idx on logs (actual rows=60 loops=1)
         Index Cond: ((ts >= '2026-01-02 00:00:00'::timestamp without time zone) AND (ts < '2026-01-02 00:01:00'::timestamp without time zone))
         Heap Fetches: 0
(4 rows)
```

### Разбор

- Запрос 1: индекс по `email` не помогает запросу по `lower(email)`: в плане остался `Seq Scan` с 99 999 отброшенными строками. Индекс по выражению `lower(email)` создаёт структуру именно для этого выражения, и план меняется на поиск по индексу.
- Запрос 2: оба столбца запроса есть в индексе `(country, age)`, поэтому `Index Only Scan` не читает таблицу; `Heap Fetches: 0` означает, что ни одной страницы таблицы не потребовалось (карта видимости заполнена после `VACUUM`).
- Запрос 3: неактивных пользователей 10%, а нужны лишь 300 из них. Частичный индекс `WHERE NOT active` содержит только такие строки и занимает 88 kB против 3104 kB полного индекса по `email`.
- Запрос 4: диапазон за одну минуту выбирает 60 строк из 200 000. Без индекса читается вся таблица, с индексом по `ts` достаточно `Index Only Scan` по 60 записям.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| точечный поиск по уникальному значению | B-дерево по столбцу | — |
| фильтр по нескольким столбцам вместе | составной индекс, порядок — от самого частого равенства | отдельные индексы на каждый столбец, если запросы всегда с обоими |
| редкая выборка из большой таблицы (неактивные, неоплаченные) | частичный индекс `WHERE …` | полный индекс по всем строкам |
| поиск по выражению (`lower(email)`) | индекс по выражению | функция над столбцом без индекса |
| таблица на сотни строк | индекс не нужен: `Seq Scan` быстрее | любой индекс |
| выборка 30–50% таблицы | `Seq Scan` | индекс: чтение таблицы через индекс дороже |
| часто пишущая таблица | минимум индексов | индекс «на всякий случай» |

Сравнение с аналогами: Индекс — главный инструмент ускорения чтения, но не единственный: можно переписать запрос ([модуль 07](../07-subqueries-and-cte/basics.ru.md)), добавить кэш или хранить предрассчитанные агрегаты. Кроме B-дерева бывают GIN для массивов и полнотекстового поиска, BRIN для огромных монотонных таблиц и хеш-индексы, они разобраны на продвинутом уровне ([advanced](advanced.ru.md)). В MySQL и SQL Server индексы работают сходным образом, но кластеризованный индекс хранит саму таблицу ([диалекты](../15-dialects/basics.ru.md)); в [MongoDB](../../../mongodb/overview.ru.md) индексы по полям документов устроены похоже.

## Попробуйте сами

1. Какой план получит `SELECT * FROM users WHERE id = 5` на таблице с первичным ключом и почему?
2. Поможет ли индекс `(country, age)` запросу `WHERE age = 33`?
3. Почему индекс по выражению `lower(email)` нужен, если уже есть индекс по `email`?

<details>
<summary>Ответы</summary>

1. `Index Scan using users_pkey`: первичный ключ создаёт индекс автоматически (раздел «Без индекса и с индексом»).
2. Он может быть использован, но менее эффективно: индекс отсортирован сначала по `country`, поэтому условие только по второму столбцу не сужает поиск так же сильно (раздел «Составной индекс»).
3. Индекс хранит значения `email`, а не `lower(email)`; планировщик не может использовать его для условия над выражением, и остаётся `Seq Scan` (запрос 1 сценария).

</details>

## Итоги

- Индекс — отсортированная копия столбцов со ссылками на строки; он ускоряет поиск, диапазоны и сортировку.
- Цена индекса — место и замедление записи: каждый `INSERT` и изменение индексируемого столбца обновляет все индексы.
- В составном индексе важен порядок столбцов: эффективнее всего работают условия по ведущим столбцам.
- Частичный индекс и индекс по выражению подгоняют структуру под конкретный запрос.
- Индекс не всегда помогает: при выборке большой доли строк или на маленькой таблице `Seq Scan` быстрее.

**Дальше:** планы в этом модуле читались поверхностно. Как планировщик выбирает между вариантами и что означают остальные строки плана — в [модуле 11](../11-query-plans/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Indexes](https://www.postgresql.org/docs/17/indexes.html)
- [PostgreSQL: Multicolumn Indexes](https://www.postgresql.org/docs/17/indexes-multicolumn.html)
- [PostgreSQL: Index-Only Scans and Covering Indexes](https://www.postgresql.org/docs/17/indexes-index-only-scans.html)
- [PostgreSQL: Partial Indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
- [PostgreSQL: Index Types](https://www.postgresql.org/docs/17/indexes-types.html)
- [PostgreSQL: CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
