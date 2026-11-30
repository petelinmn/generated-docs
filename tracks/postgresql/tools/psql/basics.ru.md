---
title: "psql: базовая теория"
lang: ru
track: postgresql
kind: library
doc: basics
slug: psql
part: 1
tags: [psql,cli,scripting]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# psql: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы](../../modules/01-postgresql-basics/basics.ru.md) · **Время:** ~1 ч

`psql` — консольный клиент PostgreSQL: интерактивная работа и выполнение скриптов.

## Подключение и первые команды

Внутри контейнера задайте `export PGUSER=postgres PGDATABASE=lab`, создайте базу `createdb -U postgres lab` и таблицу:

```bash
psql -c "create table items(id int primary key, name text); insert into items values (1,'pen'),(2,'ink')"
psql -c "select * from items order by id"
```

```text
 id | name
----+------
  1 | pen
  2 | ink
(2 rows)
```

## Мета-команды

Команды с обратной косой чертой выполняет сам `psql`, а не сервер:

| Команда | Что делает |
|---|---|
| `\l`, `\c db` | базы, подключиться |
| `\dt`, `\d table` | таблицы, описание |
| `\x` | вертикальный вывод |
| `\timing` | время выполнения |
| `\conninfo` | куда подключены |
| `\?`, `\h SELECT` | помощь по psql и по SQL |
| `\q` | выход |

## Ошибки новичка

- ❌ Забыть `;` и ждать результата → ✅ приглашение `-#` означает незаконченную команду.
- ❌ Писать `\d` в приложении → ✅ это только `psql`.

## Связанные материалы

- [Основы PostgreSQL](../../modules/01-postgresql-basics/overview.ru.md)

## Источники

- [psql](https://www.postgresql.org/docs/17/app-psql.html)
