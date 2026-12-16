---
title: "Безопасность: базовая теория"
lang: ru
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

# Безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Архитектура Oracle](../01-architecture/basics.ru.md) · **Время:** ~4 ч

Модуль о пользователях, правах, построчном доступе и аудите. Команды выполняются в SQL\*Plus под `SYSDBA` в учебной PDB `FREEPDB1`; `<password>` замените своим. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Владелец и приложение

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

`app_owner` владеет таблицей и не может входить (`NO AUTHENTICATION`). `app_reader` получил право входа и роль.

## Права действуют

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

## Кто что может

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

## Что запомнить

- Минимальные права
- Приложение не владелец
- Права через роли
- VPD фильтрует строки в базе
- Аудит переживает откат
- TDE защищает файлы

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Database Security Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/dbseg/index.html)
- [PL/SQL Packages: DBMS_RLS](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_RLS.html)
- [Transparent Data Encryption Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/dbtde/index.html)
