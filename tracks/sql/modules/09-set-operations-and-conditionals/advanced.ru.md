---
title: "Операции над множествами и условные выражения: продвинутая теория"
lang: ru
track: sql
kind: module
doc: advanced
slug: 09-set-operations-and-conditionals
part: 2
tags: [union, intersect, except, case, coalesce, nullif, set-operations, conditional-expressions, null]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Операции над множествами и условные выражения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## ALL-варианты и кратности

`INTERSECT ALL` и `EXCEPT ALL` учитывают количество повторов: для пересечения берётся минимум повторов, для разности — вычитание:

```sql
SELECT v FROM a INTERSECT ALL SELECT v FROM b ORDER BY v;
```

```text
 v
---
 2
 3

(3 rows)
```

В `a` двойка встречается 2 раза, в `b` — 1: в `INTERSECT ALL` она одна. Для `EXCEPT ALL`:

```sql
SELECT v FROM a EXCEPT ALL SELECT v FROM b ORDER BY v;
```

```text
 v
---
 1
 2
(2 rows)
```

`2` осталась один раз: 2 − 1 = 1.

## Приоритет операций

`INTERSECT` связывает сильнее, чем `UNION` и `EXCEPT`. Запрос `a UNION b INTERSECT 3` читается как `a UNION (b INTERSECT 3)`:

```sql
SELECT v FROM a UNION SELECT v FROM b INTERSECT SELECT 3 ORDER BY v;
```

```text
 v
---
 1
 2
 3

(4 rows)
```

Скобки меняют смысл:

```sql
(SELECT v FROM a UNION SELECT v FROM b) INTERSECT SELECT 3 ORDER BY v;
```

```text
 v
---
 3
(1 row)
```

## ORDER BY и LIMIT в частях

`ORDER BY` и `LIMIT` относятся ко всему результату. Чтобы применить их к части, заключите её в скобки. Обратите внимание: при `ORDER BY v DESC` `NULL` идёт **первым**, поэтому в `LIMIT 2` из `b` попали `NULL` и `4`:

```sql
(SELECT v FROM a ORDER BY v LIMIT 2) UNION ALL (SELECT v FROM b ORDER BY v DESC LIMIT 2);
```

```text
 v
---
 1
 2

 4
(4 rows)
```

## VALUES

`VALUES` — встроенная таблица значений:

```sql
SELECT * FROM (VALUES (1,'one'),(2,'two')) AS t(n, name);
```

```text
 n | name
---+------
 1 | one
 2 | two
(2 rows)
```

## NOT IN, EXCEPT и NULL

`NOT IN` с `NULL` в подзапросе даёт пусто, а `EXCEPT` сравнивает `NULL` как равные:

```sql
SELECT v FROM a WHERE v NOT IN (SELECT v FROM b);
```

```text
 v
---
(0 rows)
```

```sql
SELECT v FROM a EXCEPT SELECT v FROM b;
```

```text
 v
---
 1
(1 row)
```

Отличие: `EXCEPT` ещё убирает дубликаты, `NOT IN` — нет. Для «нет в другой таблице» без побочных эффектов используйте `NOT EXISTS` ([модуль 07](../07-subqueries-and-cte/advanced.ru.md)).

## Подвохи CASE и COALESCE

`CASE` вычисляет ветки лениво, поэтому выражение, которое упало бы, в непройденной ветке безопасно:

```sql
SELECT CASE WHEN true THEN 1 ELSE 1/0 END AS lazy;
```

```text
 lazy
------
    1
(1 row)
```

`COALESCE` тоже останавливается на первом не-`NULL`:

```sql
SELECT coalesce(NULL, NULL) AS all_null, coalesce(NULL, 'x', (1/0)::text) AS stop;
```

```text
 all_null | stop
----------+------
          | x
(1 row)
```

Без `ELSE` непопавшее условие даёт `NULL`:

```sql
SELECT CASE WHEN false THEN 1 END AS no_else;
```

```text
 no_else
---------

(1 row)
```

Условие с `NULL` проваливается в `ELSE`: заказ 5 имеет `status = NULL`, `status <> 'paid'` — `NULL` (не истина), и он попал в «paid»:

```sql
SELECT id, CASE WHEN status <> 'paid' THEN 'not paid' ELSE 'paid' END AS c FROM orders ORDER BY id;
```

```text
 id |    c
----+----------
  1 | not paid
  2 | paid
  3 | paid
  4 | not paid
  5 | paid
(5 rows)
```

Правильная проверка — `IS DISTINCT FROM`:

```sql
SELECT id, status IS NULL AS no_status, status IS DISTINCT FROM 'paid' AS not_paid FROM orders ORDER BY id;
```

```text
 id | no_status | not_paid
----+-----------+----------
  1 | f         | t
  2 | f         | f
  3 | f         | f
  4 | f         | t
  5 | t         | t
(5 rows)
```

## greatest и least

В PostgreSQL игнорируют `NULL` (проверено; в других СУБД поведение отличается, см. [модуль 15](../15-dialects/basics.ru.md)):

```sql
SELECT greatest(1, NULL, 3) AS g, least(1, NULL, 3) AS l, greatest(NULL::int, NULL) AS gn;
```

```text
 g | l | gn
---+---+----
 3 | 1 |
(1 row)
```

## Логика с NULL

```sql
SELECT true AND NULL AS a, false AND NULL AS b, true OR NULL AS c, false OR NULL AS d, NOT NULL::boolean AS e;
```

```text
 a | b | c | d | e
---+---+---+---+---
   | f | t |   |
(1 row)
```

`false AND NULL` — ложь, `true OR NULL` — истина; остальное — `NULL`.

```sql
SELECT id, total BETWEEN 40 AND 100 AS in_range FROM orders ORDER BY id;
```

```text
 id | in_range
----+----------
  1 | t
  2 | f
  3 | t
  4 | t
  5 | f
(5 rows)
```

## Планы

`UNION` требует удаления дубликатов (`HashAggregate`), `UNION ALL` — просто `Append`:

```sql
EXPLAIN (COSTS OFF) SELECT v FROM a UNION SELECT v FROM b;
```

```text
        QUERY PLAN
---------------------------
 HashAggregate
   Group Key: a.v
   ->  Append
         ->  Seq Scan on a
         ->  Seq Scan on b
(5 rows)
```

```sql
EXPLAIN (COSTS OFF) SELECT v FROM a UNION ALL SELECT v FROM b;
```

```text
     QUERY PLAN
---------------------
 Append
   ->  Seq Scan on a
   ->  Seq Scan on b
(3 rows)
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Combining Queries (UNION, INTERSECT, EXCEPT)](https://www.postgresql.org/docs/17/queries-union.html)
- [PostgreSQL: Conditional Expressions](https://www.postgresql.org/docs/17/functions-conditional.html)
- [PostgreSQL: UNION, CASE, and Related Constructs (type resolution)](https://www.postgresql.org/docs/17/typeconv-union-case.html)
