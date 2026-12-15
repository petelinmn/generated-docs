---
title: "Подзапросы и CTE: продвинутая теория"
lang: ru
track: sql
kind: module
doc: advanced
slug: 07-subqueries-and-cte
part: 2
tags: [subquery, cte, recursive-cte, exists, lateral, correlated-subquery, with]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Подзапросы и CTE: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## NOT IN и NULL

Подвох, знакомый по [модулю 01](../01-relational-model/basics.ru.md): если подзапрос в `NOT IN` вернул хотя бы один `NULL`, результат пуст:

```sql
SELECT d.name FROM depts d WHERE d.id NOT IN (SELECT dept_id FROM emps);
```

```text
 name
------
(0 rows)
```

Фильтр `IS NOT NULL` в подзапросе или `NOT EXISTS` решают проблему:

```sql
SELECT d.name FROM depts d WHERE d.id NOT IN (SELECT dept_id FROM emps WHERE dept_id IS NOT NULL);
```

```text
 name
------
 HR
(1 row)
```

## ANY и ALL

`> ALL (...)` — больше каждого значения, `= ANY (...)` — то же, что `IN`:

```sql
SELECT name, salary FROM emps WHERE salary > ALL (SELECT salary FROM emps WHERE dept_id = 2) ORDER BY id;
```

```text
 name | salary
------+--------
 Ann  |    300
 Bob  |    200
(2 rows)
```

```sql
SELECT name FROM emps WHERE salary = ANY (SELECT max(salary) FROM emps GROUP BY dept_id) ORDER BY id;
```

```text
 name
------
 Ann
 Dee
 Fay
(3 rows)
```

Fay попала в результат: группа с `dept_id IS NULL` — тоже группа, её максимум 100.

## Рекурсивные CTE

Рекурсивный CTE состоит из **якоря** (начальных строк) и **рекурсивной части**, ссылающейся на сам CTE; части соединены `UNION ALL` (или `UNION` — с устранением дублей). Выполнение идёт итерациями, пока рекурсивная часть не вернёт ноль строк.

Генерация чисел:

```sql
WITH RECURSIVE nums(n) AS (SELECT 1 UNION ALL SELECT n + 1 FROM nums WHERE n < 5) SELECT n FROM nums;
```

```text
 n
---
 1
 2
 3
 4
 5
(5 rows)
```

Обход иерархии сотрудников с глубиной и путём:

```sql
WITH RECURSIVE tree AS (
  SELECT id, name, manager_id, 0 AS depth, name::text AS path FROM emps WHERE manager_id IS NULL
  UNION ALL
  SELECT e.id, e.name, e.manager_id, t.depth + 1, t.path || ' > ' || e.name
  FROM emps e JOIN tree t ON e.manager_id = t.id
)
SELECT repeat('  ', depth) || name AS org, path FROM tree ORDER BY path;
```

```text
   org   |      path
---------+-----------------
 Ann     | Ann
   Bob   | Ann > Bob
     Cid | Ann > Bob > Cid
   Dee   | Ann > Dee
     Eve | Ann > Dee > Eve
   Fay   | Ann > Fay
(6 rows)
```

### Циклы

Если данные содержат цикл, рекурсия не закончится. Сделаем Ann подчинённой Cid и запустим обход с ограничением по времени:

```sql
UPDATE emps SET manager_id = 3 WHERE id = 1;
```

```sql
SET statement_timeout = '500ms';
WITH RECURSIVE tree AS (
  SELECT id, manager_id, 0 AS depth FROM emps WHERE id = 1
  UNION ALL
  SELECT e.id, e.manager_id, t.depth + 1 FROM emps e JOIN tree t ON e.manager_id = t.id
)
SELECT count(*) FROM tree;
```

```text
ERROR:  canceling statement due to statement timeout
```

Стандартное решение — предложение `CYCLE` (PostgreSQL 14+): оно помечает строку, чей ключ уже встречался на пути:

```sql
WITH RECURSIVE tree AS (
  SELECT id, name, manager_id FROM emps WHERE id = 1
  UNION ALL
  SELECT e.id, e.name, e.manager_id FROM emps e JOIN tree t ON e.manager_id = t.id
) CYCLE id SET is_cycle USING path
SELECT id, name, is_cycle FROM tree ORDER BY is_cycle, id;
```

```text
 id | name | is_cycle
----+------+----------
  1 | Ann  | f
  2 | Bob  | f
  3 | Cid  | f
  4 | Dee  | f
  5 | Eve  | f
  6 | Fay  | f
  1 | Ann  | t
(7 rows)
```

Строка `Ann` встретилась дважды, вторая помечена `is_cycle = t` и обход там остановился. Вернём данные в порядок:

```sql
UPDATE emps SET manager_id = NULL WHERE id = 1;
```

## MATERIALIZED и NOT MATERIALIZED

Неизменяемый, нерекурсивный CTE, на который ссылаются один раз, PostgreSQL «встраивает» в основной запрос. Подсказки управляют этим. С `MATERIALIZED` фильтр `id = 3` применяется к результату CTE:

```sql
EXPLAIN (COSTS OFF) WITH x AS MATERIALIZED (SELECT * FROM emps WHERE salary > 100) SELECT * FROM x WHERE id = 3;
```

```text
            QUERY PLAN
----------------------------------
 CTE Scan on x
   Filter: (id = 3)
   CTE x
     ->  Seq Scan on emps
           Filter: (salary > 100)
(5 rows)
```

С `NOT MATERIALIZED` условие проталкивается внутрь, и используется индекс первичного ключа:

```sql
EXPLAIN (COSTS OFF) WITH x AS NOT MATERIALIZED (SELECT * FROM emps WHERE salary > 100) SELECT * FROM x WHERE id = 3;
```

```text
             QUERY PLAN
------------------------------------
 Index Scan using emps_pkey on emps
   Index Cond: (id = 3)
   Filter: (salary > 100)
(3 rows)
```

## Изменяющие CTE

`INSERT`/`UPDATE`/`DELETE` ... `RETURNING` внутри `WITH` позволяют переместить строки одним оператором: удаляем Fay и вставляем в `depts`.

```sql
WITH del AS (DELETE FROM emps WHERE id = 6 RETURNING *) INSERT INTO depts SELECT id + 100, name FROM del RETURNING *;
```

```text
 id  | name
-----+------
 106 | Fay
(1 row)
```

## LATERAL

Подзапрос с `LATERAL` в `FROM` может ссылаться на столбцы таблиц слева от него. Самый высокооплачиваемый сотрудник каждого отдела:

```sql
SELECT d.name, top.name AS top_earner, top.salary FROM depts d LEFT JOIN LATERAL (SELECT name, salary FROM emps e WHERE e.dept_id = d.id ORDER BY salary DESC LIMIT 1) top ON true ORDER BY d.id;
```

```text
 name  | top_earner | salary
-------+------------+--------
 Eng   | Ann        |    300
 Sales | Dee        |    180
 HR    |            |
(3 rows)
```

Отдел HR без сотрудников сохранён с `NULL`: так работает `LEFT JOIN LATERAL ... ON true`.

## Генераторы

`generate_series` — функция, возвращающая таблицу; часто заменяет рекурсивный CTE для чисел и дат:

```sql
SELECT g AS n, g*g AS sq FROM generate_series(1,4) AS g;
```

```text
 n | sq
---+----
 1 |  1
 2 |  4
 3 |  9
 4 | 16
(4 rows)
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Subquery Expressions](https://www.postgresql.org/docs/17/functions-subquery.html)
- [PostgreSQL: WITH Queries (CTEs)](https://www.postgresql.org/docs/17/queries-with.html)
- [PostgreSQL: SELECT — LATERAL](https://www.postgresql.org/docs/17/sql-select.html)
