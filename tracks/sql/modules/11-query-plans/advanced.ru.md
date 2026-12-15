---
title: "Планы запросов: продвинутая теория"
lang: ru
track: sql
kind: module
doc: advanced
slug: 11-query-plans
part: 2
tags: [explain, query-plan, statistics, cost-model, hash-join, nested-loop, merge-join, analyze, work-mem, query-optimization]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Планы запросов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Алгоритмы соединения

Планировщик выбирает один из трёх алгоритмов.

**Hash Join** — строит хеш-таблицу меньшей стороны и пробегает большую; хорош для больших несортированных наборов:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT c.country, count(*), sum(o.amount) FROM orders o JOIN customers c ON c.id = o.customer_id GROUP BY c.country;
```

```text
                              QUERY PLAN
-----------------------------------------------------------------------
 HashAggregate (actual rows=5 loops=1)
   Group Key: c.country
   Batches: 1  Memory Usage: 24kB
   ->  Hash Join (actual rows=100000 loops=1)
         Hash Cond: (o.customer_id = c.id)
         ->  Seq Scan on orders o (actual rows=100000 loops=1)
         ->  Hash (actual rows=10000 loops=1)
               Buckets: 16384  Batches: 1  Memory Usage: 519kB
               ->  Seq Scan on customers c (actual rows=10000 loops=1)
(9 rows)
```

Хеш-таблица `customers` (10 000 строк) заняла 519 КБ в памяти, `orders` прочитан последовательно.

**Merge Join** — сливает два отсортированных входа (сортировка может приходить из индекса). Отключим хеш и вложенный цикл настройками планировщика, чтобы увидеть его (только для экспериментов!):

```sql
SET enable_hashjoin = off; SET enable_nestloop = off;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT c.country, count(*), sum(o.amount) FROM orders o JOIN customers c ON c.id = o.customer_id GROUP BY c.country;
```

```text
                                        QUERY PLAN
-------------------------------------------------------------------------------------------
 HashAggregate (actual rows=5 loops=1)
   Group Key: c.country
   Batches: 1  Memory Usage: 24kB
   ->  Merge Join (actual rows=100000 loops=1)
         Merge Cond: (o.customer_id = c.id)
         ->  Index Scan using orders_customer_idx on orders o (actual rows=100000 loops=1)
         ->  Index Scan using customers_pkey on customers c (actual rows=10000 loops=1)
(7 rows)
```

**Nested Loop** — для каждой строки внешнего входа ищет совпадения во внутреннем; идеален, когда внешних строк мало, а внутри есть индекс. Принудительный вариант для большого соединения; обратите внимание на узел `Memoize`, кэширующий результаты поиска (`Hits: 90000`, `Misses: 10000`):

```sql
SET enable_hashjoin = off; SET enable_mergejoin = off;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT c.country, count(*), sum(o.amount) FROM orders o JOIN customers c ON c.id = o.customer_id GROUP BY c.country;
```

```text
                                          QUERY PLAN
----------------------------------------------------------------------------------------------
 HashAggregate (actual rows=5 loops=1)
   Group Key: c.country
   Batches: 1  Memory Usage: 24kB
   ->  Nested Loop (actual rows=100000 loops=1)
         ->  Seq Scan on orders o (actual rows=100000 loops=1)
         ->  Memoize (actual rows=1 loops=100000)
               Cache Key: o.customer_id
               Cache Mode: logical
               Hits: 90000  Misses: 10000  Evictions: 0  Overflows: 0  Memory Usage: 1055kB
               ->  Index Scan using customers_pkey on customers c (actual rows=1 loops=10000)
                     Index Cond: (id = o.customer_id)
(11 rows)
```

| Алгоритм | Хорош, когда | Плох, когда |
|---|---|---|
| Nested Loop | мало внешних строк, индекс на внутренней | много внешних строк без индекса |
| Hash Join | большие несортированные входы, равенство | хеш-таблица не помещается в `work_mem` (идёт на диск) |
| Merge Join | входы уже отсортированы, неравенства диапазонами | нужна дорогая сортировка |

Параметры `enable_hashjoin` и подобные — инструмент диагностики, а не настройки для production.

## Статистика

Планировщик читает `pg_stats`:

```sql
SELECT attname, n_distinct, correlation FROM pg_stats WHERE schemaname = 'm11' AND tablename = 'orders' ORDER BY attname;
```

```text
   attname   | n_distinct |  correlation
-------------+------------+---------------
 amount      |        500 | -0.0018722567
 created     |        365 |   0.011638972
 customer_id |       9987 |   0.013199853
 id          |         -1 |             1
(4 rows)
```

`n_distinct` — число различных значений (отрицательное значение — доля строк: `-1` — все различны), `correlation` — соответствие порядка значений физическому порядку строк (1 — упорядочены; рядом с 0 — вперемешку; влияет на выбор между Index Scan и Bitmap Scan). Самые частые значения:

```sql
SELECT most_common_vals, most_common_freqs FROM pg_stats WHERE schemaname = 'm11' AND tablename = 'customers' AND attname = 'country';
```

```text
 most_common_vals |   most_common_freqs
------------------+-----------------------
 {DE,FR,PL,UK,US} | {0.2,0.2,0.2,0.2,0.2}
(1 row)
```

### Коррелированные столбцы

Планировщик по умолчанию считает условия по разным столбцам независимыми и перемножает избирательности. Здесь `zip` и `city` полностью определяют друг друга, и оценка занижена в 100 раз (`rows=1` против `actual rows=100`):

```sql
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF) SELECT count(*) FROM customers WHERE zip = 'Z7' AND city = 'C7';
```

```text
                                        QUERY PLAN
-------------------------------------------------------------------------------------------
 Aggregate  (cost=214.00..214.01 rows=1 width=8) (actual rows=1 loops=1)
   ->  Seq Scan on customers  (cost=0.00..214.00 rows=1 width=0) (actual rows=100 loops=1)
         Filter: ((zip = 'Z7'::text) AND (city = 'C7'::text))
         Rows Removed by Filter: 9900
(4 rows)
```

`CREATE STATISTICS` с зависимостями исправляет оценку:

```sql
CREATE STATISTICS cust_zip_city (dependencies) ON zip, city FROM customers; ANALYZE customers;
```

```sql
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF) SELECT count(*) FROM customers WHERE zip = 'Z7' AND city = 'C7';
```

```text
                                         QUERY PLAN
---------------------------------------------------------------------------------------------
 Aggregate  (cost=214.25..214.26 rows=1 width=8) (actual rows=1 loops=1)
   ->  Seq Scan on customers  (cost=0.00..214.00 rows=100 width=0) (actual rows=100 loops=1)
         Filter: ((zip = 'Z7'::text) AND (city = 'C7'::text))
         Rows Removed by Filter: 9900
(4 rows)
```

Теперь оценка `rows=100` совпадает с фактом. План не изменился, но для соединений такая ошибка приводит к неудачным алгоритмам.

## Память: work_mem

Сортировки и хеши используют до `work_mem` на узел. Если не помещаются — идут на диск:

```sql
SET work_mem = '64kB';
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT * FROM orders ORDER BY amount, id;
```

```text
                      QUERY PLAN
-------------------------------------------------------
 Sort (actual rows=100000 loops=1)
   Sort Key: amount, id
   Sort Method: external merge  Disk: 2608kB
   ->  Seq Scan on orders (actual rows=100000 loops=1)
(4 rows)
```

```sql
SET work_mem = '64MB';
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT * FROM orders ORDER BY amount, id;
```

```text
                      QUERY PLAN
-------------------------------------------------------
 Sort (actual rows=100000 loops=1)
   Sort Key: amount, id
   Sort Method: quicksort  Memory: 6198kB
   ->  Seq Scan on orders (actual rows=100000 loops=1)
(4 rows)
```

Диск (`external merge`, 2,6 МБ) против памяти (`quicksort`, 6,2 МБ): в памяти структура занимает больше, но намного быстрее. Увеличивайте `work_mem` осторожно: он выделяется на каждый узел и каждое соединение.

## Типичные исправления

Запрос «последний заказ клиента» сортирует найденные строки:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT * FROM orders WHERE customer_id = 42 ORDER BY created DESC LIMIT 1;
```

```text
                                     QUERY PLAN
-------------------------------------------------------------------------------------
 Limit (actual rows=1 loops=1)
   ->  Sort (actual rows=1 loops=1)
         Sort Key: created DESC
         Sort Method: top-N heapsort  Memory: 25kB
         ->  Bitmap Heap Scan on orders (actual rows=10 loops=1)
               Recheck Cond: (customer_id = 42)
               Heap Blocks: exact=10
               ->  Bitmap Index Scan on orders_customer_idx (actual rows=10 loops=1)
                     Index Cond: (customer_id = 42)
(9 rows)
```

Индекс `(customer_id, created DESC)` убирает сортировку и читает одну строку:

```sql
CREATE INDEX orders_cust_created_idx ON orders (customer_id, created DESC);
```

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT * FROM orders WHERE customer_id = 42 ORDER BY created DESC LIMIT 1;
```

```text
                                    QUERY PLAN
----------------------------------------------------------------------------------
 Limit (actual rows=1 loops=1)
   ->  Index Scan using orders_cust_created_idx on orders (actual rows=1 loops=1)
         Index Cond: (customer_id = 42)
(3 rows)
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [PostgreSQL: EXPLAIN](https://www.postgresql.org/docs/17/sql-explain.html)
- [PostgreSQL: Planner Statistics](https://www.postgresql.org/docs/17/planner-stats.html)
- [PostgreSQL: Planner Method Configuration](https://www.postgresql.org/docs/17/runtime-config-query.html)
- [PostgreSQL: CREATE STATISTICS](https://www.postgresql.org/docs/17/sql-createstatistics.html)
