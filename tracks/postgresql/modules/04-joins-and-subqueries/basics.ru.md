---
title: "Соединения и подзапросы: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 04-joins-and-subqueries
part: 1
tags: [join, subquery, cte, lateral, set-operations]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-26
---

# Соединения и подзапросы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** `SELECT` и `WHERE` · **Время:** ~2 ч

## О чём этот модуль

После [модуля 03](../03-data-modeling-ddl/basics.ru.md) данные магазина разложены по связанным таблицам: покупатели отдельно, заказы отдельно. Ответ на вопрос «сколько заказов у каждого покупателя, включая тех, у кого их нет» требует собрать строки из двух таблиц в один результат. К концу модуля читатель умеет:

- выбирать тип соединения (`JOIN`, `LEFT JOIN`, `FULL JOIN`, `CROSS JOIN`) по тому, какие строки должны остаться;
- отличать условие соединения `ON` от фильтра `WHERE` и знать, когда они дают разный результат;
- проверять наличие связанной строки через `EXISTS` и `NOT EXISTS`;
- называть промежуточный шаг запроса через `WITH`.

## Модель: склейка строк по условию

**Соединение (join)** строит пары строк двух таблиц, для которых выполняется условие `ON`. Тип соединения определяет судьбу строк без пары: `INNER JOIN` отбрасывает их, `LEFT JOIN` сохраняет строки левой таблицы и дополняет недостающие столбцы значением `NULL`, `FULL JOIN` сохраняет обе стороны. **Подзапрос** — запрос внутри другого запроса; `EXISTS (подзапрос)` отвечает «есть ли хотя бы одна строка». **`WITH`** (общее табличное выражение) даёт имя промежуточному результату, чтобы запрос читался сверху вниз.

Аналогия: соединение — сверка двух списков: гостей и приглашений. Внутреннее оставляет только совпавших, левое — всех гостей (у кого нет приглашения, там пусто), полное — и гостей без приглашения, и приглашения без гостя.

```mermaid
flowchart LR
  subgraph L[customers]
    A1[Ann]
    B1[Bob]
    E1[Eve]
  end
  subgraph R[orders]
    O1[10, 11: Ann]
    O2[12: Bob]
    O3[13: nobody]
  end
  A1 --- O1
  B1 --- O2
  E1 -. LEFT JOIN: NULL .- X[no pair]
  O3 -. FULL JOIN: NULL .- Y[no pair]
```

## Данные для примеров

Все результаты модуля получены на PostgreSQL 17.11 с этими данными. У заказа 13 намеренно нет клиента, а у Eve нет заказов.

```sql
CREATE TABLE customers (id int PRIMARY KEY, name text NOT NULL);
CREATE TABLE orders (id int PRIMARY KEY, customer_id int, amount numeric(10,2) NOT NULL);
INSERT INTO customers VALUES (1,'Ann'),(2,'Bob'),(3,'Eve');
INSERT INTO orders VALUES (10,1,50),(11,1,70),(12,2,20),(13,NULL,5);
```

## Типы соединений

| Соединение | Что остаётся в результате |
|---|---|
| `JOIN` (`INNER JOIN`) | только пары, удовлетворяющие условию |
| `LEFT JOIN` | пары и все левые строки без пары, дополненные `NULL` |
| `RIGHT JOIN` | то же со стороны правой таблицы |
| `FULL JOIN` | пары и строки без пары с обеих сторон |
| `CROSS JOIN` | каждая левая строка с каждой правой, без условия |

```sql
SELECT c.name, o.amount FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
-- Ann 50.00 | Ann 70.00 | Bob 20.00

SELECT c.name, o.amount FROM customers c LEFT JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;
-- Ann 50.00 | Ann 70.00 | Bob 20.00 | Eve NULL
```

`FULL JOIN` показывает сразу оба вида «одиночек»:

```sql
SELECT c.name, o.id AS order_id
FROM customers c FULL JOIN orders o ON o.customer_id = c.id
ORDER BY c.id, o.id;
-- Ann 10 | Ann 11 | Bob 12 | Eve NULL | NULL 13
```

`CROSS JOIN` 3 клиентов и 4 заказов даёт 12 строк.

## ON, USING и псевдонимы таблиц

`ON` принимает любое логическое условие. `USING (col)` — сокращение для равенства одноимённых колонок, и такая колонка выводится один раз. Короткие псевдонимы (`customers c`) делают условие читаемым и обязательны, когда таблица соединяется сама с собой:

```sql
CREATE TABLE employees (id int PRIMARY KEY, name text, manager_id int);
INSERT INTO employees VALUES (1,'Root',NULL),(2,'Mid',1),(3,'Leaf',2);

SELECT e.name, m.name AS manager
FROM employees e LEFT JOIN employees m ON m.id = e.manager_id
ORDER BY e.id;
-- Root NULL | Mid Root | Leaf Mid
```

## Есть ли связанная строка

```sql
-- customers that have orders: Ann, Bob (each once)
SELECT name FROM customers c
WHERE EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);

-- customers without orders: Eve
SELECT name FROM customers c
WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);
```

Соединение вернуло бы Ann дважды, по разу на заказ; `EXISTS` возвращает её один раз.

## WITH: имя для шага

```sql
WITH totals AS (
    SELECT customer_id, sum(amount) AS total FROM orders GROUP BY customer_id
)
SELECT c.name, t.total
FROM customers c JOIN totals t ON t.customer_id = c.id
WHERE t.total > 30;
-- Ann 120.00
```

## Сценарий: отчёт «все покупатели с заказами»

Скрипт использует данные из раздела «Данные для примеров» во временных таблицах. Он сравнивает внутреннее и левое соединения, строит отчёт по всем покупателям, показывает разницу между фильтром в `WHERE` и в `ON`, полное соединение, `EXISTS` против соединения и ловушку `NOT IN` с `NULL` (результаты на PostgreSQL 17.12):

`joins.sql`:

```sql
CREATE TEMP TABLE customers (id int PRIMARY KEY, name text NOT NULL);
CREATE TEMP TABLE orders (id int PRIMARY KEY, customer_id int, amount numeric(10,2) NOT NULL);
INSERT INTO customers VALUES (1,'Ann'),(2,'Bob'),(3,'Eve');
INSERT INTO orders VALUES (10,1,50),(11,1,70),(12,2,20),(13,NULL,5);

-- INNER JOIN loses Eve; LEFT JOIN keeps her
SELECT c.name, o.amount FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
SELECT c.name, o.amount FROM customers c LEFT JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;

-- the report: every customer with the number of orders and the total
SELECT c.name, count(o.id) AS orders, coalesce(sum(o.amount), 0) AS total
FROM customers c LEFT JOIN orders o ON o.customer_id = c.id
GROUP BY c.id, c.name ORDER BY c.id;

-- a filter on the right table in WHERE turns LEFT JOIN into INNER JOIN
SELECT c.name, o.amount FROM customers c LEFT JOIN orders o ON o.customer_id = c.id
WHERE o.amount > 30 ORDER BY c.id, o.id;
-- the same filter in ON keeps all customers
SELECT c.name, o.amount FROM customers c LEFT JOIN orders o ON o.customer_id = c.id AND o.amount > 30
ORDER BY c.id, o.id;

-- both kinds of loners: Eve without orders and order 13 without a customer
SELECT c.name, o.id AS order_id FROM customers c FULL JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;

-- a join repeats Ann, EXISTS does not
SELECT c.name FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY c.id;
SELECT name FROM customers c WHERE EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id) ORDER BY id;
SELECT name FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);

-- NOT IN and NULL
SELECT name FROM customers WHERE id NOT IN (SELECT customer_id FROM orders);

-- forgotten condition
SELECT count(*) AS cross_rows FROM customers CROSS JOIN orders;

-- WITH names a step
WITH totals AS (SELECT customer_id, sum(amount) AS total FROM orders GROUP BY customer_id)
SELECT c.name, t.total FROM customers c JOIN totals t ON t.customer_id = c.id WHERE t.total > 30;
```

```text
CREATE TEMP TABLE customers (id int PRIMARY KEY, name text NOT NULL);
CREATE TABLE
CREATE TEMP TABLE orders (id int PRIMARY KEY, customer_id int, amount numeric(10,2) NOT NULL);
CREATE TABLE
INSERT INTO customers VALUES (1,'Ann'),(2,'Bob'),(3,'Eve');
INSERT 0 3
INSERT INTO orders VALUES (10,1,50),(11,1,70),(12,2,20),(13,NULL,5);
INSERT 0 4
-- INNER JOIN loses Eve; LEFT JOIN keeps her
SELECT c.name, o.amount FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
 name | amount 
------+--------
 Ann  |  50.00
 Ann  |  70.00
 Bob  |  20.00
(3 rows)

SELECT c.name, o.amount FROM customers c LEFT JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;
 name | amount 
------+--------
 Ann  |  50.00
 Ann  |  70.00
 Bob  |  20.00
 Eve  |       
(4 rows)

-- the report: every customer with the number of orders and the total
SELECT c.name, count(o.id) AS orders, coalesce(sum(o.amount), 0) AS total
FROM customers c LEFT JOIN orders o ON o.customer_id = c.id
GROUP BY c.id, c.name ORDER BY c.id;
 name | orders | total  
------+--------+--------
 Ann  |      2 | 120.00
 Bob  |      1 |  20.00
 Eve  |      0 |      0
(3 rows)

-- a filter on the right table in WHERE turns LEFT JOIN into INNER JOIN
SELECT c.name, o.amount FROM customers c LEFT JOIN orders o ON o.customer_id = c.id
WHERE o.amount > 30 ORDER BY c.id, o.id;
 name | amount 
------+--------
 Ann  |  50.00
 Ann  |  70.00
(2 rows)

-- the same filter in ON keeps all customers
SELECT c.name, o.amount FROM customers c LEFT JOIN orders o ON o.customer_id = c.id AND o.amount > 30
ORDER BY c.id, o.id;
 name | amount 
------+--------
 Ann  |  50.00
 Ann  |  70.00
 Bob  |       
 Eve  |       
(4 rows)

-- both kinds of loners: Eve without orders and order 13 without a customer
SELECT c.name, o.id AS order_id FROM customers c FULL JOIN orders o ON o.customer_id = c.id ORDER BY c.id, o.id;
 name | order_id 
------+----------
 Ann  |       10
 Ann  |       11
 Bob  |       12
 Eve  |         
      |       13
(5 rows)

-- a join repeats Ann, EXISTS does not
SELECT c.name FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY c.id;
 name 
------
 Ann
 Ann
 Bob
(3 rows)

SELECT name FROM customers c WHERE EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id) ORDER BY id;
 name 
------
 Ann
 Bob
(2 rows)

SELECT name FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id);
 name 
------
 Eve
(1 row)

-- NOT IN and NULL
SELECT name FROM customers WHERE id NOT IN (SELECT customer_id FROM orders);
 name 
------
(0 rows)

-- forgotten condition
SELECT count(*) AS cross_rows FROM customers CROSS JOIN orders;
 cross_rows 
------------
         12
(1 row)

-- WITH names a step
WITH totals AS (SELECT customer_id, sum(amount) AS total FROM orders GROUP BY customer_id)
SELECT c.name, t.total FROM customers c JOIN totals t ON t.customer_id = c.id WHERE t.total > 30;
 name | total  
------+--------
 Ann  | 120.00
(1 row)
```

### Разбор

- Внутреннее соединение вернуло 3 строки без Eve, левое — 4 с `NULL` для Eve: для отчёта «все покупатели» нужно левое.
- В отчёте `count(o.id)` считает только существующие заказы (у Eve 0), а `coalesce(sum(...), 0)` заменяет `NULL` суммы нулём. `count(*)` дал бы для Eve 1: строка с `NULL` тоже строка.
- Условие `o.amount > 30` в `WHERE` убрало Bob и Eve: `NULL > 30` не истинно, и левое соединение выродилось во внутреннее. То же условие в `ON` сохранило всех покупателей, а у Bob и Eve сумма `NULL`.
- Полное соединение показало обоих одиночек: Eve без заказов и заказ 13 без покупателя.
- Обычное соединение повторило Ann дважды (по заказу), `EXISTS` — один раз; `NOT EXISTS` нашёл Eve.
- `NOT IN` вернул 0 строк: в подзапросе есть `NULL`, сравнение `id <> NULL` неизвестно, и ни одна строка не проходит. Для поиска «без заказов» используют `NOT EXISTS`.
- Соединение без условия (`CROSS JOIN`) дало 3 × 4 = 12 строк: забытый `ON` умножает размеры таблиц.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| только совпавшие пары | `JOIN` | `LEFT JOIN`: лишние строки с `NULL` |
| все строки левой таблицы, даже без пары | `LEFT JOIN` | `JOIN`: потеряет строки |
| фильтр по правой таблице, не теряя левую | условие в `ON` | условие в `WHERE`: превращает в `JOIN` |
| есть ли связанная строка | `EXISTS` | `JOIN`: даёт дубли |
| нет связанных строк | `NOT EXISTS` | `NOT IN`: ломается из-за `NULL` |
| промежуточный результат, который читается отдельно | `WITH` | вложенные подзапросы на пять уровней |

Сравнение с аналогами: в документных хранилищах связанные данные часто вкладывают друг в друга и соединений нет; в SQL данные не дублируются, а собираются запросом. Способы выполнения соединений и их стоимость — в [модуле 09](../09-performance-explain/basics.ru.md) и в [треке внутреннего устройства баз данных](../../../databases-internals/overview.ru.md).

## Попробуйте сами

1. Исправьте `NOT IN`, добавив в подзапрос `WHERE customer_id IS NOT NULL`. Что вернётся?
2. Замените `customers c LEFT JOIN orders o` на `orders o RIGHT JOIN customers c`. Изменится ли результат?
3. Как получить заказы вместе с именем покупателя, не теряя заказ 13?

<details>
<summary>Ответы</summary>

1. Одна строка — Eve (проверено запуском): без `NULL` в подзапросе сравнение работает.
2. Нет: `RIGHT JOIN` — то же самое с переставленными сторонами; результат совпадает с левым соединением.
3. `FROM orders o LEFT JOIN customers c ON o.customer_id = c.id`: левой стороной становятся заказы, а у заказа 13 имя будет `NULL` (проверено запуском).

</details>

## Ошибки новичка

- ❌ Забыть условие соединения → ✅ писать `ON`; случайное декартово произведение перемножает размеры.
- ❌ `INNER JOIN` в отчёте «все клиенты» → ✅ `LEFT JOIN`, иначе клиенты без заказов исчезнут.
- ❌ `= NULL` для поиска строк без пары → ✅ `IS NULL` или `NOT EXISTS`.
- ❌ Полагаться на порядок строк соединения → ✅ добавить `ORDER BY`.

## Итоги

- `JOIN` оставляет только пары, `LEFT JOIN` — все строки левой таблицы, `FULL JOIN` — обе стороны; недостающее заполняется `NULL`.
- Условие по правой таблице в `WHERE` превращает `LEFT JOIN` во внутреннее соединение, а в `ON` — нет.
- `EXISTS` и `NOT EXISTS` проверяют наличие связанных строк без дублей; `NOT IN` с `NULL` в подзапросе не возвращает ничего.
- Забытое условие даёт `CROSS JOIN`: число строк равно произведению размеров.
- `WITH` называет шаг запроса и делает его читаемым.

**Дальше:** соединения по большим таблицам работают медленно, если не помочь базе. Как ускорять отбор и соединение, — в [модуле 05 об индексах](../05-indexes/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [PostgreSQL 17: табличные выражения и соединения](https://www.postgresql.org/docs/17/queries-table-expressions.html)
- [PostgreSQL 17: запросы WITH](https://www.postgresql.org/docs/17/queries-with.html)
- [PostgreSQL 17: выражения с подзапросами](https://www.postgresql.org/docs/17/functions-subquery.html)
