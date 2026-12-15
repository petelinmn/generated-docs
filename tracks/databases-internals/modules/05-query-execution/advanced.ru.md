---
title: "Выполнение запросов: продвинутая теория"
lang: ru
track: databases-internals
kind: module
doc: advanced
slug: 05-query-execution
part: 1
tags: [query-execution, volcano-model, iterator-model, explain, operators, cost-model, vectorized-execution, pipeline-breaker, query-plan]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Выполнение запросов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Блокирующие операторы и конвейеры

Оператор, которому нужен весь вход прежде чем отдать первую строку, называется **блокирующим** (pipeline breaker): `Sort`, построение хеш-таблицы в `HashJoin`, `HashAgg`. План делится на конвейеры между такими операторами. Агрегация по группам в реальном плане:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT country_id, count(*) FROM users GROUP BY country_id ORDER BY country_id LIMIT 3;
```

```text
                            QUERY PLAN
------------------------------------------------------------------
 Limit (actual rows=3 loops=1)
   ->  Sort (actual rows=3 loops=1)
         Sort Key: country_id
         Sort Method: top-N heapsort  Memory: 25kB
         ->  HashAggregate (actual rows=50 loops=1)
               Group Key: country_id
               Batches: 1  Memory Usage: 24kB
               ->  Seq Scan on users (actual rows=100000 loops=1)
(8 rows)
```

`HashAggregate` прочитал все 100 000 строк и выдал 50 групп, поверх лёг `Sort` по 50 группам и `Limit`. Заметьте `Batches: 1`: хеш-таблица поместилась в память (`work_mem`); при нехватке памяти оператор сбросит часть данных на диск порциями.

## Повторные чтения и Materialize

Вложенный цикл (`Nested Loop`) читает внутренний вход заново для каждой внешней строки. Чтобы не вычислять его снова, планировщик ставит `Materialize` — оператор, запоминающий строки:

```sql
SET enable_hashjoin = off; SET enable_mergejoin = off;
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT u.id, c.code FROM users u JOIN countries c ON c.id = u.country_id WHERE u.id <= 3;
```

```text
                                 QUERY PLAN
----------------------------------------------------------------------------
 Nested Loop (actual rows=3 loops=1)
   Join Filter: (c.id = u.country_id)
   Rows Removed by Join Filter: 147
   ->  Seq Scan on countries c (actual rows=50 loops=1)
   ->  Materialize (actual rows=3 loops=50)
         ->  Index Scan using users_pkey on users u (actual rows=3 loops=1)
               Index Cond: (id <= 3)
(7 rows)
```

Внутренняя сторона (`Materialize`) исполнялась `loops=50` раз по числу строк `countries`, но запрос к `users` выполнился один раз: результат запомнен. Строки `Rows Removed by Join Filter: 147` — цена такой схемы без индекса или хеша.

## Кортеж против вектора

Модель Volcano вызывает `next()` для **каждой строки** на **каждом операторе**: миллионы вызовов функций, плохая работа с кешем процессора. Альтернатива — **векторизованное выполнение**: оператор обрабатывает пачку из тысячи строк за вызов (MonetDB/X100, колоночные базы, [модуль 10](../10-columnar-storage/basics.ru.md)). Сравним на модели один и тот же фильтр:

```python
class Op:
    """An operator of the Volcano model: open() / next() / close(). next() returns a row or None."""
    def open(self): pass
    def close(self): pass
    def __iter__(self):
        self.open()
        while (row := self.next()) is not None:
            yield row
        self.close()

class Scan(Op):
    def __init__(self, rows):
        self.rows, self.pos, self.read = rows, 0, 0
    def open(self): self.pos = 0
    def next(self):
        if self.pos >= len(self.rows):
            return None
        self.pos += 1; self.read += 1
        return self.rows[self.pos - 1]

class Filter(Op):
    def __init__(self, child, pred): self.child, self.pred = child, pred
    def open(self): self.child.open()
    def next(self):
        while (row := self.child.next()) is not None:
            if self.pred(row):
                return row
        return None

class Project(Op):
    def __init__(self, child, fn): self.child, self.fn = child, fn
    def open(self): self.child.open()
    def next(self):
        row = self.child.next()
        return None if row is None else self.fn(row)

class Limit(Op):
    def __init__(self, child, n): self.child, self.n, self.sent = child, n, 0
    def open(self): self.child.open(); self.sent = 0
    def next(self):
        if self.sent >= self.n:
            return None                       # stop pulling: the subtree is never asked for more
        row = self.child.next()
        if row is not None:
            self.sent += 1
        return row

class Sort(Op):
    """A blocking operator: it must consume ALL of its input before returning the first row."""
    def __init__(self, child, key): self.child, self.key, self.out = child, key, None
    def open(self): self.child.open(); self.out = None
    def next(self):
        if self.out is None:
            rows = []
            while (r := self.child.next()) is not None:
                rows.append(r)
            self.out = iter(sorted(rows, key=self.key))
        return next(self.out, None)

class HashJoin(Op):
    def __init__(self, build, probe, bkey, pkey):
        self.build, self.probe, self.bkey, self.pkey = build, probe, bkey, pkey
        self.table, self.pending = None, []
    def open(self): self.build.open(); self.probe.open(); self.table = None; self.pending = []
    def next(self):
        if self.table is None:                         # build phase: the whole build side
            self.table = {}
            while (r := self.build.next()) is not None:
                self.table.setdefault(self.bkey(r), []).append(r)
        while not self.pending:
            p = self.probe.next()
            if p is None:
                return None
            self.pending = [b + p for b in self.table.get(self.pkey(p), [])][::-1]
        return self.pending.pop()

class HashAgg(Op):
    def __init__(self, child, key, fn, init): self.child, self.key, self.fn, self.init, self.out = child, key, fn, init, None
    def open(self): self.child.open(); self.out = None
    def next(self):
        if self.out is None:
            acc = {}
            while (r := self.child.next()) is not None:
                k = self.key(r)
                acc[k] = self.fn(acc.get(k, self.init), r)
            self.out = iter(sorted(acc.items()))
        return next(self.out, None)

import time
N = 300_000
rows = [(i, i % 10) for i in range(N)]
t = time.perf_counter()
plan = Project(Filter(Scan(rows), lambda r: r[1] == 3), lambda r: r[0])
n_tuple = sum(1 for _ in plan)
t_tuple = time.perf_counter() - t

t = time.perf_counter()
BATCH = 1024                                              # a vectorized model: a batch per call
n_vec = 0
for i in range(0, N, BATCH):
    batch = rows[i:i + BATCH]
    n_vec += len([r[0] for r in batch if r[1] == 3])
t_vec = time.perf_counter() - t
print(f"tuple at a time: {n_tuple} rows in {t_tuple * 1000:.0f} ms")
print(f"batch of {BATCH}:    {n_vec} rows in {t_vec * 1000:.0f} ms  ({t_tuple / t_vec:.1f}x faster)")
```

```text
tuple at a time: 30000 rows in 51 ms
batch of 1024:    30000 rows in 11 ms  (4.8x faster)
```

Пакетная обработка быстрее в несколько раз: накладные расходы вызова делятся на размер пачки, а внутри пачки цикл простой. Числа зависят от машины; важен порядок разницы. Третий подход — **компиляция запроса в машинный код** (data-centric, HyPer; в PostgreSQL — JIT, включён по умолчанию, `jit = on`): конвейер превращается в один цикл без вызовов `next()`.

## Параметры планировщика

Что можно посмотреть и настроить:

```sql
SELECT name, setting FROM pg_settings WHERE name IN ('geqo_threshold','join_collapse_limit','from_collapse_limit','jit','max_parallel_workers_per_gather','enable_material','work_mem') ORDER BY name;
```

```text
              name               | setting
---------------------------------+---------
 enable_material                 | on
 from_collapse_limit             | 8
 geqo_threshold                  | 12
 jit                             | on
 join_collapse_limit             | 8
 max_parallel_workers_per_gather | 2
 work_mem                        | 4096
(7 rows)
```

`work_mem` (в КБ) ограничивает память одного узла сортировки или хеширования; `max_parallel_workers_per_gather = 2` разрешает до двух вспомогательных процессов на параллельный узел. Для запросов с многими соединениями полный перебор порядка невозможен: после `join_collapse_limit` и `from_collapse_limit` таблиц (по 8) планировщик не пересматривает порядок, а при 12 и более таблицах (`geqo_threshold`) переключается на генетический алгоритм ([модуль 09](../09-joins-and-optimizer/advanced.ru.md)).

## EXPLAIN VERBOSE

`VERBOSE` показывает, какие столбцы возвращает каждый узел и полные имена таблиц:

```sql
EXPLAIN (ANALYZE, VERBOSE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT upper(name) FROM users WHERE id = 5;
```

```text
                            QUERY PLAN
-------------------------------------------------------------------
 Index Scan using users_pkey on di05.users (actual rows=1 loops=1)
   Output: upper(name)
   Index Cond: (users.id = 5)
(3 rows)
```

В `Output` — вычисляемое выражение `upper(name)`; поиск идёт по условию на первичном ключе. Список выходных столбцов узла влияет на ширину строки (`width` в плане), а значит, на память при сортировке и хешировании: лишние столбцы в `SELECT *` делают конвейер тяжелее.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Overview of PostgreSQL Internals (path of a query)](https://www.postgresql.org/docs/17/query-path.html)
- [PostgreSQL 17: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [PostgreSQL 17: Planner Cost Constants](https://www.postgresql.org/docs/17/runtime-config-query.html#RUNTIME-CONFIG-QUERY-CONSTANTS)
- [PostgreSQL 17: The Rule System (views)](https://www.postgresql.org/docs/17/rules-views.html)
- Graefe. Volcano — An Extensible and Parallel Query Evaluation System, IEEE TKDE, 1994
- Boncz et al. MonetDB/X100: Hyper-Pipelining Query Execution, CIDR 2005
- Alex Petrov. Database Internals, chapter 1 (O'Reilly)
