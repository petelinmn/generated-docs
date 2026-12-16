---
title: "Oracle architecture: expert theory"
lang: en
track: oracle
kind: module
doc: expert
slug: 01-architecture
part: 1
tags: [oracle, instance, sga, pga, multitenant, pluggable-database, tablespace, segment, data-dictionary]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Oracle architecture: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## The path of a statement

1. The server process receives the SQL text and looks for an exact match in the Shared Pool.
2. Found: a **soft parse**, the plan is reused. Not found: a **hard parse**, with checks, optimisation and a new cursor.
3. The needed blocks come from the Buffer Cache or are read from disk.

The difference between literals and bind variables can be seen directly:

```sql
CREATE TABLE p (id NUMBER);
BEGIN
  FOR i IN 1..100 LOOP
    EXECUTE IMMEDIATE 'SELECT /* lit */ COUNT(*) FROM p WHERE id = ' || i;
    EXECUTE IMMEDIATE 'SELECT /* bind */ COUNT(*) FROM p WHERE id = :b' USING i;
  END LOOP;
END;
/
SELECT CASE WHEN sql_text LIKE '%/* lit */%' THEN 'literals' ELSE 'bind' END AS kind,
       COUNT(*) AS cursors, SUM(executions) AS executions
FROM v$sql
WHERE (sql_text LIKE 'SELECT /* lit */%' OR sql_text LIKE 'SELECT /* bind */%')
  AND parsing_schema_name = 'LEARN'
GROUP BY CASE WHEN sql_text LIKE '%/* lit */%' THEN 'literals' ELSE 'bind' END
ORDER BY 1;
```

```text
Table created.

PL/SQL procedure successfully completed.

KIND        CURSORS EXECUTIONS
-------- ---------- ----------
bind              1        100
literals        100        100
```

A hundred different literals gave a hundred cursors and a hundred hard parses; with the `:b` variable there is one cursor.

## High water mark

A segment remembers how far it has ever been filled. `DELETE` does not lower that mark, so a full scan reads the same blocks even after all rows are deleted.

```sql
CREATE TABLE h (id NUMBER, pad VARCHAR2(100));
INSERT INTO h SELECT level, RPAD('x', 100, 'x') FROM dual CONNECT BY level <= 10000;
COMMIT;
SELECT blocks FROM user_segments WHERE segment_name = 'H';
DELETE FROM h;
COMMIT;
SELECT blocks FROM user_segments WHERE segment_name = 'H';
TRUNCATE TABLE h;
SELECT blocks FROM user_segments WHERE segment_name = 'H';
```

```text
Table created.

10000 rows created.

Commit complete.

    BLOCKS
----------
       256

10000 rows deleted.

Commit complete.

    BLOCKS
----------
       256

Table truncated.

    BLOCKS
----------
         8
```

## Reference

| View | What it shows |
|---|---|
| `V$INSTANCE`, `V$DATABASE` | instance and database, log mode |
| `V$PDBS` | pluggable databases |
| `V$SESSION`, `V$PROCESS` | sessions and processes |
| `V$SQL` | cursors in the Shared Pool |
| `V$PARAMETER` | initialisation parameters |
| `V$SGAINFO`, `V$PGASTAT` | memory |
| `USER_SEGMENTS`, `USER_TABLESPACES` | used space |
| `USER_OBJECTS`, `USER_TAB_COLUMNS` | objects and columns |

Parameter values on this test server (yours will differ):

```sql
SELECT name, value FROM v$parameter WHERE name IN ('undo_retention', 'undo_tablespace', 'open_cursors', 'processes', 'max_string_size', 'db_block_size', 'compatible') ORDER BY name;
SELECT log_mode, force_logging, flashback_on FROM v$database;
SELECT group#, bytes / 1024 / 1024 AS mb, status FROM v$log ORDER BY group#;
```

```text
NAME                       VALUE
-------------------------- --------------------
compatible                 23.6.0
db_block_size              8192
max_string_size            STANDARD
open_cursors               300
processes                  200
undo_retention             900
undo_tablespace            UNDOTBS1

7 rows selected.

LOG_MODE     FORCE_LOGGING                           FLASHBACK_ON
------------ --------------------------------------- ------------------
ARCHIVELOG   YES                                     NO

    GROUP#         MB STATUS
---------- ---------- ----------------
         1        200 CURRENT
         2        200 UNUSED
         3        200 UNUSED
```

Where you are:

```sql
SELECT SYS_CONTEXT('USERENV', 'CON_ID') AS con_id, SYS_CONTEXT('USERENV', 'DB_NAME') AS db_name,
       SYS_CONTEXT('USERENV', 'SERVICE_NAME') AS service FROM dual;
SELECT con_id, name, open_mode FROM v$pdbs;
```

```text
CON_ID DB_NAME    SERVICE
------ ---------- ----------
3      FREEPDB1   freepdb1

    CON_ID NAME                       OPEN_MODE
---------- -------------------------- ------------
########## FREEPDB1                   READ WRITE
```

Limits of the Free edition: at most 2 CPU cores, 2 GB of RAM and 12 GB of user data, one instance per environment.

## Differences from PostgreSQL

| | Oracle | PostgreSQL |
|---|---|---|
| Schema | the same as a user | a separate object |
| Old row versions | in undo | in the table itself, removed by `VACUUM` |
| Unquoted names | upper case | lower case |
| Process model | server and background processes, shared SGA | a process per connection, shared buffers |

## Gotchas

### Gotcha 1. `DELETE` does not release space

After deleting all 10,000 rows the segment stayed at 256 blocks (example above). `TRUNCATE`, `ALTER TABLE … SHRINK SPACE` or `MOVE` release it.

### Gotcha 2. An empty table has no segment

It is not in `USER_SEGMENTS`, so a size report based on that view misses such tables. Take the list of tables from `USER_TABLES`.

### Gotcha 3. Literals in SQL sent by an application

Each new value is a new cursor and a hard parse: CPU and Shared Pool latches. It is also the road to SQL injection.

## Code review checklist

- [ ] The connection goes to the PDB service, not to the root container
- [ ] The application does not work as `SYS`/`SYSTEM` and has no `DBA` role
- [ ] Values are passed as bind variables
- [ ] Object names are not quoted
- [ ] The tablespace and quota of the schema are set explicitly

## Interview questions

**1. How does an instance differ from a database?**

<details><summary>Answer</summary>

The database is files on disk. The instance is the SGA and background processes. Without an instance the files are inert; in RAC several instances serve one database.

</details>

**2. What are CDB and PDB?**

<details><summary>Answer</summary>

A CDB is a container database with shared processes, SGA and redo. A PDB is a pluggable database inside it with its own data, users and dictionary.

</details>

**3. What is in the SGA and what is in the PGA?**

<details><summary>Answer</summary>

The SGA is shared: Buffer Cache, Shared Pool, Redo Buffers. The PGA is private to each server process: sorts, hash tables, session state.

</details>

**4. What does `COMMIT` wait for?**

<details><summary>Answer</summary>

For `LGWR` to write the redo to disk. Data blocks are written later by `DBW0`.

</details>

**5. Segment, extent, block?**

<details><summary>Answer</summary>

A segment is all the space of an object and consists of extents; an extent is adjacent blocks; a block is the unit of I/O.

</details>

**6. Hard and soft parse?**

<details><summary>Answer</summary>

Hard: there is no cursor, optimisation and a plan are needed. Soft: the cursor is found in the Shared Pool.

</details>

**7. Trick: does deleting all rows speed up a full scan?**

<details><summary>Answer</summary>

No: the high water mark stays and the same blocks are read.

</details>

**8. What is a `ROWID` and can it be stored as a key?**

<details><summary>Answer</summary>

The physical address of a row. It is not a key: moving the row or the table changes the address.

</details>

**9. How do `USER_`, `ALL_` and `DBA_` differ?**

<details><summary>Answer</summary>

Your own objects; objects you may access; all objects of the database (privileges needed).

</details>

**10. Why is a table created as `"Users"` "not found"?**

<details><summary>Answer</summary>

A quoted name is stored case-sensitively, while unquoted `Users` becomes `USERS`.

</details>

## Cheat sheet

```text
instance = SGA + background processes; database = files
CDB -> PDB (connect to the PDB service: FREEPDB1)
tablespace -> segment -> extent -> block
V$... runtime, USER_/ALL_/DBA_ dictionary
COMMIT waits for LGWR, not for DBWn
DELETE keeps the high water mark, TRUNCATE resets it
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Database Concepts: Introduction](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/introduction-to-oracle-database.html)
- [Database Concepts: Oracle Instance](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/oracle-database-instance.html)
- [Database Concepts: Memory Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/memory-architecture.html)
- [Database Concepts: Process Architecture](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/process-architecture.html)
- [Database Concepts: Logical Storage Structures](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/logical-storage-structures.html)
- [Database Free: Licensing Restrictions](https://docs.oracle.com/en/database/oracle/oracle-database/26/xeinl/licensing-restrictions.html)
