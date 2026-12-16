---
title: "Multitenant и обновления: базовая теория"
lang: ru
track: oracle
kind: module
doc: basics
slug: 15-multitenant-and-upgrades
part: 3
tags: [oracle, multitenant, cdb, pdb, upgrade, patching, release-update]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Multitenant и обновления: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Архитектура Oracle](../01-architecture/basics.ru.md), [Безопасность](../14-security/basics.ru.md) · **Время:** ~3 ч

Модуль об управлении PDB и о смене версий. Команды выполняются в SQL\*Plus под `SYSDBA` в учебной CDB; они создают и **удаляют** PDB — только в одноразовом окружении. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Где мы находимся

```sql
SELECT SYS_CONTEXT('USERENV', 'CON_NAME') AS container, cdb FROM v$database;
SELECT TO_CHAR(con_id) AS con_id, name, open_mode FROM v$pdbs ORDER BY v$pdbs.con_id;
SELECT version_full FROM v$instance;
```

```text
CONTAINER    CDB
------------ ---
CDB$ROOT     YES

CON_ID NAME                                          OPEN_MODE
------ --------------------------------------------- ------------
2      PDB$SEED                                      READ ONLY
3      FREEPDB1                                      READ WRITE

VERSION_FULL
-----------------
23.26.4.0.0
```

`CDB$ROOT` — общий контейнер, `PDB$SEED` — шаблон только для чтения, `FREEPDB1` — рабочая PDB.

## Создать PDB

```sql
CREATE PLUGGABLE DATABASE learnpdb ADMIN USER pdbadmin IDENTIFIED BY <password>
  FILE_NAME_CONVERT = ('pdbseed', 'learnpdb');
ALTER PLUGGABLE DATABASE learnpdb OPEN;
SELECT name, open_mode FROM v$pdbs WHERE name = 'LEARNPDB';
```

```text
Pluggable database created.

Pluggable database altered.

NAME                                          OPEN_MODE
--------------------------------------------- ------------
LEARNPDB                                      READ WRITE
```

## Внутри PDB

```sql
ALTER SESSION SET CONTAINER = learnpdb;
CREATE TABLESPACE users DATAFILE '/opt/oracle/oradata/FREE/learnpdb/users01.dbf' SIZE 20M;
CREATE USER app IDENTIFIED BY <password> DEFAULT TABLESPACE users QUOTA UNLIMITED ON users;
CREATE TABLE app.t AS SELECT level AS id FROM dual CONNECT BY level <= 100;
SELECT COUNT(*) AS rows_in_pdb FROM app.t;
```

```text
Session altered.

Tablespace created.

User created.

Table created.

ROWS_IN_PDB
-----------
        100
```

```sql
ALTER SESSION SET CONTAINER = FREEPDB1;
SELECT COUNT(*) AS users_named_app FROM dba_users WHERE username = 'APP';
ALTER SESSION SET CONTAINER = CDB$ROOT;
```

```text
Session altered.

USERS_NAMED_APP
---------------
              0

Session altered.
```

Пользователя `app` из новой PDB не видно в соседней.

## Что запомнить

- CDB содержит PDB
- PDB изолированы
- Клон и перенос — штатные операции
- Патч и смена релиза — разное
- `COMPATIBLE` необратим
- Репетируйте обновление

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Multitenant Administrator's Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/multi/index.html)
- [Database Upgrade Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/upgrd/index.html)
