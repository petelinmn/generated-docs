---
title: "Practicum: Oracle architecture"
lang: en
track: oracle
kind: module
doc: practice
slug: 01-architecture
part: 1
tags: [oracle, instance, sga, pga, multitenant, pluggable-database, tablespace, segment, data-dictionary]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Practicum: Oracle architecture

🌐 [Русский](practice.ru.md) · **English**

The server starts, and its parts are found one by one: the instance, the databases, the files, the memory and the processes.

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

## Part 1. The instance and the databases

```bash
PDB='CDB$ROOT' dba <<'EOT'
SELECT instance_name, status FROM v$instance;
SELECT con_id, name, open_mode FROM v$containers ORDER BY con_id;
EOT
```

```text
INSTANCE_NAME,STATUS
FREE,OPEN
CON_ID,NAME,OPEN_MODE
1,CDB$ROOT,READ WRITE
2,PDB$SEED,READ ONLY
3,FREEPDB1,READ WRITE
```

**Check:** there is one instance and several databases inside: the root, the `PDB$SEED` template and the working `FREEPDB1`.

## Part 2. Where a table is stored

```bash
sq <<'EOT'
CREATE TABLE orders (id NUMBER PRIMARY KEY, note VARCHAR2(100));
SELECT COUNT(*) AS segments FROM user_segments WHERE segment_name = 'ORDERS';
INSERT INTO orders SELECT level, RPAD('x', 100, 'x') FROM dual CONNECT BY level <= 20000;
COMMIT;
SELECT segment_name, tablespace_name, extents, bytes / 1024 AS kb FROM user_segments WHERE segment_name = 'ORDERS';
EOT
dba <<< "SELECT tablespace_name, file_name, bytes / 1048576 AS mb FROM dba_data_files ORDER BY 1;"
```

```text
SEGMENTS
0
SEGMENT_NAME,TABLESPACE_NAME,EXTENTS,KB
ORDERS,USERS,18,3072
TABLESPACE_NAME,FILE_NAME,MB
SYSAUX,/opt/oracle/oradata/FREE/FREEPDB1/sysaux01.dbf,400
SYSTEM,/opt/oracle/oradata/FREE/FREEPDB1/system01.dbf,300
UNDOTBS1,/opt/oracle/oradata/FREE/FREEPDB1/undotbs01.dbf,100
USERS,/opt/oracle/oradata/FREE/FREEPDB1/users01.dbf,100
```

**Check:** an empty table takes no space: the segment was created with the first row.

## Part 3. The block of a row

```bash
sq <<'EOT'
SELECT DBMS_ROWID.ROWID_BLOCK_NUMBER(rowid) - MIN(DBMS_ROWID.ROWID_BLOCK_NUMBER(rowid)) OVER () AS block, COUNT(*) AS rows_in_block FROM orders WHERE id <= 200 GROUP BY DBMS_ROWID.ROWID_BLOCK_NUMBER(rowid) ORDER BY 1;
EOT
```

```text
BLOCK,ROWS_IN_BLOCK
0,66
1,2
3,66
4,66
```

## Part 4. Reading from disk and from memory

```bash
dba <<< "ALTER SYSTEM FLUSH BUFFER_CACHE;"
sq <<'EOT'
CREATE OR REPLACE FUNCTION stat (p VARCHAR2) RETURN NUMBER IS v NUMBER; BEGIN SELECT value INTO v FROM v$mystat JOIN v$statname USING (statistic#) WHERE name = p; RETURN v; END;
/
DECLARE n NUMBER; a NUMBER;
BEGIN
  FOR i IN 1..2 LOOP
    a := stat('physical reads'); SELECT COUNT(note) INTO n FROM orders;
    DBMS_OUTPUT.PUT_LINE('run ' || i || ': blocks from disk ' || (stat('physical reads') - a));
  END LOOP;
END;
/
EOT
```

```text
run 1: blocks from disk 320
run 2: blocks from disk 0
```

**Check:** the second time the blocks came from memory.

## Part 5. Memory and processes

```bash
dba <<'EOT'
SELECT name, ROUND(bytes / 1048576) AS mb FROM v$sgainfo WHERE name IN ('Buffer Cache Size', 'Shared Pool Size', 'Redo Buffers');
SELECT name, description FROM v$bgprocess WHERE paddr <> '00' AND name IN ('DBW0', 'LGWR', 'CKPT', 'SMON', 'PMON') ORDER BY name;
EOT
```

```text
NAME,MB
Redo Buffers,4
Buffer Cache Size,1104
Shared Pool Size,384
NAME,DESCRIPTION
CKPT,checkpoint
DBW0,db writer process 0
LGWR,Redo etc.
PMON,process cleanup
SMON,System Monitor Process
```

## Part 6. The dictionary and names

```bash
sq <<'EOT'
CREATE TABLE "Mixed" (id NUMBER);
SELECT * FROM mixed;
SELECT table_name FROM user_tables ORDER BY 1;
SELECT COUNT(*) AS found FROM user_tables WHERE table_name = 'orders';
EOT
```

```text
SELECT * FROM mixed
              *
ERROR at line 1:
ORA-00942: table or view "LEARN"."MIXED" does not exist
Help: https://docs.oracle.com/error-help/db/ora-00942/
TABLE_NAME
Mixed
ORDERS
FOUND
0
```

**Check:** names without quotes are stored in upper case: the table `"Mixed"` is not found as `mixed`, and `orders` is recorded as `ORDERS` in the dictionary.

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
