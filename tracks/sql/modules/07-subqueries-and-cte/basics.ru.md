---
title: "Подзапросы и CTE: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 07-subqueries-and-cte
part: 2
tags: [subquery, cte, recursive-cte, exists, lateral, correlated-subquery, with]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Подзапросы и CTE: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [JOIN](../03-joins/basics.ru.md), [агрегация](../04-aggregation/basics.ru.md) · **Время:** ~2 ч

PostgreSQL 17.5, вывод скопирован из запуска. Таблицы: `depts(id, name)` — Eng, Sales, HR; `emps(id, name, dept_id, manager_id, salary)` — шесть сотрудников, у Ann нет начальника, у Fay нет отдела.

**Подзапрос** — `SELECT` внутри другого запроса. Он бывает скалярным (одно значение), списочным (один столбец), табличным (в `FROM`).

## Скалярный подзапрос

```sql
SELECT name, salary FROM emps WHERE salary > (SELECT avg(salary) FROM emps) ORDER BY salary DESC;
```

```text
 name | salary
------+--------
 Ann  |    300
 Bob  |    200
 Dee  |    180
(3 rows)
```

Подзапрос `(SELECT avg(salary) FROM emps)` вычислен один раз (среднее 175), и строки сравнены с ним. В списке `SELECT` скалярный подзапрос подставляет значение для каждой строки:

```sql
SELECT name, (SELECT name FROM depts d WHERE d.id = e.dept_id) AS dept FROM emps e ORDER BY id;
```

```text
 name | dept
------+-------
 Ann  | Eng
 Bob  | Eng
 Cid  | Eng
 Dee  | Sales
 Eve  | Sales
 Fay  |
(6 rows)
```

Если подзапрос вернул больше одной строки там, где нужна одна, — ошибка:

```sql
SELECT id, (SELECT id FROM emps) FROM depts;
```

```text
ERROR:  more than one row returned by a subquery used as an expression
```

Если ни одной — результат `NULL`, и сравнение `=` с ним ни с чем не совпадёт:

```sql
SELECT name FROM emps WHERE dept_id = (SELECT id FROM depts WHERE name = 'Nope');
```

```text
 name
------
(0 rows)
```

## IN

```sql
SELECT name FROM emps WHERE dept_id IN (SELECT id FROM depts WHERE name = 'Eng') ORDER BY id;
```

```text
 name
------
 Ann
 Bob
 Cid
(3 rows)
```

## Коррелированный подзапрос

Если подзапрос ссылается на столбец внешнего запроса, он вычисляется для каждой строки (логически). Сотрудники с зарплатой выше средней по своему отделу:

```sql
SELECT name FROM emps e WHERE salary > (SELECT avg(salary) FROM emps x WHERE x.dept_id = e.dept_id) ORDER BY id;
```

```text
 name
------
 Ann
 Dee
(2 rows)
```

## EXISTS

`EXISTS` проверяет, вернул ли подзапрос хотя бы одну строку; что именно в списке `SELECT` — неважно:

```sql
SELECT d.name FROM depts d WHERE EXISTS (SELECT 1 FROM emps e WHERE e.dept_id = d.id) ORDER BY d.id;
```

```text
 name
-------
 Eng
 Sales
(2 rows)
```

`NOT EXISTS` находит отделы без сотрудников:

```sql
SELECT d.name FROM depts d WHERE NOT EXISTS (SELECT 1 FROM emps e WHERE e.dept_id = d.id);
```

```text
 name
------
 HR
(1 row)
```

## Подзапрос в FROM

```sql
SELECT dept, n FROM (SELECT d.name AS dept, count(e.id) AS n FROM depts d LEFT JOIN emps e ON e.dept_id = d.id GROUP BY d.name) s WHERE n > 0 ORDER BY dept;
```

```text
 dept  | n
-------+---
 Eng   | 3
 Sales | 2
(2 rows)
```

## WITH (CTE)

**CTE** (common table expression, общее табличное выражение) даёт имя подзапросу и делает запрос читаемым сверху вниз:

```sql
WITH dept_avg AS (SELECT dept_id, avg(salary)::int AS avg_sal FROM emps GROUP BY dept_id)
SELECT e.name, e.salary, a.avg_sal FROM emps e JOIN dept_avg a USING (dept_id) ORDER BY e.id;
```

```text
 name | salary | avg_sal
------+--------+---------
 Ann  |    300 |     217
 Bob  |    200 |     217
 Cid  |    150 |     217
 Dee  |    180 |     150
 Eve  |    120 |     150
(5 rows)
```

Несколько CTE через запятую, следующие могут ссылаться на предыдущие:

```sql
WITH hi AS (SELECT * FROM emps WHERE salary >= 150), cnt AS (SELECT dept_id, count(*) AS n FROM hi GROUP BY dept_id)
SELECT d.name, coalesce(c.n,0) AS n FROM depts d LEFT JOIN cnt c ON c.dept_id = d.id ORDER BY d.id;
```

```text
 name  | n
-------+---
 Eng   | 3
 Sales | 1
 HR    | 0
(3 rows)
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Subquery Expressions](https://www.postgresql.org/docs/17/functions-subquery.html)
- [PostgreSQL: WITH Queries (CTEs)](https://www.postgresql.org/docs/17/queries-with.html)
- [PostgreSQL: SELECT — LATERAL](https://www.postgresql.org/docs/17/sql-select.html)
