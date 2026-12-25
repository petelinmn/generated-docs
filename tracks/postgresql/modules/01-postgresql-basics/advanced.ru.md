---
title: "Основы PostgreSQL: продвинутая теория"
lang: ru
track: postgresql
kind: module
doc: advanced
slug: 01-postgresql-basics
part: 1
tags: [search-path, identifiers, ddl-transactions, information-schema, pg-catalog]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Основы PostgreSQL: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Идентификаторы и регистр

Имя без кавычек приводится к нижнему регистру, имя в двойных кавычках сохраняется буквально.

```sql
CREATE TABLE public."Mixed" ("Id" int);
SELECT * FROM public.Mixed;
-- ERROR:  relation "public.mixed" does not exist
SELECT * FROM public."Mixed";   -- работает
```

Имена длиннее 63 байт (`max_identifier_length`) обрезаются с сообщением `NOTICE`, а не с ошибкой. Практическое правило: `snake_case` без кавычек. Строки пишутся в одинарных кавычках, идентификаторы — в двойных.

## search_path

`search_path` задаёт, где искать неуточнённые имена и где создавать новые объекты (в первой существующей схеме списка). `"$user"` означает схему с именем текущей роли, если она есть.

```sql
SET search_path TO app, public;                      -- до конца сеанса
BEGIN; SET LOCAL search_path TO app; COMMIT;         -- до конца транзакции
ALTER ROLE postgres IN DATABASE learn SET search_path TO app, public;  -- для новых сеансов
ALTER ROLE postgres IN DATABASE learn RESET search_path;               -- отменить
```

Начиная с PostgreSQL 15 обычные роли по умолчанию не имеют права `CREATE` в схеме `public`, но подключаться к новой базе `PUBLIC` может.

## Identity и последовательности

За identity-столбцом стоит последовательность (sequence). Явное значение для `GENERATED ALWAYS` отвергается:

```sql
INSERT INTO app.users (id, name) VALUES (100, 'X');
-- ERROR:  cannot insert a non-DEFAULT value into column "id"
-- HINT:  Use OVERRIDING SYSTEM VALUE to override.
INSERT INTO app.users (id, name) OVERRIDING SYSTEM VALUE VALUES (100, 'X');
```

Выданные номера не возвращаются при откате, поэтому в последовательности бывают пропуски:

```sql
BEGIN; INSERT INTO app.users(name) VALUES ('gone') RETURNING id;   -- 3
ROLLBACK;
INSERT INTO app.users(name) VALUES ('after') RETURNING id;         -- 4
```

## Транзакции

Без `BEGIN` каждый оператор — отдельная транзакция (autocommit). Большая часть DDL в PostgreSQL транзакционна:

```sql
BEGIN;
CREATE TABLE app.audit_log (id int);
ROLLBACK;
SELECT to_regclass('app.audit_log') IS NULL AS gone;   -- t
```

Исключения есть: например, `CREATE DATABASE` внутри блока транзакции даёт `ERROR:  CREATE DATABASE cannot run inside a transaction block`.

После ошибки транзакция переходит в состояние «прервана»: все следующие команды отвергаются до конца блока, а `COMMIT` выполняет откат. Частично продолжить позволяет точка сохранения:

```sql
BEGIN;
SAVEPOINT s;
SELECT 1/0;            -- ERROR:  division by zero
ROLLBACK TO s;
SELECT 1 AS ok;        -- 1
COMMIT;
```

## Зависимости объектов

```sql
DROP SCHEMA app;
-- ERROR:  cannot drop schema app because other objects depend on it
-- DETAIL:  table users depends on schema app
```

`DROP ... CASCADE` удалит всё зависящее. Перед ним выполните команду без `CASCADE` и прочитайте список, а лучше — внутри транзакции, которую можно откатить.

## Метаданные

```sql
SELECT table_schema, table_name FROM information_schema.tables WHERE table_schema = 'app';
-- app | users
SELECT relname, relkind FROM pg_class WHERE relnamespace = 'app'::regnamespace ORDER BY 1;
-- users r | users_id_seq S | users_pkey i
```

`information_schema` — переносимые представления из стандарта SQL; `pg_catalog` — полные сведения именно PostgreSQL (`r` — таблица, `S` — последовательность, `i` — индекс). Видно, что одна команда `CREATE TABLE` создала три объекта.

## psql в скриптах

По умолчанию `psql` после ошибки продолжает выполнять файл и завершается с кодом `0`. Скрипт из двух строк:

```sql
SELECT 1/0;
SELECT 2 AS still_running;
```

```text
$ psql -X -f bad.sql
psql:/tmp/bad.sql:1: ERROR:  division by zero
 still_running
---------------
             2
(1 row)
$ echo $?
0
$ psql -X -v ON_ERROR_STOP=1 -f bad.sql
psql:/tmp/bad.sql:1: ERROR:  division by zero
$ echo $?
3
```

Код `3` означает ошибку в скрипте при включённом `ON_ERROR_STOP`, и CI или миграция на нём остановятся. Флаг `-1` (`--single-transaction`) оборачивает весь файл в одну транзакцию: если вторая команда упала, созданная первой таблица тоже не останется. `-X` отключает личный `~/.psqlrc`, чтобы скрипт вёл себя одинаково у всех.

| Задача | Как |
|---|---|
| вывод для другой программы | `-At` — без выравнивания и заголовков; `-F,` задаёт разделитель |
| передать значение | `-v name=...` и `:'name'` в тексте: `psql` сам экранирует кавычки |
| выполнить сгенерированные команды | `\gexec` — каждая ячейка результата выполняется как SQL |
| файл на стороне клиента | `\copy` читает и пишет на машине клиента, `COPY` — на сервере |
| готов ли сервер | `pg_isready`: код `0` — принимает соединения, `2` — не отвечает |

`:'name'` подставляет значение строковым литералом и работает в тексте из файла или stdin, но не в `-c`:

```text
$ echo "SELECT :'name' AS name;" | psql -X -v name="O'Brien"
  name
---------
 O'Brien
(1 row)
```

`\gexec` полезен, когда одну команду нужно повторить для каждого объекта:

```sql
SELECT format('ANALYZE %I.%I', schemaname, tablename) FROM pg_tables WHERE schemaname='s' ORDER BY 1 \gexec
-- ANALYZE
-- ANALYZE
```

`%I` в `format` экранирует идентификатор, поэтому таблица с именем в кавычках не сломает команду.

## Лучшие практики

- Отдельная база или схема и отдельная роль для приложения; не работать под `postgres`.
- В миграциях указывать схему явно.
- Связанные DDL-изменения объединять в транзакцию.
- Не использовать имена в кавычках без причины.

## Частые ошибки

- ❌ Рассчитывать на номера без пропусков → ✅ identity даёт уникальность, не непрерывность.
- ❌ Игнорировать первую ошибку в скрипте → ✅ запускать `psql -v ON_ERROR_STOP=1 -f file.sql`.
- ❌ Менять `search_path` и забыть про это в пуле соединений → ✅ `SET LOCAL` или настройка роли.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [06 · Транзакции](../06-transactions/overview.ru.md)

## Источники

- [PostgreSQL 17: schemas](https://www.postgresql.org/docs/17/ddl-schemas.html)
- [PostgreSQL 17: lexical structure](https://www.postgresql.org/docs/17/sql-syntax-lexical.html)
- [PostgreSQL 17: identity columns](https://www.postgresql.org/docs/17/ddl-identity-columns.html)
- [PostgreSQL 17: transactions](https://www.postgresql.org/docs/17/tutorial-transactions.html)
- [PostgreSQL 17: psql](https://www.postgresql.org/docs/17/app-psql.html)
- [PostgreSQL 17: pg_isready](https://www.postgresql.org/docs/17/app-pg-isready.html)
