---
title: "Exercises: security"
lang: en
track: oracle
kind: module
doc: exercises
slug: 14-security
part: 3
tags: [oracle, security, privilege, role, vpd, audit, encryption, least-privilege, code-review]
status: draft
updated: 2026-12-16
---

# Exercises: security

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A reader

Create a user that only reads a table through a role.

<details><summary>Hint</summary>

`CREATE ROLE`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. Own rows

Show a manager only their orders.

<details><summary>Hint</summary>

`DBMS_RLS.ADD_POLICY`.

</details>

<details><summary>Solution</summary>

```sql
CONNECT / AS SYSDBA
ALTER SESSION SET CONTAINER = FREEPDB1;
CREATE OR REPLACE FUNCTION app_owner.own_rows(p_schema VARCHAR2, p_object VARCHAR2) RETURN VARCHAR2 IS
BEGIN
  RETURN 'manager = SYS_CONTEXT(''USERENV'', ''SESSION_USER'')';
END;
/
BEGIN
  DBMS_RLS.ADD_POLICY(
    object_schema => 'APP_OWNER', object_name => 'ORDERS', policy_name => 'ORDERS_BY_MANAGER',
    function_schema => 'APP_OWNER', policy_function => 'OWN_ROWS',
    statement_types => 'SELECT, UPDATE, DELETE');
END;
/
CONNECT app_anna/<password>@//localhost:1521/FREEPDB1
SELECT id, manager, total FROM app_owner.orders ORDER BY id;
CONNECT app_reader/<password>@//localhost:1521/FREEPDB1
SELECT COUNT(*) AS visible FROM app_owner.orders;
```

</details>

## 3. Audit of deletes

Record every `DELETE` from the table.

<details><summary>Hint</summary>

`CREATE AUDIT POLICY`.

</details>

<details><summary>Solution</summary>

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

</details>
