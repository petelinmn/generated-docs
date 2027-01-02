---
title: "Практикум: Индексы"
lang: ru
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

# Практикум: Индексы

🌐 **Русский** · [English](practice.en.md)

Для каждого запроса видно, каким способом он выполнен и сколько блоков прочитано: без индекса, с индексом и когда индекс не помогает.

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

Функция `plan` печатает операции и число прочитанных блоков.

## Часть 1. До и после

```bash
plan "SELECT COUNT(status) FROM orders WHERE customer_id = 7"
sq <<< "CREATE INDEX ix_customer ON orders (customer_id);"
plan "SELECT COUNT(status) FROM orders WHERE customer_id = 7"
```

```text
TABLE ACCESS FULL ORDERS blocks=696
INDEX RANGE SCAN IX_CUSTOMER blocks=4
```

**Проверка:** вместо сотен блоков прочитано четыре.

## Часть 2. Функция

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

**Проверка:** обычный индекс не пригодился, и таблица прочитана целиком. Индекс по выражению дал ответ за два блока.

## Часть 3. Составной индекс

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

**Проверка:** первый запрос читает малую часть индекса. Во втором нет первого столбца: при двух значениях `status` сервер просматривает индекс по частям (`SKIP SCAN`).

## Часть 4. NULL в индексе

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

**Проверка:** строки, где все столбцы индекса пусты, в индекс не попадают. Постоянная `0` вторым столбцом решает это.

## Часть 5. Уникальность с условием

Открытый заказ у покупателя может быть только один.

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

## Часть 6. Проверить, нужен ли индекс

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

Невидимый индекс обновляется, но запросы им не пользуются. Если ничего не замедлилось, его удаляют.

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
