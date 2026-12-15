---
title: "Операции над множествами и условные выражения: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 09-set-operations-and-conditionals
part: 2
tags: [union, intersect, except, case, coalesce, nullif, set-operations, conditional-expressions, null]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Операции над множествами и условные выражения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SELECT](../02-select/basics.ru.md), [NULL](../01-relational-model/basics.ru.md) · **Время:** ~2 ч

PostgreSQL 17.5, вывод скопирован из запуска. Таблицы `a(v)` = 1, 2, 2, 3, `NULL` и `b(v)` = 2, 3, 3, 4, `NULL`; `orders(id, status, total, discount, note)` — 5 заказов, у части `NULL` в `status`, `discount` и `note`.

## UNION, UNION ALL

`UNION` объединяет результаты и убирает дубликаты, `UNION ALL` оставляет всё:

```sql
SELECT v FROM a UNION SELECT v FROM b ORDER BY v;
```

```text
 v
---
 1
 2
 3
 4

(5 rows)
```

Результат `UNION` — 5 строк: 1, 2, 3, 4 и одна `NULL` (дубли `2`, `3` и две `NULL` схлопнулись).

```sql
SELECT v FROM a UNION ALL SELECT v FROM b ORDER BY v;
```

```text
 v
---
 1
 2
 2
 2
 3
 3
 3
 4


(10 rows)
```

`UNION ALL` вернул все 10 строк и быстрее, потому что не ищет дубли. Используйте его, когда дубликаты невозможны или нужны.

## INTERSECT и EXCEPT

```sql
SELECT v FROM a INTERSECT SELECT v FROM b ORDER BY v;
```

```text
 v
---
 2
 3

(3 rows)
```

`INTERSECT` — строки, которые есть в обоих; `NULL` при сравнении наборов считаются одинаковыми, поэтому `NULL` попал в результат (3 строки: 2, 3, `NULL`).

```sql
SELECT v FROM a EXCEPT SELECT v FROM b ORDER BY v;
```

```text
 v
---
 1
(1 row)
```

`EXCEPT` — строки первого набора, которых нет во втором: остался только `1`. Операция несимметрична:

```sql
SELECT v FROM b EXCEPT SELECT v FROM a ORDER BY v;
```

```text
 v
---
 4
(1 row)
```

## Правила

Наборы должны совпадать по числу столбцов и совместимости типов; имена столбцов берутся из первого запроса:

```sql
SELECT 1 AS x, 2 AS y UNION SELECT 3;
```

```text
ERROR:  each UNION query must have the same number of columns
LINE 1: SELECT 1 AS x, 2 AS y UNION SELECT 3;
                                           ^
```

```sql
SELECT 1 AS x UNION SELECT 'a';
```

```text
ERROR:  invalid input syntax for type integer: "a"
LINE 1: SELECT 1 AS x UNION SELECT 'a';
                                   ^
```

Типы приводятся к общему (`int` и `numeric` дали `numeric`):

```sql
SELECT 1 AS x UNION SELECT 2.5 ORDER BY x;
```

```text
  x
-----
   1
 2.5
(2 rows)
```

## CASE

`CASE WHEN ... THEN ... ELSE ... END` — условное выражение (не оператор управления):

```sql
SELECT id, total, CASE WHEN total >= 200 THEN 'big' WHEN total >= 50 THEN 'mid' ELSE 'small' END AS size FROM orders ORDER BY id;
```

```text
 id | total  | size
----+--------+-------
  1 | 100.00 | mid
  2 | 250.00 | big
  3 |  40.00 | small
  4 |  80.00 | mid
  5 |  10.00 | small
(5 rows)
```

Простая форма `CASE выражение WHEN значение ...`; без `ELSE` результат — `NULL`:

```sql
SELECT id, status, CASE status WHEN 'paid' THEN 1 WHEN 'new' THEN 0 END AS code FROM orders ORDER BY id;
```

```text
 id |  status   | code
----+-----------+------
  1 | new       |    0
  2 | paid      |    1
  3 | paid      |    1
  4 | cancelled |
  5 |           |
(5 rows)
```

Условный агрегат: `CASE` внутри `sum` или `FILTER`:

```sql
SELECT count(*) FILTER (WHERE status = 'paid') AS paid, sum(CASE WHEN status = 'paid' THEN total ELSE 0 END) AS paid_total, sum(CASE WHEN status = 'new' THEN total END) AS new_total FROM orders;
```

```text
 paid | paid_total | new_total
------+------------+-----------
    2 |     290.00 |    100.00
(1 row)
```

## COALESCE и NULLIF

`COALESCE(a, b, ...)` возвращает первый не-`NULL`:

```sql
SELECT id, discount, coalesce(discount, 0) AS d0, total - coalesce(discount, 0) AS net FROM orders ORDER BY id;
```

```text
 id | discount |  d0   |  net
----+----------+-------+--------
  1 |          |     0 | 100.00
  2 |    25.00 | 25.00 | 225.00
  3 |     0.00 |  0.00 |  40.00
  4 |          |     0 |  80.00
  5 |     5.00 |  5.00 |   5.00
(5 rows)
```

`NULLIF(a, b)` возвращает `NULL`, если `a = b`: удобно превращать «пустые» значения в `NULL` и защищаться от деления на ноль:

```sql
SELECT id, coalesce(NULLIF(note, ''), '(none)') AS note FROM orders ORDER BY id;
```

```text
 id |  note
----+--------
  1 | (none)
  2 | (none)
  3 | gift
  4 | dup
  5 | (none)
(5 rows)
```

```sql
SELECT NULLIF(5, 5) AS same, NULLIF(5, 6) AS diff, 10 / NULLIF(0, 0) AS safe;
```

```text
 same | diff | safe
------+------+------
      |    5 |
(1 row)
```

Без защиты деление на ноль — ошибка:

```sql
SELECT 10 / 0;
```

```text
ERROR:  division by zero
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Combining Queries (UNION, INTERSECT, EXCEPT)](https://www.postgresql.org/docs/17/queries-union.html)
- [PostgreSQL: Conditional Expressions](https://www.postgresql.org/docs/17/functions-conditional.html)
- [PostgreSQL: UNION, CASE, and Related Constructs (type resolution)](https://www.postgresql.org/docs/17/typeconv-union-case.html)
