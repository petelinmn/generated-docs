---
title: "Планы выполнения: продвинутая теория"
lang: ru
track: oracle
kind: module
doc: advanced
slug: 05-execution-plans
part: 1
tags: [oracle, execution-plan, dbms-xplan, join, nested-loops, hash-join, cardinality]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Планы выполнения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Таблицы из базовой теории:

```sql
CREATE TABLE customers (id NUMBER PRIMARY KEY, city VARCHAR2(20));
CREATE TABLE orders (id NUMBER PRIMARY KEY, customer_id NUMBER NOT NULL REFERENCES customers, total NUMBER);
INSERT INTO customers SELECT level, CASE WHEN level <= 10 THEN 'Perm' ELSE 'Other' END FROM dual CONNECT BY level <= 10000;
INSERT INTO orders SELECT level, MOD(level, 10000) + 1, MOD(level, 500) FROM dual CONNECT BY level <= 200000;
COMMIT;
CREATE INDEX orders_customer_ix ON orders (customer_id);
BEGIN
  DBMS_STATS.GATHER_TABLE_STATS(USER, 'CUSTOMERS', method_opt => 'FOR ALL COLUMNS SIZE 254');
  DBMS_STATS.GATHER_TABLE_STATS(USER, 'ORDERS');
END;
/
```

## Фактический план

```sql
SET SERVEROUTPUT OFF
SET FEEDBACK OFF
SELECT /*+ GATHER_PLAN_STATISTICS */ COUNT(*) AS orders_in_perm
FROM customers c JOIN orders o ON o.customer_id = c.id WHERE c.city = 'Perm';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY_CURSOR(format => 'BASIC ALLSTATS LAST +PREDICATE'));
SET FEEDBACK ON
SET SERVEROUTPUT ON
```

```text
ORDERS_IN_PERM
--------------
           200

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
EXPLAINED SQL STATEMENT:
------------------------
SELECT /*+ GATHER_PLAN_STATISTICS */ COUNT(*) AS orders_in_perm FROM
customers c JOIN orders o ON o.customer_id = c.id WHERE c.city = 'Perm'

Plan hash value: 3101501414

----------------------------------------------------------------------------------------------------
| Id  | Operation           | Name               | Starts | E-Rows | A-Rows |   A-Time   | Buffers |
----------------------------------------------------------------------------------------------------
|   0 | SELECT STATEMENT    |                    |      1 |        |      1 |00:00:00.01 |      38 |
|   1 |  SORT AGGREGATE     |                    |      1 |      1 |      1 |00:00:00.01 |      38 |
|   2 |   NESTED LOOPS      |                    |      1 |    190 |    200 |00:00:00.01 |      38 |
|*  3 |    TABLE ACCESS FULL| CUSTOMERS          |      1 |     10 |     10 |00:00:00.01 |      30 |
|*  4 |    INDEX RANGE SCAN | ORDERS_CUSTOMER_IX |     10 |     20 |    200 |00:00:00.01 |       8 |
----------------------------------------------------------------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   3 - filter("C"."CITY"='Perm')
   4 - access("O"."CUSTOMER_ID"="C"."ID")

Note
-----
   - this is an adaptive plan
```

`Starts` — сколько раз выполнялся шаг, `E-Rows` и `A-Rows` — оценка и факт на один запуск и всего, `Buffers` — прочитано блоков. `SERVEROUTPUT` нужно выключить: иначе `DISPLAY_CURSOR` покажет служебный вызов `DBMS_OUTPUT`, а не ваш запрос.

## Nested loops против hash join

Тот же запрос с принудительным хеш-соединением:

```sql
SET SERVEROUTPUT OFF
SET FEEDBACK OFF
SELECT /*+ GATHER_PLAN_STATISTICS LEADING(c o) USE_HASH(o) */ COUNT(*) AS orders_in_perm
FROM customers c JOIN orders o ON o.customer_id = c.id WHERE c.city = 'Perm';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY_CURSOR(format => 'BASIC ALLSTATS LAST'));
SET FEEDBACK ON
SET SERVEROUTPUT ON
```

```text
ORDERS_IN_PERM
--------------
           200

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
EXPLAINED SQL STATEMENT:
------------------------
SELECT /*+ GATHER_PLAN_STATISTICS LEADING(c o) USE_HASH(o) */ COUNT(*)
AS orders_in_perm FROM customers c JOIN orders o ON o.customer_id =
c.id WHERE c.city = 'Perm'

Plan hash value: 578019539

----------------------------------------------------------------------------------------------------------------------------------
| Id  | Operation              | Name               | Starts | E-Rows | A-Rows |   A-Time   | Buffers |  OMem |  1Mem | Used-Mem |
----------------------------------------------------------------------------------------------------------------------------------
|   0 | SELECT STATEMENT       |                    |      1 |        |      1 |00:00:00.01 |     455 |       |       |          |
|   1 |  SORT AGGREGATE        |                    |      1 |      1 |      1 |00:00:00.01 |     455 |       |       |          |
|*  2 |   HASH JOIN            |                    |      1 |    190 |    200 |00:00:00.01 |     455 |  2546K|  2546K| 1220K (0)|
|*  3 |    TABLE ACCESS FULL   | CUSTOMERS          |      1 |     10 |     10 |00:00:00.01 |      30 |       |       |          |
|   4 |    INDEX FAST FULL SCAN| ORDERS_CUSTOMER_IX |      1 |    200K|    200K|00:00:00.01 |     425 |       |       |          |
----------------------------------------------------------------------------------------------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   2 - access("O"."CUSTOMER_ID"="C"."ID")
   3 - filter("C"."CITY"='Perm')
```

| | Nested loops | Hash join |
|---|---|---|
| Когда | мало строк слева и есть индекс справа | много строк, соединение по равенству |
| Здесь | 38 блоков | 455 блоков |
| Память | почти не нужна | хеш-таблица в PGA |

Nested loops прочитал в 12 раз меньше: для 10 клиентов дешевле 10 обращений по индексу, чем чтение всего индекса.

## Частые ошибки

- Судить по `Cost`, не глядя на фактические строки и буферы.
- Добавлять хинт, не поняв, почему ошиблась оценка.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [SQL Tuning Guide: Generating and Displaying Execution Plans](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/generating-and-displaying-execution-plans.html)
- [SQL Tuning Guide: Joins](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/joins.html)
- [PL/SQL Packages: DBMS_XPLAN](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_XPLAN.html)
