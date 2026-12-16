---
title: "Multitenant and upgrades: basics"
lang: en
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

# Multitenant and upgrades: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Oracle architecture](../01-architecture/basics.en.md), [Security](../14-security/basics.en.md) · **Time:** ~3 h

The module is about managing PDBs and changing versions. The commands run in SQL\*Plus as `SYSDBA` in the study CDB; they create and **drop** PDBs, so only in a throwaway environment. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## Where we are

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

`CDB$ROOT` is the common container, `PDB$SEED` a read-only template, `FREEPDB1` the working PDB.

## Create a PDB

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

## Inside a PDB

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

The `app` user of the new PDB is not visible in the neighbouring one.

## What to remember

- A CDB holds PDBs
- PDBs are isolated
- Cloning and moving are routine
- A patch and a new release differ
- `COMPATIBLE` is irreversible
- Rehearse the upgrade

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Multitenant Administrator's Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/multi/index.html)
- [Database Upgrade Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/upgrd/index.html)
