---
title: "Practicum: Backup and RMAN"
lang: en
track: oracle
kind: module
doc: practice
slug: 11-backup-and-rman
part: 3
tags: [oracle, backup, rman, point-in-time-recovery, data-pump, flashback]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Practicum: Backup and RMAN

🌐 [Русский](practice.ru.md) · **English**

A backup is made, then a data file is deleted and the database is recovered. Separately a table dropped by mistake is brought back.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker, a bash terminal (Git Bash on Windows) and about 3 GB of memory are needed. The first start takes about a minute. The full Oracle image is needed here (about 7 GB on disk): the smaller `lite` image has no `rman` program. The `sq` function runs SQL as the `learn` user, `dba` as the administrator; both print tables as CSV to keep the output short.

```bash
PW=Learn_Passw0rd1
docker run -d --name oracle-practice -e ORACLE_PWD=$PW container-registry.oracle.com/database/free:latest >/dev/null
SET='SET FEEDBACK OFF SERVEROUTPUT ON LONG 2000
SET MARKUP CSV ON QUOTE OFF'
sq() { { echo "$SET"; cat; } | MSYS_NO_PATHCONV=1 docker exec -i oracle-practice sqlplus -S "${WHO:-learn}/$PW@//localhost:1521/FREEPDB1" | sed '/^ *$/d'; }
dba() { { echo "$SET"; echo "ALTER SESSION SET CONTAINER = ${PDB:-FREEPDB1};"; cat; } | MSYS_NO_PATHCONV=1 docker exec -i oracle-practice sqlplus -S / as sysdba | sed '/^ *$/d'; }
until docker logs oracle-practice 2>&1 | grep -q 'DATABASE IS READY TO USE'; do sleep 3; done
dba <<EOT
CREATE USER learn IDENTIFIED BY $PW DEFAULT TABLESPACE users QUOTA UNLIMITED ON users;
GRANT CREATE SESSION, CREATE TABLE, CREATE VIEW, CREATE SEQUENCE, CREATE PROCEDURE, CREATE TRIGGER, SELECT ANY DICTIONARY TO learn;
EOT
sq <<< "SELECT USER, SYS_CONTEXT('USERENV', 'CON_NAME') AS pdb FROM dual;"
```

```text
USER,PDB
LEARN,FREEPDB1
```

```bash
sq <<'EOT'
CREATE TABLE orders (id NUMBER PRIMARY KEY, total NUMBER);
INSERT INTO orders SELECT level, level * 10 FROM dual CONNECT BY level <= 1000;
COMMIT;
EOT
rman_run() { MSYS_NO_PATHCONV=1 docker exec -i oracle-practice rman target / | grep -E "${1:-.}"; }
PDB='CDB$ROOT' dba <<< 'SELECT log_mode FROM v$database;'
```

```text
LOG_MODE
ARCHIVELOG
```

The `ARCHIVELOG` mode is required: without it a running database cannot be backed up.

## Part 1. The backup

```bash
rman_run 'backup set complete|Finished Control' <<< "BACKUP PLUGGABLE DATABASE FREEPDB1 PLUS ARCHIVELOG;"
rman_run 'DISK' <<< "LIST BACKUP SUMMARY;" | tail -4 | awk '{print $1, $2, $3, $4}'
rman_run 'RMAN-|Finished' <<< "RESTORE PLUGGABLE DATABASE FREEPDB1 VALIDATE;"
```

```text
channel ORA_DISK_1: backup set complete, elapsed time: 00:00:01
channel ORA_DISK_1: backup set complete, elapsed time: 00:00:03
channel ORA_DISK_1: backup set complete, elapsed time: 00:00:01
Finished Control File and SPFILE Autobackup at 02-JAN-27
1 B A A
2 B F A
3 B A A
4 B F A
Finished restore at 02-JAN-27
```

**Check:** the last command read the whole backup without changing the database: it checks that a recovery is possible.

## Part 2. Losing a file

```bash
sq <<< "INSERT INTO orders SELECT 1000 + level, 1 FROM dual CONNECT BY level <= 5;
COMMIT;"
MSYS_NO_PATHCONV=1 docker exec oracle-practice rm /opt/oracle/oradata/FREE/FREEPDB1/users01.dbf      # DANGER: a simulated disk failure
dba <<'EOT' | grep -E 'ORA-01|ORA-27'
ALTER SYSTEM FLUSH BUFFER_CACHE;
SELECT COUNT(total) FROM learn.orders;
ALTER TABLESPACE users OFFLINE IMMEDIATE;
EOT
rman_run 'RMAN-|Finished|media recovery complete' <<'EOT'
RESTORE TABLESPACE FREEPDB1:users;
RECOVER TABLESPACE FREEPDB1:users;
EOT
dba <<< "ALTER TABLESPACE users ONLINE;
SELECT COUNT(*) AS orders FROM learn.orders;"
```

```text
ORA-01116: error in opening database file 15
ORA-01110: data file 15: '/opt/oracle/oradata/FREE/FREEPDB1/users01.dbf'
ORA-27041: unable to open file
Finished restore at 02-JAN-27
media recovery complete, elapsed time: 00:00:00
Finished recover at 02-JAN-27
ORDERS
1005
```

**Check:** all 1005 rows are back: the last five appeared after the backup and came from the logs.

## Part 3. A table dropped by mistake

```bash
sq <<'EOT'
DROP TABLE orders;
SELECT original_name, type FROM user_recyclebin WHERE type = 'TABLE';
FLASHBACK TABLE orders TO BEFORE DROP;
SELECT COUNT(*) AS orders FROM orders;
EOT
```

```text
ORIGINAL_NAME,TYPE
ORDERS,TABLE
ORDERS
1005
```

**Check:** the table was in the recycle bin, and no backup was needed.

## Part 4. The whole database back in time

```bash
SCN=$(dba <<< "SELECT TO_CHAR(current_scn) AS scn FROM v\$database;" | tail -1); sleep 2
sq <<< "DROP TABLE orders PURGE;"      # DANGER: bypasses the recycle bin
rman_run 'RMAN-|Finished|Statement processed|media recovery complete' <<EOT
ALTER PLUGGABLE DATABASE FREEPDB1 CLOSE IMMEDIATE;
RUN { SET UNTIL SCN $SCN; RESTORE PLUGGABLE DATABASE FREEPDB1; RECOVER PLUGGABLE DATABASE FREEPDB1; }
ALTER PLUGGABLE DATABASE FREEPDB1 OPEN RESETLOGS;
EOT
sq <<< "SELECT COUNT(*) AS orders FROM orders;"
```

```text
Statement processed
Finished restore at 02-JAN-27
media recovery complete, elapsed time: 00:00:00
Finished recover at 02-JAN-27
Statement processed
ORDERS
1005
```

**Check:** the database is back at the moment before the drop. Everything that happened afterwards is lost. Make a new backup right after `RESETLOGS`.

## Part 5. Retention

```bash
rman_run 'RETENTION|no obsolete|successfully|RMAN-' <<'EOT'
CONFIGURE RETENTION POLICY TO RECOVERY WINDOW OF 7 DAYS;
REPORT OBSOLETE;
EOT
```

```text
RMAN> CONFIGURE RETENTION POLICY TO RECOVERY WINDOW OF 7 DAYS;
CONFIGURE RETENTION POLICY TO RECOVERY WINDOW OF 7 DAYS;
new RMAN configuration parameters are successfully stored
no obsolete backups found
```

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
