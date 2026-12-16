---
title: "Безопасность: продвинутая теория"
lang: ru
track: oracle
kind: module
doc: advanced
slug: 14-security
part: 3
tags: [oracle, security, privilege, role, vpd, audit, encryption, least-privilege, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Пользователи и роль из базовой теории:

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

## Процедура вместо права на таблицу

```sql
CREATE OR REPLACE PROCEDURE app_owner.close_order(p_id NUMBER) AUTHID DEFINER IS
BEGIN
  UPDATE orders SET total = 0 WHERE id = p_id;
END;
/
GRANT EXECUTE ON app_owner.close_order TO app_reader;
CONNECT app_reader/<password>@//localhost:1521/FREEPDB1
EXEC app_owner.close_order(2)
SELECT id, total FROM app_owner.orders WHERE id = 2;
ROLLBACK;
```

```text
Procedure created.

Grant succeeded.

PL/SQL procedure successfully completed.

        ID      TOTAL
---------- ----------
         2          0

Rollback complete.
```

`app_reader` не может менять таблицу, но может вызвать процедуру, которая делает **ровно одно** разрешённое изменение с правами владельца.

## Права на всю схему

```sql
CONNECT / AS SYSDBA
ALTER SESSION SET CONTAINER = FREEPDB1;
CREATE USER app_anna IDENTIFIED BY <password>;
GRANT CREATE SESSION TO app_anna;
GRANT SELECT ANY TABLE ON SCHEMA app_owner TO app_anna;
CREATE TABLE app_owner.later (id NUMBER);
INSERT INTO app_owner.later VALUES (1);
COMMIT;
CONNECT app_anna/<password>@//localhost:1521/FREEPDB1
SELECT COUNT(*) AS new_table_visible FROM app_owner.later;
```

```text
Session altered.

User created.

Grant succeeded.

Grant succeeded.

Table created.

1 row created.

Commit complete.

NEW_TABLE_VISIBLE
-----------------
                1
```

`ON SCHEMA` (с 23ai) распространяется и на таблицы, созданные позже, без `SELECT ANY TABLE` на всю базу.

## Построчный доступ (VPD)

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

```text
Session altered.

Function created.

PL/SQL procedure successfully completed.

        ID MANAGER           TOTAL
---------- ------------ ----------
         1 APP_ANNA            100
         2 APP_ANNA            250

   VISIBLE
----------
         0
```

Политика добавляет `manager = <имя сеанса>` к любому запросу — обойти её из приложения нельзя. `app_reader` увидел ноль строк: ни одна не числится за ним.

## Частые ошибки

- Приложение подключается владельцем схемы или с ролью `DBA`.
- Права выданы `PUBLIC`.
- Пароли по умолчанию и общие учётные записи.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Database Security Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/dbseg/index.html)
- [PL/SQL Packages: DBMS_RLS](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_RLS.html)
- [Transparent Data Encryption Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/dbtde/index.html)
