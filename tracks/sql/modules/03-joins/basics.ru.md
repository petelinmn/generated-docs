---
title: "Соединения (JOIN): базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 03-joins
part: 1
tags: [join, inner-join, left-join, outer-join, cross-join, self-join, semi-join, anti-join, exists, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# Соединения (JOIN): базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SELECT](../02-select/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 02](../02-select/basics.ru.md) запрос читал одну таблицу. Но по правилам реляционной модели ([модуль 01](../01-relational-model/basics.ru.md)) данные разнесены: клиент хранится в одной таблице, его заказы — в другой. Чтобы получить их вместе, таблицы соединяют. К концу модуля читатель умеет:

- выбирать вид соединения (`INNER`, `LEFT`, `RIGHT`, `FULL`, `CROSS`);
- находить строки без пары (клиентов без заказов);
- избегать ловушек: условие во внешнем соединении и размножение строк.

## Модель: две картотеки и нитка между ними

**Соединение** (join) берёт две таблицы и склеивает строки, у которых совпадает значение в связанных графах (условие после `ON`). Представьте две картотеки и нитку, которой соединяют карточки клиента и его заказов. **Внутреннее** соединение (`INNER`) оставляет только пары с ниткой. **Левое** (`LEFT`) оставляет все карточки левой картотеки, а у тех, чей заказ не нашёлся, в графах заказа ставит `NULL`. **Полное** (`FULL`) — оставляет всё с обеих сторон; **перекрёстное** (`CROSS`) — все сочетания без условия. Если у клиента три заказа, результат содержит три строки с этим клиентом: соединение размножает строки.

```mermaid
flowchart LR
  C["customers: 4 rows"] -->|"ON o.customer_id = c.id"| J{"join kind"}
  O["orders: 4 rows"] --> J
  J -->|INNER| I["3 rows: pairs only"]
  J -->|LEFT| L["5 rows: + Boris, Dmitri with NULL"]
  J -->|FULL| F["6 rows: + order 13 without customer"]
```

## Подготовка

Примеры модуля работают на четырёх клиентах, четырёх заказах (у заказа 13 нет клиента), позициях заказов, двух небольших таблицах для перебора сочетаний и иерархии сотрудников. Скрипт создаёт всё это; запросы из разделов выполняются в `psql` после него.

```sql
CREATE TABLE customers (id int PRIMARY KEY, name text NOT NULL);
CREATE TABLE orders (id int PRIMARY KEY, customer_id int REFERENCES customers(id), total numeric(10,2) NOT NULL, status text NOT NULL);
CREATE TABLE order_items (order_id int REFERENCES orders(id), product text NOT NULL, qty int NOT NULL);
CREATE TABLE sizes (size text);
CREATE TABLE colors (color text);
CREATE TABLE employees (id int PRIMARY KEY, name text NOT NULL, manager_id int REFERENCES employees(id));
INSERT INTO customers VALUES (1,'Anna'), (2,'Boris'), (3,'Clara'), (4,'Dmitri');
INSERT INTO orders VALUES (10,1,120.00,'paid'), (11,1,35.50,'new'), (12,3,80.00,'paid'), (13,NULL,15.00,'paid');
INSERT INTO order_items VALUES (10,'Mouse',1), (10,'Keyboard',2), (11,'Cable',1), (12,'Webcam',1), (13,'Cable',1);
INSERT INTO sizes VALUES ('S'), ('M');
INSERT INTO colors VALUES ('red'), ('blue');
INSERT INTO employees VALUES (1,'Ivan',NULL), (2,'Olga',1), (3,'Petr',1), (4,'Rita',2);
```

## INNER JOIN

```sql
SELECT c.name, o.id, o.total FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
```

```text
 name  | id | total
-------+----+--------
 Anna  | 10 | 120.00
 Anna  | 11 |  35.50
 Clara | 12 |  80.00
(3 rows)
```

В результате только совпавшие пары: Boris, Dmitri и заказ 13 не попали.

## LEFT JOIN

```sql
SELECT c.name, o.id AS order_id FROM customers c LEFT JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;
```

```text
  name  | order_id
--------+----------
 Anna   |       10
 Anna   |       11
 Boris  |
 Clara  |       12
 Dmitri |
(5 rows)
```

Все клиенты сохранены; у Boris и Dmitri `order_id` пуст (`NULL`).

## RIGHT и FULL JOIN

```sql
SELECT c.name, o.id AS order_id FROM customers c RIGHT JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
```

```text
 name  | order_id
-------+----------
 Anna  |       10
 Anna  |       11
 Clara |       12
       |       13
(4 rows)
```

```sql
SELECT c.name, o.id AS order_id FROM customers c FULL JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;
```

```text
  name  | order_id
--------+----------
 Anna   |       10
 Anna   |       11
 Boris  |
 Clara  |       12
 Dmitri |
        |       13
(6 rows)
```

`RIGHT` сохраняет заказы без клиента (заказ 13), `FULL` — несовпавшие с обеих сторон. На практике `RIGHT` обычно переписывают как `LEFT`, поменяв таблицы местами.

## Клиенты без заказов (anti-join)

```sql
SELECT c.name FROM customers c LEFT JOIN orders o ON o.customer_id = c.id WHERE o.id IS NULL;
```

```text
  name
--------
 Boris
 Dmitri
(2 rows)
```

## CROSS JOIN

```sql
SELECT s.size, c.color FROM sizes s CROSS JOIN colors c ORDER BY 1, 2;
```

```text
 size | color
------+-------
 M    | blue
 M    | red
 S    | blue
 S    | red
(4 rows)
```

2 размера × 2 цвета = 4 комбинации.

## Self join

```sql
SELECT e.name AS employee, m.name AS manager FROM employees e LEFT JOIN employees m ON m.id = e.manager_id ORDER BY e.id;
```

```text
 employee | manager
----------+---------
 Ivan     |
 Olga     | Ivan
 Petr     | Ivan
 Rita     | Olga
(4 rows)
```

Таблица соединена сама с собой: `e` — сотрудник, `m` — его менеджер; у Ivan менеджера нет.

## Сценарий: отчёт по клиентам и заказам

Отчёт по выручке строится объединением клиентов, заказов и позиций заказа. Два места в нём коварны: условие в `ON` и `WHERE` при внешнем соединении и размножение строк, когда соединяют таблицу с её подчинённой таблицей.

```sql
-- 1. Paid revenue per customer; customers without paid orders must stay in the report
SELECT c.name, coalesce(sum(o.total), 0) AS paid_total
FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id AND o.status = 'paid'   -- the filter in ON
GROUP BY c.name ORDER BY c.name;

-- the same filter in WHERE turns the outer join into an inner one
SELECT c.name, coalesce(sum(o.total), 0) AS paid_total
FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id
WHERE o.status = 'paid'
GROUP BY c.name ORDER BY c.name;

-- 2. A join that multiplies rows: order 10 has two items
SELECT sum(o.total) AS wrong_total
FROM orders o JOIN order_items i ON i.order_id = o.id;

SELECT sum(o.total) AS right_total
FROM orders o
WHERE EXISTS (SELECT 1 FROM order_items i WHERE i.order_id = o.id);

-- 3. Orders and the number of items per order, orders without items kept
SELECT o.id, count(i.product) AS items
FROM orders o LEFT JOIN order_items i ON i.order_id = o.id
GROUP BY o.id ORDER BY o.id;
```

```text
-- 1. Paid revenue per customer; customers without paid orders must stay in the report
SELECT c.name, coalesce(sum(o.total), 0) AS paid_total
FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id AND o.status = 'paid'   -- the filter in ON
GROUP BY c.name ORDER BY c.name;
  name  | paid_total 
--------+------------
 Anna   |     120.00
 Boris  |          0
 Clara  |      80.00
 Dmitri |          0
(4 rows)

-- the same filter in WHERE turns the outer join into an inner one
SELECT c.name, coalesce(sum(o.total), 0) AS paid_total
FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id
WHERE o.status = 'paid'
GROUP BY c.name ORDER BY c.name;
 name  | paid_total 
-------+------------
 Anna  |     120.00
 Clara |      80.00
(2 rows)

-- 2. A join that multiplies rows: order 10 has two items
SELECT sum(o.total) AS wrong_total
FROM orders o JOIN order_items i ON i.order_id = o.id;
 wrong_total 
-------------
      370.50
(1 row)

SELECT sum(o.total) AS right_total
FROM orders o
WHERE EXISTS (SELECT 1 FROM order_items i WHERE i.order_id = o.id);
 right_total 
-------------
      250.50
(1 row)

-- 3. Orders and the number of items per order, orders without items kept
SELECT o.id, count(i.product) AS items
FROM orders o LEFT JOIN order_items i ON i.order_id = o.id
GROUP BY o.id ORDER BY o.id;
 id | items 
----+-------
 10 |     2
 11 |     1
 12 |     1
 13 |     1
(4 rows)
```

### Разбор

- Первый запрос оставил всех четырёх клиентов: Борис и Дмитрий получили `0`. Условие `o.status = 'paid'` стоит в `ON`, поэтому оно отбирает заказы при соединении, а клиент без подходящих заказов всё равно остаётся с `NULL` на месте заказа.
- Тот же фильтр в `WHERE` убрал Бориса и Дмитрия: для них `o.status` равно `NULL`, условие неизвестно, строка отброшена. Внешнее соединение превратилось во внутреннее.
- `wrong_total` = 370.50: заказ 10 соединён с двумя позициями и посчитан дважды (`120.00 × 2`); в сумме `120×2 + 35.50 + 80 + 15`. `right_total` через `EXISTS` = 250.50: каждый заказ учтён один раз.
- Третий запрос показывает ту же причину: у заказа 10 две строки в `order_items`, и `count(i.product)` равен 2. Чтобы считать суммы по заказам, агрегируют подчинённую таблицу отдельно или проверяют существование.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| данные из связанных таблиц, только пары | `INNER JOIN` | `LEFT JOIN`, если пустые пары не нужны |
| все записи основной таблицы, даже без связанных | `LEFT JOIN` | `INNER JOIN`: потеряет записи |
| строки без пары (клиенты без заказов) | `LEFT JOIN ... WHERE o.id IS NULL` или `NOT EXISTS` | `NOT IN` с возможным `NULL` ([модуль 01](../01-relational-model/basics.ru.md)) |
| все сочетания (размеры × цвета) | `CROSS JOIN` | соединение без условия по ошибке |
| иерархия в одной таблице (сотрудник — руководитель) | соединение таблицы с самой собой | два отдельных запроса в приложении |
| нужна только проверка существования | `EXISTS` | `JOIN` с `DISTINCT`: размножает строки |

Сравнение с аналогами: Соединение в базе заменяет вложенные циклы в приложении: в [Python](../../../python/overview.ru.md) то же делают двумя списками и поиском по ключу, а база выбирает алгоритм сама (вложенные циклы, хеш, слияние: [планы запросов](../11-query-plans/basics.ru.md)). В [документных базах](../../../mongodb/overview.ru.md) связанные данные вкладывают в документ, и соединение нужно реже, но данные дублируются. Вопросы выбора ключей и нормализации — в [проектировании схемы](../13-schema-design/basics.ru.md).

## Попробуйте сами

1. Сколько строк вернёт `FULL JOIN` клиентов и заказов в подготовленных данных, а `INNER JOIN`?
2. Почему фильтр `o.status = 'paid'` в `WHERE` убрал Бориса, а в `ON` — нет?
3. Что даст `CROSS JOIN` двух таблиц по 3 и 4 строки?

<details>
<summary>Ответы</summary>

1. `FULL`: 6 строк (3 пары, Борис и Дмитрий без заказов, заказ 13 без клиента). `INNER`: 3 строки — только пары (см. разделы «`INNER JOIN`» и «`RIGHT` и `FULL JOIN`»).
2. `WHERE` проверяется после соединения: для Бориса `o.status` равно `NULL`, условие не истинно, строка отбрасывается. Условие в `ON` участвует в поиске пары и не удаляет строки левой таблицы.
3. 12 строк: каждая из 3 строк с каждой из 4.

</details>

## Итоги

- `INNER JOIN` оставляет пары, `LEFT` — все строки левой таблицы, `FULL` — всё с обеих сторон, `CROSS` — все сочетания.
- Условие соединения пишут после `ON`; без него получится перекрёстное соединение.
- Клиентов без заказов находят через `LEFT JOIN ... IS NULL` или `NOT EXISTS`.
- Фильтр по правой таблице во внешнем соединении ставят в `ON`, иначе соединение становится внутренним.
- Соединение с подчинённой таблицей размножает строки: суммы считают после агрегации или через `EXISTS`.

**Дальше:** после соединения строк нужно ещё подвести итоги: суммы, количества, средние. Как группировать и агрегировать — в [модуле 04](../04-aggregation/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Joined Tables](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-JOIN)
- [PostgreSQL: Subquery Expressions (EXISTS)](https://www.postgresql.org/docs/17/functions-subquery.html)
- [PostgreSQL: Planner — join strategies](https://www.postgresql.org/docs/17/planner-optimizer.html)
