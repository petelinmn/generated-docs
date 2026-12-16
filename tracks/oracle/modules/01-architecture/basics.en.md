---
title: "Oracle architecture: basics"
lang: en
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

# Oracle architecture: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL: SELECT](../../../sql/modules/02-select/basics.en.md) · **Time:** ~3 h

The module answers the question "what did I connect to and where are my rows". The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Starting a server

```bash
docker run -d --name learn-oracle -p 1521:1521 -e ORACLE_PWD=<password> \
  container-registry.oracle.com/database/free:latest-lite
docker exec -it learn-oracle sqlplus system/<password>@//localhost:1521/FREEPDB1
```

The slim (`lite`) image has no `USERS` tablespace. Create it and a study user as `SYSTEM`:

```sql
CREATE TABLESPACE users DATAFILE '/opt/oracle/oradata/FREE/FREEPDB1/users01.dbf' SIZE 100M AUTOEXTEND ON;
CREATE USER learn IDENTIFIED BY "<password>" DEFAULT TABLESPACE users QUOTA UNLIMITED ON users;
GRANT CREATE SESSION, CREATE TABLE, CREATE VIEW, CREATE SEQUENCE, CREATE PROCEDURE, CREATE TRIGGER, CREATE TYPE TO learn;
GRANT SELECT ANY DICTIONARY TO learn;  -- only for studying the V$ views
```

## Instance and database

A **database** is files: data files, control files and redo logs. An **instance** is what lives in memory and processes and works with those files.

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

`CDB = YES` means a container database. Inside it there are pluggable databases (PDB): to an application each one looks like a separate database with its own users and objects.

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

In Oracle a **schema** is a user: the user `LEARN` has the schema `LEARN` with its objects.

## Where the rows are

| Level | What it is |
|---|---|
| tablespace | logical storage made of one or more files |
| segment | all the space of one object: a table, an index |
| extent | a contiguous run of adjacent blocks |
| data block | the smallest unit of reading and writing |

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

Two things are visible in the output. An empty table takes no space: the segment appears on the first insert (deferred segment creation). And 1000 rows of about a hundred bytes already take 24 blocks of 8192 bytes.

```sql
SELECT COUNT(DISTINCT DBMS_ROWID.ROWID_BLOCK_NUMBER(rowid)) AS blocks_with_rows, COUNT(*) AS rows_total FROM t;
```

```text
BLOCKS_WITH_ROWS ROWS_TOTAL
---------------- ----------
              16       1000
```

A `ROWID` is the physical address of a row (file, block, row number in the block); it is the fastest way to read the row.

## What to remember

- The database is files, the instance is memory and processes
- An application works inside a PDB
- A schema is a user
- Space: tablespace → segment → extent → block
- `COMMIT` waits only for redo
- Bind variables let plans be reused

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Database Concepts: Introduction](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/introduction-to-oracle-database.html)
- [Database Concepts: Oracle Instance](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/oracle-database-instance.html)
- [Database Concepts: Memory Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/memory-architecture.html)
- [Database Concepts: Process Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/process-architecture.html)
- [Database Concepts: Logical Storage Structures](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/logical-storage-structures.html)
- [Database Free: Licensing Restrictions](https://docs.oracle.com/en/database/oracle/oracle-database/26/xeinl/licensing-restrictions.html)
