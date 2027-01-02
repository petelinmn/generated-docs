---
title: "Практикум: Транзакции и undo"
lang: ru
track: oracle
kind: module
doc: practice
slug: 03-transactions-and-undo
part: 1
tags: [oracle, transaction, mvcc, undo, isolation-level, lock, deadlock, flashback]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Практикум: Транзакции и undo

🌐 **Русский** · [English](practice.en.md)

Два сеанса работают с одними строками: читатель не ждёт, писатель ждёт, а взаимная блокировка разрешается сервером.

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

```bash
sq <<'EOT'
CREATE TABLE acc (id NUMBER PRIMARY KEY, sum NUMBER NOT NULL);
INSERT INTO acc VALUES (1, 100);
INSERT INTO acc VALUES (2, 100);
COMMIT;
EOT
```

Второй сеанс изображает та же функция, запущенная в фоне через `&`.

## Часть 1. Читатель не ждёт

```bash
sq <<'EOT' &
UPDATE acc SET sum = 50 WHERE id = 1;
EXEC DBMS_SESSION.SLEEP(6);
ROLLBACK;
EOT
sleep 3
sq <<< "SELECT sum FROM acc WHERE id = 1;"
wait
```

```text
SUM
100
```

**Проверка:** прочитано последнее зафиксированное значение, хотя строка уже изменена другим сеансом.

## Часть 2. Писатель ждёт

```bash
sq <<'EOT' &
UPDATE acc SET sum = sum - 10 WHERE id = 1;
EXEC DBMS_SESSION.SLEEP(6);
COMMIT;
EOT
sleep 2
sq <<'EOT' &
UPDATE acc SET sum = sum - 10 WHERE id = 1;
COMMIT;
EOT
sleep 2
sq <<'EOT'
SELECT w.event, w.seconds_in_wait, b.state AS blocker_state FROM v$session w JOIN v$session b ON b.sid = w.blocking_session WHERE w.username = 'LEARN';
SELECT id FROM acc WHERE id = 1 FOR UPDATE NOWAIT;
SELECT id FROM acc FOR UPDATE SKIP LOCKED;
ROLLBACK;
EOT
wait; sq <<< "SELECT sum FROM acc WHERE id = 1;"
```

```text
EVENT,SECONDS_IN_WAIT,BLOCKER_STATE
enq: TX - row lock contention,2,WAITING
SELECT id FROM acc WHERE id = 1 FOR UPDATE NOWAIT
               *
ERROR at line 1:
ORA-00054: Failed to acquire a lock (Type: "TX", Name: "Transaction",
Description: "Lock held by a transaction to allow other transactions to wait
for it") because it is currently held by another session. The resource being
locked can be identified by 524319 ("usn<<16 | slot") and 519 ("sequence")
ORA-40097: Failure to acquire row lock, currently held by transaction ID
8.31.519
Help: https://docs.oracle.com/error-help/db/ora-00054/
ID
2
SUM
80
```

**Проверка:** видно, кто кого ждёт; `NOWAIT` сразу вернул ошибку, `SKIP LOCKED` взял только свободную строку. Оба списания сохранились.

## Часть 3. Потерянное изменение

```bash
take() { sq <<EOT
DECLARE s NUMBER; BEGIN SELECT sum INTO s FROM acc WHERE id = 2 $1; DBMS_SESSION.SLEEP(3); UPDATE acc SET sum = s - 10 WHERE id = 2; COMMIT; END;
/
EOT
}
take & take & wait; sq <<< "SELECT sum AS lost_update FROM acc WHERE id = 2;"
take "FOR UPDATE" & take "FOR UPDATE" & wait; sq <<< "SELECT sum AS correct FROM acc WHERE id = 2;"
```

```text
LOST_UPDATE
90
CORRECT
70
```

**Проверка:** без `FOR UPDATE` два списания дали 90 вместо 80. С блокировкой при чтении сняты оба: 70.

## Часть 4. Взаимная блокировка

```bash
pair() { sq <<EOT
UPDATE acc SET sum = sum + 1 WHERE id = $1;
EXEC DBMS_SESSION.SLEEP(3);
UPDATE acc SET sum = sum + 1 WHERE id = $2;
COMMIT;
EOT
}
{ pair 1 2 & pair 2 1 & wait; } | grep ORA-
```

```text
ORA-00060: deadlock detected while waiting for resource
```

**Проверка:** отменена одна команда, а не вся транзакция. Поэтому приложение после `ORA-00060` само делает `ROLLBACK` и повторяет.

## Часть 5. Снимок на всю транзакцию

```bash
sq <<'EOT' &
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
SELECT sum AS first_read FROM acc WHERE id = 1;
EXEC DBMS_SESSION.SLEEP(5);
SELECT sum AS second_read FROM acc WHERE id = 1;
UPDATE acc SET sum = 0 WHERE id = 1;
EOT
sleep 3; sq <<< "UPDATE acc SET sum = 555 WHERE id = 1;
COMMIT;"
wait
```

```text
FIRST_READ
81
SECOND_READ
81
UPDATE acc SET sum = 0 WHERE id = 1
       *
ERROR at line 1:
ORA-08177: can't serialize access for this transaction
Help: https://docs.oracle.com/error-help/db/ora-08177/
```

**Проверка:** оба чтения одинаковы, а попытка изменить чужую новую версию закончилась `ORA-08177`.

## Часть 6. Вернуться в прошлое

```bash
SCN=$(sq <<< "SELECT TO_CHAR(current_scn) AS scn FROM v\$database;" | tail -1)
sleep 3
sq <<EOT
DELETE FROM acc;
COMMIT;
SELECT COUNT(*) AS now FROM acc;
SELECT COUNT(*) AS before_delete FROM acc AS OF SCN $SCN;
INSERT INTO acc SELECT * FROM acc AS OF SCN $SCN;
COMMIT;
SELECT COUNT(*) AS restored FROM acc;
EOT
```

```text
NOW
0
BEFORE_DELETE
2
RESTORED
2
```

**Проверка:** удалённые и зафиксированные строки возвращены из undo. Он хранится ограниченное время, поэтому действовать нужно сразу.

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
