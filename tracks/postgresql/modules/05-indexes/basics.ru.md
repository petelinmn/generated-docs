---
title: "Индексы: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 05-indexes
part: 2
tags: [index, b-tree, gin, brin, query-plan]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-26
---

# Индексы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** `SELECT`, `WHERE`, `ORDER BY` · **Время:** ~2 ч

## О чём этот модуль

В [модуле 04](../04-joins-and-subqueries/basics.ru.md) запросы работали на нескольких строках, где скорость не заметна. Таблица событий магазина (просмотры, оплаты, ошибки) быстро вырастает до миллионов строк, и запрос «последние 10 событий пользователя» без подготовки читает её целиком. К концу модуля читатель умеет:

- объяснить, что такое индекс и чем он оплачивается;
- создать составной индекс под запрос и проверить его через `EXPLAIN`;
- понимать, почему планировщик иногда игнорирует индекс;
- читать основные узлы плана: `Seq Scan`, `Index Scan`, `Index Only Scan`, `Bitmap Scan`.

## Модель: индекс — упорядоченный указатель

**Индекс (index)** — отдельная структура, в которой значения столбца (или нескольких) хранятся в порядке сортировки со ссылками на строки таблицы. Основной тип — **B-tree** (сбалансированное дерево): поиск значения, диапазона и отсортированный вывод идут за время, почти не зависящее от размера таблицы. Цена: индекс занимает место и обновляется при каждой вставке, изменении и удалении строк. **Планировщик (planner)** выбирает способ выполнения по оценке стоимости и статистике, собранной командой `ANALYZE`; **`EXPLAIN`** показывает выбранный план.

Аналогия: предметный указатель в конце книги. Искать слово по указателю быстрее, чем перелистывать все страницы, но если нужны почти все страницы, листать книгу проще; а при каждом изменении текста указатель надо обновлять.

```mermaid
flowchart TD
  Q[query: WHERE user_id = 42] --> P{planner}
  P -->|few rows match| I[Index Scan: walk the index, fetch rows]
  P -->|most rows match| S[Seq Scan: read the whole table]
  P -->|index covers the query| O[Index Only Scan]
  I --> R[result]
  S --> R
  O --> R
```

## Данные для примеров

Все планы модуля получены на PostgreSQL 17.11 с этой таблицей. Планы зависят от данных и статистики, поэтому на других данных они могут отличаться.

```sql
CREATE TABLE events (
    id int PRIMARY KEY, user_id int NOT NULL, status text NOT NULL,
    email text NOT NULL, created_at timestamptz NOT NULL, payload jsonb NOT NULL
);
INSERT INTO events
SELECT i, i % 1000,
       CASE WHEN i % 100 = 0 THEN 'failed' ELSE 'done' END,
       'User' || i || '@example.com',
       timestamptz '2026-01-01 00:00+00' + i * interval '1 minute',
       jsonb_build_object('kind', 'k' || (i % 50))
FROM generate_series(1, 100000) i;
VACUUM ANALYZE events;
SET max_parallel_workers_per_gather = 0;   -- simpler plans for the examples
```

## Первый индекс

```sql
EXPLAIN (COSTS OFF) SELECT * FROM events WHERE user_id = 42;
-- Seq Scan on events
--   Filter: (user_id = 42)

CREATE INDEX events_user_created ON events (user_id, created_at);

EXPLAIN (COSTS OFF) SELECT * FROM events WHERE user_id = 42 ORDER BY created_at DESC LIMIT 10;
-- Limit
--   ->  Index Scan Backward using events_user_created on events
--         Index Cond: (user_id = 42)
```

`Seq Scan` читает всю таблицу и отбрасывает неподходящее. `Index Scan` идёт к нужной части индекса и достаёт строки из таблицы. Индекс упорядочен по `(user_id, created_at)`, поэтому строки одного пользователя уже расположены по времени и читаются в обратную сторону: шага сортировки нет.

## Что индексируется само

Ограничения `PRIMARY KEY` и `UNIQUE` создают уникальные B-tree-индексы. Внешний ключ **не** создаёт индекс по ссылающейся колонке.

## Составные индексы

`(user_id, created_at)` упорядочен по первой колонке, а внутри неё по второй. Он обслуживает:

| Условие запроса | Насколько хорошо |
|---|---|
| `user_id = ?` | хорошо |
| `user_id = ? AND created_at > ?` | хорошо |
| `user_id = ? ORDER BY created_at` | хорошо, без сортировки |
| только `created_at = ?` | плохо: нет первой колонки, чтобы сузить поиск |

## Селективность

```sql
CREATE INDEX events_status ON events (status);
EXPLAIN (COSTS OFF) SELECT * FROM events WHERE status = 'done';    -- Seq Scan: 99% of rows
EXPLAIN (COSTS OFF) SELECT * FROM events WHERE status = 'failed';  -- Index Scan: 1% of rows
```

Достать почти все строки через индекс дороже, чем один раз прочитать таблицу, поэтому планировщик индекс игнорирует.

## Как читать план

| Узел | Смысл |
|---|---|
| `Seq Scan` | читается вся таблица |
| `Index Scan` | индекс, затем таблица для каждого совпадения |
| `Index Only Scan` | отвечает один индекс, таблица — только когда видимость неизвестна |
| `Bitmap Index Scan` + `Bitmap Heap Scan` | сначала собрать места совпадений, потом читать страницы таблицы по порядку |

`EXPLAIN` показывает план, `EXPLAIN ANALYZE` ещё и выполняет запрос и показывает фактические строки. Осторожно: `ANALYZE` по-настоящему выполняет `UPDATE` и `DELETE`.

## Сценарий: «последние 10 событий пользователя» на 100 000 строк

Скрипт создаёт таблицу `events` из раздела «Данные для примеров» в схеме `m05`, показывает план запроса до и после составного индекса, поведение планировщика на частых и редких значениях, индекс по выражению и размеры индексов. План без `COSTS` и времени детерминирован; результаты получены на PostgreSQL 17.12:

`idx.sql`:

```sql
SET client_min_messages = warning;
DROP SCHEMA IF EXISTS m05 CASCADE;
CREATE SCHEMA m05;
SET search_path = m05;
CREATE TABLE events (
    id int PRIMARY KEY, user_id int NOT NULL, status text NOT NULL,
    email text NOT NULL, created_at timestamptz NOT NULL, payload jsonb NOT NULL
);
INSERT INTO events
SELECT i, i % 1000,
       CASE WHEN i % 100 = 0 THEN 'failed' ELSE 'done' END,
       'User' || i || '@example.com',
       timestamptz '2026-01-01 00:00+00' + i * interval '1 minute',
       jsonb_build_object('kind', 'k' || (i % 50))
FROM generate_series(1, 100000) i;
VACUUM ANALYZE events;
SET max_parallel_workers_per_gather = 0;

-- no index on user_id: the whole table is read
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM events WHERE user_id = 42 ORDER BY created_at DESC LIMIT 10;

CREATE INDEX events_user_created ON events (user_id, created_at);
ANALYZE events;

EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM events WHERE user_id = 42 ORDER BY created_at DESC LIMIT 10;

-- selectivity: the planner ignores an index for 99% of rows
CREATE INDEX events_status ON events (status);
ANALYZE events;
EXPLAIN (COSTS OFF) SELECT * FROM events WHERE status = 'done';
EXPLAIN (COSTS OFF) SELECT * FROM events WHERE status = 'failed';

-- a function on the column hides the index; an expression index brings it back
CREATE INDEX events_email ON events (email);
ANALYZE events;
EXPLAIN (COSTS OFF) SELECT id FROM events WHERE lower(email) = 'user500@example.com';
CREATE INDEX events_email_lower ON events (lower(email));
ANALYZE events;
EXPLAIN (COSTS OFF) SELECT id FROM events WHERE lower(email) = 'user500@example.com';

SELECT indexname, pg_size_pretty(pg_relation_size(('m05.' || indexname)::regclass)) AS size
FROM pg_indexes WHERE schemaname = 'm05' AND tablename = 'events' ORDER BY indexname;
```

```text
SET client_min_messages = warning;
SET
DROP SCHEMA IF EXISTS m05 CASCADE;
DROP SCHEMA
CREATE SCHEMA m05;
CREATE SCHEMA
SET search_path = m05;
SET
CREATE TABLE events (
    id int PRIMARY KEY, user_id int NOT NULL, status text NOT NULL,
    email text NOT NULL, created_at timestamptz NOT NULL, payload jsonb NOT NULL
);
CREATE TABLE
INSERT INTO events
SELECT i, i % 1000,
       CASE WHEN i % 100 = 0 THEN 'failed' ELSE 'done' END,
       'User' || i || '@example.com',
       timestamptz '2026-01-01 00:00+00' + i * interval '1 minute',
       jsonb_build_object('kind', 'k' || (i % 50))
FROM generate_series(1, 100000) i;
INSERT 0 100000
VACUUM ANALYZE events;
VACUUM
SET max_parallel_workers_per_gather = 0;
SET
-- no index on user_id: the whole table is read
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM events WHERE user_id = 42 ORDER BY created_at DESC LIMIT 10;
                        QUERY PLAN                        
----------------------------------------------------------
 Limit (actual rows=10 loops=1)
   ->  Sort (actual rows=10 loops=1)
         Sort Key: created_at DESC
         Sort Method: top-N heapsort  Memory: 27kB
         ->  Seq Scan on events (actual rows=100 loops=1)
               Filter: (user_id = 42)
               Rows Removed by Filter: 99900
(7 rows)

CREATE INDEX events_user_created ON events (user_id, created_at);
CREATE INDEX
ANALYZE events;
ANALYZE
EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF, SUMMARY OFF)
SELECT * FROM events WHERE user_id = 42 ORDER BY created_at DESC LIMIT 10;
                                       QUERY PLAN                                       
----------------------------------------------------------------------------------------
 Limit (actual rows=10 loops=1)
   ->  Index Scan Backward using events_user_created on events (actual rows=10 loops=1)
         Index Cond: (user_id = 42)
(3 rows)

-- selectivity: the planner ignores an index for 99% of rows
CREATE INDEX events_status ON events (status);
CREATE INDEX
ANALYZE events;
ANALYZE
EXPLAIN (COSTS OFF) SELECT * FROM events WHERE status = 'done';
            QUERY PLAN             
-----------------------------------
 Seq Scan on events
   Filter: (status = 'done'::text)
(2 rows)

EXPLAIN (COSTS OFF) SELECT * FROM events WHERE status = 'failed';
                QUERY PLAN                
------------------------------------------
 Index Scan using events_status on events
   Index Cond: (status = 'failed'::text)
(2 rows)

-- a function on the column hides the index; an expression index brings it back
CREATE INDEX events_email ON events (email);
CREATE INDEX
ANALYZE events;
ANALYZE
EXPLAIN (COSTS OFF) SELECT id FROM events WHERE lower(email) = 'user500@example.com';
                       QUERY PLAN                       
--------------------------------------------------------
 Seq Scan on events
   Filter: (lower(email) = 'user500@example.com'::text)
(2 rows)

CREATE INDEX events_email_lower ON events (lower(email));
CREATE INDEX
ANALYZE events;
ANALYZE
EXPLAIN (COSTS OFF) SELECT id FROM events WHERE lower(email) = 'user500@example.com';
                         QUERY PLAN                         
------------------------------------------------------------
 Index Scan using events_email_lower on events
   Index Cond: (lower(email) = 'user500@example.com'::text)
(2 rows)

SELECT indexname, pg_size_pretty(pg_relation_size(('m05.' || indexname)::regclass)) AS size
FROM pg_indexes WHERE schemaname = 'm05' AND tablename = 'events' ORDER BY indexname;
      indexname      |  size   
---------------------+---------
 events_email        | 3992 kB
 events_email_lower  | 3992 kB
 events_pkey         | 2208 kB
 events_status       | 696 kB
 events_user_created | 3104 kB
(5 rows)
```

### Разбор

- Без индекса план — `Seq Scan`: прочитано всё и отброшено `Rows Removed by Filter: 99900` строк, затем `Sort` выбрал 10 лучших.
- После `events_user_created (user_id, created_at)` план — `Index Scan Backward`: индекс отсортирован по пользователю и времени, поэтому 10 последних строк читаются с конца без сортировки и без обхода таблицы.
- По `status = 'done'` (99% строк) планировщик выбрал `Seq Scan`: идти в таблицу по индексу за почти каждой строкой дороже, чем прочитать её подряд. По `status = 'failed'` (1%) выбран индекс.
- `lower(email) = …` не использует индекс по `email`: функция над столбцом скрывает его. Индекс по выражению `(lower(email))` возвращает `Index Scan`.
- Размеры показывают цену: индекс по `email` занимает около 4 МБ, а индекс по `status` с двумя значениями — менее 1 МБ; каждый индекс замедляет запись.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| точный отбор или диапазон по столбцу в частых запросах | B-tree-индекс | индекс «на всякий случай» |
| отбор по нескольким столбцам с сортировкой | составной индекс в порядке запроса | два одностолбцовых индекса |
| условие над выражением (`lower(email)`) | индекс по выражению | функция над столбцом без индекса |
| редкий статус в большой таблице | частичный индекс (`WHERE status = 'failed'`) | индекс по всему столбцу с двумя значениями |
| JSON, полнотекстовый поиск | GIN-индекс ([модуль 08](../08-json-and-operators/basics.ru.md)) | B-tree |
| таблица с интенсивной записью | минимум индексов | индекс на каждый столбец |

Сравнение с аналогами: в [Redis](../../../redis/overview.ru.md) быстрый доступ даёт сам ключ, но выборки по диапазону и условиям требуют своих структур; в колоночных базах ([ClickHouse](../../../clickhouse/overview.ru.md)) вместо B-tree опираются на сортировку данных и разреженные индексы. Устройство B-tree — в [треке внутреннего устройства баз данных](../../../databases-internals/overview.ru.md); анализ медленных запросов продолжается в [модуле 09](../09-performance-explain/basics.ru.md).

## Попробуйте сами

1. Удалите `events_status` командой `DROP INDEX` и посмотрите план для `status = 'failed'`. Что изменится?
2. Создайте частичный индекс `events_failed ON events (created_at) WHERE status = 'failed'`. Какого он размера и для каких запросов используется?
3. Почему индекс `events_user_created` не помогает запросу по `status = 'done' AND created_at > …`?

<details>
<summary>Ответы</summary>

1. План станет `Seq Scan`: отбор по редкому значению снова читает всю таблицу (проверено запуском).
2. 40 КБ против 696 КБ у полного индекса по `status` (проверено запуском). Он используется для запросов с `status = 'failed'` и условием по `created_at`; для `status = 'done'` его использовать нельзя.
3. Индекс начинается со столбца `user_id`, а запрос на него не опирается; планировщик выбрал `Seq Scan` (проверено запуском).

</details>

## Ошибки новичка

- ❌ Считать, что индекс используется всегда → ✅ проверять через `EXPLAIN`.
- ❌ Два индекса по одной колонке там, где запросу нужен один составной → ✅ строить индекс по форме запроса.
- ❌ Забыть колонку внешнего ключа → ✅ индексировать, если по ней соединяют или удаляют.
- ❌ Проверять на десяти строках → ✅ планы на крошечных таблицах ничего не говорят.

## Итоги

- Индекс — упорядоченная структура со ссылками на строки: ускоряет отбор и сортировку, но занимает место и замедляет запись.
- `PRIMARY KEY` и `UNIQUE` создают индекс сами; внешний ключ — нет.
- Составной индекс работает слева направо; его порядок должен повторять запрос.
- Планировщик выбирает `Seq Scan`, если запрос затрагивает почти всю таблицу, и индекс, если строк мало.
- Функция над столбцом скрывает индекс; для неё создают индекс по выражению; план проверяют через `EXPLAIN`.

**Дальше:** индексы ускоряют чтение, а изменения нескольких строк должны выполняться как одно целое. Как это обеспечивают транзакции, — в [модуле 06](../06-transactions/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [PostgreSQL 17: типы индексов](https://www.postgresql.org/docs/17/indexes-types.html)
- [PostgreSQL 17: составные индексы](https://www.postgresql.org/docs/17/indexes-multicolumn.html)
- [PostgreSQL 17: index-only scans](https://www.postgresql.org/docs/17/indexes-index-only-scans.html)
- [PostgreSQL 17: CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
