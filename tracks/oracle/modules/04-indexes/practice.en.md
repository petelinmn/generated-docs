---
title: "Practicum: Indexes"
lang: en
track: oracle
kind: module
doc: practice
slug: 04-indexes
part: 1
tags: [oracle, index, b-tree, composite-index, function-based-index, clustering-factor, execution-plan, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Practicum: Indexes

🌐 [Русский](practice.ru.md) · **English**

For every query it is seen how it was executed and how many blocks were read: without an index, with an index and when an index does not help.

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

```bash
sq <<'EOT'
CREATE TABLE orders (id NUMBER PRIMARY KEY, customer_id NUMBER NOT NULL, status VARCHAR2(10) NOT NULL, email VARCHAR2(40), paid DATE);
INSERT INTO orders SELECT level, MOD(level, 2000), CASE MOD(level, 100) WHEN 0 THEN 'open' ELSE 'done' END, 'User' || level || '@example.com', CASE MOD(level, 50) WHEN 0 THEN NULL ELSE DATE '2026-01-01' + MOD(level, 300) END FROM dual CONNECT BY level <= 100000;
COMMIT;
EXEC DBMS_STATS.GATHER_TABLE_STATS(USER, 'ORDERS')
EOT
plan() { sq <<EOT | grep -E '^\|\*? +[0-9]+ ' | grep -vE 'SELECT STATEMENT|SORT AGG' | awk -F'|' '{gsub(/^ +| +$/,"",$3); gsub(/ /,"",$4); gsub(/ /,"",$NF); gsub(/ /,"",$(NF-1)); print $3, $4, "blocks=" $(NF-1)}'
ALTER SESSION SET statistics_level = ALL;
SET SERVEROUTPUT OFF
$1;
SELECT plan_table_output FROM TABLE(DBMS_XPLAN.DISPLAY_CURSOR(format => 'ALLSTATS LAST'));
EOT
}
```

The `plan` function prints the operations and the number of blocks read.

## Part 1. Before and after

```bash
plan "SELECT COUNT(status) FROM orders WHERE customer_id = 7"
sq <<< "CREATE INDEX ix_customer ON orders (customer_id);"
plan "SELECT COUNT(status) FROM orders WHERE customer_id = 7"
```

```text
TABLE ACCESS FULL ORDERS blocks=696
INDEX RANGE SCAN IX_CUSTOMER blocks=4
```

**Check:** four blocks were read instead of hundreds.

## Part 2. A function

```bash
sq <<< "CREATE INDEX ix_email ON orders (email);"
plan "SELECT COUNT(*) FROM orders WHERE LOWER(email) = 'user5@example.com'"
sq <<< "CREATE INDEX ix_email_lower ON orders (LOWER(email));"
plan "SELECT COUNT(*) FROM orders WHERE LOWER(email) = 'user5@example.com'"
```

```text
TABLE ACCESS FULL ORDERS blocks=696
INDEX RANGE SCAN IX_EMAIL_LOWER blocks=2
```

**Check:** the plain index was of no use, and the whole table was read. The index on the expression answered in two blocks.

## Part 3. A compound index

```bash
sq <<'EOT'
DROP INDEX ix_customer;
CREATE INDEX ix_status_customer ON orders (status, customer_id);
EOT
plan "SELECT COUNT(*) FROM orders WHERE status = 'open' AND customer_id < 500"
plan "SELECT COUNT(*) FROM orders WHERE customer_id = 7"
```

```text
INDEX RANGE SCAN IX_STATUS_CUSTOMER blocks=1
INDEX SKIP SCAN IX_STATUS_CUSTOMER blocks=9
```

**Check:** the first query reads a small part of the index. The second lacks the first column: with two values of `status` the server goes through the index in parts (`SKIP SCAN`).

## Part 4. NULL in an index

```bash
sq <<< "CREATE INDEX ix_paid ON orders (paid);"
plan "SELECT COUNT(*) FROM orders WHERE paid IS NULL"
sq <<< "CREATE INDEX ix_paid_null ON orders (paid, 0);"
plan "SELECT COUNT(*) FROM orders WHERE paid IS NULL"
```

```text
TABLE ACCESS FULL ORDERS blocks=696
INDEX RANGE SCAN IX_PAID_NULL blocks=10
```

**Check:** rows where all index columns are empty are not in the index. The constant `0` as a second column solves it.

## Part 5. Uniqueness with a condition

A customer may have only one open order.

```bash
sq <<'EOT'
CREATE TABLE carts (id NUMBER, customer_id NUMBER, status VARCHAR2(10));
CREATE UNIQUE INDEX ux_open ON carts (CASE status WHEN 'open' THEN customer_id END);
INSERT INTO carts VALUES (1, 7, 'done');
INSERT INTO carts VALUES (2, 7, 'done');
INSERT INTO carts VALUES (3, 7, 'open');
INSERT INTO carts VALUES (4, 7, 'open');
EOT
```

```text
INSERT INTO carts VALUES (4, 7, 'open')
*
ERROR at line 1:
ORA-00001: unique constraint (LEARN.UX_OPEN) violated on table LEARN.CARTS
columns (SYS_NC00004$)
ORA-03301: (ORA-00001 details) row with column values (SYS_NC00004$:7) already
exists
Help: https://docs.oracle.com/error-help/db/ora-00001/
```

## Part 6. Checking whether an index is needed

```bash
sq <<'EOT'
ALTER INDEX ix_email INVISIBLE;
SELECT index_name, visibility, leaf_blocks FROM user_indexes WHERE table_name = 'ORDERS' ORDER BY leaf_blocks DESC, index_name;
DROP INDEX ix_email;
EOT
```

```text
INDEX_NAME,VISIBILITY,LEAF_BLOCKS
IX_EMAIL,INVISIBLE,459
IX_EMAIL_LOWER,VISIBLE,459
IX_PAID_NULL,VISIBLE,292
IX_STATUS_CUSTOMER,VISIBLE,278
IX_PAID,VISIBLE,260
SYS_C008830,VISIBLE,187
```

An invisible index is kept up to date, but queries do not use it. If nothing slowed down, it is dropped.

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
