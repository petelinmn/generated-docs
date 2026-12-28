---
title: "Соединения и оптимизатор: продвинутая теория"
lang: ru
track: databases-internals
kind: module
doc: advanced
slug: 09-joins-and-optimizer
part: 2
tags: [joins, hash-join, merge-join, nested-loop, query-optimizer, cardinality-estimation, statistics, join-order, dynamic-programming, extended-statistics]
versions: "PostgreSQL 17.5"
status: draft
updated: 2026-12-28
---

# Соединения и оптимизатор: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Оценка числа строк: слабое место оптимизатора

Оптимизатор выбирает план по **оценке** числа строк (кардинальности, cardinality) на каждом шаге. Ошибка на первом шаге переносится на следующие: неверный размер входа превращается в неверный выбор алгоритма и порядка. Типичная причина — предположение о **независимости** условий: избирательность `A AND B` считается как произведение избирательностей. Но если столбцы связаны, это неверно. В таблице `customers` почтовый индекс однозначно определяется городом (`zip = 1000 + city`):

```sql
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF) SELECT * FROM customers WHERE city = 7 AND zip = 1007;
```

```text
                                      QUERY PLAN
--------------------------------------------------------------------------------------
 Seq Scan on customers  (cost=0.00..409.00 rows=8 width=12) (actual rows=400 loops=1)
   Filter: ((city = 7) AND (zip = 1007))
   Rows Removed by Filter: 19600
(3 rows)
```

Оптимизатор оценил `rows=8`, а на деле 400 — ошибка в 50 раз: `1/50 × 1/50 × 20 000 = 8`. Условие по `zip` ничего не добавляет к `city`, но оптимизатор этого не знает. Поможет **расширенная статистика** (extended statistics): объект, который хранит зависимость между столбцами:

```sql
CREATE STATISTICS cz_dep (dependencies) ON city, zip FROM customers;
ANALYZE customers;
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF) SELECT * FROM customers WHERE city = 7 AND zip = 1007;
```

```text
                                       QUERY PLAN
----------------------------------------------------------------------------------------
 Seq Scan on customers  (cost=0.00..409.00 rows=400 width=12) (actual rows=400 loops=1)
   Filter: ((city = 7) AND (zip = 1007))
   Rows Removed by Filter: 19600
(3 rows)
```

После `CREATE STATISTICS … (dependencies)` и `ANALYZE` оценка стала `rows=400`, как и фактическое значение. Для таких случаев есть ещё `ndistinct` (число различных сочетаний) и `mcv` (частые сочетания значений).

## Число возможных порядков соединений

Для запроса из `n` таблиц порядок соединений даёт огромное число планов. Пусть есть цепочка `A–B–C–D–E`:

| Таблица | Строк | Соединение | Избирательность |
|---|---|---|---|
| A | 1 000 | A–B | 1/100 000 |
| B | 100 000 | B–C | 1/50 |
| C | 50 | C–D | 1/50 |
| D | 20 000 | D–E | 1/10 |
| E | 10 | — | — |

Размер результата для набора таблиц — произведение их кардинальностей на избирательности соединений внутри набора. Стоимость плана — сумма размеров всех промежуточных результатов (метрика `C_out`). Два левоглубоких порядка:

| Порядок | Размеры промежуточных результатов по шагам | `C_out` |
|---|---|---|
| A, B, C, D, E | 1 000 → 1 000 → 400 000 → 400 000 | 802 000 |
| C, B, D, E, A | 100 000 → 40 000 000 → 40 000 000 → 400 000 | 80 500 000 |

Всего перестановок пяти таблиц 120, из них без перекрёстных произведений (следующая таблица связана предикатом хотя бы с одной присоединённой) — 16. Лучший из них `ABCDE`, худший `CBDEA`: разница в 100 раз. Порядок решает.

Для больших `n` перебирать всё нельзя: используется динамическое программирование по подмножествам (метод System R, Selinger, 1979). Для каждого набора таблиц запоминается лучший способ его соединить, большие наборы строятся из меньших.

```mermaid
flowchart TD
    R["результат: 400 000 строк"] --> DE["D x E: 20 000"]
    R --> ABC["C x (A x B): 1 000"]
    DE --> D["D"]
    DE --> E["E"]
    ABC --> C["C"]
    ABC --> AB["A x B: 1 000"]
    AB --> A["A"]
    AB --> B["B"]
```

Это **«кустистое»** (bushy) дерево, где соединяются два промежуточных результата: `C_out` = 20 000 + 1 000 + 1 000 + 400 000 = 422 000. Оно почти вдвое дешевле лучшего левоглубокого порядка (802 000), который присоединяет по одной таблице. Однако число планов растёт стремительно:

| `n` | Левоглубоких порядков (`n!`) | Всех бинарных деревьев (`(2n−2)!/(n−1)!`) |
|---|---|---|
| 4 | 24 | 120 |
| 6 | 720 | 30 240 |
| 8 | 40 320 | 17 297 280 |
| 10 | 3 628 800 | 17 643 225 600 |
| 12 | 479 001 600 | 28 158 588 057 600 |

При 12 таблицах левоглубоких порядков 479 млн, а всех бинарных деревьев — 28 триллионов. Поэтому оптимизатор использует динамическое программирование только до порога, а для больших запросов — приближённый **генетический алгоритм** (GEQO).


## Порядок соединений в PostgreSQL

```sql
SHOW join_collapse_limit; SHOW from_collapse_limit; SHOW geqo_threshold; SHOW default_statistics_target;
```

```text
 join_collapse_limit
---------------------
 8
(1 row)

 from_collapse_limit
---------------------
 8
(1 row)

 geqo_threshold
----------------
 12
(1 row)

 default_statistics_target
---------------------------
 100
(1 row)
```

Динамическое программирование работает, пока число таблиц в одном `FROM` не больше `join_collapse_limit` и `from_collapse_limit` (по 8): внутри этого окна оптимизатор свободно переставляет таблицы; при 12 и более таблицах (`geqo_threshold`) включается GEQO. Запрос из трёх таблиц с условием на регион:

```sql
EXPLAIN SELECT count(*) FROM orders o JOIN customers c ON c.id = o.customer_id JOIN regions r ON r.id = c.city WHERE r.name = 'r7';
```

```text
                                            QUERY PLAN
--------------------------------------------------------------------------------------------------
 Aggregate  (cost=726.02..726.03 rows=1 width=8)
   ->  Nested Loop  (cost=1.93..716.07 rows=3980 width=0)
         ->  Hash Join  (cost=1.64..367.59 rows=400 width=4)
               Hash Cond: (c.city = r.id)
               ->  Seq Scan on customers c  (cost=0.00..309.00 rows=20000 width=8)
               ->  Hash  (cost=1.62..1.62 rows=1 width=4)
                     ->  Seq Scan on regions r  (cost=0.00..1.62 rows=1 width=4)
                           Filter: (name = 'r7'::text)
         ->  Index Only Scan using orders_customer on orders o  (cost=0.29..0.77 rows=10 width=4)
               Index Cond: (customer_id = c.id)
(10 rows)
```

Оптимизатор начал с самой маленькой стороны: из `regions` выбрал одну строку, соединил с `customers` (получил 400 клиентов этого региона) и для каждого нашёл заказы по индексу (`Index Only Scan` по `orders_customer`). Если запретить переставлять таблицы (`join_collapse_limit = 1` — порядок, как записан в `FROM`), и в запросе `orders` соединяется с `customers` первой:

```sql
SET join_collapse_limit = 1;
EXPLAIN SELECT count(*) FROM orders o JOIN customers c ON c.id = o.customer_id JOIN regions r ON r.id = c.city WHERE r.name = 'r7';
```

```text
                                              QUERY PLAN
-------------------------------------------------------------------------------------------------------
 Finalize Aggregate  (cost=4659.28..4659.29 rows=1 width=8)
   ->  Gather  (cost=4659.17..4659.28 rows=1 width=8)
         Workers Planned: 1
         ->  Partial Aggregate  (cost=3659.17..3659.18 rows=1 width=8)
               ->  Hash Join  (cost=560.64..3653.31 rows=2341 width=0)
                     Hash Cond: (c.city = r.id)
                     ->  Hash Join  (cost=559.00..3318.36 rows=117056 width=4)
                           Hash Cond: (o.customer_id = c.id)
                           ->  Parallel Seq Scan on orders o  (cost=0.00..2450.47 rows=117647 width=4)
                           ->  Hash  (cost=309.00..309.00 rows=20000 width=8)
                                 ->  Seq Scan on customers c  (cost=0.00..309.00 rows=20000 width=8)
                     ->  Hash  (cost=1.62..1.62 rows=1 width=4)
                           ->  Seq Scan on regions r  (cost=0.00..1.62 rows=1 width=4)
                                 Filter: (name = 'r7'::text)
(14 rows)
```

Теперь `orders` и `customers` соединяются первыми (117 056 строк промежуточного результата), только затем фильтруется регион: стоимость 4659 против 726 — в 6 с лишним раз выше. Явный порядок `JOIN` — «подсказка» оптимизатору; ограничивают порядок осознанно (например, в запросах из очень многих таблиц), а не по привычке.

## Что делать с плохими планами

1. **Сравните оценку с фактом** (`EXPLAIN (ANALYZE)`): ищите узел, где `rows` отличается от `actual rows` в разы.
2. Обновите статистику (`ANALYZE`); для часто используемых столбцов с неравномерным распределением увеличьте `default_statistics_target` (по умолчанию 100) или цель столбца.
3. Для связанных столбцов создайте расширенную статистику (проверено выше).
4. Упростите запрос: избегайте выражений над столбцами в условиях (оптимизатор не знает их избирательность).
5. Крайняя мера — подсказки через параметры сеанса (`SET enable_nestloop = off`) или расширения; в PostgreSQL штатных хинтов нет.

> ⚠️ Проверить: утверждение, что в PostgreSQL нет штатных подсказок планировщика (в других СУБД они есть), основано на документации; в этом модуле запуском проверены алгоритмы, оценки и планы.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Planner/Optimizer](https://www.postgresql.org/docs/17/planner-optimizer.html)
- [PostgreSQL 17: Planner Statistics](https://www.postgresql.org/docs/17/planner-stats.html)
- [PostgreSQL 17: Multivariate Statistics Examples](https://www.postgresql.org/docs/17/multivariate-statistics-examples.html)
- [PostgreSQL 17: Controlling the Planner with Explicit JOIN Clauses](https://www.postgresql.org/docs/17/explicit-joins.html)
- [PostgreSQL 17: Query Planning settings (enable_*, join_collapse_limit, geqo)](https://www.postgresql.org/docs/17/runtime-config-query.html)
- Selinger et al. Access Path Selection in a Relational Database Management System, SIGMOD 1979
- Leis et al. How Good Are Query Optimizers, Really?, PVLDB 2015
- Alex Petrov. Database Internals, chapter 1 (O'Reilly)
