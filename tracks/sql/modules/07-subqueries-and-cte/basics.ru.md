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
updated: 2026-12-24
---

# Подзапросы и CTE: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [JOIN](../03-joins/basics.ru.md), [агрегация](../04-aggregation/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 04](../04-aggregation/basics.ru.md) итог считался одним запросом, но часто условие зависит от результата другого запроса: «выше среднего», «есть хотя бы один заказ». К концу модуля читатель умеет:

- вкладывать запрос в запрос: скалярный, списком (`IN`), с проверкой существования (`EXISTS`) и в `FROM`;
- писать коррелированный подзапрос, который зависит от внешней строки;
- называть шаги через `WITH` и обходить иерархию рекурсивным CTE.

## Модель: вопрос внутри вопроса

**Подзапрос** (subquery) — `SELECT` внутри другого запроса, как вопрос, ответ на который нужен, чтобы задать главный. Он бывает **скалярным** (одно значение), **списочным** (один столбец для `IN`) и **табличным** (в `FROM`). **Коррелированный** подзапрос ссылается на столбец внешней строки, поэтому логически выполняется для каждой строки. **CTE** (common table expression, `WITH`) даёт подзапросу имя, и запрос читается сверху вниз, как последовательность шагов. **Рекурсивный CTE** повторяет шаг на результате предыдущего, пока строки находятся: так обходят деревья вроде «сотрудник — руководитель».

```mermaid
flowchart TD
  W["WITH dept_avg AS (...)"] --> M["main SELECT uses dept_avg"]
  S["scalar subquery: one value"] --> M
  X["EXISTS (correlated): per outer row"] --> M
  R["WITH RECURSIVE: start + step"] --> M
```

## Подготовка

В примерах модуля используются таблицы `depts` (три отдела: Eng, Sales, HR) и `emps` (шесть сотрудников). У Ann нет руководителя, у Fay нет отдела. Скрипт создаёт таблицы и данные; запросы из разделов выполняются в `psql` после него.

```sql
CREATE TABLE depts (id int PRIMARY KEY, name text NOT NULL);
CREATE TABLE emps (id int PRIMARY KEY, name text NOT NULL, dept_id int REFERENCES depts(id), manager_id int REFERENCES emps(id), salary int NOT NULL);
INSERT INTO depts VALUES (1, 'Eng'), (2, 'Sales'), (3, 'HR');
INSERT INTO emps VALUES (1, 'Ann', 1, NULL, 300), (2, 'Bob', 1, 1, 200), (3, 'Cid', 1, 2, 150),
                        (4, 'Dee', 2, 1, 180), (5, 'Eve', 2, 4, 120), (6, 'Fay', NULL, 1, 100);
```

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

## Сценарий: зарплаты и подчинение в компании

Таблицы `depts` и `emps` описывают отделы и сотрудников с руководителями. Три задачи: найти тех, кто получает больше средней зарплаты своего отдела, найти отделы без сотрудников и построить цепочку руководителей.

```sql
-- 1. Above the average of the own department: a correlated subquery and the same with a CTE
SELECT name FROM emps e
WHERE salary > (SELECT avg(salary) FROM emps x WHERE x.dept_id = e.dept_id) ORDER BY id;

WITH dept_avg AS (SELECT dept_id, avg(salary) AS avg_sal FROM emps GROUP BY dept_id)
SELECT e.name FROM emps e JOIN dept_avg a USING (dept_id) WHERE e.salary > a.avg_sal ORDER BY e.id;

-- 2. Departments without employees: NOT IN meets a NULL (Fay has no department)
SELECT name FROM depts WHERE id NOT IN (SELECT dept_id FROM emps);
SELECT name FROM depts d WHERE NOT EXISTS (SELECT 1 FROM emps e WHERE e.dept_id = d.id);

-- 3. A recursive CTE: the chain of command above Eve
WITH RECURSIVE chain AS (
  SELECT id, name, manager_id, 0 AS level FROM emps WHERE name = 'Eve'
  UNION ALL
  SELECT m.id, m.name, m.manager_id, c.level + 1 FROM emps m JOIN chain c ON m.id = c.manager_id
)
SELECT level, name FROM chain ORDER BY level;
```

```text
-- 1. Above the average of the own department: a correlated subquery and the same with a CTE
SELECT name FROM emps e
WHERE salary > (SELECT avg(salary) FROM emps x WHERE x.dept_id = e.dept_id) ORDER BY id;
 name 
------
 Ann
 Dee
(2 rows)

WITH dept_avg AS (SELECT dept_id, avg(salary) AS avg_sal FROM emps GROUP BY dept_id)
SELECT e.name FROM emps e JOIN dept_avg a USING (dept_id) WHERE e.salary > a.avg_sal ORDER BY e.id;
 name 
------
 Ann
 Dee
(2 rows)

-- 2. Departments without employees: NOT IN meets a NULL (Fay has no department)
SELECT name FROM depts WHERE id NOT IN (SELECT dept_id FROM emps);
 name 
------
(0 rows)

SELECT name FROM depts d WHERE NOT EXISTS (SELECT 1 FROM emps e WHERE e.dept_id = d.id);
 name 
------
 HR
(1 row)

-- 3. A recursive CTE: the chain of command above Eve
WITH RECURSIVE chain AS (
  SELECT id, name, manager_id, 0 AS level FROM emps WHERE name = 'Eve'
  UNION ALL
  SELECT m.id, m.name, m.manager_id, c.level + 1 FROM emps m JOIN chain c ON m.id = c.manager_id
)
SELECT level, name FROM chain ORDER BY level;
 level | name 
-------+------
     0 | Eve
     1 | Dee
     2 | Ann
(3 rows)
```

### Разбор

- Запрос 1: коррелированный подзапрос и CTE дали один результат: Ann и Dee выше среднего своих отделов. Fay не попала ни туда, ни туда: у неё нет отдела, `NULL` не равен ничему. CTE читается сверху вниз: сначала средние по отделам, потом сравнение.
- Запрос 2: `NOT IN` вернул пустой результат, потому что среди значений подзапроса есть `NULL` (отдел Fay); `NOT EXISTS` правильно нашёл отдел `HR`. Это та же ловушка, что в [модуле 01](../01-relational-model/basics.ru.md).
- Запрос 3: рекурсивный CTE начинает с Eve и на каждом шаге добавляет руководителя прежней строки, пока `manager_id` не станет `NULL`: уровень 0 — Eve, 1 — Dee, 2 — Ann. Часть до `UNION ALL` — старт, часть после — шаг.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| сравнить значение с агрегатом (выше среднего) | скалярный подзапрос | два запроса с переносом числа в приложение |
| «для каждой строки сравнить с группой строки» | коррелированный подзапрос или CTE + соединение | вложенный цикл в приложении |
| есть ли хотя бы одна связанная строка / нет ни одной | `EXISTS` / `NOT EXISTS` | `IN` / `NOT IN` при возможном `NULL` |
| сложный запрос из шагов | `WITH` | глубоко вложенные подзапросы |
| иерархия неизвестной глубины (оргструктура, категории) | `WITH RECURSIVE` | фиксированное число самосоединений |
| результат подзапроса нужен несколько раз | CTE или временная таблица | один и тот же подзапрос в нескольких местах |

Сравнение с аналогами: Подзапросы и соединения часто взаимозаменяемы: оптимизатор может превратить `IN`/`EXISTS` в полусоединение ([планы запросов](../11-query-plans/basics.ru.md)), а коррелированный подзапрос в соединение. CTE до PostgreSQL 12 всегда вычислялся отдельно, сейчас вложенный `WITH` подставляется в запрос, если не нужен материализованный результат. Для иерархий есть и альтернативные модели ([проектирование схемы](../13-schema-design/basics.ru.md)); обход графов — в [модуле о продвинутых запросах](../14-advanced-queries/basics.ru.md). Рекурсия по смыслу близка к рекурсивным функциям в [алгоритмах](../../../algorithms/overview.ru.md).

## Попробуйте сами

1. Что вернёт запрос 2 сценария, если у Fay будет отдел `HR`?
2. Чем скалярный подзапрос отличается от коррелированного?
3. Что произойдёт, если в рекурсивном CTE убрать условие остановки (у Ann `manager_id` не `NULL`, а ссылается на Eve)?

<details>
<summary>Ответы</summary>

1. Оба варианта вернут пустой результат: отделов без сотрудников нет, а `NOT IN` больше не встречает `NULL`.
2. Скалярный подзапрос вычисляется один раз и возвращает одно значение; коррелированный ссылается на столбцы внешней строки и логически выполняется для каждой.
3. Получится цикл: Eve → Dee → Ann → Eve → … Запрос будет вычислять бесконечно, пока не упрётся в ресурсы; от циклов защищаются `UNION` вместо `UNION ALL` или счётчиком уровня.

</details>

## Итоги

- Подзапрос — `SELECT` внутри запроса: скалярный, списочный, табличный.
- Коррелированный подзапрос зависит от внешней строки; `EXISTS` проверяет наличие строк.
- `NOT EXISTS` надёжнее `NOT IN`, если в подзапросе возможны `NULL`.
- `WITH` называет шаги запроса; рекурсивный CTE состоит из старта, `UNION ALL` и шага.
- Подзапросы и соединения часто равнозначны, выбор делает оптимизатор.

**Дальше:** запросы могут сравнивать строку с группой, но не показывают итог рядом с самой строкой. Это делают оконные функции — [модуль 08](../08-window-functions/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Subquery Expressions](https://www.postgresql.org/docs/17/functions-subquery.html)
- [PostgreSQL: WITH Queries (CTEs)](https://www.postgresql.org/docs/17/queries-with.html)
- [PostgreSQL: SELECT — LATERAL](https://www.postgresql.org/docs/17/sql-select.html)
