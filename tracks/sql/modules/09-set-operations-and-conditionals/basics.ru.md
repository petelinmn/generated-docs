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
updated: 2026-12-24
---

# Операции над множествами и условные выражения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SELECT](../02-select/basics.ru.md), [NULL](../01-relational-model/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 08](../08-window-functions/basics.ru.md) строки сопоставлялись внутри одного запроса. Теперь результаты нескольких запросов объединяют и сравнивают, а значения выбирают по условию. К концу модуля читатель умеет:

- объединять и вычитать результаты через `UNION`, `INTERSECT`, `EXCEPT`;
- писать условные выражения через `CASE`;
- обрабатывать `NULL` через `COALESCE` и `NULLIF` и использовать `LATERAL`.

## Модель: множества и развилки

Результат запроса — множество строк, и над ним работают операции множеств: **`UNION`** — объединение, **`INTERSECT`** — пересечение, **`EXCEPT`** — разность (первое без второго). Без слова `ALL` они убирают дубликаты (и считают два `NULL` равными), с `ALL` — оставляют. Столбцы запросов должны совпадать по числу и совместимости типов. **`CASE`** — это выражение, а не оператор: оно возвращает значение, выбирая ветку по условию, как развилка на дороге. **`COALESCE(a, b, ...)`** берёт первое непустое, **`NULLIF(a, b)`** возвращает `NULL`, если значения равны. **`LATERAL`** разрешает подзапросу в `FROM` смотреть на столбцы строк, стоящих левее, как коррелированному подзапросу.

```mermaid
flowchart LR
  Q1["query 1 rows"] --> U{"UNION / INTERSECT / EXCEPT"}
  Q2["query 2 rows"] --> U
  U --> R["one result set"]
  R --> C["CASE / COALESCE / NULLIF per row"]
```

## Подготовка

В примерах модуля используются таблицы `a(v)` = 1, 2, 2, 3, `NULL` и `b(v)` = 2, 3, 3, 4, `NULL`, а также `orders(id, status, total, discount, note)`: пять заказов, у некоторых `status`, `discount` и `note` равны `NULL`. Скрипт создаёт таблицы и данные; запросы из разделов выполняются в `psql` после него.

```sql
CREATE TABLE a (v int);
CREATE TABLE b (v int);
INSERT INTO a VALUES (1), (2), (2), (3), (NULL);
INSERT INTO b VALUES (2), (3), (3), (4), (NULL);
CREATE TABLE orders (id int PRIMARY KEY, status text, total numeric(8,2) NOT NULL, discount numeric(8,2), note text);
INSERT INTO orders VALUES (1, 'new', 100, NULL, ''), (2, 'paid', 250, 25, NULL), (3, 'paid', 40, 0, 'gift'),
                          (4, 'cancelled', 80, NULL, 'dup'), (5, NULL, 10, 5, '');
```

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

## Сценарий: заказы, возвраты и отчёт по статусам

Пять задач вокруг таблицы `orders`: объединить заказы и возвраты в один список, найти оплаченные заказы без возврата, построить отчёт с условной логикой, безопасно посчитать долю и выбрать лучший заказ для каждого статуса через `LATERAL`.

```sql
-- 1. UNION ALL stacks result sets: orders and refunds in one list
CREATE TEMP TABLE refunds (order_id int, amount numeric(8,2));
INSERT INTO refunds VALUES (3, 40);
SELECT 'order' AS kind, id, total AS amount FROM orders WHERE status = 'paid'
UNION ALL
SELECT 'refund', order_id, -amount FROM refunds
ORDER BY id, kind;

-- 2. EXCEPT: paid orders that have no refund
SELECT id FROM orders WHERE status = 'paid'
EXCEPT
SELECT order_id FROM refunds;

-- 3. CASE and COALESCE: a status report where NULL means "unknown"
SELECT coalesce(status, 'unknown') AS status,
       count(*) AS n,
       sum(CASE WHEN total >= 50 THEN 1 ELSE 0 END) AS big_orders,
       round(avg(total - coalesce(discount, 0)), 2) AS avg_net
FROM orders GROUP BY coalesce(status, 'unknown') ORDER BY status;

-- 4. NULLIF protects a division: the share of the discount in the total
SELECT id, round(100 * discount / NULLIF(total, 0), 1) AS discount_pct FROM orders WHERE discount IS NOT NULL ORDER BY id;

-- 5. LATERAL: the biggest order of every status in the list
SELECT s.status, t.id, t.total
FROM (VALUES ('new'), ('paid')) AS s(status)
CROSS JOIN LATERAL (SELECT id, total FROM orders o WHERE o.status = s.status ORDER BY total DESC LIMIT 1) t
ORDER BY s.status;
```

```text
-- 1. UNION ALL stacks result sets: orders and refunds in one list
CREATE TEMP TABLE refunds (order_id int, amount numeric(8,2));
CREATE TABLE
INSERT INTO refunds VALUES (3, 40);
INSERT 0 1
SELECT 'order' AS kind, id, total AS amount FROM orders WHERE status = 'paid'
UNION ALL
SELECT 'refund', order_id, -amount FROM refunds
ORDER BY id, kind;
  kind  | id | amount 
--------+----+--------
 order  |  2 | 250.00
 order  |  3 |  40.00
 refund |  3 | -40.00
(3 rows)

-- 2. EXCEPT: paid orders that have no refund
SELECT id FROM orders WHERE status = 'paid'
EXCEPT
SELECT order_id FROM refunds;
 id 
----
  2
(1 row)

-- 3. CASE and COALESCE: a status report where NULL means "unknown"
SELECT coalesce(status, 'unknown') AS status,
       count(*) AS n,
       sum(CASE WHEN total >= 50 THEN 1 ELSE 0 END) AS big_orders,
       round(avg(total - coalesce(discount, 0)), 2) AS avg_net
FROM orders GROUP BY coalesce(status, 'unknown') ORDER BY status;
  status   | n | big_orders | avg_net 
-----------+---+------------+---------
 cancelled | 1 |          1 |   80.00
 new       | 1 |          1 |  100.00
 paid      | 2 |          1 |  132.50
 unknown   | 1 |          0 |    5.00
(4 rows)

-- 4. NULLIF protects a division: the share of the discount in the total
SELECT id, round(100 * discount / NULLIF(total, 0), 1) AS discount_pct FROM orders WHERE discount IS NOT NULL ORDER BY id;
 id | discount_pct 
----+--------------
  2 |         10.0
  3 |          0.0
  5 |         50.0
(3 rows)

-- 5. LATERAL: the biggest order of every status in the list
SELECT s.status, t.id, t.total
FROM (VALUES ('new'), ('paid')) AS s(status)
CROSS JOIN LATERAL (SELECT id, total FROM orders o WHERE o.status = s.status ORDER BY total DESC LIMIT 1) t
ORDER BY s.status;
 status | id | total  
--------+----+--------
 new    |  1 | 100.00
 paid   |  2 | 250.00
(2 rows)
```

### Разбор

- Запрос 1: `UNION ALL` складывает результаты друг под другом без поиска дубликатов; столбцы совпадают по числу и типам, а имена берутся из первого запроса. Возвраты выведены со знаком минус.
- Запрос 2: `EXCEPT` вычел из оплаченных заказов те, у которых есть возврат (заказ 3), и оставил заказ 2. Операция несимметрична: порядок запросов важен.
- Запрос 3: `coalesce(status, 'unknown')` заменяет пропущенный статус и в списке выбора, и в `GROUP BY`; `CASE` внутри `sum` считает условно.
- Запрос 4: `NULLIF(total, 0)` превращает нулевой знаменатель в `NULL`, и деление даёт `NULL` вместо ошибки.
- Запрос 5: `LATERAL` позволяет подзапросу ссылаться на столбцы предыдущего источника (`s.status`): подзапрос выполняется для каждого статуса и возвращает лучший заказ.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| склеить результаты нескольких запросов с одинаковой структурой | `UNION ALL` | `UNION`, если дубликаты невозможны: он дороже |
| убрать дубликаты при объединении | `UNION` | `UNION ALL` + `DISTINCT` |
| что есть в одном, но нет в другом | `EXCEPT` / `NOT EXISTS` | `NOT IN` при возможном `NULL` |
| значение по условию | `CASE WHEN` | цепочка `OR` в приложении |
| пустое значение заменить | `COALESCE` | `CASE WHEN x IS NULL` |
| защита от деления на ноль | `NULLIF(знаменатель, 0)` | проверка в приложении |
| для каждой строки получить top-1 связанных | `LATERAL` с `LIMIT` | оконная функция, если нужны все столбцы группы |

Сравнение с аналогами: `UNION` и `EXCEPT` похожи на операции с множествами в [Python](../../../python/overview.ru.md) (`|`, `-`), но строки сравниваются по всем столбцам и `NULL` считаются равными. `CASE` — выражение, а не `if`: в нём нельзя вызвать действие, только вернуть значение. `EXCEPT` в Oracle называется `MINUS` ([диалекты](../15-dialects/basics.ru.md)). `LATERAL` — стандартный способ сделать «для каждого X найти N лучших Y»; другой путь — оконные функции ([модуль 08](../08-window-functions/basics.ru.md)).

## Попробуйте сами

1. Сколько строк даст `UNION` и сколько `UNION ALL` для `a` (1, 2, 2, 3, `NULL`) и `b` (2, 3, 3, 4, `NULL`)?
2. Что вернёт `CASE status WHEN 'paid' THEN 1 END` для статуса `cancelled`?
3. Что даст `10 / NULLIF(0, 0)`?

<details>
<summary>Ответы</summary>

1. `UNION` — 5 строк (1, 2, 3, 4, `NULL`), `UNION ALL` — 10 (раздел «`UNION`, `UNION ALL`»).
2. `NULL`: без `ELSE` ни одна ветка не подошла (раздел «`CASE`»).
3. `NULL`: `NULLIF(0, 0)` возвращает `NULL`, и деление на `NULL` даёт `NULL` вместо ошибки «division by zero».

</details>

## Итоги

- `UNION`, `INTERSECT`, `EXCEPT` объединяют, пересекают и вычитают наборы строк; `ALL` оставляет дубликаты.
- Столбцы запросов совпадают по числу и совместимости типов, имена берутся из первого запроса.
- `CASE` — выражение с ветвями; без `ELSE` непопавшие значения дают `NULL`.
- `COALESCE` берёт первое непустое, `NULLIF` превращает значение в `NULL`; вместе они чистят данные и защищают деление.
- `LATERAL` позволяет подзапросу в `FROM` использовать столбцы предыдущих источников.

**Дальше:** запросы написаны, и теперь важно, как быстро они работают. Индексы и их ограничения — в [модуле 10](../10-indexes/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Combining Queries (UNION, INTERSECT, EXCEPT)](https://www.postgresql.org/docs/17/queries-union.html)
- [PostgreSQL: Conditional Expressions](https://www.postgresql.org/docs/17/functions-conditional.html)
- [PostgreSQL: UNION, CASE, and Related Constructs (type resolution)](https://www.postgresql.org/docs/17/typeconv-union-case.html)
