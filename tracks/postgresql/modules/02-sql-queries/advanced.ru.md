---
title: "SQL-запросы: продвинутая теория"
lang: ru
track: postgresql
kind: module
doc: advanced
slug: 02-sql-queries
part: 1
tags: [null, distinct, case, unions, window-functions]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# SQL-запросы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md) и ту же таблицу `orders`.

## NULL и трёхзначная логика

Условие может быть истинным, ложным или неизвестным; `WHERE` пропускает только истинные.

| Выражение | Результат |
|---|---|
| `NULL = NULL` | NULL |
| `NULL IS NOT DISTINCT FROM NULL` | true |
| `1 NOT IN (2, NULL)` | NULL |
| `TRUE OR NULL` | true |
| `FALSE AND NULL` | false |
| `'a' \|\| NULL` | NULL |
| `concat('a', NULL, 'b')` | `ab` |

`coalesce(x, 0)` подставляет первое не `NULL` значение, `nullif(a, b)` даёт `NULL`, если значения равны (удобно против деления на ноль).

При сортировке `NULL` считается больше любых значений: по возрастанию он в конце, по убыванию — в начале.

```sql
SELECT id, amount FROM orders ORDER BY amount DESC, id;
-- 4 NULL | 5 90.00 | 6 90.00 | 2 40.00 | 1 25.00 | 3 10.00
SELECT id, amount FROM orders ORDER BY amount DESC NULLS LAST, id;
-- 5 | 6 | 2 | 1 | 3 | 4
```

## DISTINCT и DISTINCT ON

`DISTINCT` убирает повторяющиеся строки результата. `DISTINCT ON (выражения)` — расширение PostgreSQL: оставляет первую строку каждой группы согласно `ORDER BY`, который должен начинаться с тех же выражений.

```sql
SELECT DISTINCT ON (customer) customer, id, amount
FROM orders ORDER BY customer, amount DESC NULLS LAST, id;
-- Ada 2 40.00 | Grace 5 90.00 | Linus 3 10.00
```

## CASE и FILTER

```sql
SELECT id, CASE WHEN amount IS NULL THEN 'unknown'
                WHEN amount >= 50   THEN 'big'
                ELSE 'small' END AS size
FROM orders ORDER BY id;
-- small, small, small, unknown, big, big

SELECT status, count(*), count(*) FILTER (WHERE amount >= 40) AS big
FROM orders GROUP BY status ORDER BY status;
-- canceled 1 1 | new 2 0 | paid 3 2
```

## Операции над наборами

| Операция | Результат |
|---|---|
| `UNION` | строки из обоих, без повторов |
| `UNION ALL` | всё подряд |
| `INTERSECT` | общие строки |
| `EXCEPT` | есть в первом, нет во втором |

```sql
SELECT customer FROM orders WHERE status = 'paid'
EXCEPT     SELECT customer FROM orders WHERE status = 'canceled';   -- Ada
SELECT customer FROM orders WHERE status = 'paid'
EXCEPT ALL SELECT customer FROM orders WHERE status = 'canceled';   -- Ada, Ada
```

Обе части обязаны иметь одинаковое число столбцов совместимых типов.

## Оконные функции

Агрегат с `OVER` не сворачивает строки: каждая остаётся и получает значение по своему окну.

```sql
SELECT id, customer, amount,
       sum(amount)  OVER (PARTITION BY customer ORDER BY id) AS running,
       row_number() OVER (PARTITION BY customer ORDER BY id) AS n
FROM orders ORDER BY customer, id;
```

```text
 id | customer | amount | running | n
----+----------+--------+---------+---
  1 | Ada      |  25.00 |   25.00 | 1
  2 | Ada      |  40.00 |   65.00 | 2
  5 | Grace    |  90.00 |   90.00 | 1
  6 | Grace    |  90.00 |  180.00 | 2
  3 | Linus    |  10.00 |   10.00 | 1
  4 | Linus    |        |   10.00 | 2
```

`rank` оставляет пропуски после равных значений (1, 1, 3), `dense_rank` — нет (1, 1, 2), `row_number` всегда различает строки. `lag` и `lead` читают соседние строки окна.

## Шаблоны: LIKE и регулярные выражения

В `LIKE` знак `_` означает любой один символ, а `%` — любую строку. Чтобы искать их буквально, нужна обратная косая черта, иначе поиск `a_b` найдёт и `axb`. Регулярные выражения POSIX пишутся операторами `~` (с учётом регистра) и `~*` (без учёта):

```sql
SELECT 'a_b' LIKE 'a_b' AS self, 'axb' LIKE 'a_b' AS any_char, 'axb' LIKE 'a\_b' AS escaped;   -- t | t | f
SELECT customer FROM orders WHERE customer ~* '^(a|g)' GROUP BY customer ORDER BY 1;            -- Ada, Grace
```

Текст от пользователя перед подстановкой в шаблон `LIKE` экранируют: иначе `%` во вводе превращается в «всё подряд».

## Даты: полуоткрытые интервалы

`BETWEEN` включает обе границы, а дата без времени в сравнении с `timestamp` означает полночь. Всё, что случилось 31 января после 00:00, выпадает из «января»:

```sql
SELECT TIMESTAMP '2026-01-31 15:00' BETWEEN '2026-01-01' AND '2026-01-31' AS between_,
       TIMESTAMP '2026-01-31 15:00' >= '2026-01-01'
   AND TIMESTAMP '2026-01-31 15:00' <  '2026-02-01' AS half_open;                              -- f | t
```

Надёжная запись — «не раньше начала, строго раньше начала следующего периода»: `>= start AND < end`.

### Периоды без строк

`GROUP BY` не создаёт группу для месяца, в котором нет заказов. Календарь строит `generate_series`, а заказы присоединяются к нему:

```sql
SELECT m::date AS month, count(o.id) AS orders, coalesce(sum(o.amount),0) AS revenue
FROM generate_series(DATE '2026-01-01', DATE '2026-04-01', INTERVAL '1 month') AS m
LEFT JOIN orders o ON o.created >= m AND o.created < m + INTERVAL '1 month' AND o.status = 'paid'
GROUP BY m ORDER BY m;
```

```text
   month    | orders | revenue
------------+--------+---------
 2026-01-01 |      2 |   65.00
 2026-02-01 |      1 |   90.00
 2026-03-01 |      0 |       0
 2026-04-01 |      0 |       0
```

`count(o.id)`, а не `count(*)`: в пустом месяце есть одна строка календаря, и `count(*)` дал бы `1`. Условие на статус стоит в `ON`: в `WHERE` оно отбросило бы пустые месяцы.

## Keyset-пагинация по нескольким столбцам

Если порядок задают два столбца, «следующие после последней строки» записывается сравнением кортежей:

```sql
SELECT id, created FROM orders
WHERE (created, id) > (DATE '2026-02-01', 3)
ORDER BY created, id LIMIT 2;
-- 4 2026-02-03 | 5 2026-02-10
```

Это короче и точнее, чем `created > d OR (created = d AND id > n)`, и соответствует одному составному [индексу](../05-indexes/overview.ru.md) по `(created, id)`.

## Частые ошибки

- ❌ `ORDER BY amount DESC` и ждать наибольшую сумму первой при наличии `NULL` → ✅ `NULLS LAST`.
- ❌ `UNION` там, где дубликаты невозможны или нужны → ✅ `UNION ALL`.
- ❌ `DISTINCT` против дублей от соединения → ✅ найти причину размножения строк.
- ❌ Фильтр по оконной функции в `WHERE` → ✅ подзапрос или CTE.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [09 · Производительность и EXPLAIN](../09-performance-explain/overview.ru.md)

## Источники

- [PostgreSQL 17: sorting rows](https://www.postgresql.org/docs/17/queries-order.html)
- [PostgreSQL 17: combining queries](https://www.postgresql.org/docs/17/queries-union.html)
- [PostgreSQL 17: window functions tutorial](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL 17: conditional expressions](https://www.postgresql.org/docs/17/functions-conditional.html)
- [PostgreSQL 17: pattern matching](https://www.postgresql.org/docs/17/functions-matching.html)
