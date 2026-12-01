---
title: "Безопасность: продвинутая теория"
lang: ru
track: mssql
kind: module
doc: advanced
slug: 13-security
part: 3
tags: [mssql,security,roles,row-level-security,encryption,data-masking]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## GRANT, DENY, REVOKE

`GRANT` разрешает, `DENY` запрещает и перевешивает разрешения из ролей, `REVOKE` убирает прежний `GRANT` или `DENY`.

```sql
DENY SELECT ON sales.orders (card) TO app_user;
EXECUTE AS USER = 'app_user';
BEGIN TRY SELECT card FROM sales.orders; END TRY
BEGIN CATCH SELECT ERROR_NUMBER(); END CATCH       -- 230: column denied
SELECT COUNT(id) FROM sales.orders;                -- 2
REVERT;
```

## Цепочка владения

Если процедура и таблица принадлежат одному владельцу, права на таблицу при вызове не проверяются: достаточно `EXECUTE`. Это способ дать узкое действие без прав на таблицу.

```sql
CREATE PROCEDURE sales.purge AS DELETE FROM sales.orders WHERE id = 999;
GO
GRANT EXECUTE ON sales.purge TO app_user;
EXECUTE AS USER = 'app_user';
EXEC sales.purge;      -- works although app_user has no DELETE
REVERT;
```

## Безопасность на уровне строк

Row-Level Security: предикат-функция и политика.

```sql
CREATE SCHEMA sec;
GO
CREATE FUNCTION sec.tenant_filter(@tenant nvarchar(20)) RETURNS TABLE WITH SCHEMABINDING AS
RETURN SELECT 1 AS ok WHERE @tenant = CAST(SESSION_CONTEXT(N'tenant') AS nvarchar(20));
GO
CREATE SECURITY POLICY sec.orders_policy
    ADD FILTER PREDICATE sec.tenant_filter(tenant) ON sales.orders,
    ADD BLOCK PREDICATE sec.tenant_filter(tenant) ON sales.orders AFTER INSERT
    WITH (STATE = ON);
GO
SELECT COUNT(*) FROM sales.orders;           -- 0, even for sa: no context is set
EXEC sp_set_session_context N'tenant', N'acme';
SELECT id, tenant FROM sales.orders;         -- 1, acme
BEGIN TRY INSERT sales.orders VALUES (3, N'globex', 'x'); END TRY
BEGIN CATCH SELECT ERROR_NUMBER(); END CATCH -- 33504: blocked
```

`FILTER` скрывает строки при чтении, изменении и удалении, `BLOCK` запрещает запись неподходящих. Значение контекста задаёт приложение: оно должно быть доверенным и сбрасываться вместе с соединением из пула.

## Источники

- [Row-level security](https://learn.microsoft.com/sql/relational-databases/security/row-level-security?view=sql-server-ver16)
- [Ownership chaining](https://learn.microsoft.com/sql/relational-databases/security/authentication-access/ownership-and-user-schema-separation?view=sql-server-ver16)
- [DENY](https://learn.microsoft.com/sql/t-sql/statements/deny-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [Процедуры](../07-programmability/overview.ru.md)
