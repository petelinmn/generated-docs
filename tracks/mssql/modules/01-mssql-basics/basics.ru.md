---
title: "Основы SQL Server: базовая теория"
lang: ru
track: mssql
kind: module
doc: basics
slug: 01-mssql-basics
part: 1
tags: [mssql,sql-server,sqlcmd,schema,batch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-11-30
---

# Основы SQL Server: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** Docker, командная строка · **Время:** ~2 ч

## Зачем это нужно

SQL Server хранит данные в таблицах, проверяет их ограничениями и выполняет запросы на языке T-SQL — диалекте SQL от Microsoft.

## Как всё устроено

| Уровень | Что это |
|---|---|
| экземпляр (instance) | запущенный сервер |
| база данных | изолированный набор объектов со своим журналом |
| схема (schema) | пространство имён внутри базы, по умолчанию `dbo` |
| объект | таблица, представление, процедура |

Служебные базы: `master`, `model` (шаблон новых баз), `msdb`, `tempdb`.

## Запуск и подключение

Контейнер и команда подключения — в [окружении трека](../../overview.ru.md#окружение). Создайте базу `shop` и переключитесь на неё:

```sql
CREATE DATABASE shop;
GO
USE shop;
GO
SELECT DB_NAME() AS db, SUSER_SNAME() AS login_name, USER_NAME() AS user_name, SCHEMA_NAME() AS default_schema;
```

```text
db    login_name  user_name  default_schema
shop  sa          dbo        dbo
```

`GO` — не команда T-SQL, а разделитель **пакетов** (batch), который понимает клиент (`sqlcmd`, SSMS). Пакет уходит на сервер целиком.

## Схема и таблица

```sql
CREATE SCHEMA app;
GO
CREATE TABLE app.users (
    id int IDENTITY(1,1) PRIMARY KEY,
    name nvarchar(100) NOT NULL,
    created_at datetime2(0) NOT NULL DEFAULT SYSUTCDATETIME()
);
INSERT INTO app.users (name) VALUES (N'Ada'), (N'Linus');
SELECT id, name FROM app.users ORDER BY id;
```

```text
id  name
1   Ada
2   Linus
```

- `IDENTITY(1,1)` — автономер: начало и шаг.
- `nvarchar` хранит Unicode; строковые литералы для него пишут с `N'...'`.
- Имя таблицы указывайте со схемой: `app.users`.

Без схемы таблица не найдётся, потому что ваша схема по умолчанию — `dbo`:

```sql
SELECT * FROM users;
```

```text
Msg 208, Level 16, State 1
Invalid object name 'users'.
```

## Полезное в sqlcmd

| Ключ или команда | Назначение |
|---|---|
| `-S`, `-U`, `-P`, `-d` | сервер, логин, пароль, база |
| `-i file.sql`, `-Q "..."` | выполнить файл или запрос и выйти |
| `-b` | ненулевой код возврата при ошибке |
| `-I` | `SET QUOTED_IDENTIFIER ON` |
| `-C` | доверять сертификату сервера |
| `-W` | убрать выравнивающие пробелы |
| `QUIT` | выйти из интерактивного режима |

## Ошибки новичка

- ❌ Писать `'текст'` в `nvarchar` без `N` → ✅ `N'текст'`: иначе символы вне кодовой страницы станут `?`.
- ❌ Считать `GO` частью SQL в коде приложения → ✅ драйвер его не понимает.
- ❌ Работать в `master` → ✅ своя база и `USE`.

## Связанные материалы

- [PostgreSQL: основы](../../../postgresql/modules/01-postgresql-basics/overview.ru.md)
- [EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)

## Источники

- [sqlcmd utility](https://learn.microsoft.com/sql/tools/sqlcmd/sqlcmd-utility?view=sql-server-ver16)
- [CREATE SCHEMA](https://learn.microsoft.com/sql/t-sql/statements/create-schema-transact-sql?view=sql-server-ver16)
