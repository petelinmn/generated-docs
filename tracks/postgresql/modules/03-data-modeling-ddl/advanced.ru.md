---
title: "Проектирование схемы и DDL: продвинутая теория"
lang: ru
track: postgresql
kind: module
doc: advanced
slug: 03-data-modeling-ddl
part: 1
tags: [normalization, enum, generated-column, migrations, on-delete]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Проектирование схемы и DDL: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md) и её таблицы.

## Нормализация

| Форма | Требование | Нарушение |
|---|---|---|
| 1NF | в ячейке одно значение | `phones = '1,2,3'` |
| 2NF | неключевой столбец зависит от всего составного ключа | название товара в `order_items` |
| 3NF | нет зависимости через неключевой столбец | email клиента в `orders` |

Денормализуют осознанно. Цена на момент заказа в `order_items` — не дубликат, а отдельный исторический факт.

## Действия внешнего ключа

| `ON DELETE` / `ON UPDATE` | Что происходит с дочерними строками |
|---|---|
| `NO ACTION` (по умолчанию) | ошибка; проверку можно отложить |
| `RESTRICT` | ошибка сразу |
| `CASCADE` | удаляются или обновляются |
| `SET NULL` | ссылка становится `NULL` |
| `SET DEFAULT` | ссылка получает значение по умолчанию |

```sql
DELETE FROM customers WHERE id = 1;
-- ERROR:  update or delete on table "customers" violates foreign key constraint "orders_customer_id_fkey" on table "orders"
DELETE FROM orders WHERE id = 1;          -- позиции удалятся каскадом
SELECT count(*) FROM order_items;         -- 0
```

## Индексы не создаются для внешних ключей

`PRIMARY KEY` и `UNIQUE` создают индекс сами, `REFERENCES` — нет. После создания четырёх таблиц у `orders` есть только `orders_pkey`, без индекса на `customer_id`. Без него соединения и удаление родителя могут читать всю дочернюю таблицу.

```sql
CREATE INDEX ON orders (customer_id);
```

## Генерируемые столбцы

```sql
CREATE TABLE invoices (
    net   numeric(12,2) NOT NULL,
    tax   numeric(12,2) NOT NULL,
    total numeric(12,2) GENERATED ALWAYS AS (net + tax) STORED);
INSERT INTO invoices (net, tax) VALUES (10, 2) RETURNING *;   -- 10.00 | 2.00 | 12.00
INSERT INTO invoices VALUES (1, 1, 5);
-- ERROR:  cannot insert a non-DEFAULT value into column "total"
```

В PostgreSQL 17 поддерживается только `STORED`: слово `VIRTUAL` даёт синтаксическую ошибку. Выражение может ссылаться лишь на столбцы той же строки и неизменяемые (immutable) функции.

## Enum, домен или таблица-справочник

```sql
CREATE TYPE status AS ENUM ('new','paid');
ALTER TYPE status ADD VALUE 'canceled' AFTER 'paid';
ALTER TYPE status RENAME VALUE 'new' TO 'created';
ALTER TYPE status DROP VALUE 'paid';
-- ERROR:  dropping an enum value is not implemented

CREATE DOMAIN email_address AS text CHECK (VALUE LIKE '%@%');
```

| Вариант | Когда |
|---|---|
| enum | набор почти не меняется |
| `CHECK (col IN (...))` | простой список в одной таблице |
| таблица-справочник | значения добавляют и удаляют, есть атрибуты |
| domain | одно правило для многих столбцов |

## Безопасные миграции

`ALTER TABLE` берёт блокировку, часто самую строгую (`ACCESS EXCLUSIVE`), и пока ждёт её, за ней выстраиваются остальные запросы. Поэтому в миграциях задают `SET lock_timeout = '2s'`.

Порядок «расширить, перенести, сузить»: добавить новое, научить приложение писать в обе формы, перенести данные порциями, переключить чтение, удалить старое отдельным релизом.

Ограничение на большой таблице добавляют в два шага:

```sql
ALTER TABLE products ADD CONSTRAINT price_max CHECK (price < 1000000) NOT VALID;
ALTER TABLE products VALIDATE CONSTRAINT price_max;
```

Первый шаг не проверяет старые строки и быстр; второй проверяет их под более слабой блокировкой.

## Уникальность только среди живых строк

При мягком удалении (soft delete) строка не удаляется, а помечается датой в `deleted_at`. Обычный `UNIQUE (email)` тогда не даст зарегистрироваться повторно. **Частичный уникальный индекс** проверяет только строки, подходящие под `WHERE`, а индекс по выражению заодно делает сравнение нечувствительным к регистру:

```sql
CREATE UNIQUE INDEX users_email_live ON users (lower(email)) WHERE deleted_at IS NULL;

INSERT INTO users (email) VALUES ('ada@example.com');
INSERT INTO users (email) VALUES ('ADA@example.com');
-- ERROR:  duplicate key value violates unique constraint "users_email_live"
-- DETAIL:  Key (lower(email))=(ada@example.com) already exists.
UPDATE users SET deleted_at = now();
INSERT INTO users (email) VALUES ('ADA@example.com');   -- INSERT 0 1
```

Ограничением таблицы (`UNIQUE` в `CREATE TABLE`) такое правило записать нельзя, только индексом. На такой индекс не может ссылаться внешний ключ.

## Индекс без остановки записи

Обычный `CREATE INDEX` блокирует запись в таблицу, пока строится. `CREATE INDEX CONCURRENTLY` записи не мешает, но работает дольше, не выполняется внутри транзакции и при неудаче оставляет за собой недействительный индекс:

```sql
CREATE UNIQUE INDEX CONCURRENTLY t_id ON t (id);   -- id has duplicates
-- ERROR:  could not create unique index "t_id"
-- DETAIL:  Key (id)=(1) is duplicated.
SELECT indexrelid::regclass, indisvalid FROM pg_index WHERE indrelid = 't'::regclass;
-- t_id | f
DROP INDEX t_id;
```

Такой индекс не используется запросами, но продолжает обновляться при записи, поэтому его удаляют и строят заново. Миграция, повторённая с `IF NOT EXISTS`, увидит существующее имя и пропустит построение.

## Частые ошибки

- ❌ `CASCADE` везде → ✅ только там, где дочерние строки не имеют смысла без родителя.
- ❌ Нет индекса на внешнем ключе → ✅ создать, если по нему соединяют или удаляют родителя.
- ❌ `DROP ... CASCADE`, чтобы «убрать ошибку» → ✅ прочитать список зависимостей.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [05 · Индексы](../05-indexes/overview.ru.md)

## Источники

- [PostgreSQL 17: constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL 17: generated columns](https://www.postgresql.org/docs/17/ddl-generated-columns.html)
- [PostgreSQL 17: enumerated types](https://www.postgresql.org/docs/17/datatype-enum.html)
- [PostgreSQL 17: ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [PostgreSQL 17: partial indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
- [PostgreSQL 17: CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
