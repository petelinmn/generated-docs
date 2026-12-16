---
title: "Индексы: продвинутая теория"
lang: ru
track: oracle
kind: module
doc: advanced
slug: 04-indexes
part: 1
tags: [oracle, index, b-tree, composite-index, function-based-index, clustering-factor, execution-plan, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Индексы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Таблица `orders` из базовой теории:

```sql
CREATE TABLE orders (
  id NUMBER PRIMARY KEY, customer_id NUMBER NOT NULL, status VARCHAR2(10) NOT NULL,
  created DATE NOT NULL, email VARCHAR2(50), pad VARCHAR2(100));
INSERT INTO orders
SELECT level, MOD(level, 1000),
       CASE WHEN MOD(level, 100) = 0 THEN 'new' ELSE 'done' END,
       DATE '2026-01-01' + MOD(level, 365), 'user' || level || '@example.com', RPAD('x', 100, 'x')
FROM dual CONNECT BY level <= 100000;
COMMIT;
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'ORDERS'); END;
/
```

## Составной индекс

```sql
CREATE INDEX orders_status_created_ix ON orders (status, created);
EXPLAIN PLAN FOR SELECT COUNT(*) FROM orders WHERE status = 'new' AND created >= DATE '2026-12-01';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
EXPLAIN PLAN FOR SELECT COUNT(*) FROM orders WHERE created = DATE '2026-12-01';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
```

```text
Index created.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 1114916037

------------------------------------------------------
| Id  | Operation         | Name                     |
------------------------------------------------------
|   0 | SELECT STATEMENT  |                          |
|   1 |  SORT AGGREGATE   |                          |
|*  2 |   INDEX RANGE SCAN| ORDERS_STATUS_CREATED_IX |
------------------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   2 - access("STATUS"='new' AND "CREATED">=TO_DATE(' 2026-12-01
              00:00:00', 'syyyy-mm-dd hh24:mi:ss'))

15 rows selected.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 4034578735

-----------------------------------------------------
| Id  | Operation        | Name                     |
-----------------------------------------------------
|   0 | SELECT STATEMENT |                          |
|   1 |  SORT AGGREGATE  |                          |
|*  2 |   INDEX SKIP SCAN| ORDERS_STATUS_CREATED_IX |
-----------------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   2 - access("CREATED"=TO_DATE(' 2026-12-01 00:00:00', 'syyyy-mm-dd
              hh24:mi:ss'))
       filter("CREATED"=TO_DATE(' 2026-12-01 00:00:00', 'syyyy-mm-dd
              hh24:mi:ss'))

17 rows selected.
```

Индекс `(status, created)` отлично работает, когда задан первый столбец: равенство по нему и диапазон по второму — оба в `access`. Без первого столбца возможен **skip scan**: Oracle перебирает значения первого столбца; это выгодно, только когда их мало.

## `NULL`

```sql
CREATE TABLE n (a NUMBER, b NUMBER);
CREATE INDEX n_a_ix ON n (a);
INSERT INTO n SELECT CASE WHEN MOD(level, 1000) <> 0 THEN level END, level FROM dual CONNECT BY level <= 100000;
COMMIT;
BEGIN DBMS_STATS.GATHER_TABLE_STATS(USER, 'N'); END;
/
EXPLAIN PLAN FOR SELECT * FROM n WHERE a IS NULL;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
CREATE INDEX n_a_nulls_ix ON n (a, 0);
EXPLAIN PLAN FOR SELECT * FROM n WHERE a IS NULL;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
```

```text
Table created.

Index created.

100000 rows created.

Commit complete.

PL/SQL procedure successfully completed.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 1014399555

----------------------------------
| Id  | Operation         | Name |
----------------------------------
|   0 | SELECT STATEMENT  |      |
|*  1 |  TABLE ACCESS FULL| N    |
----------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   1 - filter("A" IS NULL)

13 rows selected.

Index created.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 3603944303

------------------------------------------------------------
| Id  | Operation                           | Name         |
------------------------------------------------------------
|   0 | SELECT STATEMENT                    |              |
|   1 |  TABLE ACCESS BY INDEX ROWID BATCHED| N            |
|*  2 |   INDEX RANGE SCAN                  | N_A_NULLS_IX |
------------------------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   2 - access("A" IS NULL)

14 rows selected.
```

Строки, у которых **все** столбцы ключа `NULL`, в B-дерево не входят, поэтому `IS NULL` по одностолбцовому индексу не ищется. Добавка константы `(a, 0)` делает ключ непустым.

## Уникальность с условием

```sql
CREATE TABLE users_t (id NUMBER, email VARCHAR2(50), deleted CHAR(1));
CREATE UNIQUE INDEX users_live_email_ix ON users_t (CASE WHEN deleted IS NULL THEN LOWER(email) END);
INSERT INTO users_t VALUES (1, 'a@x.io', NULL);
INSERT INTO users_t VALUES (2, 'A@X.IO', 'Y');
INSERT INTO users_t VALUES (3, 'A@x.io', NULL);
```

```text
Table created.

Index created.

1 row created.

1 row created.

INSERT INTO users_t VALUES (3, 'A@x.io', NULL)
*
ERROR at line 1:
ORA-00001: unique constraint (LEARN.USERS_LIVE_EMAIL_IX) violated on table LEARN.USERS_T columns (SYS_NC00004$)
ORA-03301: (ORA-00001 details) row with column values (SYS_NC00004$:'a@x.io') already exists
Help: https://docs.oracle.com/error-help/db/ora-00001/
```

Для «удалённых» строк выражение даёт `NULL`, и они не участвуют в уникальности — так получают частичный уникальный индекс.

## Частые ошибки

- Индекс на каждый столбец «на всякий случай»: каждый замедляет `INSERT`, `UPDATE` и `DELETE`.
- Индекс с малоселективным первым столбцом там, где запросы задают другой.
- Нет индекса по внешнему ключу (см. [модуль 03](../03-transactions-and-undo/advanced.ru.md)).

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Database Concepts: Indexes and Index-Organized Tables](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/indexes-and-index-organized-tables.html)
- [SQL Language Reference: CREATE INDEX](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-INDEX.html)
