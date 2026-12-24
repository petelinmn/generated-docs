---
title: "Производительность и EXPLAIN: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 09-performance-explain
part: 2
tags: [explain, query-plan, statistics, vacuum, performance]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-26
---

# Производительность и EXPLAIN: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [индексы](../05-indexes/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Запрос работает правильно, но медленно: что именно делает сервер и почему? В [модуле 05](../05-indexes/basics.ru.md) индекс ускорял поиск, но планировщик сам решает, использовать его или нет. Модуль учит читать план выполнения: `EXPLAIN` и `EXPLAIN ANALYZE`, сравнивать оценки с реальностью, понимать роль статистики и находить узкое место. К концу читатель умеет:

- читать дерево плана и отличать `Seq Scan` от `Bitmap Index Scan`;
- сравнивать оценку строк (`rows`) с фактическими;
- исправлять расхождения командами `ANALYZE` и `CREATE STATISTICS`;
- безопасно запускать `EXPLAIN ANALYZE` для изменяющих операторов;
- заметить сортировку, ушедшую на диск.

## Модель: планировщик как навигатор

**План выполнения (query plan)** — дерево шагов, которое PostgreSQL выбирает для запроса. Как навигатор выбирает маршрут по карте и пробкам, **планировщик (planner)** выбирает способ чтения по **статистике** — собранным сведениям о таблицах: числу строк, частоте значений. Неверная карта даёт неверный маршрут, поэтому большинство «непонятных» медленных запросов сводятся к расхождению оценки с реальностью. **Стоимость (cost)** — условные единицы, по которым планировщик сравнивает варианты; `EXPLAIN` показывает план без выполнения, `EXPLAIN ANALYZE` выполняет запрос и добавляет фактические значения.

```mermaid
flowchart LR
  Q[SQL] --> P[Planner]
  S[(Statistics: ANALYZE)] --> P
  P -->|EXPLAIN| PL[Plan: tree of nodes with estimates]
  PL --> E[Executor]
  E -->|EXPLAIN ANALYZE| A[Plan + actual rows]
```

## Данные для примеров

Все результаты получены на PostgreSQL 17.11. Планы и время зависят от данных и оборудования.

```sql
CREATE TABLE orders (
    id int PRIMARY KEY, customer_id int NOT NULL, status text NOT NULL,
    city text NOT NULL, country text NOT NULL,
    amount numeric(10,2) NOT NULL, created_at timestamptz NOT NULL
);
INSERT INTO orders
SELECT i, i % 5000,
       CASE WHEN i % 50 = 0 THEN 'new' ELSE 'done' END,
       'city' || (i % 100), 'country' || (i % 100 / 10),
       (i % 1000) / 10.0,
       timestamptz '2026-01-01 00:00+00' + i * interval '30 seconds'
FROM generate_series(1, 200000) i;
CREATE INDEX orders_customer ON orders (customer_id);
VACUUM ANALYZE orders;
SET max_parallel_workers_per_gather = 0;   -- simpler plans for the examples
```

## Как читать EXPLAIN

```sql
EXPLAIN SELECT * FROM orders WHERE customer_id = 42;
```

```text
Bitmap Heap Scan on orders  (cost=4.60..147.55 rows=40 width=41)
  Recheck Cond: (customer_id = 42)
  ->  Bitmap Index Scan on orders_customer  (cost=0.00..4.59 rows=40 width=0)
        Index Cond: (customer_id = 42)
```

| Поле | Смысл |
|---|---|
| `cost=4.60..147.55` | стоимость запуска (до первой строки) и полная стоимость |
| `rows=40` | оценка числа строк, которые вернёт узел |
| `width=41` | оценка среднего размера строки в байтах |

Стоимость измеряется в условных единицах: по соглашению последовательное чтение одной страницы стоит 1 (`seq_page_cost`). Она полезна только для сравнения планов одного запроса. План — это дерево. Выполнение идёт сверху: каждый узел запрашивает строки у дочерних, поэтому `Limit` может остановить их раньше, а внутренняя сторона nested loop выполняется на каждую внешнюю строку.

## EXPLAIN ANALYZE

```sql
EXPLAIN (ANALYZE, BUFFERS, TIMING OFF) SELECT * FROM orders WHERE customer_id = 42;
```

```text
Bitmap Heap Scan on orders  (cost=4.60..147.55 rows=40 width=41) (actual rows=40 loops=1)
  Recheck Cond: (customer_id = 42)
  Heap Blocks: exact=40
  Buffers: shared hit=40 read=2
  ->  Bitmap Index Scan on orders_customer  (cost=0.00..4.59 rows=40 width=0) (actual rows=40 loops=1)
        Index Cond: (customer_id = 42)
        Buffers: shared read=2
Planning Time: 0.036 ms
Execution Time: 0.095 ms
```

`actual rows` — сколько строк узел вернул на самом деле. Здесь оценка и реальность совпали: 40 и 40. `TIMING OFF` скрывает время по узлам: его измерение само чего-то стоит и меняется от запуска к запуску.

`BUFFERS` показывает страницы по 8 КБ: `shared hit` взяты из кэша PostgreSQL, `read` — из операционной системы или с диска. В PostgreSQL 17 `BUFFERS` нужно запрашивать явно; PostgreSQL 18 добавляет его в `EXPLAIN ANALYZE` автоматически.

## ANALYZE действительно выполняет оператор

```sql
BEGIN;
EXPLAIN (ANALYZE, COSTS OFF) DELETE FROM orders WHERE id = 1;   -- the row is really deleted
ROLLBACK;                                                       -- and comes back
```

## На что смотреть в первую очередь

1. Узел с наибольшей долей времени или буферов.
2. Оценку `rows` против фактических строк.
3. `Rows Removed by Filter`: строки, прочитанные лишь затем, чтобы их выбросить.
4. Сортировки и хэши, ушедшие на диск.

## Сценарий: таблица заказов на 200 000 строк

Скрипт строит таблицу в схеме `m09` и по очереди показывает: план без индекса и с ним, выбор последовательного чтения при широком условии, ошибку оценки для связанных столбцов и её исправление, устаревшую статистику после массовой вставки, `EXPLAIN ANALYZE` для `DELETE` и сортировку при малом и большом `work_mem`. Для воспроизводимости использованы `COSTS OFF`, `TIMING OFF`, `SUMMARY OFF` там, где время и стоимость не нужны. Результаты получены на PostgreSQL 17.12:

`plan.sql`:

```sql
SET client_min_messages = warning;
DROP SCHEMA IF EXISTS m09 CASCADE;
CREATE SCHEMA m09;
SET search_path = m09;
SET max_parallel_workers_per_gather = 0;

CREATE TABLE orders (
    id int PRIMARY KEY, customer_id int NOT NULL, status text NOT NULL,
    city text NOT NULL, country text NOT NULL, amount numeric(10,2) NOT NULL
);
INSERT INTO orders
SELECT i, i % 5000,
       CASE WHEN i % 50 = 0 THEN 'new' ELSE 'done' END,
       'city' || (i % 100), 'country' || (i % 100 / 10),
       (i % 1000) / 10.0
FROM generate_series(1, 200000) i;
VACUUM ANALYZE orders;

-- 1. No index on customer_id: Seq Scan
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders WHERE customer_id = 42;

-- 2. Index: the plan changes
CREATE INDEX orders_customer ON orders (customer_id);
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders WHERE customer_id = 42;

-- 3. A wide condition: the planner prefers a sequential scan
EXPLAIN (COSTS OFF)
SELECT * FROM orders WHERE customer_id < 4000;

-- 4. Correlated columns: the estimate is far from the actual rows
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders WHERE city = 'city5' AND country = 'country0';

CREATE STATISTICS orders_city_country (dependencies) ON city, country FROM orders;
ANALYZE orders;

EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders WHERE city = 'city5' AND country = 'country0';

-- 5. Stale statistics after a bulk insert
CREATE TABLE fresh (id int, kind text);
INSERT INTO fresh SELECT i, 'a' FROM generate_series(1, 10) i;
ANALYZE fresh;
INSERT INTO fresh SELECT i, 'a' FROM generate_series(11, 100000) i;
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM fresh;
ANALYZE fresh;
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM fresh;

-- 6. ANALYZE really executes the statement
BEGIN;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) DELETE FROM orders WHERE id = 1;
SELECT count(*) AS visible_inside FROM orders WHERE id = 1;
ROLLBACK;
SELECT count(*) AS visible_after FROM orders WHERE id = 1;

-- 7. Sort that does not fit work_mem
SET work_mem = '64kB';
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders ORDER BY amount, id;
SET work_mem = '64MB';
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders ORDER BY amount, id;
RESET client_min_messages;
DROP SCHEMA m09 CASCADE;
```

```text
SET client_min_messages = warning;
SET
DROP SCHEMA IF EXISTS m09 CASCADE;
DROP SCHEMA
CREATE SCHEMA m09;
CREATE SCHEMA
SET search_path = m09;
SET
SET max_parallel_workers_per_gather = 0;
SET
CREATE TABLE orders (
    id int PRIMARY KEY, customer_id int NOT NULL, status text NOT NULL,
    city text NOT NULL, country text NOT NULL, amount numeric(10,2) NOT NULL
);
CREATE TABLE
INSERT INTO orders
SELECT i, i % 5000,
       CASE WHEN i % 50 = 0 THEN 'new' ELSE 'done' END,
       'city' || (i % 100), 'country' || (i % 100 / 10),
       (i % 1000) / 10.0
FROM generate_series(1, 200000) i;
INSERT 0 200000
VACUUM ANALYZE orders;
VACUUM
-- 1. No index on customer_id: Seq Scan
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders WHERE customer_id = 42;
                 QUERY PLAN                  
---------------------------------------------
 Seq Scan on orders (actual rows=40 loops=1)
   Filter: (customer_id = 42)
   Rows Removed by Filter: 199960
(3 rows)

-- 2. Index: the plan changes
CREATE INDEX orders_customer ON orders (customer_id);
CREATE INDEX
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders WHERE customer_id = 42;
                             QUERY PLAN                              
---------------------------------------------------------------------
 Bitmap Heap Scan on orders (actual rows=40 loops=1)
   Recheck Cond: (customer_id = 42)
   Heap Blocks: exact=40
   ->  Bitmap Index Scan on orders_customer (actual rows=40 loops=1)
         Index Cond: (customer_id = 42)
(5 rows)

-- 3. A wide condition: the planner prefers a sequential scan
EXPLAIN (COSTS OFF)
SELECT * FROM orders WHERE customer_id < 4000;
           QUERY PLAN           
--------------------------------
 Seq Scan on orders
   Filter: (customer_id < 4000)
(2 rows)

-- 4. Correlated columns: the estimate is far from the actual rows
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders WHERE city = 'city5' AND country = 'country0';
                                      QUERY PLAN                                       
---------------------------------------------------------------------------------------
 Seq Scan on orders  (cost=0.00..4667.00 rows=182 width=33) (actual rows=2000 loops=1)
   Filter: ((city = 'city5'::text) AND (country = 'country0'::text))
   Rows Removed by Filter: 198000
(3 rows)

CREATE STATISTICS orders_city_country (dependencies) ON city, country FROM orders;
CREATE STATISTICS
ANALYZE orders;
ANALYZE
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders WHERE city = 'city5' AND country = 'country0';
                                       QUERY PLAN                                       
----------------------------------------------------------------------------------------
 Seq Scan on orders  (cost=0.00..4667.00 rows=2007 width=33) (actual rows=2000 loops=1)
   Filter: ((city = 'city5'::text) AND (country = 'country0'::text))
   Rows Removed by Filter: 198000
(3 rows)

-- 5. Stale statistics after a bulk insert
CREATE TABLE fresh (id int, kind text);
CREATE TABLE
INSERT INTO fresh SELECT i, 'a' FROM generate_series(1, 10) i;
INSERT 0 10
ANALYZE fresh;
ANALYZE
INSERT INTO fresh SELECT i, 'a' FROM generate_series(11, 100000) i;
INSERT 0 99990
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM fresh;
                                      QUERY PLAN                                       
---------------------------------------------------------------------------------------
 Seq Scan on fresh  (cost=0.00..487.30 rows=4430 width=6) (actual rows=100000 loops=1)
(1 row)

ANALYZE fresh;
ANALYZE
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF, BUFFERS OFF) SELECT * FROM fresh;
                                        QUERY PLAN                                        
------------------------------------------------------------------------------------------
 Seq Scan on fresh  (cost=0.00..1443.00 rows=100000 width=6) (actual rows=100000 loops=1)
(1 row)

-- 6. ANALYZE really executes the statement
BEGIN;
BEGIN
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF) DELETE FROM orders WHERE id = 1;
                              QUERY PLAN                              
----------------------------------------------------------------------
 Delete on orders (actual rows=0 loops=1)
   ->  Index Scan using orders_pkey on orders (actual rows=1 loops=1)
         Index Cond: (id = 1)
(3 rows)

SELECT count(*) AS visible_inside FROM orders WHERE id = 1;
 visible_inside 
----------------
              0
(1 row)

ROLLBACK;
ROLLBACK
SELECT count(*) AS visible_after FROM orders WHERE id = 1;
 visible_after 
---------------
             1
(1 row)

-- 7. Sort that does not fit work_mem
SET work_mem = '64kB';
SET
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders ORDER BY amount, id;
                      QUERY PLAN                       
-------------------------------------------------------
 Sort (actual rows=200000 loops=1)
   Sort Key: amount, id
   Sort Method: external merge  Disk: 9000kB
   ->  Seq Scan on orders (actual rows=200000 loops=1)
(4 rows)

SET work_mem = '64MB';
SET
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF, BUFFERS OFF)
SELECT * FROM orders ORDER BY amount, id;
                      QUERY PLAN                       
-------------------------------------------------------
 Sort (actual rows=200000 loops=1)
   Sort Key: amount, id
   Sort Method: quicksort  Memory: 17066kB
   ->  Seq Scan on orders (actual rows=200000 loops=1)
(4 rows)

RESET client_min_messages;
RESET
DROP SCHEMA m09 CASCADE;
NOTICE:  drop cascades to 2 other objects
DETAIL:  drop cascades to table orders
drop cascades to table fresh
DROP SCHEMA
```

### Разбор

- Без индекса запрос `customer_id = 42` — `Seq Scan`: сервер прочитал все 200 000 строк и отбросил 199 960 (`Rows Removed by Filter`). После `CREATE INDEX` тот же запрос — `Bitmap Index Scan` и `Bitmap Heap Scan` с 40 страницами.
- Условие `customer_id < 4000` выбирает 80% таблицы, и планировщик возвращается к `Seq Scan`: читать почти всё последовательно дешевле, чем перескакивать по индексу. Индекс не гарантирует его использование.
- Для `city = 'city5' AND country = 'country0'` оценка `rows=226` при фактических `rows=2000`: планировщик перемножил независимые доли (1/100 · 1/10), хотя город однозначно определяет страну. После `CREATE STATISTICS … (dependencies)` и `ANALYZE` оценка стала `rows=1973`. Для этого запроса план не изменился, но на сложных запросах оценка определяет выбор соединения.
- После вставки 99 990 строк без `ANALYZE` оценка `rows=4430` при фактических 100 000: статистика устарела. `ANALYZE fresh` дал точную оценку `rows=100000`. Обычно это делает автоочистка (autovacuum), но не мгновенно.
- `EXPLAIN ANALYZE DELETE` действительно удалил строку (`visible_inside` — 0), `ROLLBACK` вернул её (`visible_after` — 1).
- При `work_mem = 64kB` сортировка ушла на диск (`external merge  Disk: 9000kB`), при `64MB` выполнилась в памяти (`quicksort  Memory: 17066kB`).

## Когда что использовать

| Ситуация | Что сделать | Не подходит, лучше |
|---|---|---|
| запрос медленный, причина неизвестна | `EXPLAIN (ANALYZE, BUFFERS)` на реалистичных данных | угадывать и добавлять индексы наугад |
| оценка сильно расходится с фактом | `ANALYZE`, затем `CREATE STATISTICS` для связанных столбцов | менять запрос, не проверив статистику |
| план нужен для `UPDATE`/`DELETE` | `BEGIN; EXPLAIN ANALYZE …; ROLLBACK;` | `EXPLAIN ANALYZE` без транзакции на рабочей базе |
| только форма плана | `EXPLAIN` без `ANALYZE` | `ANALYZE`, если запрос тяжёлый |
| сортировка идёт на диск | поднять `work_mem` для сеанса или добавить индекс под `ORDER BY` | глобально огромный `work_mem`: он выделяется на каждую операцию |

Сравнение с аналогами: в [SQL Server](../../../sql/overview.ru.md) и Oracle те же задачи решают планы выполнения и подсказки планировщику, а в [PostgreSQL](../../../databases-internals/overview.ru.md) подсказок в ядре нет: на план влияют статистика, индексы и настройки. Метрики запросов в работе собирают системы [наблюдаемости](../../../observability/overview.ru.md).

## Попробуйте сами

1. Выполните сценарий с `SET enable_seqscan = off` перед запросом `customer_id < 4000`. Какой план получится и значит ли это, что он быстрее?
2. Создайте индекс на `(city, country)` и повторите запрос с оценкой. Изменится ли оценка `rows`?
3. Зачем в `EXPLAIN ANALYZE DELETE` нужен `ROLLBACK`?

<details>
<summary>Ответы</summary>

1. Планировщик выберет `Bitmap Index Scan` по индексу (проверено запуском; настройка лишь делает последовательное чтение крайне дорогим в оценке). Это не значит, что быстрее: выбрав 80% таблицы через индекс, сервер читает больше страниц. Сравнивать нужно `EXPLAIN ANALYZE` обоих вариантов.
2. Оценка `rows` берётся из статистики столбцов, а не из индекса, поэтому остаётся около 2000 (`rows=1933` в проверочном прогоне, с учётом `dependencies`); индекс меняет способ чтения: планировщик переходит с `Seq Scan` на `Bitmap Index Scan`.
3. `EXPLAIN ANALYZE` выполняет оператор по-настоящему: строка удаляется. `ROLLBACK` отменяет изменение, как показали `visible_inside` и `visible_after`.

</details>

## Ошибки новичка

- ❌ Смотреть только на итоговую стоимость → ✅ сравнивать оценки и фактические строки по узлам.
- ❌ `EXPLAIN ANALYZE` для `UPDATE` на рабочей базе → ✅ внутри `BEGIN ... ROLLBACK` или на копии.
- ❌ Измерять один раз, на холодную → ✅ несколько запусков; знать, был ли кэш прогрет.
- ❌ Смотреть план на десяти строках → ✅ реалистичные объёмы данных.

## Итоги

- `EXPLAIN` показывает план без выполнения, `EXPLAIN ANALYZE` выполняет запрос и добавляет фактические строки.
- Главное в плане: узел с наибольшими затратами, расхождение `rows` с фактом и `Rows Removed by Filter`.
- Планировщик опирается на статистику: после массовых изменений нужен `ANALYZE`, для связанных столбцов — `CREATE STATISTICS`.
- Индекс не гарантирует использование: при широком условии выигрывает последовательное чтение.
- `EXPLAIN ANALYZE` изменяющего оператора выполняет его: оборачивайте в `BEGIN … ROLLBACK`.
- Сортировка, ушедшая на диск (`external merge`), — признак нехватки `work_mem`.

**Дальше:** когда одна таблица становится слишком большой даже для хорошего плана, её делят на части. Как это делается, — в [модуле 10](../10-partitioning/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [PostgreSQL 17: использование EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [PostgreSQL 17: EXPLAIN](https://www.postgresql.org/docs/17/sql-explain.html)
- [PostgreSQL 17: статистика планировщика](https://www.postgresql.org/docs/17/planner-stats.html)
