---
title: "Планы запросов: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 11-query-plans
part: 2
tags: [explain, query-plan, statistics, cost-model, hash-join, nested-loop, merge-join, analyze, work-mem, query-optimization]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# Планы запросов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Индексы](../10-indexes/basics.ru.md), [JOIN](../03-joins/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 10](../10-indexes/basics.ru.md) планы читались поверхностно: достаточно было отличить `Seq Scan` от `Index Scan`. Теперь план разбирается целиком. К концу модуля читатель умеет:

- получать план через `EXPLAIN`, `EXPLAIN ANALYZE` и `BUFFERS`;
- читать дерево плана и сравнивать оценку `rows` с реальным `actual rows`;
- объяснять, почему планировщик выбрал именно этот способ.

## Модель: маршрут навигатора

**План запроса** (query plan) — это дерево операций, по которому база выполнит запрос. SQL описывает, *что* нужно получить, а план — *как*. Аналогия — навигатор: из пункта А в пункт Б ведут несколько маршрутов, и **планировщик** (planner) оценивает каждый по **стоимости** (cost) в условных единицах и выбирает дешёвый. Оценка строится на **статистике** — сведениях о размере таблиц и распределении значений в столбцах. Неверная статистика даёт неверную оценку и неудачный маршрут, как навигатор с устаревшей картой.

```mermaid
flowchart LR
  S["SQL"] --> P["planner"]
  ST["statistics"] --> P
  P --> PL["plan tree"]
  PL --> E["executor"]
  E --> R["rows"]
```

Листья дерева — обращения к таблицам (`Seq Scan`, `Index Scan`), узлы выше — соединения, сортировки и агрегаты. Дерево читается снизу вверх: листья отдают строки родителям.

## Подготовка

Модуль работает с таблицами `customers` (10 000 строк: `id`, `name`, `country` из пяти значений, `zip`, `city`) и `orders` (100 000 строк: `id`, `customer_id`, `amount`, `created`; индекс по `customer_id`). Данные детерминированы, после загрузки выполнен `VACUUM ANALYZE`. Числа `cost=` — условные единицы планировщика, а не миллисекунды; оценки строк после `ANALYZE` зависят от выборки и на другой машине отличаются на доли процента.

```sql
CREATE TABLE customers AS
SELECT g AS id, 'Customer ' || g AS name, (ARRAY['DE','FR','ES','IT','PL'])[1 + g % 5] AS country,
       lpad((g % 900 + 100)::text, 5, '0') AS zip, 'City ' || (g % 50) AS city
FROM generate_series(1, 10000) AS g;
ALTER TABLE customers ADD PRIMARY KEY (id);
CREATE TABLE orders AS
SELECT g AS id, 1 + (g * 7) % 10000 AS customer_id,
       CASE WHEN g % 1000 < 18 THEN 501 + g % 100
            WHEN g % 1000 < 218 THEN 401 + g % 100
            ELSE 1 + g % 400 END AS amount,
       DATE '2025-01-01' + g % 365 AS created
FROM generate_series(1, 100000) AS g;
ALTER TABLE orders ADD PRIMARY KEY (id);
CREATE INDEX orders_customer_idx ON orders (customer_id);
VACUUM ANALYZE customers;
VACUUM ANALYZE orders;
```

## EXPLAIN

`EXPLAIN` показывает план **без выполнения** запроса:

```sql
EXPLAIN SELECT * FROM orders WHERE id = 500;
```

```text
                                QUERY PLAN
---------------------------------------------------------------------------
 Index Scan using orders_pkey on orders  (cost=0.29..8.31 rows=1 width=16)
   Index Cond: (id = 500)
(2 rows)
```

Как читать: `Index Scan using orders_pkey` — узел (способ доступа к таблице); `cost=0.29..8.31` — оценка стоимости «до первой строки .. до последней»; `rows=1` — **оценка** числа строк; `width=16` — средний размер строки в байтах. Условие поиска — `Index Cond`.

Для запроса с фильтром по столбцу без индекса:

```sql
EXPLAIN SELECT * FROM orders WHERE amount > 400;
```

```text
                          QUERY PLAN
--------------------------------------------------------------
 Seq Scan on orders  (cost=0.00..1826.00 rows=22109 width=16)
   Filter: (amount > 400)
(2 rows)
```

## EXPLAIN ANALYZE

`EXPLAIN ANALYZE` **выполняет** запрос и добавляет фактические данные: `actual rows`, число проходов (`loops`), отброшенные фильтром строки:

```sql
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF) SELECT * FROM orders WHERE amount > 400;
```

```text
                                        QUERY PLAN
------------------------------------------------------------------------------------------
 Seq Scan on orders  (cost=0.00..1826.00 rows=22109 width=16) (actual rows=21800 loops=1)
   Filter: (amount > 400)
   Rows Removed by Filter: 78200
(3 rows)
```

Оценка 21 991 строк (у вас число может немного отличаться: `ANALYZE` берёт выборку), фактически 21 800 — оценка хорошая. Главное правило диагностики: **сравнивайте `rows` (оценку) и `actual rows`**. Большое расхождение означает, что планировщик выбрал план по неверным данным.

> `EXPLAIN ANALYZE` действительно выполняет команду. Для `INSERT`/`UPDATE`/`DELETE` оборачивайте её в транзакцию с `ROLLBACK`:

```sql
BEGIN;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) DELETE FROM orders WHERE amount > 500;
ROLLBACK;
SELECT count(*) FROM orders;
```

```text
                     QUERY PLAN
-----------------------------------------------------
 Delete on orders (actual rows=0 loops=1)
   ->  Seq Scan on orders (actual rows=1800 loops=1)
         Filter: (amount > 500)
         Rows Removed by Filter: 98200
(4 rows)

 count
--------
 100000
(1 row)
```

Фактически было найдено 1800 строк на удаление, но после отката в таблице снова 100 000.

## Чтение дерева

План читается снизу вверх и справа налево: листья (сканы таблиц) отдают строки родителям (соединение, сортировка, агрегат). Отступ показывает вложенность. Небольшое соединение по первичному ключу:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT c.name, o.amount FROM orders o JOIN customers c ON c.id = o.customer_id WHERE o.id < 20;
```

```text
                                  QUERY PLAN
-------------------------------------------------------------------------------
 Nested Loop (actual rows=19 loops=1)
   ->  Index Scan using orders_pkey on orders o (actual rows=19 loops=1)
         Index Cond: (id < 20)
   ->  Index Scan using customers_pkey on customers c (actual rows=1 loops=19)
         Index Cond: (id = o.customer_id)
(5 rows)
```

`Nested Loop` берёт 19 строк из `orders` и для каждой выполняет поиск в `customers` (`loops=19`).

## BUFFERS

`BUFFERS` показывает, сколько страниц прочитано из кэша (`shared hit`) и с диска (`read`):

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS) SELECT * FROM orders WHERE id = 500;
```

```text
                           QUERY PLAN
----------------------------------------------------------------
 Index Scan using orders_pkey on orders (actual rows=1 loops=1)
   Index Cond: (id = 500)
   Buffers: shared hit=3
(3 rows)
```

Понадобились три страницы кэша: страницы индекса на пути к строке и страница таблицы. При первом запуске на холодном кэше страницы, загруженные с диска, показываются как `read`; выше приведён повторный запуск.

## Чем отличается оценка от факта

Планировщик знает размеры таблиц и **статистику** столбцов. Число строк таблицы и страниц:

```sql
SELECT relname, reltuples::bigint AS est_rows, relpages FROM pg_class WHERE relname IN ('orders','customers') ORDER BY relname;
```

```text
  relname  | est_rows | relpages
-----------+----------+----------
 customers |    10000 |       84
 orders    |   100000 |      576
(2 rows)
```

Если статистики нет, оценки грубые: в новой таблице `fresh` до `ANALYZE` оценка 251 строка, после — около 5000 (фактически 5000):

```sql
CREATE TABLE fresh (id int PRIMARY KEY, v int); INSERT INTO fresh SELECT g, g % 10 FROM generate_series(1, 50000) g;
```

```sql
EXPLAIN SELECT * FROM fresh WHERE v = 3;
```

```text
                       QUERY PLAN
---------------------------------------------------------
 Seq Scan on fresh  (cost=0.00..849.15 rows=251 width=8)
   Filter: (v = 3)
(2 rows)
```

```sql
ANALYZE fresh; EXPLAIN SELECT * FROM fresh WHERE v = 3;
```

```text
                        QUERY PLAN
----------------------------------------------------------
 Seq Scan on fresh  (cost=0.00..847.00 rows=5035 width=8)
   Filter: (v = 3)
(2 rows)
```

Автоматически статистику обновляет autovacuum, но после больших загрузок запускайте `ANALYZE` вручную.

## Сценарий: как планировщик выбирает способ выполнения

Четыре эксперимента на таблицах `orders` и `customers`: один столбец с индексом при разной селективности, соединение двух больших таблиц, сортировка при разном `work_mem` и оценка строк до и после `ANALYZE`. Параллельные планы отключены, чтобы планы были одинаковыми от запуска к запуску.

```sql
SET max_parallel_workers_per_gather = 0;
-- 1. The same column: few rows use the index, many rows do not
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM orders WHERE customer_id = 42;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM orders WHERE customer_id < 9000;

-- 2. Many rows on both sides: a hash join instead of a nested loop
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT c.country, count(*) AS n, sum(o.amount) AS total
FROM orders o JOIN customers c ON c.id = o.customer_id
GROUP BY c.country ORDER BY c.country;

-- 3. A sort in memory and a sort on disk
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM orders ORDER BY amount, id;
SET work_mem = '16MB';
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM orders ORDER BY amount, id;
RESET work_mem;

-- 4. Statistics: the estimate before and after ANALYZE
CREATE TABLE batch AS SELECT g AS id, g % 10 AS v FROM generate_series(1, 50000) g;
EXPLAIN SELECT * FROM batch WHERE v = 3;
ANALYZE batch;
EXPLAIN SELECT * FROM batch WHERE v = 3;
```

```text
SET max_parallel_workers_per_gather = 0;
SET
-- 1. The same column: few rows use the index, many rows do not
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM orders WHERE customer_id = 42;
                               QUERY PLAN                                
-------------------------------------------------------------------------
 Bitmap Heap Scan on orders (actual rows=10 loops=1)
   Recheck Cond: (customer_id = 42)
   Heap Blocks: exact=10
   ->  Bitmap Index Scan on orders_customer_idx (actual rows=10 loops=1)
         Index Cond: (customer_id = 42)
(5 rows)

EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM orders WHERE customer_id < 9000;
                   QUERY PLAN                   
------------------------------------------------
 Seq Scan on orders (actual rows=89990 loops=1)
   Filter: (customer_id < 9000)
   Rows Removed by Filter: 10010
(3 rows)

-- 2. Many rows on both sides: a hash join instead of a nested loop
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT c.country, count(*) AS n, sum(o.amount) AS total
FROM orders o JOIN customers c ON c.id = o.customer_id
GROUP BY c.country ORDER BY c.country;
                                 QUERY PLAN                                  
-----------------------------------------------------------------------------
 Sort (actual rows=5 loops=1)
   Sort Key: c.country
   Sort Method: quicksort  Memory: 25kB
   ->  HashAggregate (actual rows=5 loops=1)
         Group Key: c.country
         Batches: 1  Memory Usage: 24kB
         ->  Hash Join (actual rows=100000 loops=1)
               Hash Cond: (o.customer_id = c.id)
               ->  Seq Scan on orders o (actual rows=100000 loops=1)
               ->  Hash (actual rows=10000 loops=1)
                     Buckets: 16384  Batches: 1  Memory Usage: 519kB
                     ->  Seq Scan on customers c (actual rows=10000 loops=1)
(12 rows)

-- 3. A sort in memory and a sort on disk
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM orders ORDER BY amount, id;
                      QUERY PLAN                       
-------------------------------------------------------
 Sort (actual rows=100000 loops=1)
   Sort Key: amount, id
   Sort Method: external merge  Disk: 1768kB
   ->  Seq Scan on orders (actual rows=100000 loops=1)
(4 rows)

SET work_mem = '16MB';
SET
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF) SELECT id FROM orders ORDER BY amount, id;
                      QUERY PLAN                       
-------------------------------------------------------
 Sort (actual rows=100000 loops=1)
   Sort Key: amount, id
   Sort Method: quicksort  Memory: 5416kB
   ->  Seq Scan on orders (actual rows=100000 loops=1)
(4 rows)

RESET work_mem;
RESET
-- 4. Statistics: the estimate before and after ANALYZE
CREATE TABLE batch AS SELECT g AS id, g % 10 AS v FROM generate_series(1, 50000) g;
SELECT 50000
EXPLAIN SELECT * FROM batch WHERE v = 3;
                       QUERY PLAN                        
---------------------------------------------------------
 Seq Scan on batch  (cost=0.00..979.20 rows=289 width=8)
   Filter: (v = 3)
(2 rows)

ANALYZE batch;
ANALYZE
EXPLAIN SELECT * FROM batch WHERE v = 3;
                        QUERY PLAN                        
----------------------------------------------------------
 Seq Scan on batch  (cost=0.00..881.00 rows=4925 width=8)
   Filter: (v = 3)
(2 rows)
```

### Разбор

- Запрос 1: для `customer_id = 42` найдено 10 строк, и планировщик использует индекс (`Bitmap Index Scan`). Для `customer_id < 9000` подходит 89 990 строк из 100 000, и читать их через индекс дороже, чем просмотреть таблицу: выбран `Seq Scan`. Один и тот же индекс используется или нет в зависимости от доли выбираемых строк.
- Запрос 2: нужны все заказы, поэтому `Hash Join` строит хеш-таблицу по меньшей таблице (`customers`, 10 000 строк, `Hash`) и проходит по `orders` один раз. `Nested Loop` потребовал бы 100 000 поисков. Результат группируется (`HashAggregate`) и сортируется 5 строк.
- Запрос 3: сортировка 100 000 строк не помещается в `work_mem` по умолчанию (4 МБ) и идёт через диск: `external merge  Disk: 1768kB`. После `SET work_mem = '16MB'` та же сортировка выполняется в памяти (`quicksort  Memory: 5416kB`).
- Запрос 4: у только что созданной таблицы статистики нет и оценка `rows=289` грубая; после `ANALYZE` оценка `rows=4925` близка к реальным 5000 строк.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| узнать, как будет выполнен запрос, не выполняя его | `EXPLAIN` | `EXPLAIN ANALYZE` на тяжёлом запросе в проде |
| найти реальные узкие места | `EXPLAIN (ANALYZE, BUFFERS)` | только `EXPLAIN`: оценки могут быть неверны |
| проверить `UPDATE` или `DELETE` | `EXPLAIN ANALYZE` внутри транзакции с `ROLLBACK` | без `ROLLBACK`: команда реально выполнится |
| оценка сильно расходится с фактом | `ANALYZE` таблицы | перебор индексов вслепую |
| сортировка уходит на диск | увеличить `work_mem` для сеанса | глобальное увеличение: память умножается на число соединений |
| сравнить два варианта запроса | сравнить планы и `actual rows` | сравнивать только время одного прогона |

Сравнение с аналогами: `EXPLAIN` есть в большинстве СУБД, но формат различается: в MySQL — `EXPLAIN`/`EXPLAIN ANALYZE`, в SQL Server — графический план и `SET SHOWPLAN`, в Oracle — `EXPLAIN PLAN` ([диалекты](../15-dialects/basics.ru.md)). В [MongoDB](../../../mongodb/overview.ru.md) аналог — `explain()`. Подсказки планировщику в PostgreSQL нет: влиять приходится через индексы ([модуль 10](../10-indexes/basics.ru.md)), статистику и запрос. Время выполнения измеряет сам `ANALYZE`, а профилировщики приложения дают картину целиком.

## Попробуйте сами

1. Выполняет ли `EXPLAIN` без `ANALYZE` запрос `DELETE FROM orders`?
2. Что означает большой разрыв между `rows` и `actual rows`?
3. Почему для `customer_id < 9000` выбран `Seq Scan`, хотя индекс есть?

<details>
<summary>Ответы</summary>

1. Нет: `EXPLAIN` без `ANALYZE` только строит план. `EXPLAIN ANALYZE` команду выполняет, поэтому для `DELETE` его оборачивают в транзакцию с `ROLLBACK` (раздел «EXPLAIN ANALYZE»).
2. Планировщик выбирал план по неверной оценке: статистика устарела или не учитывает зависимость данных. Первое действие — `ANALYZE` (раздел «Почему оценка отличается от факта»).
3. Условию отвечает 89 990 строк из 100 000, и чтение через индекс дороже, чем последовательный просмотр таблицы (запрос 1 сценария).

</details>

## Итоги

- `EXPLAIN` показывает план без выполнения, `EXPLAIN ANALYZE` выполняет запрос и добавляет реальные числа, `BUFFERS` — обращения к страницам.
- План — дерево: листья читают таблицы, узлы выше соединяют, сортируют и агрегируют.
- Главный диагностический признак — расхождение `rows` и `actual rows`.
- Планировщик выбирает по оценке стоимости: один и тот же индекс используется при малой доле строк и игнорируется при большой.
- Статистику обновляет `ANALYZE`; после больших загрузок его стоит запускать вручную.

**Дальше:** запросы читают данные, но параллельные пользователи их ещё и меняют. Как база защищает данные при одновременной работе — в [модуле 12](../12-transactions-and-isolation/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [PostgreSQL: EXPLAIN](https://www.postgresql.org/docs/17/sql-explain.html)
- [PostgreSQL: Planner Statistics](https://www.postgresql.org/docs/17/planner-stats.html)
- [PostgreSQL: Planner Method Configuration](https://www.postgresql.org/docs/17/runtime-config-query.html)
- [PostgreSQL: CREATE STATISTICS](https://www.postgresql.org/docs/17/sql-createstatistics.html)
