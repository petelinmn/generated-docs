---
title: "Соединения и оптимизатор: базовая теория"
lang: ru
track: databases-internals
kind: module
doc: basics
slug: 09-joins-and-optimizer
part: 2
tags: [joins, hash-join, merge-join, nested-loop, query-optimizer, cardinality-estimation, statistics, join-order, dynamic-programming, extended-statistics]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Соединения и оптимизатор: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Выполнение запросов](../05-query-execution/basics.ru.md), [SQL: соединения](../../../sql/modules/03-joins/basics.ru.md) · **Время:** ~2 ч

Соединение (join) — самый дорогой оператор типичного запроса, а порядок и способ соединений определяют разницу между миллисекундами и минутами. Модуль реализует три классических алгоритма соединения на Python 3.14, показывает, как оптимизатор выбирает между ними в PostgreSQL 17.5, и объясняет, откуда берутся плохие планы. Вывод скопирован из запуска.

## Три алгоритма

- **Вложенные циклы** (nested loop): для каждой строки левой стороны перебрать правую.
- **Хеш-соединение** (hash join): построить хеш-таблицу по одной стороне (build), пройти другую (probe).
- **Соединение слиянием** (merge join): отсортировать обе стороны по ключу и слить их, как две отсортированные последовательности.

```python
import time

def nested_loop(R, S, rk, sk):
    out, cmp = [], 0
    for r in R:
        for s in S:
            cmp += 1
            if r[rk] == s[sk]:
                out.append(r + s)
    return out, cmp

def hash_join(R, S, rk, sk):
    table, cmp = {}, 0
    for s in S:                                   # build on the smaller side
        table.setdefault(s[sk], []).append(s); cmp += 1
    out = []
    for r in R:                                   # probe
        cmp += 1
        out += [r + s for s in table.get(r[rk], [])]
    return out, cmp

def merge_join(R, S, rk, sk):
    R, S = sorted(R, key=lambda t: t[rk]), sorted(S, key=lambda t: t[sk])   # sort cost is not counted below
    out, i, j, cmp = [], 0, 0, 0
    while i < len(R) and j < len(S):
        cmp += 1
        if R[i][rk] < S[j][sk]: i += 1
        elif R[i][rk] > S[j][sk]: j += 1
        else:
            j2 = j
            while j2 < len(S) and S[j2][sk] == R[i][rk]:
                out.append(R[i] + S[j2]); j2 += 1
            i += 1
    return out, cmp
```

Сравним число сравнений на 2000 и 500 строках:

```python
# (functions from above)
R = [(i, i % 500) for i in range(2000)]          # (id, key)
S = [(k, f"s{k}") for k in range(500)]           # (key, name)
for name, fn in (("nested loop", nested_loop), ("hash join  ", hash_join), ("merge join ", merge_join)):
    out, cmp = fn(R, S, 1, 0)
    print(f"{name}: {len(out)} rows, {cmp:>9,} comparisons")
```

```text
nested loop: 2000 rows, 1,000,000 comparisons
hash join  : 2000 rows,     2,500 comparisons
merge join : 2000 rows,     2,499 comparisons
```

Вложенные циклы выполнили 1 000 000 сравнений (2000 × 500), хеш-соединение и слияние — около 2500: линейная работа. Стоимость сортировки для слияния в счёт не вошла: если входы не отсортированы, добавляется `n log n`.

| Алгоритм | Работа | Нужно | Хорош, когда |
|---|---|---|---|
| Вложенные циклы | `N × M` (с индексом: `N × log M`) | ничего (с индексом — быстрый поиск) | одна сторона мала или есть индекс на другой |
| Хеш-соединение | `N + M` | память под хеш-таблицу; только равенство | большие несортированные входы, равенство ключей |
| Слияние | `N + M` после сортировки | отсортированные входы (индекс или `Sort`) | входы уже отсортированы, нужен порядок, неравенства по диапазону |

## Выбор алгоритма в PostgreSQL

Один запрос: заказы с суммой меньше 10, сгруппированные по городу клиента (200 000 заказов, 20 000 клиентов). Оптимизатор выбирает самый дешёвый план:

```sql
SELECT (SELECT count(*) FROM customers) AS customers, (SELECT count(*) FROM orders) AS orders;
```

```text
 customers | orders
-----------+--------
     20000 | 200000
(1 row)
```

```sql
EXPLAIN SELECT c.city, count(*) FROM orders o JOIN customers c ON c.id = o.customer_id WHERE o.amount < 10 GROUP BY c.city;
```

```text
                                             QUERY PLAN
-----------------------------------------------------------------------------------------------------
 Finalize GroupAggregate  (cost=4313.44..4319.94 rows=50 width=12)
   Group Key: c.city
   ->  Gather Merge  (cost=4313.44..4319.19 rows=50 width=12)
         Workers Planned: 1
         ->  Sort  (cost=3313.43..3313.56 rows=50 width=12)
               Sort Key: c.city
               ->  Partial HashAggregate  (cost=3311.52..3312.02 rows=50 width=12)
                     Group Key: c.city
                     ->  Hash Join  (cost=559.00..3306.33 rows=1039 width=4)
                           Hash Cond: (o.customer_id = c.id)
                           ->  Parallel Seq Scan on orders o  (cost=0.00..2744.59 rows=1044 width=4)
                                 Filter: (amount < 10)
                           ->  Hash  (cost=309.00..309.00 rows=20000 width=8)
                                 ->  Seq Scan on customers c  (cost=0.00..309.00 rows=20000 width=8)
(14 rows)
```

Выбрано **хеш-соединение**: хеш-таблица строится по `customers` (20 000 строк), а отфильтрованные `orders` проходят через неё (план параллельный — `Gather Merge`, `Parallel Seq Scan`). Запретим PostgreSQL этот алгоритм и посмотрим, что он выберет следующим. Параметры `enable_*` — отладочные: они не запрещают, а делают способ очень дорогим:

```sql
SET enable_hashjoin = off; SET enable_nestloop = off;
EXPLAIN SELECT c.city, count(*) FROM orders o JOIN customers c ON c.id = o.customer_id WHERE o.amount < 10 GROUP BY c.city;
```

```text
                                             QUERY PLAN
----------------------------------------------------------------------------------------------------
 HashAggregate  (cost=4595.45..4595.95 rows=50 width=12)
   Group Key: c.city
   ->  Merge Join  (cost=3870.08..4586.62 rows=1766 width=4)
         Merge Cond: (c.id = o.customer_id)
         ->  Index Scan using customers_pkey on customers c  (cost=0.29..640.29 rows=20000 width=8)
         ->  Sort  (cost=3869.79..3874.23 rows=1775 width=4)
               Sort Key: o.customer_id
               ->  Seq Scan on orders o  (cost=0.00..3774.00 rows=1775 width=4)
                     Filter: (amount < 10)
(9 rows)
```

Теперь `Merge Join`: клиенты читаются по индексу первичного ключа (уже отсортированы), заказы сортируются. Полная стоимость выше (4596 против 4320). Запретим и слияние, и хеш:

```sql
SET enable_hashjoin = off; SET enable_mergejoin = off;
EXPLAIN SELECT c.city, count(*) FROM orders o JOIN customers c ON c.id = o.customer_id WHERE o.amount < 10 GROUP BY c.city;
```

```text
                                                   QUERY PLAN
----------------------------------------------------------------------------------------------------------------
 Finalize GroupAggregate  (cost=4460.67..4467.17 rows=50 width=12)
   Group Key: c.city
   ->  Gather Merge  (cost=4460.67..4466.42 rows=50 width=12)
         Workers Planned: 1
         ->  Sort  (cost=3460.66..3460.78 rows=50 width=12)
               Sort Key: c.city
               ->  Partial HashAggregate  (cost=3458.75..3459.25 rows=50 width=12)
                     Group Key: c.city
                     ->  Nested Loop  (cost=0.29..3453.55 rows=1039 width=4)
                           ->  Parallel Seq Scan on orders o  (cost=0.00..2744.59 rows=1044 width=4)
                                 Filter: (amount < 10)
                           ->  Index Scan using customers_pkey on customers c  (cost=0.29..0.68 rows=1 width=8)
                                 Index Cond: (id = o.customer_id)
(13 rows)
```

`Nested Loop`: для каждого из отфильтрованных заказов выполняется поиск клиента по индексу `customers_pkey` (`Index Scan … Index Cond: (id = o.customer_id)`). Цена тоже выше, чем у хеш-соединения (4467 против 4320), поэтому оптимизатор в первом плане выбрал хеш. Выбор — результат сравнения оценок стоимости: чем больше соединяемых строк, тем выгоднее хеш; при малом числе внешних строк и индексе выигрывает вложенный цикл:

```sql
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF)
SELECT o.id FROM orders o JOIN customers c ON c.id = o.customer_id WHERE c.id = 77;
```

```text
                                                     QUERY PLAN
---------------------------------------------------------------------------------------------------------------------
 Nested Loop  (cost=4.66..50.24 rows=10 width=4) (actual rows=10 loops=1)
   ->  Index Only Scan using customers_pkey on customers c  (cost=0.29..8.30 rows=1 width=4) (actual rows=1 loops=1)
         Index Cond: (id = 77)
         Heap Fetches: 1
   ->  Bitmap Heap Scan on orders o  (cost=4.37..41.84 rows=10 width=8) (actual rows=10 loops=1)
         Recheck Cond: (customer_id = 77)
         Heap Blocks: exact=10
         ->  Bitmap Index Scan on orders_customer  (cost=0.00..4.37 rows=10 width=0) (actual rows=10 loops=1)
               Index Cond: (customer_id = 77)
(9 rows)
```

Одного клиента (`c.id = 77`) и его десять заказов PostgreSQL соединил вложенным циклом: хеш-таблица ради одной строки была бы лишней.

## Путь доступа и избирательность

Выбор способа чтения таблицы зависит от **избирательности** (selectivity) условия — доли подходящих строк:

```sql
EXPLAIN (COSTS OFF) SELECT * FROM orders WHERE status = 'new';
EXPLAIN (COSTS OFF) SELECT * FROM orders WHERE status = 'done';
EXPLAIN (COSTS OFF) SELECT * FROM orders WHERE id < 100;
EXPLAIN (COSTS OFF) SELECT * FROM orders WHERE id < 150000;
```

```text
                QUERY PLAN
------------------------------------------
 Index Scan using orders_status on orders
   Index Cond: (status = 'new'::text)
(2 rows)

            QUERY PLAN
-----------------------------------
 Seq Scan on orders
   Filter: (status = 'done'::text)
(2 rows)

               QUERY PLAN
----------------------------------------
 Index Scan using orders_pkey on orders
   Index Cond: (id < 100)
(2 rows)

       QUERY PLAN
-------------------------
 Seq Scan on orders
   Filter: (id < 150000)
(2 rows)
```

Условие `status = 'new'` выбирает около 1% строк — берётся индекс; `status = 'done'` выбирает 99% — читать по индексу почти всю таблицу невыгодно, и выбран `Seq Scan`. Аналогично `id < 100` — индекс, `id < 150000` — полное чтение. Откуда оптимизатор знает долю? Из **статистики**:

```sql
SELECT attname, n_distinct, most_common_vals, most_common_freqs FROM pg_stats WHERE schemaname = 'di09' AND tablename = 'orders' AND attname IN ('status', 'customer_id') ORDER BY attname;
```

```text
   attname   | n_distinct | most_common_vals |       most_common_freqs
-------------+------------+------------------+-------------------------------
 customer_id |  -0.100505 | {113,1839}       | {0.00023333334,0.00023333334}
 status      |          2 | {done,new}       | {0.9907,0.0093}
(2 rows)
```

`pg_stats` хранит для столбца число различных значений (`n_distinct`; отрицательное — доля от числа строк: −0,1005 значит ≈ 20 100 различных значений при 200 000 строк), самые частые значения и их частоты (`most_common_vals`, `most_common_freqs`). Для `status` видно, что `done` — около 99%, `new` — около 1%. Статистика собирается по **выборке** командой `ANALYZE` (или автоматически), поэтому оценки приблизительны:

```sql
EXPLAIN (ANALYZE, TIMING OFF, SUMMARY OFF) SELECT * FROM orders WHERE status = 'new';
```

```text
                                                 QUERY PLAN
-------------------------------------------------------------------------------------------------------------
 Index Scan using orders_status on orders  (cost=0.29..206.93 rows=1860 width=16) (actual rows=2000 loops=1)
   Index Cond: (status = 'new'::text)
(2 rows)
```

Оценка 1860 строк против фактических 2000: близко, и план выбран верно. Когда оценки сильно ошибаются, оптимизатор выбирает плохие планы — об этом [расширенный уровень](advanced.ru.md).

## Что запомнить

- Три алгоритма: вложенные циклы (мало строк, индекс), хеш (равенство, большие входы), слияние (отсортированные входы).
- Оптимизатор перебирает варианты и выбирает по **оценке** стоимости; хеш, слияние и вложенный цикл отличаются по стоимости на одном и том же запросе (4320, 4596, 4467).
- Способ чтения таблицы зависит от избирательности условия: 1% — индекс, 99% — полное сканирование.
- Оценки берутся из статистики (`pg_stats`) по выборке и приблизительны.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Planner/Optimizer](https://www.postgresql.org/docs/17/planner-optimizer.html)
- [PostgreSQL 17: Planner Statistics](https://www.postgresql.org/docs/17/planner-stats.html)
- [PostgreSQL 17: Multivariate Statistics Examples](https://www.postgresql.org/docs/17/multivariate-statistics-examples.html)
- [PostgreSQL 17: Controlling the Planner with Explicit JOIN Clauses](https://www.postgresql.org/docs/17/explicit-joins.html)
- [PostgreSQL 17: Query Planning settings (enable_*, join_collapse_limit, geqo)](https://www.postgresql.org/docs/17/runtime-config-query.html)
- Selinger et al. Access Path Selection in a Relational Database Management System, SIGMOD 1979
- Leis et al. How Good Are Query Optimizers, Really?, PVLDB 2015
- Alex Petrov. Database Internals, chapter 1 (O'Reilly)
