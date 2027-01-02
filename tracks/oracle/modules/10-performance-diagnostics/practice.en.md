---
title: "Practicum: Performance diagnostics"
lang: en
track: oracle
kind: module
doc: practice
slug: 10-performance-diagnostics
part: 2
tags: [oracle, wait-event, awr, ash, db-time, tracing, performance]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Practicum: Performance diagnostics

🌐 [Русский](practice.ru.md) · **English**

Slow work is created on purpose, and then the cause is found from waits, session history and the heaviest queries.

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
CREATE TABLE t (id NUMBER PRIMARY KEY, g NUMBER, pad VARCHAR2(200));
INSERT INTO t SELECT level, MOD(level, 100), RPAD('x', 200, 'x') FROM dual CONNECT BY level <= 100000;
COMMIT;
EOT
```

## Part 1. What a session is doing now

```bash
sq <<'EOT' &
UPDATE t SET pad = 'a' WHERE id = 1;
EXEC DBMS_SESSION.SLEEP(12)
ROLLBACK;
EOT
sleep 2
sq <<'EOT' &
EXEC DBMS_APPLICATION_INFO.SET_MODULE('billing', 'close-day')
UPDATE t SET pad = 'b' WHERE id = 1;
ROLLBACK;
EOT
sleep 5
dba <<'EOT'
SELECT s.module, s.event, s.seconds_in_wait AS seconds, (SELECT sql_text FROM v$sql q WHERE q.sql_id = s.sql_id AND ROWNUM = 1) AS sql FROM v$session s WHERE s.blocking_session IS NOT NULL;
EOT
wait
```

```text
MODULE,EVENT,SECONDS,SQL
billing,enq: TX - row lock contention,5,UPDATE t SET pad = 'b' WHERE id = 1
```

**Check:** the session labelled `billing` waits for a row lock. The application sets the label itself, and without it the search takes much longer.

## Part 2. The heaviest queries

```bash
sq <<'EOT'
DECLARE n NUMBER; BEGIN FOR i IN 1..200 LOOP SELECT COUNT(pad) INTO n FROM t WHERE g = MOD(i, 100); END LOOP; END;
/
SELECT executions AS runs, buffer_gets, ROUND(buffer_gets / executions) AS per_run, SUBSTR(sql_text, 1, 50) AS sql FROM v$sql WHERE parsing_schema_name = 'LEARN' AND command_type = 3 AND executions > 0 ORDER BY buffer_gets DESC FETCH FIRST 2 ROWS ONLY;
EOT
```

```text
RUNS,BUFFER_GETS,PER_RUN,SQL
200,616304,3082,SELECT COUNT(PAD) FROM T WHERE G = MOD(:B1 , 100)
1,132,132,SELECT /* OPT_DYN_SAMP */ /*+ ALL_ROWS IGNORE_WHER
```

## Part 3. Fixing and checking

```bash
sq <<'EOT'
CREATE INDEX ix_g ON t (g);
DECLARE n NUMBER; BEGIN FOR i IN 1..200 LOOP SELECT COUNT(*) INTO n FROM t WHERE g = MOD(i, 100); END LOOP; END;
/
SELECT executions AS runs, ROUND(buffer_gets / executions) AS per_run, SUBSTR(sql_text, 1, 50) AS sql FROM v$sql WHERE sql_text LIKE 'SELECT COUNT(*) FROM T WHERE G = %' ORDER BY last_active_time DESC FETCH FIRST 1 ROW ONLY;
EOT
```

```text
RUNS,PER_RUN,SQL
200,4,SELECT COUNT(*) FROM T WHERE G = MOD(:B1 , 100)
```

**Check:** instead of reading the whole table, a few blocks per query.

## Part 4. Where the time went

```bash
sq <<'EOT'
DECLARE n NUMBER; BEGIN SELECT COUNT(*) INTO n FROM t a, t b WHERE a.g = b.g AND a.id <= 3000; DBMS_SESSION.SLEEP(1); END;
/
SELECT stat_name, ROUND(value / 1000) AS ms FROM v$sess_time_model WHERE sid = SYS_CONTEXT('USERENV', 'SID') AND stat_name IN ('DB time', 'DB CPU') ORDER BY 1;
SELECT event, ROUND(time_waited_micro / 1000) AS ms FROM v$session_event WHERE sid = SYS_CONTEXT('USERENV', 'SID') AND wait_class <> 'Idle' ORDER BY time_waited_micro DESC FETCH FIRST 2 ROWS ONLY;
EOT
```

```text
STAT_NAME,MS
DB CPU,95
DB time,103
EVENT,MS
log file sync,19
events in waitclass Other,2
```

**Check:** the sleep is not in `DB time`: idle time says nothing about the load on the server.

## Part 5. What happened a minute ago

```bash
dba <<'EOT'
SELECT NVL(event, 'ON CPU') AS activity, COUNT(*) AS seconds FROM v$active_session_history WHERE user_id = (SELECT user_id FROM dba_users WHERE username = 'LEARN') GROUP BY event ORDER BY 2 DESC FETCH FIRST 3 ROWS ONLY;
SELECT module, COUNT(*) AS seconds FROM v$active_session_history WHERE module = 'billing' GROUP BY module;
EOT
```

```text
ACTIVITY,SECONDS
enq: TX - row lock contention,10
ON CPU,3
log file sync,2
MODULE,SECONDS
billing,10
```

**Check:** the lock is long gone, but the history remembers it. In the Enterprise edition ASH and AWR need the Diagnostics Pack licence.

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
