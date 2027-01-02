---
title: "Практикум: Redo и восстановление"
lang: ru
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

# Практикум: Redo и восстановление

🌐 **Русский** · [English](practice.en.md)

Измеряется, сколько журнала пишет каждая операция, затем сервер убивается посреди работы, и видно, какие данные уцелели.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker, терминал bash (в Windows — Git Bash) и около 3 ГБ памяти. Первый запуск занимает около минуты. Функция `sq` выполняет SQL пользователем `learn`, `dba` — администратором; обе печатают таблицы в виде CSV, чтобы вывод был коротким.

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

## Часть 1. Группы журнала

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

**Проверка:** запись перешла в следующую группу, предыдущая ещё нужна для восстановления (`ACTIVE`).

## Часть 2. Сколько пишет операция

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

**Проверка:** откат тоже пишет в журнал: он выполняет обратные изменения.

## Часть 3. Частый COMMIT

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

## Часть 4. Убить сервер

Первый сеанс фиксирует строку, второй оставляет транзакцию открытой.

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

**Проверка:** после аварийной остановки зафиксированная строка на месте, незавершённая исчезла.

## Часть 5. Что записано о восстановлении

```bash
MSYS_NO_PATHCONV=1 docker exec oracle-practice bash -c 'grep -hoE "(Beginning|Completed) crash recovery.*|[0-9]+ data blocks read, [0-9]+ data blocks written, [0-9]+ redo k-bytes read" $(find /opt/oracle/diag -name "alert_*.log") | tail -3'
```

```text
Beginning crash recovery of 1 threads
Completed crash recovery at
8508 data blocks read, 8508 data blocks written, 72194 redo k-bytes read
```

Сначала применён журнал, затем отменены незавершённые транзакции.

## Часть 6. Загрузка почти без журнала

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

При `FORCE_LOGGING = YES` сервер пишет журнал даже для таблиц `NOLOGGING`: иначе копии и резервный сервер останутся без этих данных.

## Убрать за собой

```bash
docker rm -f -v oracle-practice
```

```text
oracle-practice
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
