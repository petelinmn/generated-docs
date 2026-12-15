---
title: "Индексы: продвинутая теория"
lang: ru
track: sql
kind: module
doc: advanced
slug: 10-indexes
part: 2
tags: [index, b-tree, composite-index, covering-index, partial-index, gin, brin, explain, selectivity]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Индексы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Когда индекс не используется

**Функция над столбцом.** Индекс по `email` не помогает искать по `lower(email)`:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE lower(email) = 'u50000@x.com';
```

```text
                   QUERY PLAN
-------------------------------------------------
 Seq Scan on users (actual rows=1 loops=1)
   Filter: (lower(email) = 'u50000@x.com'::text)
   Rows Removed by Filter: 99999
(3 rows)
```

Решение — индекс по выражению:

```sql
CREATE INDEX users_lower_email_idx ON users (lower(email));
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE lower(email) = 'u50000@x.com';
```

```text
                                QUERY PLAN
--------------------------------------------------------------------------
 Bitmap Heap Scan on users (actual rows=1 loops=1)
   Recheck Cond: (lower(email) = 'u50000@x.com'::text)
   Heap Blocks: exact=1
   ->  Bitmap Index Scan on users_lower_email_idx (actual rows=1 loops=1)
         Index Cond: (lower(email) = 'u50000@x.com'::text)
(5 rows)
```

То же с арифметикой над столбцом: `id + 1 = 50001` не использует индекс по `id`, нужно писать `id = 50000`:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM users WHERE id + 1 = 50001;
```

```text
                QUERY PLAN
-------------------------------------------
 Seq Scan on users (actual rows=1 loops=1)
   Filter: ((id + 1) = 50001)
   Rows Removed by Filter: 99999
(3 rows)
```

**Низкая избирательность.** Если условию подходит почти вся таблица, последовательное чтение дешевле индекса (даже если индекс есть):

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT count(*) FROM users WHERE active;
```

```text
                     QUERY PLAN
-----------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   ->  Seq Scan on users (actual rows=90000 loops=1)
         Filter: active
         Rows Removed by Filter: 10000
(4 rows)
```

**Префикс `LIKE`.** `LIKE 'abc%'` может использовать B-tree, превращая условие в диапазон (`>= 'u5000' AND < 'u5001'`). Здесь индекс использован и покрывает запрос (Index Only Scan):

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT count(*) FROM users WHERE email LIKE 'u5000%';
```

```text
                                  QUERY PLAN
-------------------------------------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   ->  Index Only Scan using users_email_idx on users (actual rows=11 loops=1)
         Index Cond: ((email >= 'u5000'::text) AND (email < 'u5001'::text))
         Filter: (email ~~ 'u5000%'::text)
         Heap Fetches: 0
(5 rows)
```

Это сработало, потому что база создана с локалью `C`. В других локалях для `LIKE 'abc%'` нужен индекс с классом операторов `text_pattern_ops` (или `varchar_pattern_ops`).

> ⚠️ Проверить: поведение `LIKE`-индекса в локалях, отличных от `C`, взято из документации PostgreSQL и не проверялось запуском (тестовая база — в локали `C`).

## Частичный индекс

Индекс по части строк мал и быстр. Только неактивные пользователи (10%):

```sql
CREATE INDEX users_inactive_idx ON users (id) WHERE NOT active;
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT id FROM users WHERE NOT active AND id < 100;
```

```text
                                QUERY PLAN
---------------------------------------------------------------------------
 Index Only Scan using users_inactive_idx on users (actual rows=9 loops=1)
   Index Cond: (id < 100)
   Heap Fetches: 0
(3 rows)
```

```sql
SELECT pg_size_pretty(pg_relation_size('users_inactive_idx')) AS partial_index, pg_size_pretty(pg_relation_size('users_email_idx')) AS full_index;
```

```text
 partial_index | full_index
---------------+------------
 240 kB        | 3104 kB
(1 row)
```

Индекс 240 КБ против 3 МБ полного. Запрос должен содержать условие, из которого следует предикат индекса (`NOT active`).

## Покрывающий индекс и Index Only Scan

Если все нужные столбцы есть в индексе, таблицу можно не читать. `INCLUDE` добавляет столбцы в лист индекса, не делая их ключом:

```sql
CREATE INDEX users_created_incl_idx ON users (created) INCLUDE (country);
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT created, country FROM users WHERE created = DATE '2021-01-01';
```

```text
                                   QUERY PLAN
---------------------------------------------------------------------------------
 Index Only Scan using users_created_incl_idx on users (actual rows=100 loops=1)
   Index Cond: (created = '2021-01-01'::date)
   Heap Fetches: 0
(3 rows)
```

`Heap Fetches: 0` — в таблицу не заходили. Столбец `email` в индексе нет, поэтому второй запрос ходит в таблицу:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT created, email FROM users WHERE created = DATE '2021-01-01';
```

```text
                                 QUERY PLAN
-----------------------------------------------------------------------------
 Bitmap Heap Scan on users (actual rows=100 loops=1)
   Recheck Cond: (created = '2021-01-01'::date)
   Heap Blocks: exact=100
   ->  Bitmap Index Scan on users_created_incl_idx (actual rows=100 loops=1)
         Index Cond: (created = '2021-01-01'::date)
(5 rows)
```

Для `Index Only Scan` нужна карта видимости (visibility map): её заполняет `VACUUM`. На только что изменённой таблице `Heap Fetches` будет больше нуля.

## Другие типы индексов

| Тип | Для чего |
|---|---|
| B-tree (по умолчанию) | `=`, `<`, `>`, `BETWEEN`, `ORDER BY`, префикс `LIKE` |
| Hash | только `=` |
| GIN | массивы, `jsonb`, полнотекстовый поиск: «содержит» |
| GiST | геометрия, диапазоны, ближайшие соседи, exclusion |
| BRIN | очень большие таблицы с естественной упорядоченностью (время) |

GIN для массива тегов:

```sql
CREATE INDEX users_tags_gin ON users USING gin (tags);
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT count(*) FROM users WHERE tags @> ARRAY['vip'];
```

```text
                                 QUERY PLAN
----------------------------------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   ->  Bitmap Heap Scan on users (actual rows=1000 loops=1)
         Recheck Cond: (tags @> '{vip}'::text[])
         Heap Blocks: exact=1000
         ->  Bitmap Index Scan on users_tags_gin (actual rows=1000 loops=1)
               Index Cond: (tags @> '{vip}'::text[])
(6 rows)
```

BRIN хранит минимум/максимум по блокам страниц, поэтому крошечный. Сравним размеры на монотонном `ts`:

```sql
CREATE INDEX logs_ts_btree ON logs (ts); CREATE INDEX logs_ts_brin ON logs USING brin (ts);
```

```sql
SELECT pg_size_pretty(pg_relation_size('logs_ts_btree')) AS btree, pg_size_pretty(pg_relation_size('logs_ts_brin')) AS brin;
```

```text
  btree  | brin
---------+-------
 4408 kB | 24 kB
(1 row)
```

BRIN примерно в 180 раз меньше. Он даёт приблизительный результат: PostgreSQL читает блоки, а затем перепроверяет строки. Уберём B-tree и посмотрим план по BRIN:

```sql
DROP INDEX logs_ts_btree;
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT count(*) FROM logs WHERE ts >= '2026-01-02 00:00:00' AND ts < '2026-01-02 00:01:00';
```

```text
                                                                      QUERY PLAN
------------------------------------------------------------------------------------------------------------------------------------------------------
 Aggregate (actual rows=1 loops=1)
   ->  Bitmap Heap Scan on logs (actual rows=60 loops=1)
         Recheck Cond: ((ts >= '2026-01-02 00:00:00'::timestamp without time zone) AND (ts < '2026-01-02 00:01:00'::timestamp without time zone))
         Rows Removed by Index Recheck: 17348
         Heap Blocks: lossy=128
         ->  Bitmap Index Scan on logs_ts_brin (actual rows=1280 loops=1)
               Index Cond: ((ts >= '2026-01-02 00:00:00'::timestamp without time zone) AND (ts < '2026-01-02 00:01:00'::timestamp without time zone))
(7 rows)
```

`Rows Removed by Index Recheck: 17348` — цена компактности. BRIN работает, только если физический порядок строк коррелирует со значением.

## Уникальные индексы и CONCURRENTLY

Уникальный индекс обеспечивает ограничение уникальности:

```sql
CREATE UNIQUE INDEX users_email_uq ON users (email);
```

```sql
INSERT INTO users VALUES (100001, 'u1@x.com', 'DE', 20, DATE '2020-01-01', true, ARRAY['std']);
```

```text
ERROR:  duplicate key value violates unique constraint "users_email_uq"
DETAIL:  Key (email)=(u1@x.com) already exists.
```

Обычный `CREATE INDEX` блокирует запись в таблицу на время построения. `CREATE INDEX CONCURRENTLY` строит индекс без блокировки записи, но медленнее и не может выполняться внутри транзакции:

```sql
CREATE INDEX CONCURRENTLY users_age_idx ON users (age);
```

Все индексы таблицы:

```sql
SELECT indexname FROM pg_indexes WHERE schemaname = 'm10' AND tablename = 'users' ORDER BY indexname;
```

```text
       indexname
------------------------
 users_age_idx
 users_country_age_idx
 users_created_incl_idx
 users_email_idx
 users_email_uq
 users_inactive_idx
 users_lower_email_idx
 users_pkey
 users_tags_gin
(9 rows)
```

Удаление:

```sql
DROP INDEX users_age_idx;
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Indexes](https://www.postgresql.org/docs/17/indexes.html)
- [PostgreSQL: Multicolumn Indexes](https://www.postgresql.org/docs/17/indexes-multicolumn.html)
- [PostgreSQL: Index-Only Scans and Covering Indexes](https://www.postgresql.org/docs/17/indexes-index-only-scans.html)
- [PostgreSQL: Partial Indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
- [PostgreSQL: Index Types](https://www.postgresql.org/docs/17/indexes-types.html)
- [PostgreSQL: CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
