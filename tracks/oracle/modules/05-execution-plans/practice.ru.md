---
title: "Практикум: Планы выполнения"
lang: ru
track: oracle
kind: module
doc: practice
slug: 05-execution-plans
part: 1
tags: [oracle, execution-plan, dbms-xplan, join, nested-loops, hash-join, cardinality]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Практикум: Планы выполнения

🌐 **Русский** · [English](practice.en.md)

План запроса сначала предсказывается, затем сравнивается с тем, что произошло на самом деле.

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
CREATE TABLE customers (id NUMBER PRIMARY KEY, city VARCHAR2(20));
CREATE TABLE orders (id NUMBER PRIMARY KEY, customer_id NUMBER NOT NULL, total NUMBER);
INSERT INTO customers SELECT level, CASE WHEN level <= 10 THEN 'Riga' ELSE 'Oslo' END FROM dual CONNECT BY level <= 10000;
INSERT INTO orders SELECT level, MOD(level, 10000) + 1, MOD(level, 500) FROM dual CONNECT BY level <= 200000;
COMMIT;
CREATE INDEX ix_customer ON orders (customer_id);
EXEC DBMS_STATS.GATHER_TABLE_STATS(USER, 'CUSTOMERS', method_opt => 'FOR ALL COLUMNS SIZE 254')
EXEC DBMS_STATS.GATHER_TABLE_STATS(USER, 'ORDERS')
EOT
```

## Часть 1. Предсказание

```bash
sq <<'EOT'
EXPLAIN PLAN FOR SELECT c.city, o.total FROM customers c JOIN orders o ON o.customer_id = c.id WHERE c.id = 7;
SELECT plan_table_output FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +PREDICATE -NOTE'));
EOT
```

```text
PLAN_TABLE_OUTPUT
Plan hash value: 2841171226
--------------------------------------------------------------------
| Id  | Operation                            | Name        | Rows  |
--------------------------------------------------------------------
|   0 | SELECT STATEMENT                     |             |    20 |
|   1 |  NESTED LOOPS                        |             |    20 |
|   2 |   TABLE ACCESS BY INDEX ROWID        | CUSTOMERS   |     1 |
|*  3 |    INDEX UNIQUE SCAN                 | SYS_C008828 |     1 |
|   4 |   TABLE ACCESS BY INDEX ROWID BATCHED| ORDERS      |    20 |
|*  5 |    INDEX RANGE SCAN                  | IX_CUSTOMER |    20 |
--------------------------------------------------------------------
Predicate Information (identified by operation id):
---------------------------------------------------
   3 - access("C"."ID"=7)
   5 - access("O"."CUSTOMER_ID"=7)
```

План читают изнутри: сначала самые глубокие строки. Запрос при этом не выполнялся.

## Часть 2. Что было на самом деле

```bash
actual() { sq <<EOT | grep -E '^\|'
SET SERVEROUTPUT OFF
$1;
SELECT plan_table_output FROM TABLE(DBMS_XPLAN.DISPLAY_CURSOR(format => 'BASIC ROWSTATS LAST IOSTATS'));
EOT
}
actual "SELECT /*+ GATHER_PLAN_STATISTICS */ COUNT(*) FROM customers c JOIN orders o ON o.customer_id = c.id WHERE c.city = 'Riga'"
actual "SELECT /*+ GATHER_PLAN_STATISTICS */ COUNT(*) FROM customers c JOIN orders o ON o.customer_id = c.id WHERE c.city = 'Oslo'"
```

```text
| Id  | Operation           | Name        | Starts | E-Rows | A-Rows | Buffers |
|   0 | SELECT STATEMENT    |             |      1 |        |      1 |      30 |
|   1 |  SORT AGGREGATE     |             |      1 |      1 |      1 |      30 |
|   2 |   NESTED LOOPS      |             |      1 |    190 |    200 |      30 |
|*  3 |    TABLE ACCESS FULL| CUSTOMERS   |      1 |     10 |     10 |      22 |
|*  4 |    INDEX RANGE SCAN | IX_CUSTOMER |     10 |     20 |    200 |       8 |
| Id  | Operation              | Name        | Starts | E-Rows | A-Rows | Buffers |
|   0 | SELECT STATEMENT       |             |      1 |        |      1 |     447 |
|   1 |  SORT AGGREGATE        |             |      1 |      1 |      1 |     447 |
|*  2 |   HASH JOIN            |             |      1 |    199K|    199K|     447 |
|*  3 |    TABLE ACCESS FULL   | CUSTOMERS   |      1 |   9990 |   9990 |      22 |
|   4 |    INDEX FAST FULL SCAN| IX_CUSTOMER |      1 |    200K|    200K|     425 |
```

**Проверка:** для десяти покупателей выбран поиск по индексу, для почти всех — чтение таблиц целиком и соединение через хеш. Ожидание `E-Rows` близко к факту `A-Rows`.

## Часть 3. Плохой план насильно

```bash
actual "SELECT /*+ GATHER_PLAN_STATISTICS LEADING(c o) USE_NL(o) INDEX(o ix_customer) */ SUM(o.total) FROM customers c JOIN orders o ON o.customer_id = c.id WHERE c.city = 'Oslo'"
```

```text
| Id  | Operation                     | Name        | Starts | E-Rows | A-Rows | Buffers |
|   0 | SELECT STATEMENT              |             |      1 |        |      1 |     202K|
|   1 |  SORT AGGREGATE               |             |      1 |      1 |      1 |     202K|
|   2 |   NESTED LOOPS                |             |      1 |    199K|    199K|     202K|
|   3 |    NESTED LOOPS               |             |      1 |    199K|    199K|    2981 |
|*  4 |     TABLE ACCESS FULL         | CUSTOMERS   |      1 |   9990 |   9990 |      22 |
|*  5 |     INDEX RANGE SCAN          | IX_CUSTOMER |   9990 |     20 |    199K|    2959 |
|   6 |    TABLE ACCESS BY INDEX ROWID| ORDERS      |    199K|     20 |    199K|     199K|
```

**Проверка:** сравните `Buffers`: индекс для большинства строк прочитал во много раз больше блоков. Полное чтение таблицы не всегда плохо.

## Часть 4. Ошибка в оценке

```bash
sq <<'EOT'
CREATE TABLE cars (id NUMBER, make VARCHAR2(10), model VARCHAR2(10));
INSERT INTO cars SELECT level, 'M' || MOD(level, 20), 'X' || MOD(level, 20) FROM dual CONNECT BY level <= 20000;
COMMIT;
EXEC DBMS_STATS.GATHER_TABLE_STATS(USER, 'CARS')
EOT
actual "SELECT /*+ GATHER_PLAN_STATISTICS */ COUNT(*) FROM cars WHERE make = 'M7' AND model = 'X7'"
sq <<'EOT'
SELECT DBMS_STATS.CREATE_EXTENDED_STATS(USER, 'CARS', '(MAKE, MODEL)') IS NOT NULL AS created FROM dual;
EXEC DBMS_STATS.GATHER_TABLE_STATS(USER, 'CARS', method_opt => 'FOR ALL COLUMNS SIZE 1', no_invalidate => FALSE)
EOT
actual "SELECT /*+ GATHER_PLAN_STATISTICS */ COUNT(*) FROM cars WHERE make = 'M7' AND model = 'X7'"
```

```text
| Id  | Operation          | Name | Starts | E-Rows | A-Rows | Buffers |
|   0 | SELECT STATEMENT   |      |      1 |        |      1 |      52 |
|   1 |  SORT AGGREGATE    |      |      1 |      1 |      1 |      52 |
|*  2 |   TABLE ACCESS FULL| CARS |      1 |     50 |   1000 |      52 |
CREATED
TRUE
| Id  | Operation          | Name | Starts | E-Rows | A-Rows | Buffers |
|   0 | SELECT STATEMENT   |      |      1 |        |      1 |      52 |
|   1 |  SORT AGGREGATE    |      |      1 |      1 |      1 |      52 |
|*  2 |   TABLE ACCESS FULL| CARS |      1 |   1000 |   1000 |      52 |
```

**Проверка:** сервер считал марку и модель независимыми и ошибся в 20 раз. Статистика по паре столбцов исправила оценку.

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
