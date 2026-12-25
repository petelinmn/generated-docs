---
title: "DDL и ограничения: базовая теория"
lang: ru
track: sql
kind: module
doc: basics
slug: 06-ddl-and-constraints
part: 1
tags: [ddl, constraints, primary-key, foreign-key, check, data-types, alter-table, identity]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-24
---

# DDL и ограничения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Реляционная модель](../01-relational-model/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 05](../05-data-modification/basics.ru.md) данные менялись в готовых таблицах. Теперь разберём, как таблицы создаются и как ограничения защищают данные, пока приложение с ними не работает. К концу модуля читатель умеет:

- описывать таблицу через `CREATE TABLE` с типами и значениями по умолчанию;
- выбирать тип: `numeric` для денег, `timestamptz` для моментов времени, `text` для строк;
- задавать `PRIMARY KEY`, `UNIQUE`, `NOT NULL`, `CHECK`, `FOREIGN KEY` и действия при удалении;
- менять структуру живой таблицы через `ALTER TABLE`.

## Модель: правила дома

**DDL** (Data Definition Language) — команды, которые описывают структуру: таблицы, типы, ограничения. Таблица — шаблон карточки: для каждой графы указан тип (что можно записать), значение по умолчанию и правила. Ограничения — правила внутреннего распорядка: их проверяет сама база при любой записи, из любого приложения, скрипта или ручной команды, поэтому они надёжнее проверок в коде. Внешний ключ дополнительно решает судьбу связанных строк при удалении: `RESTRICT` запрещает, `CASCADE` удаляет подчинённые, `SET NULL` обнуляет ссылку.

```mermaid
flowchart TD
  C["shop_customers: PK, UNIQUE email"] -->|"FK, ON DELETE RESTRICT"| O["shop_orders: CHECK status, CHECK total > 0"]
  O -->|"FK, ON DELETE CASCADE"| L["shop_order_lines: PK (order_id, line_no), CHECK qty > 0"]
```

## CREATE TABLE

```sql
CREATE TABLE authors (id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY, name text NOT NULL, email text);
CREATE TABLE books (
  id int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  author_id int NOT NULL REFERENCES authors(id) ON DELETE CASCADE,
  isbn char(13) UNIQUE,
  title text NOT NULL,
  pages int CHECK (pages > 0),
  price numeric(8,2) NOT NULL DEFAULT 0 CHECK (price >= 0),
  status text NOT NULL DEFAULT 'draft' CHECK (status IN ('draft','published')),
  created_at timestamptz NOT NULL DEFAULT now()
);
```

Что здесь есть: первичный ключ (`PRIMARY KEY`), identity-столбец, внешний ключ (`REFERENCES`), уникальность (`UNIQUE`), `NOT NULL`, значения по умолчанию (`DEFAULT`) и проверки (`CHECK`). Итоговая структура:

```sql
\d books
```

```text
                                      Table "m06.books"
   Column   |           Type           | Collation | Nullable |           Default
------------+--------------------------+-----------+----------+------------------------------
 id         | integer                  |           | not null | generated always as identity
 author_id  | integer                  |           | not null |
 isbn       | character(13)            |           |          |
 title      | text                     |           | not null |
 pages      | integer                  |           |          |
 price      | numeric(8,2)             |           | not null | 0
 status     | text                     |           | not null | 'draft'::text
 created_at | timestamp with time zone |           | not null | now()
Indexes:
    "books_pkey" PRIMARY KEY, btree (id)
    "books_isbn_key" UNIQUE CONSTRAINT, btree (isbn)
Check constraints:
    "books_pages_check" CHECK (pages > 0)
    "books_price_check" CHECK (price >= 0::numeric)
    "books_status_check" CHECK (status = ANY (ARRAY['draft'::text, 'published'::text]))
Foreign-key constraints:
    "books_author_id_fkey" FOREIGN KEY (author_id) REFERENCES authors(id) ON DELETE CASCADE
```

PostgreSQL сам дал имена ограничениям (`books_pkey`, `books_pages_check`, ...). Явные имена удобнее: `CONSTRAINT books_pages_positive CHECK (pages > 0)`.

## Типы данных

| Нужно | Тип | Замечание |
|---|---|---|
| целое | `smallint`, `integer`, `bigint` | 2, 4, 8 байт |
| деньги, точные дроби | `numeric(p,s)` | точный, без ошибок округления |
| приближённые дроби | `real`, `double precision` | быстрые, но неточные |
| строка | `text`, `varchar(n)`, `char(n)` | в PostgreSQL `text` не медленнее `varchar` |
| дата и время | `date`, `timestamp`, `timestamptz` | для моментов времени — `timestamptz` |
| логический | `boolean` | `true`, `false`, `NULL` |
| уникальный идентификатор | `uuid` | |
| структура | `jsonb`, `array`, `enum` | |

Числа с плавающей точкой неточны, `numeric` — точный:

```sql
SELECT 0.1::float8+0.2::float8 AS f8, 0.1::numeric+0.2::numeric AS n, (0.1::float8+0.2::float8)=0.3 AS eq_f, (0.1::numeric+0.2::numeric)=0.3 AS eq_n;
```

```text
         f8          |  n  | eq_f | eq_n
---------------------+-----+------+------
 0.30000000000000004 | 0.3 | f    | t
(1 row)
```

Переполнение целого — ошибка, а не тихое обрезание; `bigint` вмещает больше:

```sql
SELECT 2147483647::int + 1;
```

```text
ERROR:  integer out of range
```

```sql
SELECT 2147483647::bigint + 1 AS ok;
```

```text
     ok
------------
 2147483648
(1 row)
```

`numeric(5,2)` хранит максимум три цифры до запятой:

```sql
SELECT 12345.678::numeric(5,2);
```

```text
ERROR:  numeric field overflow
DETAIL:  A field with precision 5, scale 2 must round to an absolute value less than 10^3.
```

Явное приведение к `varchar(n)` усекает строку. Длина считается в символах, не в байтах:

```sql
SELECT 'abc'::varchar(2);
```

```text
 varchar
---------
 ab
(1 row)
```

```sql
SELECT length('héllo') AS chars, octet_length('héllo') AS bytes, 'abc'::char(5) || '|' AS padded, 'abc'::varchar(5) || '|' AS varying;
```

```text
 chars | bytes | padded | varying
-------+-------+--------+---------
     5 |     6 | abc|   | abc|
(1 row)
```

`timestamptz` приводит момент к UTC при хранении и показывает в часовом поясе сессии (здесь `+04`), а `timestamp` хранит «как есть» без зоны:

```sql
SELECT '2026-03-01 10:00+02'::timestamptz AS tz, '2026-03-01 10:00'::timestamp AS plain;
```

```text
           tz           |        plain
------------------------+---------------------
 2026-03-01 12:00:00+04 | 2026-03-01 10:00:00
(1 row)
```

## Ограничения

**NOT NULL** запрещает пустое значение. **PRIMARY KEY** = `UNIQUE` + `NOT NULL`:

```sql
CREATE TABLE pk (id int PRIMARY KEY); INSERT INTO pk VALUES (NULL);
```

```text
ERROR:  null value in column "id" of relation "pk" violates not-null constraint
DETAIL:  Failing row contains (null).
```

**UNIQUE** разрешает несколько `NULL` (они не равны друг другу), если не указать `NULLS NOT DISTINCT`:

```sql
CREATE TABLE u (a int, b int, UNIQUE (a,b)); INSERT INTO u VALUES (1,NULL),(1,NULL); SELECT count(*) FROM u;
```

```text
 count
-------
     2
(1 row)
```

```sql
CREATE TABLE u2 (a int, b int, UNIQUE NULLS NOT DISTINCT (a,b)); INSERT INTO u2 VALUES (1,NULL),(1,NULL);
```

```text
ERROR:  duplicate key value violates unique constraint "u2_a_b_key"
DETAIL:  Key (a, b)=(1, null) already exists.
```

**CHECK** отвергает строку, если условие ложно. Если условие даёт `NULL`, строка проходит:

```sql
CREATE TABLE ch (a int, b int, CHECK (a < b)); INSERT INTO ch VALUES (NULL, 1), (1, NULL); SELECT count(*) FROM ch;
```

```text
 count
-------
     2
(1 row)
```

Нарушения на таблице `books`:

```sql
INSERT INTO authors (name) VALUES ('Lem'), ('Strugatsky') RETURNING id;
```

```text
 id
----
  1
  2
(2 rows)
```

```sql
INSERT INTO books (author_id, title, pages) VALUES (1,'Solaris',204);
```

```sql
INSERT INTO books (author_id, title, pages) VALUES (1,'Bad',0);
```

```text
ERROR:  new row for relation "books" violates check constraint "books_pages_check"
DETAIL:  Failing row contains (2, 1, null, Bad, 0, 0.00, draft, 2026-12-15 18:47:47.256309+04).
```

```sql
INSERT INTO books (author_id, title, status) VALUES (1,'Bad2','archived');
```

```text
ERROR:  new row for relation "books" violates check constraint "books_status_check"
DETAIL:  Failing row contains (3, 1, null, Bad2, null, 0.00, archived, 2026-12-15 18:47:47.294246+04).
```

```sql
INSERT INTO books (author_id, title, isbn) VALUES (2,'A','1234567890123'),(2,'B','1234567890123');
```

```text
ERROR:  duplicate key value violates unique constraint "books_isbn_key"
DETAIL:  Key (isbn)=(1234567890123) already exists.
```

Корректная строка осталась, остальные отвергнуты:

```sql
SELECT id, title, status, price, pages FROM books;
```

```text
 id |  title  | status | price | pages
----+---------+--------+-------+-------
  1 | Solaris | draft  |  0.00 |   204
(1 row)
```

## Внешние ключи

Внешний ключ запрещает ссылку на несуществующую строку:

```sql
CREATE TABLE p2 (id int PRIMARY KEY); CREATE TABLE c2 (id int, p int REFERENCES p2); INSERT INTO c2 VALUES (1,5);
```

```text
ERROR:  insert or update on table "c2" violates foreign key constraint "c2_p_fkey"
DETAIL:  Key (p)=(5) is not present in table "p2".
```

И удаление строки, на которую ссылаются:

```sql
INSERT INTO p2 VALUES (1); INSERT INTO c2 VALUES (1,1); DELETE FROM p2;
```

```text
ERROR:  update or delete on table "p2" violates foreign key constraint "c2_p_fkey" on table "c2"
DETAIL:  Key (id)=(1) is still referenced from table "c2".
```

Это поведение по умолчанию (`NO ACTION`). Другие варианты: `ON DELETE CASCADE` удаляет зависимые строки, `ON DELETE SET NULL` обнуляет ссылку. В `books` задан `CASCADE`:

```sql
DELETE FROM authors WHERE id = 1;
```

```sql
SELECT count(*) FROM books;
```

```text
 count
-------
     0
(1 row)
```

Каскад удалил книги автора 1 вместе с автором. Вариант `SET NULL`:

```sql
CREATE TABLE p (id int PRIMARY KEY); CREATE TABLE c (id int, p int REFERENCES p ON DELETE SET NULL); INSERT INTO p VALUES (1); INSERT INTO c VALUES (1,1); DELETE FROM p; SELECT * FROM c;
```

```text
 id | p
----+---
  1 |
(1 row)
```

## DEFAULT

`DEFAULT` подставляется, только если столбец не указан. Явный `NULL` его не активирует:

```sql
CREATE TABLE d (id int, t timestamptz DEFAULT now(), n int DEFAULT 5); INSERT INTO d (id) VALUES (1); INSERT INTO d (id, n) VALUES (2, NULL); SELECT id, n, t IS NOT NULL AS has_t FROM d;
```

```text
 id | n | has_t
----+---+-------
  1 | 5 | t
  2 |   | t
(2 rows)
```

## ALTER TABLE и DROP

```sql
ALTER TABLE books ADD COLUMN lang text NOT NULL DEFAULT 'en';
```

Добавление `CHECK` проверяет и новые, и существующие строки:

```sql
ALTER TABLE books ADD CONSTRAINT books_title_len CHECK (length(title) <= 10);
```

```sql
INSERT INTO books (author_id, title) VALUES (2,'A very long title');
```

```text
ERROR:  new row for relation "books" violates check constraint "books_title_len"
DETAIL:  Failing row contains (6, 2, null, A very long title, null, 0.00, draft, 2026-12-15 18:47:48.66631+04, en).
```

Столбец `NOT NULL` без значения по умолчанию нельзя добавить в непустую таблицу:

```sql
CREATE TABLE t1 (a int); INSERT INTO t1 VALUES (1); ALTER TABLE t1 ADD COLUMN b int NOT NULL;
```

```text
ERROR:  column "b" of relation "t1" contains null values
```

Переименование и удаление столбцов:

```sql
ALTER TABLE books DROP COLUMN lang;
ALTER TABLE books RENAME COLUMN title TO name;
```

`DROP TABLE` отказывается удалять таблицу, на которую ссылаются:

```sql
DROP TABLE authors;
```

```text
ERROR:  cannot drop table authors because other objects depend on it
DETAIL:  constraint books_author_id_fkey on table books depends on table authors
HINT:  Use DROP ... CASCADE to drop the dependent objects too.
```

`IF EXISTS` делает команду безопасной для повторного запуска:

```sql
DROP TABLE IF EXISTS nothere;
```

```text
NOTICE:  table "nothere" does not exist, skipping
```

## Сценарий: схема заказов с именованными ограничениями

Три таблицы описывают клиентов, заказы и строки заказа. У каждого правила есть имя, поэтому сообщение об ошибке сразу показывает, что нарушено. В конце структура живой таблицы меняется через `ALTER TABLE`.

```sql
-- The orders schema with named constraints
CREATE TABLE shop_customers (
  id    int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  email text NOT NULL,
  CONSTRAINT shop_customers_email_key UNIQUE (email)
);
CREATE TABLE shop_orders (
  id          int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  customer_id int NOT NULL REFERENCES shop_customers(id) ON DELETE RESTRICT,
  status      text NOT NULL DEFAULT 'new',
  total       numeric(10,2) NOT NULL,
  created_at  timestamptz NOT NULL DEFAULT now(),
  CONSTRAINT shop_orders_status_valid CHECK (status IN ('new', 'paid', 'shipped')),
  CONSTRAINT shop_orders_total_positive CHECK (total > 0)
);
CREATE TABLE shop_order_lines (
  order_id int NOT NULL REFERENCES shop_orders(id) ON DELETE CASCADE,
  line_no  int NOT NULL,
  qty      int NOT NULL CHECK (qty > 0),
  PRIMARY KEY (order_id, line_no)
);

INSERT INTO shop_customers (email) VALUES ('anna@example.com');
INSERT INTO shop_orders (customer_id, total) VALUES (1, 120.00);
INSERT INTO shop_order_lines VALUES (1, 1, 2), (1, 2, 1);

-- 1. Each rule rejects its own violation
INSERT INTO shop_customers (email) VALUES ('anna@example.com');
INSERT INTO shop_orders (customer_id, total, status) VALUES (1, 10, 'lost');
INSERT INTO shop_orders (customer_id, total) VALUES (1, 0);
INSERT INTO shop_orders (customer_id, total) VALUES (99, 10);

-- 2. Foreign-key actions: RESTRICT on the customer, CASCADE on the lines
DELETE FROM shop_customers WHERE id = 1;
DELETE FROM shop_orders WHERE id = 1;
SELECT count(*) AS lines_left FROM shop_order_lines;

-- 3. A change of the structure of a live table
ALTER TABLE shop_customers ADD COLUMN vip boolean NOT NULL DEFAULT false;
SELECT id, email, vip FROM shop_customers;
```

```text
-- The orders schema with named constraints
CREATE TABLE shop_customers (
  id    int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  email text NOT NULL,
  CONSTRAINT shop_customers_email_key UNIQUE (email)
);
CREATE TABLE
CREATE TABLE shop_orders (
  id          int GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  customer_id int NOT NULL REFERENCES shop_customers(id) ON DELETE RESTRICT,
  status      text NOT NULL DEFAULT 'new',
  total       numeric(10,2) NOT NULL,
  created_at  timestamptz NOT NULL DEFAULT now(),
  CONSTRAINT shop_orders_status_valid CHECK (status IN ('new', 'paid', 'shipped')),
  CONSTRAINT shop_orders_total_positive CHECK (total > 0)
);
CREATE TABLE
CREATE TABLE shop_order_lines (
  order_id int NOT NULL REFERENCES shop_orders(id) ON DELETE CASCADE,
  line_no  int NOT NULL,
  qty      int NOT NULL CHECK (qty > 0),
  PRIMARY KEY (order_id, line_no)
);
CREATE TABLE
INSERT INTO shop_customers (email) VALUES ('anna@example.com');
INSERT 0 1
INSERT INTO shop_orders (customer_id, total) VALUES (1, 120.00);
INSERT 0 1
INSERT INTO shop_order_lines VALUES (1, 1, 2), (1, 2, 1);
INSERT 0 2
-- 1. Each rule rejects its own violation
INSERT INTO shop_customers (email) VALUES ('anna@example.com');
ERROR:  duplicate key value violates unique constraint "shop_customers_email_key"
DETAIL:  Key (email)=(anna@example.com) already exists.
INSERT INTO shop_orders (customer_id, total, status) VALUES (1, 10, 'lost');
ERROR:  new row for relation "shop_orders" violates check constraint "shop_orders_status_valid"
DETAIL:  Failing row contains (2, 1, lost, 10.00, 2026-12-25 11:19:30.314802+00).
INSERT INTO shop_orders (customer_id, total) VALUES (1, 0);
ERROR:  new row for relation "shop_orders" violates check constraint "shop_orders_total_positive"
DETAIL:  Failing row contains (3, 1, new, 0.00, 2026-12-25 11:19:30.31523+00).
INSERT INTO shop_orders (customer_id, total) VALUES (99, 10);
ERROR:  insert or update on table "shop_orders" violates foreign key constraint "shop_orders_customer_id_fkey"
DETAIL:  Key (customer_id)=(99) is not present in table "shop_customers".
-- 2. Foreign-key actions: RESTRICT on the customer, CASCADE on the lines
DELETE FROM shop_customers WHERE id = 1;
ERROR:  update or delete on table "shop_customers" violates foreign key constraint "shop_orders_customer_id_fkey" on table "shop_orders"
DETAIL:  Key (id)=(1) is still referenced from table "shop_orders".
DELETE FROM shop_orders WHERE id = 1;
DELETE 1
SELECT count(*) AS lines_left FROM shop_order_lines;
 lines_left 
------------
          0
(1 row)

-- 3. A change of the structure of a live table
ALTER TABLE shop_customers ADD COLUMN vip boolean NOT NULL DEFAULT false;
ALTER TABLE
SELECT id, email, vip FROM shop_customers;
 id |      email       | vip 
----+------------------+-----
  1 | anna@example.com | f
(1 row)
```

### Разбор

- Запрос 1: каждое нарушение даёт ошибку со своим именем: `shop_customers_email_key` (повтор почты), `shop_orders_status_valid` (недопустимый статус), `shop_orders_total_positive` (сумма 0) и `shop_orders_customer_id_fkey` (клиента 99 нет). Именованные ограничения читаются в журнале без догадок.
- Запрос 2: `ON DELETE RESTRICT` не позволил удалить клиента, у которого есть заказы. Заказ удалился, а вместе с ним по `ON DELETE CASCADE` исчезли обе строки (`lines_left` = 0).
- Запрос 3: `ADD COLUMN ... NOT NULL DEFAULT false` добавил столбец в таблицу с данными: существующая строка получила значение по умолчанию, поэтому ограничение `NOT NULL` не нарушено.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| деньги и точные дроби | `numeric(p, s)` | `float`: ошибки округления |
| момент времени | `timestamptz` | `timestamp` без зоны, строка |
| допустимые значения из короткого списка | `CHECK (status IN (...))` или `enum` | произвольный текст |
| связь между таблицами | `FOREIGN KEY` | проверка только в приложении |
| удаление родителя вместе с подчинёнными | `ON DELETE CASCADE` | ручное удаление в нескольких запросах |
| запретить удалять родителя с детьми | `ON DELETE RESTRICT` (по умолчанию `NO ACTION`) | `CASCADE` для важных данных |
| менять схему часто и непредсказуемо | документная база или `jsonb` | десятки необязательных столбцов |

Сравнение с аналогами: Ограничения в базе проверяются всегда, а проверки в приложении ([EF Core](../../../entity-framework-core/overview.ru.md), [Python](../../../python/overview.ru.md)) можно обойти другим клиентом или ошибкой; поэтому правила дублируют в обоих местах, а в базе оставляют основные. Типы различаются между СУБД: `timestamptz` и `text` специфичны для PostgreSQL ([диалекты](../15-dialects/basics.ru.md)). Хорошая схема — предмет [модуля о проектировании](../13-schema-design/basics.ru.md).

## Попробуйте сами

1. Что произойдёт, если в сценарии удалить клиента с id 1 после удаления его заказа?
2. Почему для денег выбирают `numeric`, а не `float8`?
3. Чем `PRIMARY KEY` отличается от `UNIQUE`?

<details>
<summary>Ответы</summary>

1. Удаление пройдёт: ссылающихся заказов нет, и `RESTRICT` ничего не блокирует.
2. `float8` двоично приближённый: `0.1 + 0.2 = 0.30000000000000004`, и сравнение с `0.3` ложно; `numeric` хранит десятичные дроби точно (раздел «Типы данных»).
3. `PRIMARY KEY` = `UNIQUE` + `NOT NULL`, и он один на таблицу; `UNIQUE` допускает `NULL` (несколько) и может быть многократным.

</details>

## Итоги

- `CREATE TABLE` задаёт столбцы, типы, значения по умолчанию и ограничения.
- Деньги хранят в `numeric`, моменты времени — в `timestamptz`; переполнение целого — ошибка.
- `PRIMARY KEY`, `UNIQUE`, `NOT NULL`, `CHECK`, `FOREIGN KEY` защищают данные независимо от приложения; ограничениям дают имена.
- Действие внешнего ключа при удалении выбирают явно: `RESTRICT`, `CASCADE`, `SET NULL`.
- `ALTER TABLE` меняет живую таблицу: новый `NOT NULL`-столбец требует значения по умолчанию.

**Дальше:** схема готова, но запросы часто нужно строить из результатов других запросов. Подзапросы и общие табличные выражения — в [модуле 07](../07-subqueries-and-cte/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL: Data Types](https://www.postgresql.org/docs/17/datatype.html)
- [PostgreSQL: ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
