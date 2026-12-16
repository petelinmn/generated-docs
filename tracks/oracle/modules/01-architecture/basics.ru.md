---
title: "Архитектура Oracle: базовая теория"
lang: ru
track: oracle
kind: module
doc: basics
slug: 01-architecture
part: 1
tags: [oracle, instance, sga, pga, multitenant, pluggable-database, tablespace, segment, data-dictionary]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Архитектура Oracle: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL: выборка](../../../sql/modules/02-select/basics.ru.md) · **Время:** ~3 ч

Модуль отвечает на вопрос «куда я подключился и где лежат мои строки». Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Как поднять сервер

```bash
docker run -d --name learn-oracle -p 1521:1521 -e ORACLE_PWD=<password> \
  container-registry.oracle.com/database/free:latest-lite
docker exec -it learn-oracle sqlplus system/<password>@//localhost:1521/FREEPDB1
```

В облегчённом образе (`lite`) нет табличного пространства `USERS`. Для учебной схемы создайте его и пользователя под `SYSTEM`:

```sql
CREATE TABLESPACE users DATAFILE '/opt/oracle/oradata/FREE/FREEPDB1/users01.dbf' SIZE 100M AUTOEXTEND ON;
CREATE USER learn IDENTIFIED BY "<password>" DEFAULT TABLESPACE users QUOTA UNLIMITED ON users;
GRANT CREATE SESSION, CREATE TABLE, CREATE VIEW, CREATE SEQUENCE, CREATE PROCEDURE, CREATE TRIGGER, CREATE TYPE TO learn;
GRANT SELECT ANY DICTIONARY TO learn;  -- only for studying the V$ views
```

## Экземпляр и база данных

**База данных** — файлы: данные, управляющие файлы и журналы повтора (redo log). **Экземпляр** — то, что живёт в памяти и процессах и работает с этими файлами.

```sql
SELECT instance_name, status, version_full FROM v$instance;
SELECT name, open_mode, cdb, log_mode FROM v$database;
```

```text
INSTANCE_NAME    STATUS       VERSION_FULL
---------------- ------------ -----------------
FREE             OPEN         23.26.4.0.0

NAME                       OPEN_MODE    CDB LOG_MODE
-------------------------- ------------ --- ------------
FREE                       READ WRITE   YES ARCHIVELOG
```

`CDB = YES` — это контейнерная база. Внутри неё есть подключаемые базы (pluggable database, PDB): для приложения каждая выглядит как отдельная база со своими пользователями и объектами.

```sql
SELECT SYS_CONTEXT('USERENV', 'CON_NAME') AS container,
       SYS_CONTEXT('USERENV', 'SESSION_USER') AS usr,
       SYS_CONTEXT('USERENV', 'CURRENT_SCHEMA') AS schema_name
FROM dual;
```

```text
CONTAINER    USR        SCHEMA_NAME
------------ ---------- ------------
FREEPDB1     LEARN      LEARN
```

В Oracle **схема** — это пользователь: у пользователя `LEARN` есть схема `LEARN` с его объектами.

## Где лежат строки

| Уровень | Что это |
|---|---|
| табличное пространство (tablespace) | логическое хранилище из одного или нескольких файлов |
| сегмент (segment) | всё место одного объекта: таблицы, индекса |
| экстент (extent) | непрерывный кусок соседних блоков |
| блок (data block) | минимальная единица чтения и записи |

```sql
CREATE TABLE t (id NUMBER, pad VARCHAR2(100)) SEGMENT CREATION DEFERRED;
SELECT COUNT(*) AS segments FROM user_segments WHERE segment_name = 'T';
INSERT INTO t SELECT level, RPAD('x', 100, 'x') FROM dual CONNECT BY level <= 1000;
COMMIT;
SELECT segment_name, segment_type, tablespace_name, extents, blocks FROM user_segments WHERE segment_name = 'T';
SELECT value AS block_size FROM v$parameter WHERE name = 'db_block_size';
```

```text
Table created.

  SEGMENTS
----------
         0

1000 rows created.

Commit complete.

SEGMENT_NAME   SEGMENT_TYPE TABLESPACE_NAME     EXTENTS     BLOCKS
-------------- ------------ ---------------- ---------- ----------
T              TABLE        USERS                     3         24

BLOCK_SIZE
----------
8192
```

Две вещи, которые видно в выводе. Пустая таблица не занимает места: сегмент появляется при первой вставке (deferred segment creation). А 1000 строк по сотне байт уже заняли 24 блока по 8192 байта.

```sql
SELECT COUNT(DISTINCT DBMS_ROWID.ROWID_BLOCK_NUMBER(rowid)) AS blocks_with_rows, COUNT(*) AS rows_total FROM t;
```

```text
BLOCKS_WITH_ROWS ROWS_TOTAL
---------------- ----------
              16       1000
```

`ROWID` — физический адрес строки (файл, блок, номер строки в блоке); по нему строка читается быстрее всего.

## Что запомнить

- База — файлы, экземпляр — память и процессы
- Приложение работает внутри PDB
- Схема — это пользователь
- Место: табличное пространство → сегмент → экстент → блок
- `COMMIT` ждёт только redo
- Связанные переменные позволяют переиспользовать планы

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Database Concepts: Introduction](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/introduction-to-oracle-database.html)
- [Database Concepts: Oracle Instance](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/oracle-database-instance.html)
- [Database Concepts: Memory Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/memory-architecture.html)
- [Database Concepts: Process Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/process-architecture.html)
- [Database Concepts: Logical Storage Structures](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/logical-storage-structures.html)
- [Database Free: Licensing Restrictions](https://docs.oracle.com/en/database/oracle/oracle-database/26/xeinl/licensing-restrictions.html)
