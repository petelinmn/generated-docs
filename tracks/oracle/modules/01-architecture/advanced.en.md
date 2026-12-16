---
title: "Oracle architecture: advanced theory"
lang: en
track: oracle
kind: module
doc: advanced
slug: 01-architecture
part: 1
tags: [oracle, instance, sga, pga, multitenant, pluggable-database, tablespace, segment, data-dictionary]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Oracle architecture: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Memory: SGA and PGA

The **SGA** (system global area) is the shared memory of the instance. The **PGA** (program global area) is private memory of each server process: sorts, hash joins, session variables.

```sql
SELECT name, ROUND(bytes / 1024 / 1024) AS mb FROM v$sgainfo
WHERE name IN ('Buffer Cache Size', 'Shared Pool Size', 'Redo Buffers', 'Maximum SGA Size')
ORDER BY bytes DESC;
```

```text
NAME                               MB
-------------------------- ----------
Maximum SGA Size                 1529
Buffer Cache Size                1104
Shared Pool Size                  384
Redo Buffers                        4
```

| SGA area | What it keeps |
|---|---|
| Buffer Cache | copies of data blocks; blocks are read and changed here |
| Shared Pool | parsed statements and plans, PL/SQL code, dictionary cache |
| Redo Buffers | change records before they go to the log |

## Background processes

```sql
SELECT pname FROM v$process
WHERE pname IN ('PMON', 'SMON', 'DBW0', 'LGWR', 'CKPT', 'MMON', 'RECO')
ORDER BY pname;
```

```text
PNAME
-----
CKPT
DBW0
LGWR
MMON
PMON
RECO
SMON

7 rows selected.
```

| Process | Job |
|---|---|
| `DBW0` | writes modified blocks from the cache to data files |
| `LGWR` | writes redo to the log; `COMMIT` waits for it |
| `CKPT` | records checkpoints |
| `SMON` | instance recovery after a failure |
| `PMON` | cleans up after failed processes |
| `MMON` | collects diagnostic statistics |

`COMMIT` does not wait for data blocks to be written: it is enough that the redo is on disk. That makes commit fast, and `DBW0` writes the blocks later.

## Data dictionary

Everything about your own objects is in the `USER_*` views; `ALL_*` shows what you may access, `DBA_*` the whole database. The `V$` views show the state of the running instance.

```sql
CREATE VIEW v_small AS SELECT id FROM t WHERE id < 10;
SELECT object_name, object_type, status FROM user_objects ORDER BY object_name;
SELECT column_name, data_type, data_length FROM user_tab_columns WHERE table_name = 'T' ORDER BY column_id;
```

```text
View created.

OBJECT_NAME    OBJECT_TYPE  STATUS
-------------- ------------ -------
T              TABLE        VALID
V_SMALL        VIEW         VALID

COLUMN_NAME  DATA_TYPE    DATA_LENGTH
------------ ------------ -----------
ID           NUMBER                22
PAD          VARCHAR2             100
```

## Case of names

```sql
CREATE TABLE "MixedCase" (x NUMBER);
SELECT table_name FROM user_tables ORDER BY table_name;
SELECT * FROM MixedCase;
```

```text
Table created.

TABLE_NAME
--------------
MixedCase
T

SELECT * FROM MixedCase
              *
ERROR at line 1:
ORA-00942: table or view "LEARN"."MIXEDCASE" does not exist
Help: https://docs.oracle.com/error-help/db/ora-00942/
```

Oracle converts unquoted names to **upper** case. A quoted name is kept as written, and from then on it can only be written in quotes. PostgreSQL, on the contrary, converts to lower case.

## Common mistakes

- Connecting to `CDB$ROOT` (service `FREE`) instead of the PDB (`FREEPDB1`) and creating objects there.
- Working as `SYS` or `SYSTEM`.
- Creating tables with quoted names.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Database Concepts: Introduction](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/introduction-to-oracle-database.html)
- [Database Concepts: Oracle Instance](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/oracle-database-instance.html)
- [Database Concepts: Memory Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/memory-architecture.html)
- [Database Concepts: Process Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/process-architecture.html)
- [Database Concepts: Logical Storage Structures](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/logical-storage-structures.html)
- [Database Free: Licensing Restrictions](https://docs.oracle.com/en/database/oracle/oracle-database/26/xeinl/licensing-restrictions.html)
