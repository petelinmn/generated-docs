---
title: "Practicum: Security"
lang: en
track: oracle
kind: module
doc: practice
slug: 14-security
part: 3
tags: [oracle, security, privilege, role, vpd, audit, encryption, least-privilege, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Practicum: Security

🌐 [Русский](practice.ru.md) · **English**

The application works as a separate user, not as the owner of the tables. It is checked what it is allowed to do and whose rows it sees.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker, a bash terminal (Git Bash on Windows) and about 3 GB of memory are needed. The first start takes about a minute. The `sq` function runs SQL as the `learn` user, `dba` as the administrator; both print tables as CSV to keep the output short.

```bash
PW=Learn_Passw0rd1
docker run -d --name oracle-practice -e ORACLE_PWD=$PW container-registry.oracle.com/database/free:latest-lite >/dev/null
SET='SET FEEDBACK OFF SERVEROUTPUT ON LONG 2000
SET MARKUP CSV ON QUOTE OFF'
sq() { { echo "$SET"; cat; } | MSYS_NO_PATHCONV=1 docker exec -i oracle-practice sqlplus -S "${WHO:-learn}/$PW@//localhost:1521/FREEPDB1" | sed '/^ *$/d'; }
dba() { { echo "$SET"; echo "ALTER SESSION SET CONTAINER = ${PDB:-FREEPDB1};"; cat; } | MSYS_NO_PATHCONV=1 docker exec -i oracle-practice sqlplus -S / as sysdba | sed '/^ *$/d'; }
until docker logs oracle-practice 2>&1 | grep -q 'DATABASE IS READY TO USE'; do sleep 3; done
dba <<EOT
CREATE TABLESPACE users DATAFILE '/opt/oracle/oradata/FREE/FREEPDB1/users01.dbf' SIZE 100M AUTOEXTEND ON;
CREATE USER learn IDENTIFIED BY $PW DEFAULT TABLESPACE users QUOTA UNLIMITED ON users;
GRANT CREATE SESSION, CREATE TABLE, CREATE VIEW, CREATE SEQUENCE, CREATE PROCEDURE, CREATE TRIGGER, SELECT ANY DICTIONARY TO learn;
EOT
sq <<< "SELECT USER, SYS_CONTEXT('USERENV', 'CON_NAME') AS pdb FROM dual;"
```

```text
USER,PDB
LEARN,FREEPDB1
```

```bash
sq <<'EOT'
CREATE TABLE orders (id NUMBER PRIMARY KEY, tenant VARCHAR2(10), total NUMBER);
INSERT INTO orders VALUES (1, 'acme', 50);
INSERT INTO orders VALUES (2, 'globex', 70);
COMMIT;
EOT
```

## Part 1. The application user

```bash
dba <<< "CREATE USER app IDENTIFIED BY $PW;"
WHO=app sq <<< "SELECT 1 FROM dual;" | grep -o 'ORA-0[0-9]*' | head -1
dba <<< "CREATE ROLE app_role;
GRANT CREATE SESSION TO app;
GRANT SELECT, INSERT ON learn.orders TO app_role;
GRANT app_role TO app;"
WHO=app sq <<'EOT'
SELECT COUNT(*) AS orders FROM learn.orders;
DELETE FROM learn.orders;
DROP TABLE learn.orders;
EOT
```

```text
ORA-01045
ORDERS
2
DELETE FROM learn.orders
                  *
ERROR at line 1:
ORA-41900: missing DELETE privilege on "LEARN"."ORDERS"
Help: https://docs.oracle.com/error-help/db/ora-41900/
DROP TABLE learn.orders
                 *
ERROR at line 1:
ORA-01031: insufficient privileges
Help: https://docs.oracle.com/error-help/db/ora-01031/
```

**Check:** without the `CREATE SESSION` right even logging in is impossible. Once the role is granted, reading works, while deleting rows or the table does not.

## Part 2. A procedure instead of a right

```bash
sq <<'EOT'
CREATE PROCEDURE cancel_order (p_id NUMBER) AS BEGIN DELETE FROM orders WHERE id = p_id; DBMS_OUTPUT.PUT_LINE('deleted: ' || SQL%ROWCOUNT); END;
/
INSERT INTO orders VALUES (3, 'acme', 1);
COMMIT;
GRANT EXECUTE ON cancel_order TO app;
EOT
WHO=app sq <<< "EXEC learn.cancel_order(3)
COMMIT;"
```

```text
deleted: 1
```

**Check:** the order is deleted although the user has no `DELETE` right: the procedure runs with the owner's rights.

## Part 3. A role inside a procedure

```bash
dba <<< "GRANT CREATE PROCEDURE TO app;"
WHO=app sq <<'EOT'
CREATE PROCEDURE total AS n NUMBER; BEGIN SELECT SUM(total) INTO n FROM learn.orders; DBMS_OUTPUT.PUT_LINE(n); END;
/
SELECT SUBSTR(text, 1, 70) AS error FROM user_errors WHERE ROWNUM = 1;
EOT
sq <<< "GRANT SELECT ON orders TO app;"
WHO=app sq <<< "ALTER PROCEDURE total COMPILE;
EXEC total"
```

```text
Warning: Procedure created with compilation errors.
ERROR
PL/SQL: ORA-00942: table or view "LEARN"."ORDERS" does not exist
120
```

**Check:** rights received through a role do not work in a stored procedure: a direct grant is needed.

## Part 4. Own rows only

```bash
dba <<'EOT'
CREATE CONTEXT app_ctx USING learn.set_tenant;
GRANT EXECUTE ON DBMS_RLS TO learn;
EOT
sq <<'EOT'
CREATE PROCEDURE set_tenant (p VARCHAR2) AS BEGIN DBMS_SESSION.SET_CONTEXT('app_ctx', 'tenant', p); END;
/
CREATE FUNCTION only_tenant (s VARCHAR2, o VARCHAR2) RETURN VARCHAR2 AS BEGIN RETURN CASE WHEN USER = s THEN NULL ELSE 'tenant = SYS_CONTEXT(''app_ctx'', ''tenant'')' END; END;
/
EXEC DBMS_RLS.ADD_POLICY(USER, 'ORDERS', 'by_tenant', USER, 'only_tenant', 'select,insert,update,delete', update_check => TRUE)
GRANT EXECUTE ON set_tenant TO app;
EOT
WHO=app sq <<'EOT'
SELECT COUNT(*) AS without_tenant FROM learn.orders;
EXEC learn.set_tenant('acme')
SELECT id, tenant FROM learn.orders;
INSERT INTO learn.orders VALUES (9, 'globex', 1);
EOT
```

```text
WITHOUT_TENANT
0
ID,TENANT
1,acme
INSERT INTO learn.orders VALUES (9, 'globex', 1)
                  *
ERROR at line 1:
ORA-28115: policy with check option violation
Help: https://docs.oracle.com/error-help/db/ora-28115/
```

**Check:** with no tenant there are no rows, with one only its own are visible, and writing a row for another is refused.

## Part 5. Who can do what

```bash
dba <<'EOT'
SELECT grantee, privilege, table_name FROM dba_tab_privs WHERE grantee IN ('APP', 'APP_ROLE') ORDER BY 1, 3, 2;
SELECT grantee, privilege FROM dba_sys_privs WHERE grantee = 'APP' ORDER BY 2;
EOT
```

```text
GRANTEE,PRIVILEGE,TABLE_NAME
APP,EXECUTE,CANCEL_ORDER
APP,SELECT,ORDERS
APP,EXECUTE,SET_TENANT
APP_ROLE,INSERT,ORDERS
APP_ROLE,SELECT,ORDERS
GRANTEE,PRIVILEGE
APP,CREATE PROCEDURE
APP,CREATE SESSION
```

## Part 6. An action log

```bash
dba <<'EOT'
CREATE AUDIT POLICY orders_audit ACTIONS DELETE ON learn.orders;
AUDIT POLICY orders_audit;
EOT
WHO=app sq <<< "DELETE FROM learn.orders;" >/dev/null
dba <<'EOT'
SELECT dbusername, action_name, return_code FROM unified_audit_trail WHERE object_name = 'ORDERS' AND action_name = 'DELETE';
ALTER USER app ACCOUNT LOCK;
EOT
WHO=app sq <<< "SELECT 1 FROM dual;" | grep -o 'ORA-28000.*' | head -1
```

```text
DBUSERNAME,ACTION_NAME,RETURN_CODE
APP,DELETE,2004
ORA-28000: The account is locked; login denied.
```

**Check:** the failed attempt is recorded too: code 2004 means a security violation.

## Cleaning up

```bash
docker rm -f -v oracle-practice
```

```text
oracle-practice
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
