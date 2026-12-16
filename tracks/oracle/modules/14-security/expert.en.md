---
title: "Security: expert theory"
lang: en
track: oracle
kind: module
doc: expert
slug: 14-security
part: 3
tags: [oracle, security, privilege, role, vpd, audit, encryption, least-privilege, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Security: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Audit

The users and the table from the examples above:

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
CONNECT / AS SYSDBA
ALTER SESSION SET CONTAINER = FREEPDB1;
CREATE AUDIT POLICY orders_delete_audit ACTIONS DELETE ON app_owner.orders;
AUDIT POLICY orders_delete_audit;
GRANT DELETE ON app_owner.orders TO app_anna;
CONNECT app_anna/<password>@//localhost:1521/FREEPDB1
DELETE FROM app_owner.orders WHERE id = 1;
ROLLBACK;
CONNECT / AS SYSDBA
ALTER SESSION SET CONTAINER = FREEPDB1;
SELECT dbusername, action_name, object_name, return_code
FROM unified_audit_trail
WHERE unified_audit_policies LIKE '%ORDERS_DELETE_AUDIT%' AND event_timestamp > SYSTIMESTAMP - INTERVAL '1' MINUTE;
```

```text
Session altered.

Audit policy created.

Audit succeeded.

Grant succeeded.

1 row deleted.

Rollback complete.

Session altered.

DBUSERNAME   ACTION_NAME  OBJECT_NAME    RETURN_CODE
------------ ------------ -------------- -----------
APP_ANNA     DELETE       ORDERS                   0
```

The policy writes to `UNIFIED_AUDIT_TRAIL` even a rolled back action. `RETURN_CODE = 0` is success; failed attempts are seen with an error code.

## Encryption and hashes

```sql
SELECT SUBSTR(STANDARD_HASH('secret', 'SHA256'), 1, 32) AS sha256_start FROM dual;
SELECT name, value FROM v$parameter WHERE name IN ('tablespace_encryption', 'wallet_root');
```

```text
SHA256_START
--------------------------------
2BB80D537B1DA3E38BD30361AA855686

NAME                                          VALUE
--------------------------------------------- --------------------
tablespace_encryption                         MANUAL_ENABLE
wallet_root
```

TDE encrypts tablespaces and columns; the key lives in a wallet or an external store. With an empty `wallet_root` TDE is not configured. Store passwords of application users not with `STANDARD_HASH` but with a slow salted function in the application.

> ⚠️ Verify: TDE and a wallet were not set up here (it needs an instance restart), the behaviour is described from the documentation. TDE is part of the Advanced Security option in Enterprise Edition.

## Definer's and invoker's rights

Procedures run with the owner's rights by default, and roles are not in effect in them. `AUTHID CURRENT_USER` runs with the caller's rights. An injection in a definer's rights procedure gives the attacker those rights.

## Also

Profiles limit failed logins and password age; Database Vault separates the administrator from the data; Data Redaction masks values in results; network encryption is switched on in `sqlnet.ora` or with TCPS.

## Reference

| Kind of privilege | Example |
|---|---|
| system | `CREATE TABLE`, `CREATE SESSION` |
| object | `SELECT ON owner.table` |
| on a schema | `SELECT ANY TABLE ON SCHEMA s` |
| through a role | `GRANT role TO user` |

| Task | Means |
|---|---|
| only some rows | VPD, a view |
| only some columns | a view, column privileges for `UPDATE` |
| hide values in output | Data Redaction |
| who did what | Unified Auditing |
| protect files | TDE |
| protect from a DBA | Database Vault |

| View | What it shows |
|---|---|
| `DBA_SYS_PRIVS`, `DBA_TAB_PRIVS`, `DBA_ROLE_PRIVS` | granted privileges |
| `SESSION_PRIVS`, `SESSION_ROLES` | in effect in the session |
| `DBA_POLICIES` | VPD policies |
| `UNIFIED_AUDIT_TRAIL` | audit records |

## Gotchas

### Gotcha 1. VPD does not apply to `SYS`

`SYS` and users with `EXEMPT ACCESS POLICY` see everything.

### Gotcha 2. Roles in procedures

A privilege through a role does not work inside a definer's rights procedure: a direct `GRANT` is needed.

### Gotcha 3. TDE does not protect from queries

A user with `SELECT` reads decrypted data.

## Code review checklist

- [ ] The application is neither the owner nor a `DBA`
- [ ] Privileges are gathered in roles, nothing extra
- [ ] Nothing is granted to `PUBLIC` without need
- [ ] Passwords are not in code or the repository
- [ ] Sensitive actions are audited
- [ ] Dynamic SQL is checked for injection

## Code review example 1: an application with the `DBA` role

A bad deployment script:

```sql
CREATE USER app_web IDENTIFIED BY <password>;
GRANT DBA TO app_web;
SELECT COUNT(*) AS system_privileges FROM dba_sys_privs WHERE grantee = 'DBA';
SELECT grantee, granted_role FROM dba_role_privs WHERE grantee = 'APP_WEB';
```

```text
User created.

Grant succeeded.

SYSTEM_PRIVILEGES
-----------------
              287

GRANTEE      GRANTED_ROLE
------------ --------------
APP_WEB      DBA
```

Reviewer remarks: one leak of the web application password gives away the whole database: hundreds of system privileges to read one table.

The fix:

```sql
REVOKE DBA FROM app_web;
GRANT CREATE SESSION, app_read_role TO app_web;
SELECT grantee, granted_role FROM dba_role_privs WHERE grantee = 'APP_WEB';
DROP USER app_web CASCADE;
```

```text
Revoke succeeded.

Grant succeeded.

GRANTEE      GRANTED_ROLE
------------ --------------
APP_WEB      APP_READ_ROLE

User dropped.
```

## Interview questions

**1. What is least privilege?**

<details><summary>Answer</summary>

Only what the task needs.

</details>

**2. A role against a direct privilege?**

<details><summary>Answer</summary>

A role groups; it does not work in definer's rights procedures.

</details>

**3. What is VPD?**

<details><summary>Answer</summary>

A policy adding a condition to queries.

</details>

**4. What is Unified Auditing?**

<details><summary>Answer</summary>

One trail of actions driven by policies.

</details>

**5. Trick: does TDE encrypt data for the application?**

<details><summary>Answer</summary>

No, it receives it in the clear.

</details>

**6. Why are definer procedures dangerous?**

<details><summary>Answer</summary>

An injection gives the owner's rights.

</details>

**7. Why an owner without a password?**

<details><summary>Answer</summary>

Nobody can log in as it and abuse it.

</details>

**8. What does `ON SCHEMA` give?**

<details><summary>Answer</summary>

Rights on schema objects, future ones included.

</details>

**9. Who bypasses VPD?**

<details><summary>Answer</summary>

`SYS` and `EXEMPT ACCESS POLICY`.

</details>

**10. Where does an application get its password?**

<details><summary>Answer</summary>

From a secret store or a wallet, not from code.

</details>

## Cheat sheet

```text
owner: NO AUTHENTICATION
app user: CREATE SESSION + role
row filter: DBMS_RLS (VPD)
CREATE AUDIT POLICY ...; AUDIT POLICY ...;
TDE protects files, not queries
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Database Security Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/dbseg/index.html)
- [PL/SQL Packages: DBMS_RLS](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_RLS.html)
- [Transparent Data Encryption Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/dbtde/index.html)
