---
title: "Query execution: basics"
lang: en
track: databases-internals
kind: module
doc: basics
slug: 05-query-execution
part: 1
tags: [query-execution, volcano-model, iterator-model, explain, operators, cost-model, vectorized-execution, pipeline-breaker, query-plan]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Query execution: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL: SELECT](../../../sql/modules/02-select/basics.en.md), [SQL: query plans](../../../sql/modules/11-query-plans/basics.en.md) · **Time:** ~2 h

SQL says **what** to get but not **how**. Between the query text and the result there is a pipeline that parses the query, chooses a way to execute it and runs a tree of operators. The module walks through this path, implements the classic execution model (Volcano) in Python 3.14 and checks it against real PostgreSQL 17.5 plans. Output is copied from a run.

## The path of a query

1. **Parse**: the text becomes a tree; syntax errors are raised here.
2. **Analyze**: table and column names are matched against the schema, types are checked.
3. **Rewrite**: views are replaced by their definitions.
4. **Plan**: the optimizer enumerates ways to execute and chooses the cheapest by cost estimate.
5. **Execute**: the executor runs the tree of operators and returns rows to the client.

A plan is a **tree of operators**: leaves read tables and indexes, inner nodes filter, join, sort and aggregate.

## The Volcano model: operators with `next()`

The most common execution model is the **iterator** one (Volcano, Graefe, 1994). Each operator has three methods: `open()`, `next()` and `close()`. `next()` returns the next row or `None`. An operator does not store a whole result: it **requests** rows from its child one at a time when needed (a pull model).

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
```

The query "names of users from country 1" is `Project(Filter(Scan(...)))`:

```python
# (operators from above)
users = [(i, f"user{i}", i % 3) for i in range(1, 11)]          # (id, name, country_id)
plan = Project(Filter(Scan(users), lambda r: r[2] == 1), lambda r: (r[0], r[1]))
print(list(plan))
```

```text
[(1, 'user1'), (4, 'user4'), (7, 'user7'), (10, 'user10')]
```

The root asks `Project` for a row, which asks `Filter`, which asks `Scan`. A row moves up the tree without accumulating. Each operator is small and does not know what lies below: this makes the set of operators extensible.

## Laziness and early stop

Since rows are requested one at a time, `LIMIT` can stop the whole chain:

```python
# (operators from above)
rows = [(i,) for i in range(1_000_000)]
scan = Scan(rows)
plan = Limit(Filter(scan, lambda r: r[0] % 2 == 0), 5)
print(list(plan))
print("rows read from the scan:", scan.read, "of", len(rows))
scan2 = Scan(rows)
plan2 = Limit(Sort(scan2, key=lambda r: -r[0]), 5)
print(list(plan2))
print("rows read from the scan under a Sort:", scan2.read, "of", len(rows))
```

```text
[(0,), (2,), (4,), (6,), (8,)]
rows read from the scan: 9 of 1000000
[(999999,), (999998,), (999997,), (999996,), (999995,)]
rows read from the scan under a Sort: 1000000 of 1000000
```

The first query read only nine of a million rows: five even numbers were collected and `Limit` stopped asking. In the second query a `Sort` sits under `Limit` — a **blocking operator**: to produce the first row it must receive **all** its input, and the table was read entirely. This is why `ORDER BY ... LIMIT` without a suitable index is expensive.

## Join and aggregation

`HashJoin` builds a hash table on one side (build), then reads the other (probe) and finds matches. `HashAgg` groups rows:

```python
# (operators from above)
users = [(1, "ann", 10), (2, "bob", 20), (3, "eve", 10), (4, "dan", 30)]    # (id, name, country_id)
countries = [(10, "NL"), (20, "FR"), (40, "DE")]                           # (id, code)
join = HashJoin(Scan(countries), Scan(users), bkey=lambda c: c[0], pkey=lambda u: u[2])
print(list(Project(join, lambda r: (r[3], r[1]))))
agg = HashAgg(Scan(users), key=lambda u: u[2], fn=lambda acc, u: acc + 1, init=0)
print(list(agg))
```

```text
[('ann', 'NL'), ('bob', 'FR'), ('eve', 'NL')]
[(10, 2), (20, 1), (30, 1)]
```

Country 30 is missing in the reference table, so `dan` vanished from the join result (an inner join), while the aggregate counted everyone: two rows in group 10.

## The same plan in PostgreSQL

`EXPLAIN` shows the tree of operators. A query with a join, a filter, a sort and `LIMIT`:

```sql
EXPLAIN (COSTS OFF)
SELECT u.name, c.code FROM users u JOIN countries c ON c.id = u.country_id WHERE u.id < 1000 ORDER BY u.name LIMIT 5;
```

```text
                        QUERY PLAN
----------------------------------------------------------
 Limit
   ->  Sort
         Sort Key: u.name
         ->  Hash Join
               Hash Cond: (u.country_id = c.id)
               ->  Index Scan using users_pkey on users u
                     Index Cond: (id < 1000)
               ->  Hash
                     ->  Seq Scan on countries c
(9 rows)
```

Read it by nesting, from the bottom up: `Index Scan` and `Seq Scan` are leaves, `Hash Join` joins them, `Sort` sorts the result, `Limit` takes five rows. These are the same operators we implemented.

Early stop in a real plan:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM users WHERE name LIKE 'user1%' LIMIT 5;
```

```text
                   QUERY PLAN
-------------------------------------------------
 Limit (actual rows=5 loops=1)
   ->  Seq Scan on users (actual rows=5 loops=1)
         Filter: (name ~~ 'user1%'::text)
         Rows Removed by Filter: 8
(4 rows)
```

`Seq Scan` returned only five rows (`actual rows=5`) and skipped eight (`Rows Removed by Filter: 8`): the scan stopped as soon as `Limit` got its five rows. Now the same selection with a sort by a non-indexed column:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM users ORDER BY name LIMIT 5;
```

```text
                         QUERY PLAN
------------------------------------------------------------
 Limit (actual rows=5 loops=1)
   ->  Sort (actual rows=5 loops=1)
         Sort Key: name
         Sort Method: top-N heapsort  Memory: 25kB
         ->  Seq Scan on users (actual rows=100000 loops=1)
(5 rows)
```

`Sort` is a blocking operator: `Seq Scan` returned all 100,000 rows before `Sort` returned the first. PostgreSQL uses a `top-N heapsort` (keeps only the best five rows in memory, 25 kB), but everything still has to be read. If the sort matches an index:

```sql
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM users ORDER BY id LIMIT 5;
```

```text
                             QUERY PLAN
--------------------------------------------------------------------
 Limit (actual rows=5 loops=1)
   ->  Index Scan using users_pkey on users (actual rows=5 loops=1)
(2 rows)
```

`Index Scan` returns rows already in the right order, and `Limit` stops it after five: the sort disappeared from the plan.

## Where cost numbers come from

The optimizer estimates cost in abstract units. For a full scan it is computed by the formula `pages × seq_page_cost + rows × cpu_tuple_cost`. Check on the `users` table:

```sql
SELECT relpages, reltuples::int AS tuples FROM pg_class WHERE oid = 'users'::regclass;
SHOW seq_page_cost; SHOW cpu_tuple_cost; SHOW cpu_operator_cost;
EXPLAIN SELECT * FROM users;
```

```text
 relpages | tuples
----------+--------
      636 | 100000
(1 row)

 seq_page_cost
---------------
 1
(1 row)

 cpu_tuple_cost
----------------
 0.01
(1 row)

 cpu_operator_cost
-------------------
 0.0025
(1 row)

                          QUERY PLAN
--------------------------------------------------------------
 Seq Scan on users  (cost=0.00..1636.00 rows=100000 width=17)
(1 row)
```

636 pages × 1.0 + 100,000 rows × 0.01 = 1636 — exactly what `EXPLAIN` showed. Checking the formula and adding a condition (`+ rows × cpu_operator_cost`):

```sql
SELECT relpages * 1.0 + reltuples * 0.01 AS seq_scan_cost FROM pg_class WHERE oid = 'users'::regclass;
EXPLAIN SELECT * FROM users WHERE country_id = 7;
```

```text
 seq_scan_cost
---------------
          1636
(1 row)

                         QUERY PLAN
------------------------------------------------------------
 Seq Scan on users  (cost=0.00..1886.00 rows=2007 width=17)
   Filter: (country_id = 7)
(2 rows)
```

```sql
SELECT relpages * 1.0 + reltuples * (0.01 + 0.0025) AS seq_scan_with_filter FROM pg_class WHERE oid = 'users'::regclass;
```

```text
 seq_scan_with_filter
----------------------
                 1886
(1 row)
```

1636 + 100,000 × 0.0025 = 1886: exactly what `Seq Scan` with a filter costs. Cost is not seconds but a sum of page reads and row processing by constants; what matters is not the absolute value but comparing plans.

## Views vanish

A view is a saved query; at the rewrite stage it is substituted into the query:

```sql
CREATE VIEW big_users AS SELECT * FROM users WHERE id > 99000;
EXPLAIN (COSTS OFF) SELECT name FROM big_users WHERE country_id = 7;
```

```text
              QUERY PLAN
--------------------------------------
 Index Scan using users_pkey on users
   Index Cond: (id > 99000)
   Filter: (country_id = 7)
(3 rows)
```

The plan has no view `big_users`: what remains is an `Index Scan` on the table with the condition `id > 99000` from the definition and the filter `country_id = 7` from the query.

## Takeaways

- A query goes through parse, analyze, rewrite, plan and execute.
- A plan is a tree of operators; in the Volcano model each operator requests rows from its children through `next()`.
- Laziness lets `LIMIT` stop work: the first query read 9 rows of a million.
- `Sort`, hash table construction and `HashAgg` are blocking: they need all their input.
- Cost is a formula by page and row counts; you can verify it by hand.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: Overview of PostgreSQL Internals (path of a query)](https://www.postgresql.org/docs/17/query-path.html)
- [PostgreSQL 17: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [PostgreSQL 17: Planner Cost Constants](https://www.postgresql.org/docs/17/runtime-config-query.html#RUNTIME-CONFIG-QUERY-CONSTANTS)
- [PostgreSQL 17: The Rule System (views)](https://www.postgresql.org/docs/17/rules-views.html)
- Graefe. Volcano — An Extensible and Parallel Query Evaluation System, IEEE TKDE, 1994
- Boncz et al. MonetDB/X100: Hyper-Pipelining Query Execution, CIDR 2005
- Alex Petrov. Database Internals, chapter 1 (O'Reilly)
