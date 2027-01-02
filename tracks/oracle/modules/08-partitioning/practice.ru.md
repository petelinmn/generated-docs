---
title: "Практикум: Секционирование"
lang: ru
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

# Практикум: Секционирование

🌐 **Русский** · [English](practice.en.md)

Продажи делятся по месяцам: новый месяц появляется сам, старый убирается мгновенно, а индексы переживают это по-разному.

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

## Часть 1. Секции создаются сами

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

## Часть 2. Читать нужный месяц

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

**Проверка:** функция над столбцом даты заставила прочитать все секции.

## Часть 3. Локальный и глобальный индекс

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

**Проверка:** удаление месяца испортило глобальный индекс. Запрос, которому он указан подсказкой, завершился ошибкой, а без подсказки сервер молча прочитал бы всю таблицу.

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

**Проверка:** с `UPDATE GLOBAL INDEXES` индекс остался рабочим, лишние записи будут убраны позже.

## Часть 4. Мгновенная загрузка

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

Данные готовят в отдельной таблице и меняют местами с пустой секцией. `LOCK TABLE` заставляет сервер создать секцию заранее.

## Часть 5. Чужая строка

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

**Проверка:** строка не из того месяца остановила обмен.

## Часть 6. Несколько ключей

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
