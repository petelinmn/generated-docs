---
title: "Практикум: Таблицы и типы данных"
lang: ru
track: oracle
kind: module
doc: practice
slug: 02-tables-and-data-types
part: 1
tags: [oracle, data-types, null, sequence, identity, constraints, ddl, temporary-table]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Практикум: Таблицы и типы данных

🌐 **Русский** · [English](practice.en.md)

Типы и ограничения проверяются на данных, которые обычно удивляют: пустая строка, время в дате, откат после DDL.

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

## Часть 1. Пустая строка

```bash
sq <<'EOT'
CREATE TABLE t (id NUMBER, name VARCHAR2(10));
INSERT INTO t VALUES (1, '');
INSERT INTO t VALUES (2, 'a');
SELECT COUNT(*) AS equal_empty FROM t WHERE name = '';
SELECT COUNT(*) AS is_null FROM t WHERE name IS NULL;
SELECT 'x' || NULL || 'y' AS joined FROM dual;
EOT
```

```text
EQUAL_EMPTY
0
IS_NULL
1
JOINED
xy
```

**Проверка:** пустая строка — это `NULL`, поэтому сравнение с `''` ничего не находит.

## Часть 2. Числа

```bash
sq <<'EOT'
CREATE TABLE n (price NUMBER(5,2));
INSERT INTO n VALUES (1.239);
INSERT INTO n VALUES (999.99);
INSERT INTO n VALUES (1000);
SELECT price FROM n;
SELECT CASE WHEN 0.1 + 0.2 = 0.3 THEN 'equal' ELSE 'not equal' END AS as_number, CASE WHEN 0.1d + 0.2d = 0.3d THEN 'equal' ELSE 'not equal' END AS as_double FROM dual;
EOT
```

```text
INSERT INTO n VALUES (1000)
                      *
ERROR at line 1:
ORA-01438: value 1000 greater than specified precision (5, 2) for column
Help: https://docs.oracle.com/error-help/db/ora-01438/
PRICE
1.24
999.99
AS_NUMBER,AS_DOUBLE
equal,not equal
```

**Проверка:** лишние знаки округлены без ошибки, а слишком большое число отклонено.

## Часть 3. Дата со временем

```bash
sq <<'EOT'
CREATE TABLE o (id NUMBER, created DATE);
INSERT INTO o VALUES (1, DATE '2026-03-01');
INSERT INTO o VALUES (2, TO_DATE('2026-03-01 15:30', 'YYYY-MM-DD HH24:MI'));
SELECT COUNT(*) AS by_equality FROM o WHERE created = DATE '2026-03-01';
SELECT COUNT(*) AS by_range FROM o WHERE created >= DATE '2026-03-01' AND created < DATE '2026-03-02';
SELECT TO_CHAR(ADD_MONTHS(DATE '2026-01-31', 1), 'YYYY-MM-DD') AS next_month FROM dual;
EOT
```

```text
BY_EQUALITY
1
BY_RANGE
2
NEXT_MONTH
2026-02-28
```

**Проверка:** `DATE` хранит и время: сравнение на равенство потеряло заказ в 15:30.

## Часть 4. Ограничения

```bash
sq <<'EOT'
CREATE TABLE customers (id NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY, email VARCHAR2(50) CONSTRAINT uq_email UNIQUE);
CREATE TABLE orders (id NUMBER PRIMARY KEY, customer_id NUMBER NOT NULL CONSTRAINT fk_customer REFERENCES customers, total NUMBER CONSTRAINT ck_total CHECK (total >= 0));
INSERT INTO customers (email) VALUES ('a@example.com');
INSERT INTO customers (email) VALUES (NULL);
INSERT INTO customers (email) VALUES (NULL);
INSERT INTO customers (email) VALUES ('a@example.com');
INSERT INTO orders VALUES (1, 99, 5);
INSERT INTO orders VALUES (1, 1, -5);
SELECT COUNT(*) AS customers FROM customers;
EOT
```

```text
INSERT INTO customers (email) VALUES ('a@example.com')
*
ERROR at line 1:
ORA-00001: unique constraint (LEARN.UQ_EMAIL) violated on table LEARN.CUSTOMERS
columns (EMAIL)
ORA-03301: (ORA-00001 details) row with column values (EMAIL:'a@example.com')
already exists
Help: https://docs.oracle.com/error-help/db/ora-00001/
INSERT INTO orders VALUES (1, 99, 5)
*
ERROR at line 1:
ORA-02291: integrity constraint (LEARN.FK_CUSTOMER) violated - parent key not
found
Help: https://docs.oracle.com/error-help/db/ora-02291/
INSERT INTO orders VALUES (1, 1, -5)
*
ERROR at line 1:
ORA-02290: check constraint (LEARN.CK_TOTAL) violated
Help: https://docs.oracle.com/error-help/db/ora-02290/
CUSTOMERS
3
```

**Проверка:** `NULL` в уникальном столбце может повторяться.

## Часть 5. DDL фиксирует транзакцию

```bash
sq <<'EOT'
INSERT INTO orders VALUES (10, 1, 50);
CREATE TABLE other (id NUMBER);
ROLLBACK;
SELECT COUNT(*) AS orders_after_rollback FROM orders;
EOT
```

```text
ORDERS_AFTER_ROLLBACK
1
```

**Проверка:** откат ничего не отменил: `CREATE TABLE` зафиксировал вставку.

## Часть 6. Отложенная проверка

```bash
sq <<'EOT'
CREATE TABLE child (id NUMBER, parent_id NUMBER CONSTRAINT fk_parent REFERENCES customers DEFERRABLE INITIALLY DEFERRED);
INSERT INTO child VALUES (1, 777);
SELECT COUNT(*) AS accepted_for_now FROM child;
COMMIT;
SELECT COUNT(*) AS after_commit FROM child;
EOT
```

```text
ACCEPTED_FOR_NOW
1
COMMIT
*
ERROR at line 1:
ORA-02091: transaction rolled back
ORA-02291: integrity constraint (LEARN.FK_PARENT) violated - parent key not
found
Help: https://docs.oracle.com/error-help/db/ora-02091/
AFTER_COMMIT
0
```

**Проверка:** ошибка появилась только при `COMMIT`, и транзакция отменена целиком.

## Часть 7. Временная таблица

```bash
sq <<'EOT'
CREATE GLOBAL TEMPORARY TABLE tmp (id NUMBER) ON COMMIT DELETE ROWS;
INSERT INTO tmp VALUES (1);
SELECT COUNT(*) AS before_commit FROM tmp;
COMMIT;
SELECT COUNT(*) AS after_commit FROM tmp;
EOT
```

```text
BEFORE_COMMIT
1
AFTER_COMMIT
0
```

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
