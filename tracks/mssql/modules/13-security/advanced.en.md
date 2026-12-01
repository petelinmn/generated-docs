---
title: "Security: advanced"
lang: en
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

# Security: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## GRANT, DENY, REVOKE

`GRANT` allows, `DENY` forbids and outweighs permissions from roles, `REVOKE` removes an earlier `GRANT` or `DENY`.

```sql
DENY SELECT ON sales.orders (card) TO app_user;
EXECUTE AS USER = 'app_user';
BEGIN TRY SELECT card FROM sales.orders; END TRY
BEGIN CATCH SELECT ERROR_NUMBER(); END CATCH       -- 230: column denied
SELECT COUNT(id) FROM sales.orders;                -- 2
REVERT;
```

## Ownership chaining

When a procedure and a table have the same owner, table permissions are not checked on the call: `EXECUTE` is enough. This grants a narrow action without table rights.

```sql
CREATE PROCEDURE sales.purge AS DELETE FROM sales.orders WHERE id = 999;
GO
GRANT EXECUTE ON sales.purge TO app_user;
EXECUTE AS USER = 'app_user';
EXEC sales.purge;      -- works although app_user has no DELETE
REVERT;
```

## Row-level security

A predicate function and a policy.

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

`FILTER` hides rows from reads, updates and deletes; `BLOCK` forbids writing unsuitable ones. The application sets the context value: it must be trusted and reset with a pooled connection.

## Sources

- [Row-level security](https://learn.microsoft.com/sql/relational-databases/security/row-level-security?view=sql-server-ver16)
- [Ownership chaining](https://learn.microsoft.com/sql/relational-databases/security/authentication-access/ownership-and-user-schema-separation?view=sql-server-ver16)
- [DENY](https://learn.microsoft.com/sql/t-sql/statements/deny-transact-sql?view=sql-server-ver16)

## Related materials

- [Procedures](../07-programmability/overview.en.md)
