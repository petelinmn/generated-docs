---
title: "Practicum: Partitioning"
lang: en
track: oracle
kind: module
doc: practice
slug: 08-partitioning
part: 2
tags: [oracle, partitioning, partition-pruning, local-index, global-index, interval-partitioning]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Practicum: Partitioning

🌐 [Русский](practice.ru.md) · **English**

Sales are split by month: a new month appears by itself, an old one is removed instantly, and indexes survive it in different ways.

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

## Part 1. Partitions create themselves

```bash
sq <<'EOT'
CREATE TABLE sales (id NUMBER, sold DATE NOT NULL, region VARCHAR2(10), amount NUMBER) PARTITION BY RANGE (sold) INTERVAL (NUMTOYMINTERVAL(1, 'MONTH')) (PARTITION p0 VALUES LESS THAN (DATE '2026-01-01'));
SELECT COUNT(*) AS partitions FROM user_tab_partitions WHERE table_name = 'SALES';
INSERT INTO sales SELECT level, DATE '2026-01-01' + MOD(level, 90), CASE MOD(level, 2) WHEN 0 THEN 'EU' ELSE 'US' END, 1 FROM dual CONNECT BY level <= 90000;
COMMIT;
EXEC DBMS_STATS.GATHER_TABLE_STATS(USER, 'SALES')
SELECT partition_position AS pos, num_rows FROM user_tab_partitions WHERE table_name = 'SALES' ORDER BY 1;
EOT
```

```text
PARTITIONS
1
POS,NUM_ROWS
1,0
2,31000
3,28000
4,31000
```

## Part 2. Reading the needed month

```bash
pruning() { sq <<EOT | grep -E 'PARTITION RANGE' | awk -F'|' '{gsub(/ +/," ",$0); print $3, "from", $5, "to", $6}'
EXPLAIN PLAN FOR SELECT SUM(amount) FROM sales WHERE $1;
SELECT plan_table_output FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PARTITION'));
EOT
}
pruning "sold >= DATE '2026-02-01' AND sold < DATE '2026-03-01'"
pruning "TO_CHAR(sold, 'YYYY-MM') = '2026-02'"
```

```text
 PARTITION RANGE SINGLE from  3  to  3
 PARTITION RANGE ALL from  1  to 1048575
```

**Check:** a function over the date column forced reading all partitions.

## Part 3. Local and global indexes

```bash
sq <<'EOT'
CREATE INDEX ix_local ON sales (region) LOCAL;
CREATE INDEX ix_global ON sales (id);
ALTER TABLE sales DROP PARTITION FOR (DATE '2026-01-15');
SELECT index_name, status FROM user_indexes WHERE table_name = 'SALES' ORDER BY 1;
INSERT INTO sales SELECT 1, DATE '2026-02-02', 'EU', 1 FROM dual;
SELECT /*+ INDEX(sales ix_global) */ COUNT(*) AS n FROM sales WHERE id = 1;
EOT
```

```text
INDEX_NAME,STATUS
IX_GLOBAL,UNUSABLE
IX_LOCAL,N/A
SELECT /*+ INDEX(sales ix_global) */ COUNT(*) AS n FROM sales WHERE id = 1
*
ERROR at line 1:
ORA-01502: index 'LEARN.IX_GLOBAL' or partition of such index is in unusable
state
Help: https://docs.oracle.com/error-help/db/ora-01502/
```

**Check:** removing a month broke the global index. The query hinted to use it ended with an error, and without the hint the server would silently read the whole table.

```bash
sq <<'EOT'
ROLLBACK;
ALTER INDEX ix_global REBUILD;
ALTER TABLE sales DROP PARTITION FOR (DATE '2026-02-15') UPDATE GLOBAL INDEXES;
SELECT index_name, status, orphaned_entries FROM user_indexes WHERE index_name = 'IX_GLOBAL';
SELECT COUNT(*) AS rows_left FROM sales;
EOT
```

```text
INDEX_NAME,STATUS,ORPHANED_ENTRIES
IX_GLOBAL,VALID,YES
ROWS_LEFT
31000
```

**Check:** with `UPDATE GLOBAL INDEXES` the index stayed usable; the extra entries will be removed later.

## Part 4. Instant loading

```bash
sq <<'EOT'
CREATE TABLE stage FOR EXCHANGE WITH TABLE sales;
INSERT INTO stage SELECT level, DATE '2026-04-10', 'EU', 5 FROM dual CONNECT BY level <= 50000;
COMMIT;
LOCK TABLE sales PARTITION FOR (DATE '2026-04-10') IN SHARE MODE;
ALTER TABLE sales EXCHANGE PARTITION FOR (DATE '2026-04-10') WITH TABLE stage UPDATE GLOBAL INDEXES;
SELECT COUNT(*) AS april FROM sales PARTITION FOR (DATE '2026-04-10');
SELECT COUNT(*) AS stage_rows FROM stage;
EOT
```

```text
APRIL
50000
STAGE_ROWS
0
```

The data is prepared in a separate table and swapped with an empty partition. `LOCK TABLE` makes the server create the partition beforehand.

## Part 5. A row out of place

```bash
sq <<'EOT'
INSERT INTO stage VALUES (1, DATE '2026-09-09', 'EU', 5);
COMMIT;
ALTER TABLE sales EXCHANGE PARTITION FOR (DATE '2026-04-10') WITH TABLE stage;
EOT
```

```text
ALTER TABLE sales EXCHANGE PARTITION FOR (DATE '2026-04-10') WITH TABLE stage
                                                                        *
ERROR at line 1:
ORA-14099: all rows in table do not qualify for specified partition
Help: https://docs.oracle.com/error-help/db/ora-14099/
```

**Check:** a row from the wrong month stopped the exchange.

## Part 6. Two keys

```bash
sq <<'EOT'
CREATE TABLE logs (id NUMBER, day DATE, host VARCHAR2(20)) PARTITION BY RANGE (day) SUBPARTITION BY HASH (host) SUBPARTITIONS 4 (PARTITION p1 VALUES LESS THAN (DATE '2026-02-01'), PARTITION p2 VALUES LESS THAN (DATE '2026-03-01'));
SELECT partition_name, COUNT(*) AS subpartitions FROM user_tab_subpartitions WHERE table_name = 'LOGS' GROUP BY partition_name ORDER BY 1;
EOT
```

```text
PARTITION_NAME,SUBPARTITIONS
P1,4
P2,4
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
