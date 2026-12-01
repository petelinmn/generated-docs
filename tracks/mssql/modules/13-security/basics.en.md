---
title: "Security: basics"
lang: en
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

# Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](../01-mssql-basics/basics.en.md) · **Time:** ~2 h

## Logins and users

A **login** is access to the server. A **user** is a principal inside a database, usually mapped to a login. Grant permissions to **roles**.

> Passwords in the examples are for a throwaway test bed only.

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

Check permissions by running a query as the user:

```sql
EXECUTE AS USER = 'app_user';
SELECT COUNT(*) FROM sales.orders;                 -- 2
BEGIN TRY DELETE FROM sales.orders; END TRY
BEGIN CATCH SELECT ERROR_NUMBER(); END CATCH       -- 229: permission denied
REVERT;
```

## Beginner mistakes

- ❌ An application running as `sa`.
- ❌ `db_owner` "so that it works".
- ❌ A password in the repository.

## Sources

- [Principals](https://learn.microsoft.com/sql/relational-databases/security/authentication-access/principals-database-engine?view=sql-server-ver16)
- [GRANT](https://learn.microsoft.com/sql/t-sql/statements/grant-transact-sql?view=sql-server-ver16)

## Related materials

- [Authentication](../../../csharp/recipes/jwt-auth/overview.en.md)
