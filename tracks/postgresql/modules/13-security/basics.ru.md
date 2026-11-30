---
title: "Безопасность: базовая теория"
lang: ru
track: postgresql
kind: module
doc: basics
slug: 13-security
part: 3
tags: [security,roles,privileges,row-level-security,tls,sql-injection]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы](../01-postgresql-basics/basics.ru.md), [DDL](../03-data-modeling-ddl/basics.ru.md) · **Время:** ~2 ч

## Зачем это нужно

Если приложение подключается суперпользователем, любая ошибка или SQL-инъекция даёт доступ ко всему. Принцип наименьших привилегий: каждая роль получает ровно то, что ей нужно.

Защита состоит из слоёв: кто может подключиться (`pg_hba.conf`), кто он (аутентификация), что ему можно (привилегии), какие строки он видит (RLS), зашифрован ли канал (TLS).

## Роли

В PostgreSQL и пользователи, и группы — роли (role). Роль с `LOGIN` может подключаться; групповая обычно `NOLOGIN`. Пароли в примерах — только для стенда. Выполняйте под суперпользователем.

```sql
CREATE DATABASE app;
\c app
CREATE ROLE app_read NOLOGIN;
CREATE ROLE alice LOGIN PASSWORD 'alice-pass';
GRANT app_read TO alice;

CREATE SCHEMA shop;
CREATE TABLE shop.orders (id int PRIMARY KEY, tenant text NOT NULL, total numeric NOT NULL);
INSERT INTO shop.orders VALUES (1, 'acme', 10), (2, 'globex', 20);
```

## Привилегии по уровням

Чтобы прочитать таблицу, нужны права и на схему, и на таблицу. `SET ROLE` позволяет проверить это, не переподключаясь:

```sql
SET ROLE alice;
SELECT * FROM shop.orders;
RESET ROLE;

GRANT USAGE ON SCHEMA shop TO app_read;
SET ROLE alice;
SELECT * FROM shop.orders;
RESET ROLE;

GRANT SELECT ON ALL TABLES IN SCHEMA shop TO app_read;
SET ROLE alice;
SELECT count(*) FROM shop.orders;
DELETE FROM shop.orders;
RESET ROLE;
```

```text
ERROR:  permission denied for schema shop
ERROR:  permission denied for table orders
 count
-------
     2
ERROR:  permission denied for table orders
```

## Будущие таблицы

`ALL TABLES` действует только на существующие. Для новых задайте привилегии по умолчанию:

```sql
CREATE TABLE shop.later (id int);
SET ROLE alice; SELECT * FROM shop.later; RESET ROLE;

ALTER DEFAULT PRIVILEGES IN SCHEMA shop GRANT SELECT ON TABLES TO app_read;
CREATE TABLE shop.later2 (id int);
SET ROLE alice; SELECT count(*) FROM shop.later2; RESET ROLE;
```

```text
ERROR:  permission denied for table later
 count
-------
     0
```

`ALTER DEFAULT PRIVILEGES` действует на объекты, которые создаст **та роль, что выполнила команду** (или указанная в `FOR ROLE`).

С версии 15 у `PUBLIC` нет права `CREATE` в схеме `public`.

## SQL-инъекции

Никогда не склеивайте SQL из пользовательского ввода: передавайте значения параметрами. Так делают все драйверы, например [psycopg](../../overview.ru.md#библиотеки-и-инструменты).

## Ошибки новичка

- ❌ Приложение под `postgres` → ✅ отдельная роль без лишних прав.
- ❌ Права напрямую пользователям → ✅ групповые роли.
- ❌ Пароль в коде или репозитории → ✅ переменные окружения, хранилище секретов.

## Связанные материалы

- [Идентификация и безопасность: system design](../../../system-design/modules/15-security-architecture/overview.ru.md)
- [DDL](../03-data-modeling-ddl/overview.ru.md)

## Источники

- [Database Roles](https://www.postgresql.org/docs/17/user-manag.html)
- [Privileges](https://www.postgresql.org/docs/17/ddl-priv.html)
