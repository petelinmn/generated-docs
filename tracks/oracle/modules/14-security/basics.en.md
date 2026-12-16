---
title: "Security: basics"
lang: en
track: oracle
kind: module
doc: basics
slug: 14-security
part: 3
tags: [oracle, security, privilege, role, vpd, audit, encryption, least-privilege, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Security: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Oracle architecture](../01-architecture/basics.en.md) · **Time:** ~4 h

The module is about users, privileges, row-level access and audit. The commands run in SQL\*Plus as `SYSDBA` in the study PDB `FREEPDB1`; replace `<password>` with your own. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## The owner and the application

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

```text
User created.

Table created.

1 row created.

1 row created.

1 row created.

Commit complete.

Role created.

Grant succeeded.

User created.

Grant succeeded.
```

`app_owner` owns the table and cannot log in (`NO AUTHENTICATION`). `app_reader` got the right to log in and a role.

## The privileges work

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

## Who can do what

```sql
CONNECT / AS SYSDBA
ALTER SESSION SET CONTAINER = FREEPDB1;
SELECT grantee, granted_role FROM dba_role_privs WHERE grantee = 'APP_READER';
SELECT role, table_name, privilege FROM role_tab_privs WHERE role = 'APP_READ_ROLE';
```

```text
Session altered.

GRANTEE      GRANTED_ROLE
------------ --------------
APP_READER   APP_READ_ROLE

ROLE             TABLE_NAME     PRIVILEGE
---------------- -------------- ----------------------
APP_READ_ROLE    ORDERS         SELECT
```

## What to remember

- Least privilege
- The application is not the owner
- Privileges through roles
- VPD filters rows in the database
- Audit survives a rollback
- TDE protects files

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Database Security Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/dbseg/index.html)
- [PL/SQL Packages: DBMS_RLS](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_RLS.html)
- [Transparent Data Encryption Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/dbtde/index.html)
