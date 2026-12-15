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
updated: 2026-12-15
---

# Планы запросов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Индексы](../10-indexes/basics.ru.md), [JOIN](../03-joins/basics.ru.md) · **Время:** ~2 ч

PostgreSQL 17.5, вывод скопирован из запуска. Таблицы: `customers` (10 000 строк: `id`, `name`, `country` — 5 значений, `zip`, `city`) и `orders` (100 000 строк: `id`, `customer_id`, `amount`, `created`; индекс по `customer_id`). Данные детерминированы, выполнен `VACUUM ANALYZE`. Числа стоимости (`cost=`) — условные единицы планировщика, а не миллисекунды; из-за выборочного `ANALYZE` оценки строк на вашей машине могут отличаться на доли процента.

**План запроса** — дерево операций, которым база выполнит запрос. SQL описывает *что* нужно, план — *как* это сделать. Прочитать план — главный навык оптимизации.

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
 Seq Scan on orders  (cost=0.00..1791.00 rows=21991 width=16)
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
 Seq Scan on orders  (cost=0.00..1791.00 rows=21991 width=16) (actual rows=21800 loops=1)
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
 Planning:
   Buffers: shared hit=87
(5 rows)
```

Понадобились три страницы кэша: страницы индекса на пути к строке и страница таблицы.

## Чем отличается оценка от факта

Планировщик знает размеры таблиц и **статистику** столбцов. Число строк таблицы и страниц:

```sql
SELECT relname, reltuples::bigint AS est_rows, relpages FROM pg_class WHERE relname IN ('orders','customers') AND relnamespace = 'm11'::regnamespace ORDER BY relname;
```

```text
  relname  | est_rows | relpages
-----------+----------+----------
 customers |    10000 |       64
 orders    |   100000 |      541
(2 rows)
```

Если статистики нет, оценки грубые: в новой таблице `fresh` до `ANALYZE` оценка 251 строка, после — 4988 (фактически 5000):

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
 Seq Scan on fresh  (cost=0.00..847.00 rows=4988 width=8)
   Filter: (v = 3)
(2 rows)
```

Автоматически статистику обновляет autovacuum, но после больших загрузок запускайте `ANALYZE` вручную.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [PostgreSQL: EXPLAIN](https://www.postgresql.org/docs/17/sql-explain.html)
- [PostgreSQL: Planner Statistics](https://www.postgresql.org/docs/17/planner-stats.html)
- [PostgreSQL: Planner Method Configuration](https://www.postgresql.org/docs/17/runtime-config-query.html)
- [PostgreSQL: CREATE STATISTICS](https://www.postgresql.org/docs/17/sql-createstatistics.html)
