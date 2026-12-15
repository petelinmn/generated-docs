---
title: "Проектирование схемы: продвинутая теория"
lang: ru
track: sql
kind: module
doc: advanced
slug: 13-schema-design
part: 3
tags: [schema-design, normalization, denormalization, surrogate-key, many-to-many, soft-delete, temporal-data, jsonb, multi-tenancy, foreign-key]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Проектирование схемы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Суррогатные и естественные ключи

**Естественный ключ** — реальный атрибут (email, ISBN); **суррогатный** — технический (`id`). Естественные ключи меняются (email сменили) и бывают составными; суррогатные стабильны, но не защищают от дублей реальных объектов: рядом с суррогатным ключом нужен `UNIQUE` на естественный атрибут (как `email` у `customers`).

Размеры ключей:

```sql
SELECT pg_column_size(1::int) AS int_bytes, pg_column_size(1::bigint) AS bigint_bytes, pg_column_size(gen_random_uuid()) AS uuid_bytes;
```

```text
 int_bytes | bigint_bytes | uuid_bytes
-----------+--------------+------------
         4 |            8 |         16
(1 row)
```

`int` — 4 байта, `bigint` — 8, `uuid` — 16. Ключ дублируется в каждом индексе и во внешних ключах, поэтому размер важен. `uuid` удобен для генерации вне базы и при слиянии данных; `gen_random_uuid()` даёт случайные значения, из-за чего вставки в индекс по такому ключу размазаны по всему дереву.

## Мягкое удаление

Вместо `DELETE` строка помечается `deleted_at`. Проблема: уникальность email должна действовать только среди **неудалённых**. Частичный уникальный индекс:

```sql
CREATE TABLE accounts (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, email text NOT NULL, deleted_at timestamptz);
CREATE UNIQUE INDEX accounts_email_active ON accounts (email) WHERE deleted_at IS NULL;
INSERT INTO accounts (email) VALUES ('ann@x.com');
```

```sql
INSERT INTO accounts (email) VALUES ('ann@x.com');
```

```text
ERROR:  duplicate key value violates unique constraint "accounts_email_active"
DETAIL:  Key (email)=(ann@x.com) already exists.
```

После пометки удалённой можно завести новую запись с тем же email:

```sql
UPDATE accounts SET deleted_at = now() WHERE email = 'ann@x.com';
INSERT INTO accounts (email) VALUES ('ann@x.com');
SELECT id, email, deleted_at IS NOT NULL AS deleted FROM accounts ORDER BY id;
```

```text
 id |   email   | deleted
----+-----------+---------
  1 | ann@x.com | t
  3 | ann@x.com | f
(2 rows)
```

Платите за это везде: каждый запрос должен учитывать `deleted_at IS NULL` (удобно через представление), а внешние ключи не знают о «мягком» удалении.

## Версии во времени

Цена товара меняется; нужно знать цену на дату. Диапазон `daterange` плюс exclusion-ограничение запрещает пересечения периодов:

```sql
CREATE EXTENSION IF NOT EXISTS btree_gist;
CREATE TABLE price_history (product_id int NOT NULL, price numeric(8,2) NOT NULL, valid daterange NOT NULL, EXCLUDE USING gist (product_id WITH =, valid WITH &&));
INSERT INTO price_history VALUES (1, 1.50, '[2026-01-01,2026-03-01)'), (1, 2.00, '[2026-03-01,)');
```

```sql
INSERT INTO price_history VALUES (1, 1.80, '[2026-02-15,2026-04-01)');
```

```text
ERROR:  conflicting key value violates exclusion constraint "price_history_product_id_valid_excl"
DETAIL:  Key (product_id, valid)=(1, [2026-02-15,2026-04-01)) conflicts with existing key (product_id, valid)=(1, [2026-01-01,2026-03-01)).
```

Запрос «цена на дату» — оператор содержания `@>`:

```sql
SELECT price FROM price_history WHERE product_id = 1 AND valid @> DATE '2026-02-10' ;
```

```text
 price
-------
  1.50
(1 row)
```

## JSON в реляционной схеме

`jsonb` подходит для **разреженных, слабо структурированных** атрибутов (характеристики товаров разных видов). Регулярные, часто фильтруемые данные лучше хранить в обычных столбцах.

```sql
CREATE TABLE items (id int PRIMARY KEY, kind text NOT NULL, attrs jsonb NOT NULL DEFAULT '{}' CHECK (jsonb_typeof(attrs) = 'object'));
INSERT INTO items VALUES (1,'shirt','{"color":"red","size":"M"}'),(2,'shirt','{"color":"blue","size":"L"}'),(3,'book','{"pages":300,"author":"Lem"}');
CREATE INDEX items_attrs_gin ON items USING gin (attrs);
```

```sql
SELECT id, attrs->>'color' AS color, (attrs->>'pages')::int AS pages FROM items ORDER BY id;
```

```text
 id | color | pages
----+-------+-------
  1 | red   |
  2 | blue  |
  3 |       |   300
(3 rows)
```

Поиск по содержимому использует GIN-индекс:

```sql
SELECT id FROM items WHERE attrs @> '{"color":"red"}';
```

```text
 id
----
  1
(1 row)
```

Схему внутри `jsonb` база не контролирует, но `CHECK` может ограничить тип верхнего уровня:

```sql
INSERT INTO items VALUES (4,'x','[1,2]');
```

```text
ERROR:  new row for relation "items" violates check constraint "items_attrs_check"
DETAIL:  Failing row contains (4, x, [1, 2]).
```

Отсутствующий ключ даёт `NULL`, а не ошибку:

```sql
SELECT (attrs->>'pages')::int + 1 AS p FROM items WHERE id = 1;
```

```text
 p
---

(1 row)
```

## Иерархии

**Список смежности** (`parent_id`) — самое простое; обход делает рекурсивный CTE ([модуль 07](../07-subqueries-and-cte/advanced.ru.md)):

```sql
CREATE TABLE categories (id int PRIMARY KEY, parent_id int REFERENCES categories(id), name text NOT NULL);
INSERT INTO categories VALUES (1,NULL,'Electronics'),(2,1,'Phones'),(3,1,'Laptops'),(4,2,'Smartphones'),(5,NULL,'Books');
```

```sql
WITH RECURSIVE t AS (SELECT id, name, name::text AS path FROM categories WHERE parent_id IS NULL UNION ALL SELECT c.id, c.name, t.path || '/' || c.name FROM categories c JOIN t ON c.parent_id = t.id) SELECT id, path FROM t ORDER BY path;
```

```text
 id |              path
----+--------------------------------
  5 | Books
  1 | Electronics
  3 | Electronics/Laptops
  2 | Electronics/Phones
  4 | Electronics/Phones/Smartphones
(5 rows)
```

Расширение `ltree` хранит путь и поддерживает операторы поддерева:

```sql
CREATE EXTENSION IF NOT EXISTS ltree;
SELECT 'Electronics.Phones.Smartphones'::ltree <@ 'Electronics'::ltree AS is_under, nlevel('Electronics.Phones.Smartphones') AS depth, subpath('Electronics.Phones.Smartphones', 1) AS tail;
```

```text
 is_under | depth |        tail
----------+-------+--------------------
 t        |     3 | Phones.Smartphones
(1 row)
```

Другие подходы: материализованный путь (строка пути), вложенные множества, таблица замыканий (все пары предок-потомок). Выбор зависит от того, чего больше — чтений поддеревьев или перемещений узлов.

## Справочники вместо enum

Таблица-справочник с внешним ключом защищает значения и позволяет добавлять новые без изменения схемы:

```sql
CREATE TABLE order_statuses (code text PRIMARY KEY, label text NOT NULL);
INSERT INTO order_statuses VALUES ('new','New'),('paid','Paid');
CREATE TABLE tickets (id int PRIMARY KEY, status text NOT NULL REFERENCES order_statuses(code));
INSERT INTO tickets VALUES (1,'new');
```

```sql
INSERT INTO tickets VALUES (2,'shipped');
```

```text
ERROR:  insert or update on table "tickets" violates foreign key constraint "tickets_status_fkey"
DETAIL:  Key (status)=(shipped) is not present in table "order_statuses".
```

```sql
INSERT INTO order_statuses VALUES ('shipped','Shipped'); INSERT INTO tickets VALUES (2,'shipped'); SELECT * FROM tickets ORDER BY id;
```

```text
 id | status
----+---------
  1 | new
  2 | shipped
(2 rows)
```

Альтернативы: `CHECK (status IN (...))` (изменение требует `ALTER TABLE`) и тип `ENUM` (значения добавляются, но не удаляются и не переименовываются так же просто).

## Изоляция арендаторов

В многопользовательских (multi-tenant) системах строки арендаторов не должны ссылаться друг на друга. Составной внешний ключ включает `tenant_id`:

```sql
CREATE TABLE tenants (id int PRIMARY KEY);
CREATE TABLE projects (tenant_id int NOT NULL REFERENCES tenants(id), id int NOT NULL, name text NOT NULL, PRIMARY KEY (id), UNIQUE (tenant_id, id));
CREATE TABLE tasks (id int PRIMARY KEY, tenant_id int NOT NULL, project_id int NOT NULL, title text NOT NULL, FOREIGN KEY (tenant_id, project_id) REFERENCES projects (tenant_id, id));
INSERT INTO tenants VALUES (1),(2);
INSERT INTO projects VALUES (1,100,'Alpha'),(2,200,'Beta');
INSERT INTO tasks VALUES (1,1,100,'ok');
```

```sql
INSERT INTO tasks VALUES (2, 1, 200, 'cross-tenant');
```

```text
ERROR:  insert or update on table "tasks" violates foreign key constraint "tasks_tenant_id_project_id_fkey"
DETAIL:  Key (tenant_id, project_id)=(1, 200) is not present in table "projects".
```

## Взаимоисключающие столбцы

Если купон — либо процент, либо сумма, это выражается ограничением:

```sql
CREATE TABLE coupons (id int PRIMARY KEY, code text NOT NULL, percent int, amount numeric(8,2), CONSTRAINT one_kind CHECK (num_nonnulls(percent, amount) = 1));
INSERT INTO coupons VALUES (1,'A',10,NULL),(2,'B',NULL,5.00);
```

```sql
INSERT INTO coupons VALUES (3,'C',10,5.00);
```

```text
ERROR:  new row for relation "coupons" violates check constraint "one_kind"
DETAIL:  Failing row contains (3, C, 10, 5.00).
```

## Антипаттерны

| Антипаттерн | Проблема | Лучше |
|---|---|---|
| Список значений в одном столбце (`'a,b,c'`) | нельзя индексировать, нет ссылочной целостности | таблица-связка или массив/`jsonb` осознанно |
| EAV (`entity, attribute, value`) | типы теряются, запросы громоздки | обычные столбцы + `jsonb` для редкого |
| Полиморфные ссылки (`owner_type`, `owner_id`) | нет внешнего ключа | отдельные внешние ключи или таблицы-связки |
| `NULL` вместо «не применимо» повсюду | неясная семантика | отдельные таблицы или ограничения |
| Нет внешних ключей «ради скорости» | сироты в данных | внешние ключи + индексы |
| `float` для денег | ошибки округления | `numeric` |

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Range Types](https://www.postgresql.org/docs/17/rangetypes.html)
- [PostgreSQL: JSON Types](https://www.postgresql.org/docs/17/datatype-json.html)
- [PostgreSQL: ltree](https://www.postgresql.org/docs/17/ltree.html)
- [PostgreSQL: Partial Indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
