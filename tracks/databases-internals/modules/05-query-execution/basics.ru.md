---
title: "Выполнение запросов: базовая теория"
lang: ru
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

# Выполнение запросов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL: SELECT](../../../sql/modules/02-select/basics.ru.md), [SQL: планы запросов](../../../sql/modules/11-query-plans/basics.ru.md) · **Время:** ~2 ч

SQL говорит, **что** получить, но не **как**. Между текстом запроса и результатом лежит конвейер, который разбирает запрос, выбирает способ выполнения и запускает дерево операторов. Модуль разбирает этот путь, реализует классическую модель выполнения (Volcano) на Python 3.14 и сверяет её с реальными планами PostgreSQL 17.5. Вывод скопирован из запуска.

## Путь запроса

1. **Разбор** (parse): текст превращается в дерево; ошибки синтаксиса выдаются здесь.
2. **Анализ** (analyze): имена таблиц и столбцов сопоставляются со схемой, проверяются типы.
3. **Переписывание** (rewrite): представления (views) заменяются их определениями.
4. **Планирование** (plan): оптимизатор перебирает способы выполнения и по оценке стоимости выбирает самый дешёвый.
5. **Выполнение** (execute): исполнитель запускает дерево операторов и отдаёт строки клиенту.

План — это **дерево операторов**: листья читают таблицы и индексы, внутренние узлы фильтруют, соединяют, сортируют и агрегируют.

## Модель Volcano: операторы с `next()`

Самая распространённая модель выполнения — **итераторная** (Volcano, Graefe, 1994). У каждого оператора три метода: `open()`, `next()` и `close()`. `next()` возвращает следующую строку или `None`. Оператор не хранит результат целиком: он **запрашивает** строки у дочернего оператора по одной, когда они нужны (pull-модель).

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

Запрос «имена пользователей из страны 1» — это `Project(Filter(Scan(...)))`:

```python
# (operators from above)
users = [(i, f"user{i}", i % 3) for i in range(1, 11)]          # (id, name, country_id)
plan = Project(Filter(Scan(users), lambda r: r[2] == 1), lambda r: (r[0], r[1]))
print(list(plan))
```

```text
[(1, 'user1'), (4, 'user4'), (7, 'user7'), (10, 'user10')]
```

Корень запрашивает строку у `Project`, тот — у `Filter`, а тот — у `Scan`. Строка движется вверх по дереву, не накапливаясь. Каждый оператор — маленький и не знает, что ниже: это делает набор операторов расширяемым.

## Ленивость и ранняя остановка

Раз строки запрашиваются по одной, `LIMIT` может остановить всю цепочку:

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

Первый запрос прочитал из миллиона строк только девять: пять чётных чисел набрались, и `Limit` перестал запрашивать. Во втором запросе под `Limit` стоит `Sort` — **блокирующий оператор**: чтобы выдать первую строку, он обязан получить **весь** вход, и таблица была прочитана целиком. Поэтому `ORDER BY ... LIMIT` без подходящего индекса дорог.

## Соединение и агрегация

`HashJoin` строит хеш-таблицу по одной стороне (build), затем читает вторую (probe) и находит совпадения. `HashAgg` группирует строки:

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

Страна 30 отсутствует в справочнике, поэтому `dan` из результата соединения пропал (внутреннее соединение), а агрегат посчитал всех: две строки в группе 10.

## Тот же план в PostgreSQL

`EXPLAIN` показывает дерево операторов. Запрос с соединением, фильтром, сортировкой и `LIMIT`:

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

Читать нужно снизу вверх по вложенности: `Index Scan` и `Seq Scan` — листья, `Hash Join` соединяет их, `Sort` сортирует результат, `Limit` берёт пять строк. Это те же операторы, что мы реализовали.

Ранняя остановка в реальном плане:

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

`Seq Scan` отдал только пять строк (`actual rows=5`) и пропустил восемь (`Rows Removed by Filter: 8`): сканирование остановилось, как только `Limit` получил свои пять строк. Теперь та же выборка с сортировкой по неиндексированному столбцу:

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

`Sort` — блокирующий оператор: `Seq Scan` отдал все 100 000 строк, прежде чем `Sort` вернул первую. PostgreSQL использует `top-N heapsort` (держит в памяти только пять лучших строк, 25 КБ), но читать всё равно приходится. Если сортировка совпадает с индексом:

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

`Index Scan` отдаёт строки уже в нужном порядке, и `Limit` останавливает его после пяти: сортировка исчезла из плана.

## Откуда берутся числа стоимости

Оптимизатор оценивает стоимость в условных единицах. Для полного сканирования она считается по формуле: `страниц × seq_page_cost + строк × cpu_tuple_cost`. Проверим на таблице `users`:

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

636 страниц × 1,0 + 100 000 строк × 0,01 = 1636 — ровно столько показал `EXPLAIN`. Проверка формулы и добавление условия (`+ строк × cpu_operator_cost`):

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

1636 + 100 000 × 0,0025 = 1886: ровно столько стоит `Seq Scan` с фильтром. Стоимость — не секунды, а сумма чтений страниц и обработки строк по константам; важна не абсолютная величина, а сравнение планов.

## Представления исчезают

Представление — это сохранённый запрос; на этапе переписывания оно подставляется в запрос:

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

В плане нет представления `big_users`: остался `Index Scan` по таблице с условием `id > 99000` из определения и фильтром `country_id = 7` из запроса.

## Что запомнить

- Запрос проходит разбор, анализ, переписывание, планирование и выполнение.
- План — дерево операторов; в модели Volcano каждый оператор запрашивает строки у дочерних через `next()`.
- Ленивость позволяет `LIMIT` остановить работу: первый запрос прочитал 9 строк из миллиона.
- `Sort`, построение хеш-таблицы и `HashAgg` — блокирующие: им нужен весь вход.
- Стоимость — формула по числу страниц и строк; её можно проверить руками.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: Overview of PostgreSQL Internals (path of a query)](https://www.postgresql.org/docs/17/query-path.html)
- [PostgreSQL 17: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)
- [PostgreSQL 17: Planner Cost Constants](https://www.postgresql.org/docs/17/runtime-config-query.html#RUNTIME-CONFIG-QUERY-CONSTANTS)
- [PostgreSQL 17: The Rule System (views)](https://www.postgresql.org/docs/17/rules-views.html)
- Graefe. Volcano — An Extensible and Parallel Query Evaluation System, IEEE TKDE, 1994
- Boncz et al. MonetDB/X100: Hyper-Pipelining Query Execution, CIDR 2005
- Alex Petrov. Database Internals, chapter 1 (O'Reilly)
