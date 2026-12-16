---
title: "Multitenant и обновления: продвинутая теория"
lang: ru
track: oracle
kind: module
doc: advanced
slug: 15-multitenant-and-upgrades
part: 3
tags: [oracle, multitenant, cdb, pdb, upgrade, patching, release-update]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Multitenant и обновления: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Новая PDB из базовой теории:

```sql
CREATE PLUGGABLE DATABASE learnpdb ADMIN USER pdbadmin IDENTIFIED BY <password>
  FILE_NAME_CONVERT = ('pdbseed', 'learnpdb');
ALTER PLUGGABLE DATABASE learnpdb OPEN;
SELECT name, open_mode FROM v$pdbs WHERE name = 'LEARNPDB';
```

```sql
ALTER SESSION SET CONTAINER = learnpdb;
CREATE TABLESPACE users DATAFILE '/opt/oracle/oradata/FREE/learnpdb/users01.dbf' SIZE 20M;
CREATE USER app IDENTIFIED BY <password> DEFAULT TABLESPACE users QUOTA UNLIMITED ON users;
CREATE TABLE app.t AS SELECT level AS id FROM dual CONNECT BY level <= 100;
SELECT COUNT(*) AS rows_in_pdb FROM app.t;
```

## Клонирование

```sql
CREATE PLUGGABLE DATABASE learnclone FROM learnpdb
  FILE_NAME_CONVERT = ('learnpdb', 'learnclone');
ALTER PLUGGABLE DATABASE learnclone OPEN;
ALTER SESSION SET CONTAINER = learnclone;
SELECT COUNT(*) AS rows_in_clone FROM app.t;
ALTER SESSION SET CONTAINER = CDB$ROOT;
```

```text
Pluggable database created.

Pluggable database altered.

Session altered.

ROWS_IN_CLONE
-------------
          100

Session altered.
```

Клон — полная копия с данными: удобно для тестов.

## Переезд

```sql
ALTER PLUGGABLE DATABASE learnclone CLOSE IMMEDIATE;
ALTER PLUGGABLE DATABASE learnclone UNPLUG INTO '/tmp/learnclone.xml';
DROP PLUGGABLE DATABASE learnclone KEEP DATAFILES;
SELECT COUNT(*) AS plugged FROM v$pdbs WHERE name = 'LEARNCLONE';
CREATE PLUGGABLE DATABASE learnmoved USING '/tmp/learnclone.xml' NOCOPY TEMPFILE REUSE;
ALTER PLUGGABLE DATABASE learnmoved OPEN;
SELECT name, open_mode FROM v$pdbs WHERE name = 'LEARNMOVED';
```

```text
Pluggable database altered.

Pluggable database altered.

Pluggable database dropped.

   PLUGGED
----------
         0

Pluggable database created.

Pluggable database altered.

NAME                                          OPEN_MODE
--------------------------------------------- ------------
LEARNMOVED                                    READ WRITE
```

`UNPLUG` записывает описание PDB в XML, файлы данных остаются; `CREATE … USING` подключает их в эту или другую CDB. Так переносят и обновляют.

## Общие и локальные пользователи

```sql
CREATE USER c##monitor IDENTIFIED BY <password> CONTAINER = ALL;
ALTER SESSION SET CONTAINER = learnpdb;
SELECT username, common FROM dba_users WHERE username IN ('APP', 'C##MONITOR') ORDER BY username;
ALTER SESSION SET CONTAINER = CDB$ROOT;
DROP USER c##monitor;
```

```text
User created.

Session altered.

USERNAME     COM
------------ ---
APP          NO
C##MONITOR   YES

Session altered.

User dropped.
```

Общий пользователь (`c##…`) существует во всех контейнерах, локальный — только в своём.

## Частые ошибки

- Забыли открыть PDB и сохранить состояние (`ALTER PLUGGABLE DATABASE … SAVE STATE`): после перезапуска она закрыта.
- Клонирование рабочих персональных данных в тест без маскирования.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Multitenant Administrator's Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/multi/index.html)
- [Database Upgrade Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/upgrd/index.html)
