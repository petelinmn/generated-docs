---
title: "Секционирование: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 10-partitioning
part: 3
tags: [partitioning, partition-pruning, retention, ddl]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Секционирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [DDL и ограничения](../03-data-modeling-ddl/basics.ru.md), [индексы](../05-indexes/basics.ru.md) · **Время:** ~2 ч

## Зачем это нужно

Таблица событий, логов или измерений растёт без конца: индексы увеличиваются, а удаление старых данных через `DELETE` оставляет мёртвые строки, которые должен убирать `VACUUM`. Секционирование (partitioning) делит одну логическую таблицу на несколько физических — секции (partitions). Приложение работает с родительской таблицей, а PostgreSQL сам направляет строки в нужную секцию и читает только те, что нужны запросу.

## Первая секционированная таблица

Родитель объявляет способ деления `PARTITION BY` и ключ секционирования (partition key). Сам он строк не хранит.

```sql
SET timezone = 'UTC';

CREATE TABLE events (
    id         bigint GENERATED ALWAYS AS IDENTITY,
    created_at timestamptz NOT NULL,
    kind       text NOT NULL,
    PRIMARY KEY (id, created_at)
) PARTITION BY RANGE (created_at);

CREATE TABLE events_2026_01 PARTITION OF events
    FOR VALUES FROM ('2026-01-01 00:00+00') TO ('2026-02-01 00:00+00');
CREATE TABLE events_2026_02 PARTITION OF events
    FOR VALUES FROM ('2026-02-01 00:00+00') TO ('2026-03-01 00:00+00');

INSERT INTO events (created_at, kind) VALUES
    ('2026-01-15 10:00+00', 'click'),
    ('2026-02-01 00:00+00', 'view');

SELECT tableoid::regclass AS partition, id, created_at, kind FROM events ORDER BY id;
```

```text
   partition    | id |       created_at       | kind
----------------+----+------------------------+-------
 events_2026_01 |  1 | 2026-01-15 10:00:00+00 | click
 events_2026_02 |  2 | 2026-02-01 00:00:00+00 | view
```

- `tableoid::regclass` показывает, в какой таблице физически лежит строка.
- Нижняя граница `FROM` **включается**, верхняя `TO` **исключается**. Поэтому полночь 1 февраля попала в февраль, а соседние секции стыкуются без дыр и пересечений.
- Границы для `timestamptz` пишите с явным смещением: без него значение читается в часовом поясе сессии.

Если подходящей секции нет, вставка падает:

```sql
INSERT INTO events (created_at, kind) VALUES ('2026-03-05 00:00+00', 'click');
```

```text
ERROR:  no partition of relation "events" found for row
DETAIL:  Partition key of the failing row contains (created_at) = (2026-03-05 00:00:00+00).
```

Секции нужно создавать заранее: по расписанию (cron, задача приложения) или расширением вроде `pg_partman`.

## Отсечение секций

Отсечение секций (partition pruning) — главный выигрыш в запросах: по условию на ключ планировщик понимает, какие секции читать.

```sql
EXPLAIN (COSTS OFF) SELECT * FROM events
WHERE created_at >= '2026-02-10 00:00+00' AND created_at < '2026-02-11 00:00+00';
```

```text
 Seq Scan on events_2026_02 events
   Filter: ((created_at >= '2026-02-10 00:00:00+00'::timestamp with time zone) AND (created_at < '2026-02-11 00:00:00+00'::timestamp with time zone))
```

Январская секция в плане отсутствует. Но если обернуть ключ в функцию, отсечь нечего:

```sql
EXPLAIN (COSTS OFF) SELECT * FROM events
WHERE date_trunc('month', created_at) = '2026-02-01 00:00+00';
```

```text
 Append
   ->  Seq Scan on events_2026_01 events_1
         Filter: (date_trunc('month'::text, created_at) = '2026-02-01 00:00:00+00'::timestamp with time zone)
   ->  Seq Scan on events_2026_02 events_2
         Filter: (date_trunc('month'::text, created_at) = '2026-02-01 00:00:00+00'::timestamp with time zone)
```

Пишите условия диапазоном по самому ключу. Подробнее о чтении планов — [Производительность и EXPLAIN](../09-performance-explain/basics.ru.md).

## Ключи и индексы

Индекс, созданный на родителе, появляется на каждой секции, в том числе на будущих:

```sql
CREATE INDEX events_kind_idx ON events (kind);

SELECT indexrelid::regclass AS index, indrelid::regclass AS table
FROM pg_index WHERE indrelid IN ('events_2026_01'::regclass, 'events_2026_02'::regclass)
ORDER BY indexrelid::regclass::text;
```

```text
          index          |     table
-------------------------+----------------
 events_2026_01_kind_idx | events_2026_01
 events_2026_01_pkey     | events_2026_01
 events_2026_02_kind_idx | events_2026_02
 events_2026_02_pkey     | events_2026_02
```

Уникальность проверяется индексом внутри каждой секции. Поэтому `PRIMARY KEY` и `UNIQUE` **обязаны включать все столбцы ключа секционирования**:

```sql
CREATE TABLE bad (id int PRIMARY KEY, d date) PARTITION BY RANGE (d);
```

```text
ERROR:  unique constraint on partitioned table must include all partitioning columns
DETAIL:  PRIMARY KEY constraint on table "bad" lacks column "d" which is part of the partition key.
```

## Удаление старых данных

Удалить месяц — значит удалить таблицу. Это быстрая операция над каталогом, без построчного удаления и мёртвых строк:

```sql
DROP TABLE events_2026_01;
SELECT count(*) FROM events;
```

```text
 count
-------
     1
```

`DROP TABLE` секции берёт блокировку `ACCESS EXCLUSIVE` на родителя, то есть на мгновение останавливает все запросы к таблице. Мягкий вариант — отсоединение — в [продвинутой теории](advanced.ru.md).

## Когда секционировать

Секционирование окупается на **очень больших** таблицах (ориентир из документации — таблица больше объёма памяти сервера), когда запросы фильтруют по ключу или данные удаляются целыми порциями. Для обычной таблицы с хорошим индексом оно только добавит сложности.

## Ошибки новичка

- ❌ Не создать секцию на следующий период → ✅ создавать заранее и следить за этим.
- ❌ Выбрать ключ, по которому не фильтруют → ✅ ключ берётся из условий реальных запросов и правил хранения.
- ❌ Ждать глобальной уникальности `id` → ✅ уникальный ключ включает ключ секционирования.
- ❌ Считать `TO` включающей границей → ✅ следующая секция начинается ровно с `TO` предыдущей.

## Связанные материалы

- [Индексы](../05-indexes/overview.ru.md)
- [Производительность и EXPLAIN](../09-performance-explain/overview.ru.md)
- [Репликация и шардирование: system design](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)

## Источники

- [Table Partitioning](https://www.postgresql.org/docs/17/ddl-partitioning.html)
- [CREATE TABLE](https://www.postgresql.org/docs/17/sql-createtable.html)
