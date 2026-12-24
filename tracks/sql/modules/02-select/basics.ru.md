---
title: "SELECT: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 02-select
part: 1
tags: [select, where, order-by, limit, offset, keyset-pagination, distinct, like, expressions, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# SELECT: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [реляционная модель](../01-relational-model/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 01](../01-relational-model/basics.ru.md) таблицы и `NULL` были описаны, теперь из таблицы нужно получать данные. `SELECT` — основной оператор SQL. К концу модуля читатель умеет:

- выбирать столбцы и вычислять выражения, давать им имена;
- фильтровать строки через `WHERE` с `BETWEEN`, `IN`, `LIKE`;
- сортировать с учётом `NULL` и выводить результат страницами.

## Модель: вопрос к картотеке

Запрос `SELECT` — вопрос к картотеке: «из какой таблицы (`FROM`), какие карточки (`WHERE`), какие графы (список после `SELECT`), в каком порядке (`ORDER BY`), сколько штук (`LIMIT`)». Результат — новая временная таблица. Порядок записи не совпадает с порядком выполнения: сначала база выбирает таблицу, затем отбирает строки, затем вычисляет выражения и только потом сортирует и обрезает. Поэтому в `WHERE` нельзя использовать имя, данное через `AS` в списке выбора, а в `ORDER BY` можно.

```mermaid
flowchart LR
  F["FROM: take the table"] --> W["WHERE: keep matching rows"]
  W --> S["SELECT: compute columns"]
  S --> D["DISTINCT: drop duplicates"]
  D --> O["ORDER BY: sort"]
  O --> L["LIMIT / OFFSET: cut a page"]
```

## Подготовка

В примерах модуля используется таблица `products`: десять товаров четырёх категорий. Остаток (`stock`) неизвестен у двух товаров, там стоит `NULL`. Скрипт создаёт таблицу и данные; запрос из любого раздела можно выполнять в `psql` после него.

```sql
CREATE TABLE products (id int PRIMARY KEY, name text NOT NULL, category text NOT NULL, price numeric(8,2) NOT NULL, stock int, added date NOT NULL);
INSERT INTO products VALUES
  (1,  'Mouse',        'input',     19.50,  40, '2026-01-10'),
  (2,  'Keyboard',     'input',     49.90,  15, '2026-01-12'),
  (3,  'Monitor 27',   'display',  229.00,   8, '2026-02-01'),
  (4,  'Monitor 24',   'display',  159.00,   0, '2026-02-03'),
  (5,  'USB hub',      'accessory', 24.00,NULL, '2026-02-10'),
  (6,  'Webcam',       'input',     59.00,   5, '2026-03-01'),
  (7,  'Speaker',      'audio',     45.00,  20, '2026-03-05'),
  (8,  'Laptop stand', 'accessory', 34.00,NULL, '2026-03-12'),
  (9,  'Cable HDMI',   'accessory',  9.90, 100, '2026-04-01'),
  (10, 'Headphones',   'audio',     89.00,  12, '2026-04-15');
```

## Выбор, выражения, сортировка

```sql
SELECT name, price, price * 1.2 AS price_with_vat FROM products WHERE category = 'input' ORDER BY price DESC;
```

```text
   name   | price | price_with_vat
----------+-------+----------------
 Webcam   | 59.00 |         70.800
 Keyboard | 49.90 |         59.880
 Mouse    | 19.50 |         23.400
(3 rows)
```

`price * 1.2` вычисляется для каждой строки; `AS` даёт имя столбцу; `ORDER BY ... DESC` — по убыванию.

## Фильтрация

```sql
SELECT name, price FROM products WHERE price BETWEEN 20 AND 50 AND category IN ('input','audio','accessory') ORDER BY price;
```

```text
     name     | price
--------------+-------
 USB hub      | 24.00
 Laptop stand | 34.00
 Speaker      | 45.00
 Keyboard     | 49.90
(4 rows)
```

```sql
SELECT name FROM products WHERE name LIKE 'Monitor%' OR name ILIKE '%hdmi%' ORDER BY name;
```

```text
    name
------------
 Cable HDMI
 Monitor 24
 Monitor 27
(3 rows)
```

`LIKE` чувствителен к регистру, `ILIKE` (расширение PostgreSQL) — нет; `%` — любая последовательность символов.

## Уникальные значения

```sql
SELECT DISTINCT category FROM products ORDER BY category;
```

```text
 category
-----------
 accessory
 audio
 display
 input
(4 rows)
```

## NULL в сортировке и условиях

```sql
SELECT name, stock FROM products ORDER BY stock DESC NULLS LAST, name LIMIT 4;
```

```text
    name    | stock
------------+-------
 Cable HDMI |   100
 Mouse      |    40
 Speaker    |    20
 Keyboard   |    15
(4 rows)
```

В PostgreSQL по умолчанию `NULL` считается больше любого значения: при `DESC` он идёт первым, поэтому `NULLS LAST` ставит его в конец.

```sql
SELECT name, stock, COALESCE(stock, 0) AS stock_or_zero, stock > 0 AS in_stock FROM products WHERE id IN (4,5) ORDER BY id;
```

```text
    name    | stock | stock_or_zero | in_stock
------------+-------+---------------+----------
 Monitor 24 |     0 |             0 | f
 USB hub    |       |             0 |
(2 rows)
```

`stock > 0` для `NULL` даёт `NULL` — товар без данных не «в наличии» и не «нет в наличии».

## Постраничная выдача

```sql
SELECT id, name FROM products ORDER BY id LIMIT 3 OFFSET 3;
```

```text
 id |    name
----+------------
  4 | Monitor 24
  5 | USB hub
  6 | Webcam
(3 rows)
```

`LIMIT 3 OFFSET 3` — строки 4–6 при фиксированном порядке. Без `ORDER BY` страницы были бы случайными.

## Целочисленное деление

```sql
SELECT 7 / 2 AS int_div, 7 / 2.0 AS numeric_div, 7 % 2 AS modulo, round(2.5) AS r25, round(3.5) AS r35, round(2.5::float8) AS rf25;
```

```text
 int_div |    numeric_div     | modulo | r25 | r35 | rf25
---------+--------------------+--------+-----+-----+------
       3 | 3.5000000000000000 |      1 |   3 |   4 |    2
(1 row)
```

`7 / 2` с целыми — `3`; `round(2.5)` для `numeric` даёт 3 (от нуля), для `float8` — 2 (к чётному): будьте осторожны с типами.

## Сценарий: прайс-лист каталога

Каталог магазина — таблица `products`: название, категория, цена, остаток, дата добавления. Три запроса строят прайс-лист с НДС, находят товары без данных об остатке и выводят страницы по три.

```sql
-- 1. A price list: VAT, a search by name, a stable order
SELECT name, price, round(price * 1.2, 2) AS price_with_vat
FROM products
WHERE category IN ('input', 'audio') AND name ILIKE '%o%'
ORDER BY price DESC, name;

-- 2. Stock: NULL is "no data", not "zero"
SELECT name, stock,
       stock > 0 AS in_stock,
       coalesce(stock, 0) > 0 AS in_stock_or_zero
FROM products
WHERE stock IS NULL OR stock = 0
ORDER BY id;

-- 3. Pages of 3 products with a stable order (ties broken by id)
SELECT id, name, price FROM products ORDER BY price, id LIMIT 3 OFFSET 0;
SELECT id, name, price FROM products ORDER BY price, id LIMIT 3 OFFSET 3;
```

```text
-- 1. A price list: VAT, a search by name, a stable order
SELECT name, price, round(price * 1.2, 2) AS price_with_vat
FROM products
WHERE category IN ('input', 'audio') AND name ILIKE '%o%'
ORDER BY price DESC, name;
    name    | price | price_with_vat 
------------+-------+----------------
 Headphones | 89.00 |         106.80
 Keyboard   | 49.90 |          59.88
 Mouse      | 19.50 |          23.40
(3 rows)

-- 2. Stock: NULL is "no data", not "zero"
SELECT name, stock,
       stock > 0 AS in_stock,
       coalesce(stock, 0) > 0 AS in_stock_or_zero
FROM products
WHERE stock IS NULL OR stock = 0
ORDER BY id;
     name     | stock | in_stock | in_stock_or_zero 
--------------+-------+----------+------------------
 Monitor 24   |     0 | f        | f
 USB hub      |       |          | f
 Laptop stand |       |          | f
(3 rows)

-- 3. Pages of 3 products with a stable order (ties broken by id)
SELECT id, name, price FROM products ORDER BY price, id LIMIT 3 OFFSET 0;
 id |    name    | price 
----+------------+-------
  9 | Cable HDMI |  9.90
  1 | Mouse      | 19.50
  5 | USB hub    | 24.00
(3 rows)

SELECT id, name, price FROM products ORDER BY price, id LIMIT 3 OFFSET 3;
 id |     name     | price 
----+--------------+-------
  8 | Laptop stand | 34.00
  7 | Speaker      | 45.00
  2 | Keyboard     | 49.90
(3 rows)
```

### Разбор

- Запрос 1: условие `WHERE` отбирает категории и подстроку без учёта регистра (`ILIKE`), `price * 1.2` вычисляется для каждой строки, `round(..., 2)` оставляет два знака, а `ORDER BY price DESC, name` задаёт полный порядок: при равных ценах решает название.
- Запрос 2: для `USB hub` и `Laptop stand` остаток неизвестен (`NULL`), поэтому `stock > 0` даёт пустое значение, а не `f`; для `Monitor 24` остаток 0, и `stock > 0` равно `f`. `coalesce(stock, 0) > 0` сводит оба случая к «нет в наличии», когда различать их не нужно.
- Запрос 3: сортировка по `price, id` однозначна, поэтому `OFFSET 3` начинается ровно там, где кончилась первая страница; без `id` товары с равной ценой могли бы оказаться на обеих страницах или ни на одной.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| выбрать нужные столбцы и строки | `SELECT` со списком столбцов и `WHERE` | `SELECT *` в коде приложения: состав столбцов меняется |
| поиск по части названия | `LIKE` / `ILIKE` | полнотекстовый поиск ([PostgreSQL](../../../postgresql/overview.ru.md)) для больших текстов |
| страницы списка с небольшим смещением | `LIMIT` + `OFFSET` с полным порядком | `OFFSET` на тысячи строк: он читает и выбрасывает пропущенное |
| уникальные значения | `DISTINCT` | `GROUP BY` без агрегатов ради тех же целей |
| значения с неизвестным остатком | `IS NULL`, `COALESCE` | сравнение `= NULL` |

Сравнение с аналогами: `SELECT` описывает, что получить, а не как: порядок действий выбирает оптимизатор ([планы запросов](../11-query-plans/basics.ru.md)). В [Python](../../../python/overview.ru.md) аналогичный отбор пишут циклом или генератором, а в SQL он сводится к одному выражению, которое база может выполнить по индексу ([индексы](../10-indexes/basics.ru.md)). Сортировка `NULL` зависит от СУБД: PostgreSQL считает `NULL` наибольшим, SQL Server — наименьшим ([диалекты](../15-dialects/basics.ru.md)).

## Попробуйте сами

1. Что вернёт сценарий, если в запросе 3 убрать `, id` из `ORDER BY`?
2. Почему `WHERE in_stock` не работает, если `in_stock` объявлено в списке `SELECT` того же запроса?
3. Что покажет `SELECT 7 / 2, 7 / 2.0`?

<details>
<summary>Ответы</summary>

1. Результат останется корректным, пока цены различны, но порядок строк с равной ценой не определён: страницы могут пересекаться или пропускать строки. Стабильный порядок задаёт уникальный столбец.
2. `WHERE` выполняется раньше `SELECT`: псевдонима ещё нет. Условие повторяют (`WHERE stock > 0`) или берут подзапрос.
3. `3` и `3.5000000000000000`: деление двух целых целочисленное, а при `numeric` дробное (раздел «Целочисленное деление»).

</details>

## Итоги

- `SELECT` возвращает таблицу: `FROM`, `WHERE`, список столбцов, `ORDER BY`, `LIMIT`.
- Порядок выполнения: `FROM`, `WHERE`, `SELECT`, `DISTINCT`, `ORDER BY`, `LIMIT`; псевдонимы доступны только в конце.
- `BETWEEN`, `IN`, `LIKE`/`ILIKE` задают условия; `NULL` проверяют через `IS NULL`.
- Порядок строк гарантирует только `ORDER BY`; для страниц нужен полный порядок.
- Целочисленное деление и округление зависят от типов.

**Дальше:** данные часто лежат в нескольких таблицах: заказы и клиенты, товары и категории. Как соединять их запросом — в [модуле 03](../03-joins/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Queries](https://www.postgresql.org/docs/17/queries.html)
- [PostgreSQL: SELECT](https://www.postgresql.org/docs/17/sql-select.html)
- [PostgreSQL: Pattern Matching](https://www.postgresql.org/docs/17/functions-matching.html)
- [PostgreSQL: LIMIT and OFFSET](https://www.postgresql.org/docs/17/queries-limit.html)
