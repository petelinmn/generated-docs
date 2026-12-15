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
updated: 2026-12-15
---

# DDL и ограничения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Реляционная модель](../01-relational-model/basics.ru.md) · **Время:** ~2 ч

PostgreSQL 17.5, вывод скопирован из запуска. **DDL** (Data Definition Language) описывает структуру: таблицы, типы, ограничения. Ограничения — это правила, которые база проверяет сама, независимо от приложения.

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
DETAIL:  Failing row contains (2, 1, null, Bad, 0, 0.00, draft, 2026-12-15 18:36:18.892323+04).
```

```sql
INSERT INTO books (author_id, title, status) VALUES (1,'Bad2','archived');
```

```text
ERROR:  new row for relation "books" violates check constraint "books_status_check"
DETAIL:  Failing row contains (3, 1, null, Bad2, null, 0.00, archived, 2026-12-15 18:36:18.930952+04).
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
DETAIL:  Failing row contains (6, 2, null, A very long title, null, 0.00, draft, 2026-12-15 18:36:19.967512+04, en).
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

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL: Data Types](https://www.postgresql.org/docs/17/datatype.html)
- [PostgreSQL: ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
