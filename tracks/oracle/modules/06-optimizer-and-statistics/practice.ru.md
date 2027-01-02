---
title: "Практикум: Оптимизатор и статистика"
lang: ru
track: oracle
kind: module
doc: practice
slug: 06-optimizer-and-statistics
part: 2
tags: [oracle, optimizer, statistics, histogram, cardinality, hint, dbms-stats]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Практикум: Оптимизатор и статистика

🌐 **Русский** · [English](practice.en.md)

Сервер выбирает план по статистике. Опыты показывают, что происходит, когда её нет, когда она устарела и когда данные распределены неравномерно.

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
CREATE TABLE orders (id NUMBER, status VARCHAR2(10), pad VARCHAR2(100));
INSERT INTO orders SELECT level, CASE WHEN level <= 100 THEN 'open' ELSE 'done' END, RPAD('x', 100, 'x') FROM dual CONNECT BY level <= 50000;
COMMIT;
CREATE INDEX ix_status ON orders (status);
EOT
guess() { sq <<EOT | grep -E '^\|\*? +[1-9] ' | grep -E 'TABLE ACCESS|INDEX' | awk -F'|' '{print $3, "expected rows:", $5}' | tr -s ' '
EXPLAIN PLAN FOR SELECT /*+ dynamic_sampling(0) */ pad FROM orders WHERE status = '$1';
SELECT plan_table_output FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS'));
EOT
}
```

## Часть 1. Без гистограммы

```bash
sq <<'EOT'
EXEC DBMS_STATS.GATHER_TABLE_STATS(USER, 'ORDERS', method_opt => 'FOR ALL COLUMNS SIZE 1', no_invalidate => FALSE)
SELECT num_rows, blocks FROM user_tables WHERE table_name = 'ORDERS';
SELECT column_name, num_distinct, histogram FROM user_tab_col_statistics WHERE column_name = 'STATUS';
EOT
guess open; guess done
```

```text
NUM_ROWS,BLOCKS
50000,874
COLUMN_NAME,NUM_DISTINCT,HISTOGRAM
STATUS,2,NONE
 TABLE ACCESS FULL expected rows: 25000
 TABLE ACCESS FULL expected rows: 25000
```

**Проверка:** сервер знает только, что значений два, и для обоих ждёт половину таблицы. Для ста открытых заказов это ошибка в 250 раз.

## Часть 2. С гистограммой

```bash
sq <<< "EXEC DBMS_STATS.GATHER_TABLE_STATS(USER, 'ORDERS', method_opt => 'FOR COLUMNS SIZE 254 status', no_invalidate => FALSE)"
guess open; guess done
```

```text
 TABLE ACCESS BY INDEX ROWID BATCHED expected rows: 100
 INDEX RANGE SCAN expected rows: 100
 TABLE ACCESS FULL expected rows: 49900
```

**Проверка:** для редкого значения выбран индекс, для частого — чтение таблицы.

## Часть 3. Устаревшая статистика

```bash
sq <<'EOT'
INSERT INTO orders SELECT 50000 + level, 'new', RPAD('x', 100, 'x') FROM dual CONNECT BY level <= 30000;
COMMIT;
SELECT num_rows, stale_stats FROM user_tab_statistics WHERE table_name = 'ORDERS';
EOT
guess new
sq <<< "EXEC DBMS_STATS.GATHER_TABLE_STATS(USER, 'ORDERS', no_invalidate => FALSE)"
guess new
```

```text
NUM_ROWS,STALE_STATS
50000,YES
 TABLE ACCESS BY INDEX ROWID BATCHED expected rows: 50
 INDEX RANGE SCAN expected rows: 50
 TABLE ACCESS FULL expected rows: 30000
```

**Проверка:** значения `new` в старой статистике нет, поэтому ожидание намного меньше настоящих 30 000.

## Часть 4. Вернуть прежнюю статистику

```bash
sq <<'EOT'
SELECT COUNT(*) AS saved_versions FROM user_tab_stats_history WHERE table_name = 'ORDERS';
EXEC DBMS_STATS.RESTORE_TABLE_STATS(USER, 'ORDERS', SYSTIMESTAMP - INTERVAL '3' SECOND, no_invalidate => FALSE)
EXEC DBMS_STATS.LOCK_TABLE_STATS(USER, 'ORDERS')
EXEC DBMS_STATS.GATHER_TABLE_STATS(USER, 'ORDERS')
EOT
```

```text
SAVED_VERSIONS
3
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'ORDERS'); END;
*
ERROR at line 1:
ORA-20005: object statistics are locked (stattype = ALL)
ORA-06512: at "SYS.DBMS_STATS", line 46128
ORA-06512: at "SYS.DBMS_STATS", line 45502
ORA-06512: at "SYS.DBMS_STATS", line 9352
ORA-06512: at "SYS.DBMS_STATS", line 10758
ORA-06512: at "SYS.DBMS_STATS", line 44642
ORA-06512: at "SYS.DBMS_STATS", line 45650
ORA-06512: at "SYS.DBMS_STATS", line 46109
ORA-06512: at line 1
```

Если план испортился после сбора статистики, прежнюю версию возвращают. Закрепить её можно блокировкой: следующий сбор отклонён.

## Часть 5. Закрепить план

```bash
sq <<'EOT'
EXEC DBMS_STATS.UNLOCK_TABLE_STATS(USER, 'ORDERS')
EXEC DBMS_STATS.GATHER_TABLE_STATS(USER, 'ORDERS', no_invalidate => FALSE)
SELECT COUNT(pad) AS n FROM orders WHERE status = 'open';
EOT
dba <<'EOT'
DECLARE n PLS_INTEGER; v VARCHAR2(20);
BEGIN
  SELECT sql_id INTO v FROM v$sqlarea WHERE sql_text = 'SELECT COUNT(pad) AS n FROM orders WHERE status = ''open''';
  n := DBMS_SPM.LOAD_PLANS_FROM_CURSOR_CACHE(sql_id => v);
  DBMS_OUTPUT.PUT_LINE('plans pinned: ' || n);
END;
/
EOT
sq <<'EOT'
DROP INDEX ix_status;
CREATE INDEX ix_status ON orders (status);
SET SERVEROUTPUT OFF
SELECT COUNT(pad) AS n FROM orders WHERE status = 'open';
SELECT plan_table_output FROM TABLE(DBMS_XPLAN.DISPLAY_CURSOR(format => 'BASIC +NOTE'));
EOT
```

```text
N
100
N
100
PLAN_TABLE_OUTPUT
EXPLAINED SQL STATEMENT:
------------------------
SELECT COUNT(pad) AS n FROM orders WHERE status = 'open'
Plan hash value: 1898829724
----------------------------------------------------------
| Id  | Operation                            | Name      |
----------------------------------------------------------
|   0 | SELECT STATEMENT                     |           |
|   1 |  SORT AGGREGATE                      |           |
|   2 |   TABLE ACCESS BY INDEX ROWID BATCHED| ORDERS    |
|   3 |    INDEX RANGE SCAN                  | IX_STATUS |
----------------------------------------------------------
Note
-----
   - SQL plan baseline SQL_PLAN_73a0rqbz9n4hu97f2c423 used for this statement
```

**Проверка:** в примечании к плану указано, что использован сохранённый план (`SQL plan baseline`).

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
