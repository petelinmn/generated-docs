---
title: "Выполнение запросов: базовая теория"
lang: ru
track: databases-internals
kind: module
doc: basics
slug: 05-query-execution
part: 1
tags: [query-execution, volcano-model, iterator-model, explain, operators, cost-model, vectorized-execution, pipeline-breaker, query-plan]
versions: "PostgreSQL 17.5"
status: draft
updated: 2026-12-28
---

# Выполнение запросов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL: SELECT](../../../sql/modules/02-select/basics.ru.md), [SQL: планы запросов](../../../sql/modules/11-query-plans/basics.ru.md) · **Время:** ~2 ч

SQL говорит, **что** получить, но не **как**. Между текстом запроса и результатом лежит конвейер, который разбирает запрос, выбирает способ выполнения и запускает дерево операторов. Модуль разбирает этот путь, разбирает классическую модель выполнения (Volcano) и сверяет её с реальными планами PostgreSQL 17.5.

## Путь запроса

1. **Разбор** (parse): текст превращается в дерево; ошибки синтаксиса выдаются здесь.
2. **Анализ** (analyze): имена таблиц и столбцов сопоставляются со схемой, проверяются типы.
3. **Переписывание** (rewrite): представления (views) заменяются их определениями.
4. **Планирование** (plan): оптимизатор перебирает способы выполнения и по оценке стоимости выбирает самый дешёвый.
5. **Выполнение** (execute): исполнитель запускает дерево операторов и отдаёт строки клиенту.

План — это **дерево операторов**: листья читают таблицы и индексы, внутренние узлы фильтруют, соединяют, сортируют и агрегируют.

## Модель Volcano: операторы с `next()`

Самая распространённая модель выполнения — **итераторная** (Volcano, Graefe, 1994). У каждого оператора три метода: `open()`, `next()` и `close()`. `next()` возвращает следующую строку или «строк больше нет». Оператор не хранит результат целиком: он **запрашивает** строки у дочернего оператора по одной, когда они нужны (pull-модель).

| Оператор | Что делает на `next()` | Копит ли строки |
|---|---|---|
| Scan | отдаёт следующую строку таблицы | нет |
| Filter | запрашивает строки у дочернего, пока не найдёт подходящую | нет |
| Project | берёт строку и оставляет нужные столбцы | нет |
| Limit | после `n` строк перестаёт запрашивать | нет |
| Sort | сначала забирает весь вход, потом отдаёт по одной | весь вход |
| HashJoin | сначала строит хеш-таблицу по одной стороне, потом идёт по второй | сторона build |
| HashAgg | сначала читает весь вход в группы | группы |

Запрос «имена пользователей из страны 1» — это `Project(Filter(Scan(users)))`:

```mermaid
sequenceDiagram
    participant C as Клиент
    participant P as Project
    participant F as Filter (country = 1)
    participant S as Scan users
    C->>P: next()
    P->>F: next()
    F->>S: next()
    S-->>F: (1, user1, 1)
    F-->>P: подходит
    P-->>C: (1, user1)
    C->>P: next()
    P->>F: next()
    F->>S: next()
    S-->>F: (2, user2, 2) — не подходит
    F->>S: next()
    S-->>F: (3, user3, 0) — не подходит
    F->>S: next()
    S-->>F: (4, user4, 1)
    F-->>P: подходит
    P-->>C: (4, user4)
```

Корень запрашивает строку у `Project`, тот — у `Filter`, а тот — у `Scan`. Строка движется вверх по дереву, не накапливаясь. Каждый оператор — маленький и не знает, что ниже: это делает набор операторов расширяемым.


## Ленивость и ранняя остановка

Раз строки запрашиваются по одной, `LIMIT` может остановить всю цепочку. Таблица из миллиона строк с номерами 0–999 999:

```mermaid
flowchart BT
    subgraph A["без сортировки"]
        S1[Scan] --> F1["Filter: чётные"] --> L1["Limit 5"]
    end
    subgraph B["с сортировкой по убыванию"]
        S2[Scan] --> O2["Sort"] --> L2["Limit 5"]
    end
```

| План | Результат | Прочитано строк из таблицы |
|---|---|---|
| Limit 5 над Filter | 0, 2, 4, 6, 8 | 9 |
| Limit 5 над Sort | 999999 … 999995 | 1 000 000 |

Первый запрос прочитал из миллиона строк только девять: пять чётных чисел набрались, и `Limit` перестал запрашивать. Во втором под `Limit` стоит `Sort` — **блокирующий оператор**: чтобы выдать первую строку, он обязан получить **весь** вход, и таблица прочитана целиком. Поэтому `ORDER BY ... LIMIT` без подходящего индекса дорог.


## Соединение и агрегация

`HashJoin` строит хеш-таблицу по одной стороне (build), затем читает вторую (probe) и находит совпадения. `HashAgg` группирует строки.

| users (id, имя, страна) | countries (id, код) |
|---|---|
| 1, ann, 10 | 10, NL |
| 2, bob, 20 | 20, FR |
| 3, eve, 10 | 40, DE |
| 4, dan, 30 | |

```mermaid
flowchart BT
    C["Scan countries"] -->|build| J["HashJoin по id страны"]
    U["Scan users"] -->|probe| J
    J --> P["Project имя, код"]
    U2["Scan users"] --> G["HashAgg: count по стране"]
```

| Результат соединения | Результат агрегации (страна, количество) |
|---|---|
| ann NL, bob FR, eve NL | 10 — 2, 20 — 1, 30 — 1 |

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
