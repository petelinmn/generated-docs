---
title: "Представления и функции: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 07-views-functions
part: 2
tags: [view, materialized-view, plpgsql, stored-procedure, trigger]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-26
---

# Представления и функции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** `SELECT`, соединения · **Время:** ~2 ч

## О чём этот модуль

После [модуля 04](../04-joins-and-subqueries/basics.ru.md) запросы магазина стали длинными, а условия вроде «только активные товары» или «цена с налогом» повторяются в десятках мест. К концу модуля читатель умеет:

- дать запросу имя с помощью представления и объяснить, что оно хранит;
- написать SQL-функцию с параметрами по умолчанию;
- вернуть из функции набор строк и использовать её в `FROM`;
- понимать, чем представление отличается от копии данных и от материализованного результата.

## Модель: именованный запрос и именованное выражение

**Представление (view)** — сохранённый запрос с именем: при обращении к нему сервер подставляет запрос и работает с текущими данными. Оно не ускоряет выполнение и не хранит копию. Представление скрывает лишние столбцы и строки и фиксирует одно определение вместо десятка копий. **Функция** — именованное выражение или набор команд с параметрами. Для SQL-функции заданы **категория изменчивости**: `IMMUTABLE` (результат зависит только от аргументов), `STABLE` (не меняет данные, внутри запроса стабилен), `VOLATILE` (по умолчанию, может менять данные и давать разное). **Долларовые кавычки** `$$ … $$` позволяют записывать тело функции без экранирования кавычек.

Аналогия: представление — ярлык на рабочем столе, который открывает актуальный файл, а не его копию; функция — формула в ячейке таблицы, которую можно вызывать с разными аргументами.

```mermaid
flowchart LR
  P[(products table)] --> V[view active_products: query with a name]
  V --> Q[your query]
  P --> F[function cheaper_than: parameters in, rows out]
  F --> Q
```

## Данные для примеров

Все результаты получены на PostgreSQL 17.11.

```sql
CREATE TABLE products (
    id int PRIMARY KEY, name text NOT NULL,
    price numeric(10,2) NOT NULL, active boolean NOT NULL DEFAULT true
);
INSERT INTO products VALUES (1,'Pen',2,true), (2,'Book',15,true), (3,'Lamp',30,false);
```

## Представления

```sql
CREATE VIEW active_products AS
    SELECT id, name, price, active FROM products WHERE active;

SELECT id, name FROM active_products ORDER BY id;   -- 1 Pen | 2 Book
```

Представление — не копия: каждый запрос к нему выполняет базовый запрос на текущих данных. Оно даёт запросу имя и место, где можно ограничить колонки и строки.

## SQL-функции

```sql
CREATE FUNCTION price_with_tax(price numeric, rate numeric DEFAULT 0.2) RETURNS numeric
LANGUAGE sql IMMUTABLE
RETURN round(price * (1 + rate), 2);

SELECT price_with_tax(10), price_with_tax(10, rate => 0.1);   -- 12.00 | 11.00
```

У параметров бывают значения по умолчанию, их можно передавать по имени через `=>`. `IMMUTABLE` говорит, что результат зависит только от аргументов.

## Функции, возвращающие строки

```sql
CREATE FUNCTION cheaper_than(limit_price numeric) RETURNS TABLE (id int, price numeric)
LANGUAGE sql STABLE AS $$
    SELECT id, price FROM products WHERE price < limit_price
$$;

SELECT * FROM cheaper_than(20) ORDER BY id;
```

Табличную функцию используют в `FROM`, и она соединяется как таблица.

## Долларовые кавычки

Тело функции — это строка. `$$ ... $$` позволяет писать внутри кавычки без экранирования. Более новые формы `RETURN expr` и `BEGIN ATOMIC ... END` разбираются при создании функции.

## Сценарий: каталог магазина

Скрипт создаёт таблицу `products` в схеме `m07`, представление, две функции и показывает, что представление отражает изменения данных и «замораживает» список столбцов при `SELECT *`. Результаты получены на PostgreSQL 17.12:

`views.sql`:

```sql
SET client_min_messages = warning;
DROP SCHEMA IF EXISTS m07 CASCADE;
CREATE SCHEMA m07;
SET search_path = m07;
CREATE TABLE products (
    id int PRIMARY KEY, name text NOT NULL,
    price numeric(10,2) NOT NULL, active boolean NOT NULL DEFAULT true
);
INSERT INTO products VALUES (1,'Pen',2,true), (2,'Book',15,true), (3,'Lamp',30,false);

-- a view names a query; it is not a copy of the data
CREATE VIEW active_products AS
    SELECT id, name, price FROM products WHERE active;
SELECT id, name FROM active_products ORDER BY id;
UPDATE products SET active = true WHERE id = 3;
SELECT id, name FROM active_products ORDER BY id;

-- a view built with SELECT * keeps the columns of its creation time
CREATE VIEW all_products AS SELECT * FROM products;
ALTER TABLE products ADD COLUMN stock int NOT NULL DEFAULT 0;
SELECT * FROM all_products WHERE id = 1;
SELECT * FROM products WHERE id = 1;

-- a scalar function with a default parameter
CREATE FUNCTION price_with_tax(price numeric, rate numeric DEFAULT 0.2) RETURNS numeric
LANGUAGE sql IMMUTABLE
RETURN round(price * (1 + rate), 2);
SELECT price_with_tax(10) AS default_rate, price_with_tax(10, rate => 0.1) AS rate_10;

-- a table function is used like a table
CREATE FUNCTION cheaper_than(limit_price numeric) RETURNS TABLE (id int, price numeric)
LANGUAGE sql STABLE AS $$
    SELECT p.id, p.price FROM products p WHERE p.price < limit_price
$$;
SELECT * FROM cheaper_than(20) ORDER BY id;
SELECT p.name, c.price FROM cheaper_than(20) c JOIN products p ON p.id = c.id ORDER BY p.id;

-- the definition of a view is stored in the database
\sv active_products
```

```text
SET client_min_messages = warning;
SET
DROP SCHEMA IF EXISTS m07 CASCADE;
DROP SCHEMA
CREATE SCHEMA m07;
CREATE SCHEMA
SET search_path = m07;
SET
CREATE TABLE products (
    id int PRIMARY KEY, name text NOT NULL,
    price numeric(10,2) NOT NULL, active boolean NOT NULL DEFAULT true
);
CREATE TABLE
INSERT INTO products VALUES (1,'Pen',2,true), (2,'Book',15,true), (3,'Lamp',30,false);
INSERT 0 3
-- a view names a query; it is not a copy of the data
CREATE VIEW active_products AS
    SELECT id, name, price FROM products WHERE active;
CREATE VIEW
SELECT id, name FROM active_products ORDER BY id;
 id | name 
----+------
  1 | Pen
  2 | Book
(2 rows)

UPDATE products SET active = true WHERE id = 3;
UPDATE 1
SELECT id, name FROM active_products ORDER BY id;
 id | name 
----+------
  1 | Pen
  2 | Book
  3 | Lamp
(3 rows)

-- a view built with SELECT * keeps the columns of its creation time
CREATE VIEW all_products AS SELECT * FROM products;
CREATE VIEW
ALTER TABLE products ADD COLUMN stock int NOT NULL DEFAULT 0;
ALTER TABLE
SELECT * FROM all_products WHERE id = 1;
 id | name | price | active 
----+------+-------+--------
  1 | Pen  |  2.00 | t
(1 row)

SELECT * FROM products WHERE id = 1;
 id | name | price | active | stock 
----+------+-------+--------+-------
  1 | Pen  |  2.00 | t      |     0
(1 row)

-- a scalar function with a default parameter
CREATE FUNCTION price_with_tax(price numeric, rate numeric DEFAULT 0.2) RETURNS numeric
LANGUAGE sql IMMUTABLE
RETURN round(price * (1 + rate), 2);
CREATE FUNCTION
SELECT price_with_tax(10) AS default_rate, price_with_tax(10, rate => 0.1) AS rate_10;
 default_rate | rate_10 
--------------+---------
        12.00 |   11.00
(1 row)

-- a table function is used like a table
CREATE FUNCTION cheaper_than(limit_price numeric) RETURNS TABLE (id int, price numeric)
LANGUAGE sql STABLE AS $$
    SELECT p.id, p.price FROM products p WHERE p.price < limit_price
$$;
CREATE FUNCTION
SELECT * FROM cheaper_than(20) ORDER BY id;
 id | price 
----+-------
  1 |  2.00
  2 | 15.00
(2 rows)

SELECT p.name, c.price FROM cheaper_than(20) c JOIN products p ON p.id = c.id ORDER BY p.id;
 name | price 
------+-------
 Pen  |  2.00
 Book | 15.00
(2 rows)

-- the definition of a view is stored in the database
\sv active_products
CREATE OR REPLACE VIEW m07.active_products AS
 SELECT id,
    name,
    price
   FROM products
  WHERE active
```

### Разбор

- Представление `active_products` до изменения вернуло 2 товара, после `UPDATE` исходной таблицы — 3: оно не хранит копию, запрос выполняется по текущим данным.
- `all_products` создано как `SELECT *`: после `ALTER TABLE … ADD COLUMN stock` в нём нет нового столбца, а в таблице есть. Список столбцов фиксируется при создании, поэтому в представлениях перечисляют столбцы.
- `price_with_tax(10)` использовал значение по умолчанию (12.00), `rate => 0.1` передал параметр по имени (11.00).
- `cheaper_than(20)` вернула таблицу и использована в `FROM`, а затем в соединении. Псевдонимы (`p.id`) устраняют путаницу между столбцами таблицы и столбцами результата функции.
- `\sv` печатает определение: сервер хранит текст запроса, а не результат.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| повторяющееся условие или соединение | представление | копипаста запроса в каждом месте |
| ограничить доступ к столбцам и строкам | представление + права ([модуль 13](../13-security/basics.ru.md)) | права на всю таблицу |
| ускорить тяжёлый отчёт | материализованное представление или индекс ([модуль 05](../05-indexes/basics.ru.md)) | обычное представление: оно не ускоряет |
| вычисление с параметрами | SQL-функция | повторение формулы в запросах |
| сложная логика с ветвлением и циклами | PL/pgSQL или код приложения | цепочка вложенных SQL-функций |

Сравнение с аналогами: в Oracle аналогичная возможность функций и процедур расширена языком [PL/SQL](../../../plsql/overview.ru.md); логику можно держать и в приложении, что проще тестировать и версионировать. Принципы выбора — в [треке проектирования ПО](../../../software-design/overview.ru.md).

## Попробуйте сами

1. Выполните `UPDATE active_products SET price = 3 WHERE id = 1`. Изменится ли таблица?
2. Выполните `ALTER TABLE products DROP COLUMN price`. Что ответит сервер?
3. Чем `IMMUTABLE` отличается от `VOLATILE` для функции `price_with_tax`?

<details>
<summary>Ответы</summary>

1. Да: простое представление (одна таблица без агрегатов) допускает изменение, цена в таблице станет 3.00 (проверено запуском).
2. Ошибка: столбец используется представлением (`view all_products depends on column price of table products`); удалить можно только вместе с зависимыми объектами через `CASCADE` (проверено запуском).
3. `IMMUTABLE` обещает, что результат зависит только от аргументов; на этом основаны оптимизации (например, использование в индексе по выражению). `VOLATILE` такого обещания не даёт, и для чистого вычисления его указывать не нужно.

</details>

## Ошибки новичка

- ❌ Ждать, что представление ускорит запрос → ✅ выполняется тот же запрос.
- ❌ `SELECT *` в представлении → ✅ перечислять колонки.
- ❌ Называть параметр как колонку → ✅ префикс вроде `p_`.
- ❌ Логика в функциях, которую никто не хранит в системе контроля версий → ✅ это код, с миграциями.

## Итоги

- Представление — именованный запрос: хранит определение, а не данные, и не ускоряет выполнение.
- `SELECT *` в представлении фиксирует столбцы на момент создания: столбцы перечисляют явно.
- SQL-функция принимает параметры, в том числе со значениями по умолчанию и по имени (`=>`).
- Функция с `RETURNS TABLE` используется в `FROM` как таблица.
- Категория изменчивости (`IMMUTABLE`, `STABLE`, `VOLATILE`) описывает поведение функции для планировщика.

**Дальше:** хранить в одном столбце структурированный документ, например параметры заказа, позволяют JSON и массивы. Как с ними работать, — в [модуле 08](../08-json-and-operators/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [PostgreSQL 17: CREATE VIEW](https://www.postgresql.org/docs/17/sql-createview.html)
- [PostgreSQL 17: CREATE FUNCTION](https://www.postgresql.org/docs/17/sql-createfunction.html)
- [PostgreSQL 17: поведение триггеров](https://www.postgresql.org/docs/17/trigger-definition.html)
