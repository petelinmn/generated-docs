---
title: "Реляционная модель: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 01-relational-model
part: 1
tags: [relational-model, primary-key, foreign-key, null, three-valued-logic, normalization, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# Реляционная модель: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** нет · **Время:** ~1,5 ч

## О чём этот модуль

Это первый модуль трека: данные в реляционной базе хранятся в таблицах, и прежде чем писать запросы, нужно понять, как они устроены. К концу модуля читатель умеет:

- описать таблицу с первичным и внешним ключом и ограничениями;
- объяснить, что такое `NULL` и почему сравнение с ним не работает;
- находить клиентов без заказов и считать агрегаты, не теряя строки из-за `NULL`.

Знание других языков программирования не нужно; для запуска примеров потребуется [контейнер PostgreSQL](../../../docker/overview.ru.md).

## Модель: картотека со связями

**Реляционная база данных** — набор таблиц, связанных ключами. Таблица похожа на картотеку: каждая карточка (**строка**, row) описывает один объект, а каждая графа (**столбец**, column) — одно свойство. **Первичный ключ** (primary key) — графа, по которой карточку находят однозначно (`id` клиента). **Внешний ключ** (foreign key) — графа, в которой записан ключ карточки из другой картотеки: `orders.customer_id` указывает на `customers.id`. Так сведения хранятся один раз: адрес клиента лежит в `customers`, а заказ только ссылается на него. **Ограничения** (constraints) — правила, которые база проверяет сама: ключ уникален, поле не пусто, ссылка существует. Особое значение — `NULL`: «неизвестно». Это не ноль и не пустая строка, и логика с ним трёхзначная: истина, ложь, неизвестно.

```mermaid
erDiagram
  customers ||--o{ orders : "customer_id references id"
  customers { int id PK  text name  text email  text city }
  orders { int id PK  int customer_id FK  numeric total  text status  text coupon }
```

## Подготовка

Примеры модуля работают на трёх клиентах и трёх заказах. Скрипт создаёт таблицы и данные (запуск в `psql`, контейнер PostgreSQL — по ссылке выше). Дальнейшие запросы выполняются в этой базе.

```sql
CREATE TABLE customers (id int PRIMARY KEY, name text NOT NULL, email text UNIQUE, city text);
CREATE TABLE orders (id int PRIMARY KEY, customer_id int NOT NULL REFERENCES customers(id),
                     total numeric(10,2) NOT NULL, status text NOT NULL, coupon text);
INSERT INTO customers VALUES (1,'Anna','a@example.com','Riga'), (2,'Boris',NULL,'Tallinn'), (3,'Clara','c@example.com',NULL);
INSERT INTO orders VALUES (10,1,120.00,'paid','SPRING'), (11,1,35.50,'new',NULL), (12,3,80.00,'paid',NULL);
```

## Таблицы, строки, ключи

Таблица описывает один вид сущностей. **Первичный ключ** — столбец (или набор), однозначно определяющий строку. **Внешний ключ** (`REFERENCES`) указывает на ключ другой таблицы. Соединение таблиц по ключу:

```sql
SELECT c.name, o.id AS order_id, o.total FROM customers c JOIN orders o ON o.customer_id = c.id ORDER BY o.id;
```

```text
 name  | order_id | total
-------+----------+--------
 Anna  |       10 | 120.00
 Anna  |       11 |  35.50
 Clara |       12 |  80.00
(3 rows)
```

## Ограничения защищают данные

База сама отвергает нарушения:

```sql
INSERT INTO customers VALUES (1,'Fake','f@example.com','Riga');
```

```text
ERROR:  duplicate key value violates unique constraint "customers_pkey"
DETAIL:  Key (id)=(1) already exists.
```

```sql
INSERT INTO customers (id, name) VALUES (6, NULL);
```

```text
ERROR:  null value in column "name" of relation "customers" violates not-null constraint
DETAIL:  Failing row contains (6, null, null, null).
```

```sql
INSERT INTO orders VALUES (13, 99, 10.00, 'new');
```

```text
ERROR:  insert or update on table "orders" violates foreign key constraint "orders_customer_id_fkey"
DETAIL:  Key (customer_id)=(99) is not present in table "customers".
```

Дубликат ключа, `NULL` в `NOT NULL` и «осиротевшая» ссылка отвергаются. Удаление клиента, на которого ссылаются заказы, тоже запрещено по умолчанию:

```sql
DELETE FROM customers WHERE id = 1;
```

```text
ERROR:  update or delete on table "customers" violates foreign key constraint "orders_customer_id_fkey" on table "orders"
DETAIL:  Key (id)=(1) is still referenced from table "orders".
```

## NULL и трёхзначная логика

`NULL` означает «неизвестно». Любое сравнение с ним даёт `NULL`, а не истину или ложь:

```sql
SELECT NULL = NULL AS eq, NULL IS NULL AS is_null, NULL AND false AS and_false, NULL OR true AS or_true, NOT NULL::boolean AS not_null;
```

```text
 eq | is_null | and_false | or_true | not_null
----+---------+-----------+---------+----------
    | t       | f         | t       |
(1 row)
```

Пустое значение в `eq` — это `NULL`. Проверять нужно `IS NULL`. Операторы `AND`/`OR` следуют таблицам трёхзначной логики: `NULL AND false` — `false`, `NULL OR true` — `true`.

## WHERE и неизвестность

`WHERE` оставляет строки, где условие **истинно**; `NULL` отбрасывается. Клиентка Clara живёт в городе `NULL`, и вот что получается:

```sql
SELECT name, city FROM customers WHERE city <> 'Riga';
```

```text
 name  |  city
-------+---------
 Boris | Tallinn
(1 row)
```

Clara пропала: `NULL <> 'Riga'` — неизвестно. Чтобы учесть `NULL`, используют `IS DISTINCT FROM`:

```sql
SELECT name, city FROM customers WHERE city IS DISTINCT FROM 'Riga';
```

```text
 name  |  city
-------+---------
 Boris | Tallinn
 Clara |
(2 rows)
```

## Уникальность и NULL

`UNIQUE` допускает несколько `NULL`: два неизвестных значения не считаются равными.

```sql
INSERT INTO customers VALUES (4,'Dmitri',NULL,'Riga'), (5,'Elena',NULL,'Riga');
SELECT id, name FROM customers WHERE email IS NULL ORDER BY id;
```

```text
 id |  name
----+--------
  2 | Boris
  4 | Dmitri
  5 | Elena
(3 rows)
```

## Нормализация коротко

Храните каждый факт один раз: не повторяйте адрес клиента в каждой строке заказа, а ссылайтесь на `customers`. Это убирает противоречия при обновлении (подробнее — [проектирование схемы](../13-schema-design/overview.ru.md)).

## Сценарий: магазин и ловушки `NULL`

Магазин хранит клиентов и заказы. У клиента может не быть города или почты, у заказа — купона: значение неизвестно, и в таблице стоит `NULL`. Три запроса показывают, как `NULL` влияет на сравнение, на поиск клиентов без заказов и на агрегаты.

```sql
-- 1. A comparison with NULL is never true
SELECT name FROM customers WHERE city = NULL;
SELECT name FROM customers WHERE city IS NULL;

-- 2. NOT IN and NULL: the trap
SELECT name FROM customers WHERE id NOT IN (SELECT customer_id FROM orders) ORDER BY name;
SELECT name FROM customers WHERE id NOT IN (SELECT 3 UNION ALL SELECT NULL) ORDER BY name;
SELECT name FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id) ORDER BY name;

-- 3. Aggregates skip NULL
SELECT count(*) AS all_orders, count(coupon) AS with_coupon, round(avg(total), 2) AS avg_total FROM orders;
SELECT id, coalesce(coupon, 'none') AS coupon FROM orders ORDER BY id;
```

```text
-- 1. A comparison with NULL is never true
SELECT name FROM customers WHERE city = NULL;
 name 
------
(0 rows)

SELECT name FROM customers WHERE city IS NULL;
 name  
-------
 Clara
(1 row)

-- 2. NOT IN and NULL: the trap
SELECT name FROM customers WHERE id NOT IN (SELECT customer_id FROM orders) ORDER BY name;
  name  
--------
 Boris
 Dmitri
 Elena
(3 rows)

SELECT name FROM customers WHERE id NOT IN (SELECT 3 UNION ALL SELECT NULL) ORDER BY name;
 name 
------
(0 rows)

SELECT name FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id = c.id) ORDER BY name;
  name  
--------
 Boris
 Dmitri
 Elena
(3 rows)

-- 3. Aggregates skip NULL
SELECT count(*) AS all_orders, count(coupon) AS with_coupon, round(avg(total), 2) AS avg_total FROM orders;
 all_orders | with_coupon | avg_total 
------------+-------------+-----------
          3 |           1 |     78.50
(1 row)

SELECT id, coalesce(coupon, 'none') AS coupon FROM orders ORDER BY id;
 id | coupon 
----+--------
 10 | SPRING
 11 | none
 12 | none
(3 rows)
```

### Разбор

- `city = NULL` вернул ноль строк, а `city IS NULL` нашёл Клару: сравнение с `NULL` даёт «неизвестно», а `WHERE` оставляет только «истину».
- `NOT IN (SELECT customer_id FROM orders)` нашёл клиентов без заказов (Бориса, Дмитрия и Елену; двое последних добавлены в разделе «Уникальность и NULL»): в списке нет `NULL`. Если в подзапросе есть `NULL` (второй запрос), результат пуст: `id NOT IN (3, NULL)` для любого `id`, кроме 3, превращается в «неизвестно». Такой запрос молча теряет строки. `NOT EXISTS` не зависит от `NULL` и вернул тех же троих.
- `count(*)` считает строки (3), а `count(coupon)` — только непустые значения (1): агрегаты пропускают `NULL`. Среднее `78.50` посчитано по столбцу `total`, в котором пустых нет.
- `coalesce(coupon, 'none')` подставляет значение вместо `NULL`.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| данные со связями и строгими правилами (заказы, платежи, учёт) | реляционная база | файл или таблица без ключей |
| нужны запросы «найди всё, что…», отчёты, объединения | SQL | перебор в коде приложения |
| данные разной формы, часто меняется структура | документная база ([MongoDB](../../../mongodb/overview.ru.md)) | жёсткая схема |
| кэш, очередь, счётчики с низкой задержкой | [Redis](../../../redis/overview.ru.md) | реляционная таблица |
| пустое значение — тоже информация | `NULL` с осознанным `IS NULL` | `0` или `''` вместо «неизвестно» |

Сравнение с аналогами: Реляционная модель гарантирует целостность связей и ограничения, но требует заранее описанной схемы; документные базы ([MongoDB](../../../mongodb/overview.ru.md)) гибче, но проверку связей берёт на себя приложение. В коде приложения (`null` в [JavaScript](../../../javascript/overview.ru.md), `None` в [Python](../../../python/overview.ru.md)) `null == null` истинно, а в SQL `NULL = NULL` неизвестно; это источник ошибок при переходе между языками.

## Попробуйте сами

1. Что вернёт `SELECT name FROM customers WHERE city <> 'Riga'` для клиентов Anna (Riga), Boris (Tallinn), Clara (`NULL`)?
2. Почему в сценарии `NOT IN` с подзапросом, содержащим `NULL`, дал пустой результат?
3. Чем `count(coupon)` отличается от `count(*)`?

<details>
<summary>Ответы</summary>

1. Одну строку, Boris: у Clara `NULL <> 'Riga'` неизвестно, и строка отбрасывается (раздел «`WHERE` и неизвестное»). Включить её можно через `city IS DISTINCT FROM 'Riga'`.
2. `id NOT IN (3, NULL)` раскрывается в `id <> 3 AND id <> NULL`; второе условие всегда неизвестно, поэтому результат не бывает истинным. `NOT EXISTS` свободен от этой ловушки.
3. `count(*)` считает строки, `count(coupon)` — строки, где `coupon` не `NULL`. В сценарии 3 и 1.

</details>

## Итоги

- Таблица описывает один вид объектов; строка — объект, столбец — свойство.
- Первичный ключ идентифицирует строку, внешний ключ ссылается на строку другой таблицы.
- Ограничения (`PRIMARY KEY`, `UNIQUE`, `NOT NULL`, `REFERENCES`) база проверяет сама.
- `NULL` означает «неизвестно»: сравнивают через `IS NULL` и `IS DISTINCT FROM`, а не через `=`.
- `NOT IN` с `NULL` в списке теряет строки; безопаснее `NOT EXISTS`. Агрегаты пропускают `NULL`.

**Дальше:** таблицы и ключи описаны, осталось научиться выбирать из них нужное. Как написать запрос, отфильтровать и отсортировать строки — в [модуле 02](../02-select/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Comparison Functions and Operators](https://www.postgresql.org/docs/17/functions-comparison.html)
- [PostgreSQL: Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [E. F. Codd, A Relational Model of Data for Large Shared Data Banks (1970)](https://dl.acm.org/doi/10.1145/362384.362685)
