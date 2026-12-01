---
title: "Безопасность: базовая теория"
lang: ru
track: mssql
kind: module
doc: basics
slug: 13-security
part: 3
tags: [mssql,security,roles,row-level-security,encryption,data-masking]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы](../01-mssql-basics/basics.ru.md) · **Время:** ~2 ч

## Логины и пользователи

**Логин** — вход на сервер. **Пользователь** — принципал внутри базы, обычно связанный с логином. Права удобно давать **ролям**.

> Пароли в примерах — только для одноразового стенда.

```sql
CREATE LOGIN app_login WITH PASSWORD = 'Learn_App_Passw0rd!';
CREATE USER app_user FOR LOGIN app_login;
GO
CREATE SCHEMA sales;
GO
CREATE TABLE sales.orders (id int, tenant nvarchar(20), card char(16));
INSERT sales.orders VALUES (1, N'acme', '4111111111111111'), (2, N'globex', '5500000000000004');

CREATE ROLE reader;
GRANT SELECT ON SCHEMA::sales TO reader;
ALTER ROLE reader ADD MEMBER app_user;
```

Проверить права можно, выполнив запрос от имени пользователя:

```sql
EXECUTE AS USER = 'app_user';
SELECT COUNT(*) FROM sales.orders;                 -- 2
BEGIN TRY DELETE FROM sales.orders; END TRY
BEGIN CATCH SELECT ERROR_NUMBER(); END CATCH       -- 229: permission denied
REVERT;
```

## Ошибки новичка

- ❌ Приложение под `sa`.
- ❌ `db_owner` «чтобы работало».
- ❌ Пароль в репозитории.

## Источники

- [Principals](https://learn.microsoft.com/sql/relational-databases/security/authentication-access/principals-database-engine?view=sql-server-ver16)
- [GRANT](https://learn.microsoft.com/sql/t-sql/statements/grant-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [Аутентификация и безопасность](../../../csharp/recipes/jwt-auth/overview.ru.md)
