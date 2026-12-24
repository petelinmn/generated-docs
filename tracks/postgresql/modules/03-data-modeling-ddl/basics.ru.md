---
title: "Проектирование схемы и DDL: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 03-data-modeling-ddl
part: 1
tags: [ddl, data-types, primary-key, foreign-key, constraints]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-11-30
---

# Проектирование схемы и DDL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL-запросы](../02-sql-queries/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 02](../02-sql-queries/basics.ru.md) заказы хранили имя покупателя обычным текстом: одно и то же имя можно записать по-разному, а заказ можно создать для несуществующего покупателя. Правила, которые выполняются всегда, независимо от приложения, задаются в самой базе. К концу модуля читатель умеет:

- выбирать типы столбцов, в том числе для денег и моментов времени;
- описывать ограничения `PRIMARY KEY`, `UNIQUE`, `NOT NULL`, `CHECK` и внешние ключи;
- разложить данные магазина по связанным таблицам;
- читать сообщения об нарушении ограничений и понимать, что делают `ON DELETE CASCADE` и запрет удаления.

## Модель: схема данных как набор правил

**Ограничение (constraint)** — правило, которое сервер проверяет при каждой записи; нарушившая его команда отклоняется целиком. **Внешний ключ (foreign key, `REFERENCES`)** — столбец, значение которого обязано существовать в другой таблице: так строка заказа ссылается на покупателя. **Нормализация** — раскладывание данных так, чтобы каждый факт хранился один раз: покупатель — в `customers`, цена товара — в `products`, а заказ ссылается на них. Связь «многие ко многим» (заказ содержит много товаров, товар входит во много заказов) выражается третьей таблицей `order_items`.

Аналогия: ограничения — турникеты на входе: неважно, кто идёт (приложение, ручной запрос, скрипт), недопустимая строка не пройдёт.

```mermaid
erDiagram
    customers ||--o{ orders : places
    orders ||--o{ order_items : contains
    products ||--o{ order_items : appears_in
```

## Зачем это нужно

Схема — это правила, которые база соблюдает всегда, какой бы код ни писал в неё данные. Ограничение, объявленное в таблице, нельзя обойти ошибкой в приложении или ручным запросом.

Результаты получены на PostgreSQL 17.11.

## Выбор типа

| Данные | Тип | Замечание |
|---|---|---|
| целые | `integer`, `bigint` | `bigint` для растущих ключей |
| деньги | `numeric(12,2)` | точная десятичная арифметика |
| измерения | `double precision` | приближённый |
| строки | `text` | `varchar(n)` если нужен предел |
| логический | `boolean` | |
| дата | `date` | |
| момент времени | `timestamptz` | |
| идентификатор | `uuid`, identity | |

```sql
SELECT 0.1::float8 + 0.2::float8 AS f, 0.1 + 0.2 AS n;
-- 0.30000000000000004 | 0.3
```

## Таблицы и ограничения

```sql
CREATE TABLE customers (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    email text NOT NULL UNIQUE);
CREATE TABLE products (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    sku   text NOT NULL UNIQUE,
    price numeric(12,2) NOT NULL CHECK (price >= 0));
CREATE TABLE orders (
    id          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    customer_id bigint NOT NULL REFERENCES customers(id),
    created_at  timestamptz NOT NULL DEFAULT now());
CREATE TABLE order_items (
    order_id   bigint NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    product_id bigint NOT NULL REFERENCES products(id),
    quantity   int NOT NULL CHECK (quantity > 0),
    PRIMARY KEY (order_id, product_id));

INSERT INTO customers (email) VALUES ('ada@example.com');
INSERT INTO products (sku, price) VALUES ('A', 10);
INSERT INTO orders (customer_id) VALUES (1);
INSERT INTO order_items VALUES (1, 1, 2);
```

```mermaid
erDiagram
    customers ||--o{ orders : places
    orders ||--o{ order_items : contains
    products ||--o{ order_items : appears_in
```

| Ограничение | Гарантирует |
|---|---|
| `PRIMARY KEY` | уникальность и не `NULL`; один на таблицу |
| `UNIQUE` | нет повторов |
| `NOT NULL` | значение есть |
| `CHECK` | условие не ложно |
| `REFERENCES` | родительская строка существует |
| `DEFAULT` | значение, если не задано (не ограничение) |

Нарушение отклоняет всю команду:

```sql
INSERT INTO products (sku, price) VALUES ('B', -1);
-- ERROR:  new row for relation "products" violates check constraint "products_price_check"
INSERT INTO orders (customer_id) VALUES (99);
-- ERROR:  insert or update on table "orders" violates foreign key constraint "orders_customer_id_fkey"
```

## Изменение и удаление

```sql
ALTER TABLE products ADD COLUMN active boolean NOT NULL DEFAULT true;
ALTER TABLE products DROP COLUMN active;
CREATE TABLE scratch (id int);
DROP TABLE scratch;
```

`DROP` удаляет вместе с данными. Сначала убедитесь, что есть резервная копия и что вы подключены к нужной базе.

## Сценарий: схема магазина и нарушения правил

Скрипт создаёт четыре таблицы в отдельной схеме `m03`, вставляет корректные данные и затем по очереди пытается нарушить каждое правило. Результаты получены на PostgreSQL 17.12 (`psql -a`, ошибки показаны там, где они произошли):

`ddl.sql`:

```sql
SET client_min_messages = warning;
DROP SCHEMA IF EXISTS m03 CASCADE;
CREATE SCHEMA m03;
SET search_path = m03;

CREATE TABLE customers (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    email text NOT NULL UNIQUE);
CREATE TABLE products (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    sku   text NOT NULL UNIQUE,
    price numeric(12,2) NOT NULL CHECK (price >= 0));
CREATE TABLE orders (
    id          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    customer_id bigint NOT NULL REFERENCES customers(id),
    created_at  timestamptz NOT NULL DEFAULT now());
CREATE TABLE order_items (
    order_id   bigint NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    product_id bigint NOT NULL REFERENCES products(id),
    quantity   int NOT NULL CHECK (quantity > 0),
    PRIMARY KEY (order_id, product_id));

INSERT INTO customers (email) VALUES ('ada@example.com');
INSERT INTO products (sku, price) VALUES ('A', 10), ('B', 25.50);
INSERT INTO orders (customer_id) VALUES (1);
INSERT INTO order_items VALUES (1, 1, 2), (1, 2, 1);

-- every rule rejects a bad row
INSERT INTO customers (email) VALUES ('ada@example.com');
INSERT INTO products (sku, price) VALUES ('C', -1);
INSERT INTO orders (customer_id) VALUES (99);
INSERT INTO order_items VALUES (1, 1, 5);
INSERT INTO order_items VALUES (1, 2, 0);
INSERT INTO products (sku) VALUES ('D');

-- a parent with children cannot be deleted; a cascade removes the children
DELETE FROM products WHERE id = 1;
SELECT count(*) AS items_before FROM order_items;
DELETE FROM orders WHERE id = 1;
SELECT count(*) AS items_after FROM order_items;

-- money and floats
SELECT 0.1::float8 + 0.2::float8 AS float_sum, 0.1 + 0.2 AS numeric_sum;
\d m03.order_items
```

```text
SET client_min_messages = warning;
SET
DROP SCHEMA IF EXISTS m03 CASCADE;
DROP SCHEMA
CREATE SCHEMA m03;
CREATE SCHEMA
SET search_path = m03;
SET
CREATE TABLE customers (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    email text NOT NULL UNIQUE);
CREATE TABLE
CREATE TABLE products (
    id    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    sku   text NOT NULL UNIQUE,
    price numeric(12,2) NOT NULL CHECK (price >= 0));
CREATE TABLE
CREATE TABLE orders (
    id          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    customer_id bigint NOT NULL REFERENCES customers(id),
    created_at  timestamptz NOT NULL DEFAULT now());
CREATE TABLE
CREATE TABLE order_items (
    order_id   bigint NOT NULL REFERENCES orders(id) ON DELETE CASCADE,
    product_id bigint NOT NULL REFERENCES products(id),
    quantity   int NOT NULL CHECK (quantity > 0),
    PRIMARY KEY (order_id, product_id));
CREATE TABLE
INSERT INTO customers (email) VALUES ('ada@example.com');
INSERT 0 1
INSERT INTO products (sku, price) VALUES ('A', 10), ('B', 25.50);
INSERT 0 2
INSERT INTO orders (customer_id) VALUES (1);
INSERT 0 1
INSERT INTO order_items VALUES (1, 1, 2), (1, 2, 1);
INSERT 0 2
-- every rule rejects a bad row
INSERT INTO customers (email) VALUES ('ada@example.com');
ERROR:  duplicate key value violates unique constraint "customers_email_key"
DETAIL:  Key (email)=(ada@example.com) already exists.
INSERT INTO products (sku, price) VALUES ('C', -1);
ERROR:  new row for relation "products" violates check constraint "products_price_check"
DETAIL:  Failing row contains (3, C, -1.00).
INSERT INTO orders (customer_id) VALUES (99);
ERROR:  insert or update on table "orders" violates foreign key constraint "orders_customer_id_fkey"
DETAIL:  Key (customer_id)=(99) is not present in table "customers".
INSERT INTO order_items VALUES (1, 1, 5);
ERROR:  duplicate key value violates unique constraint "order_items_pkey"
DETAIL:  Key (order_id, product_id)=(1, 1) already exists.
INSERT INTO order_items VALUES (1, 2, 0);
ERROR:  new row for relation "order_items" violates check constraint "order_items_quantity_check"
DETAIL:  Failing row contains (1, 2, 0).
INSERT INTO products (sku) VALUES ('D');
ERROR:  null value in column "price" of relation "products" violates not-null constraint
DETAIL:  Failing row contains (4, D, null).
-- a parent with children cannot be deleted; a cascade removes the children
DELETE FROM products WHERE id = 1;
ERROR:  update or delete on table "products" violates foreign key constraint "order_items_product_id_fkey" on table "order_items"
DETAIL:  Key (id)=(1) is still referenced from table "order_items".
SELECT count(*) AS items_before FROM order_items;
 items_before 
--------------
            2
(1 row)

DELETE FROM orders WHERE id = 1;
DELETE 1
SELECT count(*) AS items_after FROM order_items;
 items_after 
-------------
           0
(1 row)

-- money and floats
SELECT 0.1::float8 + 0.2::float8 AS float_sum, 0.1 + 0.2 AS numeric_sum;
      float_sum      | numeric_sum 
---------------------+-------------
 0.30000000000000004 |         0.3
(1 row)

\d m03.order_items
                Table "m03.order_items"
   Column   |  Type   | Collation | Nullable | Default 
------------+---------+-----------+----------+---------
 order_id   | bigint  |           | not null | 
 product_id | bigint  |           | not null | 
 quantity   | integer |           | not null | 
Indexes:
    "order_items_pkey" PRIMARY KEY, btree (order_id, product_id)
Check constraints:
    "order_items_quantity_check" CHECK (quantity > 0)
Foreign-key constraints:
    "order_items_order_id_fkey" FOREIGN KEY (order_id) REFERENCES orders(id) ON DELETE CASCADE
    "order_items_product_id_fkey" FOREIGN KEY (product_id) REFERENCES products(id)
```

### Разбор

- Повторный адрес `ada@example.com` отклонён ограничением `UNIQUE` (`customers_email_key`); заказ покупателя 99 — внешним ключом: такого покупателя нет.
- Цена `-1` нарушает `CHECK (price >= 0)`, количество `0` — `CHECK (quantity > 0)`, товар без цены — `NOT NULL`. Сообщение называет ограничение и строку, поэтому причина понятна сразу.
- Вторая запись пары `(1, 1)` в `order_items` нарушает составной первичный ключ: один товар в заказе указывается один раз, число штук хранит `quantity`.
- `DELETE FROM products WHERE id = 1` отклонён: на товар ссылается строка заказа. Удаление заказа (`ON DELETE CASCADE`) убрало и его строки: `items_after` равно 0.
- Деньги хранит `numeric`: `0.1 + 0.2` даёт `0.3`, а те же числа в `float8` — `0.30000000000000004`.
- `\d` показывает итоговое описание: типы, `not null`, индекс первичного ключа, `CHECK` и внешние ключи с правилом каскада.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| деньги | `numeric(12,2)` | `float`: ошибки округления |
| момент времени | `timestamptz` | `timestamp` без часового пояса, если важен абсолютный момент |
| уникальность | `UNIQUE` в базе | проверка только в приложении: гонка запросов |
| связь между таблицами | внешний ключ | текстовое поле «по договорённости» |
| список значений у сущности | отдельная таблица | значения через запятую в одном столбце |
| проверка допустимого диапазона | `CHECK` | только валидация в форме |

Сравнение с аналогами: в документных и ключ-значение хранилищах ([OpenSearch](../../../opensearch/overview.ru.md), [Redis](../../../redis/overview.ru.md)) такие правила проверяет приложение, а реляционная база принимает их на себя; цена — менее гибкая схема, которую меняют командами `ALTER TABLE`. Более глубокие вопросы проектирования — в [треке SQL](../../../sql/overview.ru.md).

## Попробуйте сами

1. Выполните `DROP TABLE customers`, пока на неё ссылается `orders`. Что ответит сервер?
2. Добавьте в непустую таблицу `products` столбец `stock int NOT NULL` без значения по умолчанию. Получится ли?
3. Вставьте покупателя `Ada@example.com`, когда есть `ada@example.com`. Сработает ли `UNIQUE`?

<details>
<summary>Ответы</summary>

1. `cannot drop table customers because other objects depend on it` и подсказка про `DROP … CASCADE`, которая удалит и зависимые ограничения (проверено запуском).
2. Нет: `column "stock" of relation "products" contains null values` — у существующих строк нет значения; нужен `DEFAULT 0` или заполнение в несколько шагов.
3. Нет, вставка пройдёт: `UNIQUE` различает регистр, и в таблице будет 2 строки. Для нечувствительной к регистру уникальности нужен индекс по `lower(email)` или тип `citext`.

</details>

## Ошибки новичка

- ❌ Деньги в `float` → ✅ `numeric`.
- ❌ Внешний ключ без `NOT NULL`, когда связь обязательна → ✅ добавить `NOT NULL`.
- ❌ Проверять уникальность только в приложении → ✅ `UNIQUE` в базе: два параллельных запроса пройдут проверку в коде.
- ❌ Список значений через запятую в одном столбце → ✅ отдельная таблица.

## Итоги

- Типы выбирают по смыслу: деньги — `numeric`, момент времени — `timestamptz`, растущие ключи — `bigint`.
- Ограничения (`PRIMARY KEY`, `UNIQUE`, `NOT NULL`, `CHECK`, `REFERENCES`) действуют всегда, а нарушившая команда отклоняется целиком.
- Внешний ключ защищает от ссылок на несуществующие строки и от удаления того, на что ссылаются; `ON DELETE CASCADE` удаляет зависимые строки.
- Каждый факт хранят один раз; связь «многие ко многим» выражает промежуточная таблица.
- `DROP` и `ALTER` меняют данные необратимо: перед ними нужна резервная копия.

**Дальше:** данные теперь разложены по таблицам, и ответы на вопросы магазина лежат сразу в нескольких. Как собирать их запросом, — в [модуле 04](../04-joins-and-subqueries/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)

## Источники

- [PostgreSQL 17: data types](https://www.postgresql.org/docs/17/datatype.html)
- [PostgreSQL 17: constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL 17: modifying tables](https://www.postgresql.org/docs/17/ddl-alter.html)
