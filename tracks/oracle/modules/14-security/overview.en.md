---
title: "Security"
lang: en
track: oracle
kind: module
doc: overview
slug: 14-security
part: 3
levels: [1, 2, 3, 4]
tags: [oracle, security, privilege, role, vpd, audit, encryption, least-privilege, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The base is least privilege: an application connects as a separate user that does not own the tables, and rights are gathered in roles. For access to part of the rows there is **VPD**: the database adds a condition to the query itself. **Unified Auditing** records who did what, and **TDE** encrypts files on disk: it protects from a stolen disk, not from a user with privileges.

## Key ideas

- Least privilege
- The application is not the owner
- Privileges through roles
- VPD filters rows in the database
- Audit survives a rollback
- TDE protects files

## Minimal example

```sql
CREATE USER app_owner NO AUTHENTICATION DEFAULT TABLESPACE users QUOTA 50M ON users;
CREATE TABLE app_owner.orders (id NUMBER PRIMARY KEY, manager VARCHAR2(30), total NUMBER);
INSERT INTO app_owner.orders VALUES (1, 'APP_ANNA', 100);
INSERT INTO app_owner.orders VALUES (2, 'APP_ANNA', 250);
INSERT INTO app_owner.orders VALUES (3, 'BORIS', 900);
COMMIT;
CREATE ROLE app_read_role;
GRANT SELECT ON app_owner.orders TO app_read_role;
CREATE USER app_reader IDENTIFIED BY <password>;
GRANT CREATE SESSION, app_read_role TO app_reader;
```

```sql
CONNECT app_reader/<password>@//localhost:1521/FREEPDB1
SELECT COUNT(*) AS visible FROM app_owner.orders;
UPDATE app_owner.orders SET total = 0;
SELECT role FROM session_roles;
```

```text
   VISIBLE
----------
         3

UPDATE app_owner.orders SET total = 0
                 *
ERROR at line 1:
ORA-41900: missing UPDATE privilege on "APP_OWNER"."ORDERS"
Help: https://docs.oracle.com/error-help/db/ora-41900/

ROLE
----------------
APP_READ_ROLE
```

## When you need this

- **Needed:** always.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | owner, application, roles |
| [2. Advanced](advanced.en.md) | procedures, schema privileges, VPD |
| [3. Expert](expert.en.md) | audit, encryption, code privileges |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Previous module: RAC](../13-rac-and-availability/overview.en.md)
- [Next module: multitenant and upgrades](../15-multitenant-and-upgrades/overview.en.md)
- [PL/SQL: dynamic SQL and injection](../../../plsql/modules/10-dynamic-sql/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [PostgreSQL: security](../../../postgresql/modules/13-security/overview.en.md)
- [Track glossary](../../glossary.en.md)
