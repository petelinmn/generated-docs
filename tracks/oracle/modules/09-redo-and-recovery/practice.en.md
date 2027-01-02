---
title: "Practicum: Redo and recovery"
lang: en
track: oracle
kind: module
doc: practice
slug: 09-redo-and-recovery
part: 2
tags: [oracle, redo-log, checkpoint, archivelog, instance-recovery, commit]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Practicum: Redo and recovery

🌐 [Русский](practice.ru.md) · **English**

It is measured how much log every operation writes, then the server is killed in the middle of work and it shows which data survived.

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

## Part 1. Log groups

```bash
PDB='CDB$ROOT' dba <<'EOT'
SELECT group#, bytes / 1048576 AS mb, status FROM v$log ORDER BY group#;
SELECT log_mode FROM v$database;
ALTER SYSTEM SWITCH LOGFILE;
SELECT group#, status FROM v$log ORDER BY group#;
EOT
```

```text
GROUP#,MB,STATUS
1,200,CURRENT
2,200,UNUSED
3,200,UNUSED
LOG_MODE
ARCHIVELOG
GROUP#,STATUS
1,ACTIVE
2,CURRENT
3,UNUSED
```

**Check:** writing moved to the next group, the previous one is still needed for recovery (`ACTIVE`).

## Part 2. How much an operation writes

```bash
sq <<'EOT'
CREATE TABLE t (id NUMBER, pad VARCHAR2(200));
CREATE OR REPLACE FUNCTION redo RETURN NUMBER IS v NUMBER; BEGIN SELECT value INTO v FROM v$mystat JOIN v$statname USING (statistic#) WHERE name = 'redo size'; RETURN v; END;
/
DECLARE
  v NUMBER;
  PROCEDURE show (what VARCHAR2) IS BEGIN DBMS_OUTPUT.PUT_LINE(RPAD(what, 16) || ROUND((redo - v) / 1048576, 1) || ' MB'); v := redo; END;
BEGIN
  v := redo;
  INSERT INTO t SELECT level, RPAD('x', 200, 'x') FROM dual CONNECT BY level <= 50000; show('insert');
  UPDATE t SET pad = LOWER(pad); show('update');
  DELETE FROM t; show('delete');
  ROLLBACK; show('rollback');
END;
/
EOT
```

```text
insert          11.5 MB
update          4.5 MB
delete          10.8 MB
rollback        13.6 MB
```

**Check:** a rollback also writes to the log: it makes the reverse changes.

## Part 3. Frequent COMMIT

```bash
sq <<'EOT'
CREATE TABLE c (id NUMBER);
DECLARE v NUMBER := redo; t0 NUMBER := DBMS_UTILITY.GET_TIME;
BEGIN
  FOR i IN 1..20000 LOOP INSERT INTO c VALUES (i); COMMIT; END LOOP;
  DBMS_OUTPUT.PUT_LINE('commit per row: ' || ROUND((redo - v) / 1024) || ' KB'); v := redo;
  INSERT INTO c SELECT level FROM dual CONNECT BY level <= 20000; COMMIT;
  DBMS_OUTPUT.PUT_LINE('one statement:  ' || ROUND((redo - v) / 1024) || ' KB');
END;
/
EOT
```

```text
commit per row: 10259 KB
one statement:  314 KB
```

## Part 4. Killing the server

The first session commits a row, the second leaves its transaction open.

```bash
sq <<'EOT'
CREATE TABLE crash (note VARCHAR2(20));
INSERT INTO crash VALUES ('committed');
COMMIT;
EOT
sq <<'EOT' >/dev/null 2>&1 &
INSERT INTO crash VALUES ('not committed');
EXEC DBMS_SESSION.SLEEP(20)
EOT
sleep 3
PDB='CDB$ROOT' dba <<'EOT'
ALTER SYSTEM SWITCH LOGFILE;
SHUTDOWN ABORT
STARTUP
EOT
wait
until sq <<< "SELECT note FROM crash;" | grep -A3 NOTE; do sleep 2; done
```

```text
ORACLE instance shut down.
ORACLE instance started.
Total System Global Area,1603452272,bytes
Fixed Size,5086576,bytes
Variable Size,436207616,bytes
Database Buffers,1157627904,bytes
Redo Buffers,4530176,bytes
Database mounted.
Database opened.
NOTE
committed
```

**Check:** after the abrupt stop the committed row is in place, the unfinished one is gone.

## Part 5. What is recorded about the recovery

```bash
MSYS_NO_PATHCONV=1 docker exec oracle-practice bash -c 'grep -hoE "(Beginning|Completed) crash recovery.*|[0-9]+ data blocks read, [0-9]+ data blocks written, [0-9]+ redo k-bytes read" $(find /opt/oracle/diag -name "alert_*.log") | tail -3'
```

```text
Beginning crash recovery of 1 threads
Completed crash recovery at
8508 data blocks read, 8508 data blocks written, 72194 redo k-bytes read
```

First the log was applied, then the unfinished transactions were undone.

## Part 6. Loading with almost no log

```bash
PDB='CDB$ROOT' dba <<< 'SELECT force_logging FROM v$database;'
sq <<'EOT'
CREATE TABLE big (id NUMBER, pad VARCHAR2(200)) NOLOGGING;
DECLARE v NUMBER := redo;
BEGIN INSERT /*+ APPEND */ INTO big SELECT level, RPAD('x', 200, 'x') FROM dual CONNECT BY level <= 50000; DBMS_OUTPUT.PUT_LINE('append nologging: ' || ROUND((redo - v) / 1048576, 1) || ' MB'); COMMIT; END;
/
EOT
```

```text
FORCE_LOGGING
YES
append nologging: 11.7 MB
```

With `FORCE_LOGGING = YES` the server writes the log even for `NOLOGGING` tables: otherwise backups and a standby server would lack this data.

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
