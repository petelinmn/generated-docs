---
title: "Индексы: базовая теория"
lang: ru
track: oracle
kind: module
doc: basics
slug: 04-indexes
part: 1
tags: [oracle, index, b-tree, composite-index, function-based-index, clustering-factor, execution-plan, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Индексы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Архитектура Oracle](../01-architecture/basics.ru.md), [SQL: индексы](../../../sql/modules/10-indexes/basics.ru.md) · **Время:** ~4 ч

Модуль о том, когда индекс используется, когда нет и почему. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Данные примера

100 000 заказов, по 100 на каждого клиента.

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

```text
Table created.

100000 rows created.

Commit complete.

PL/SQL procedure successfully completed.
```

## Без индекса и с индексом

```sql
EXPLAIN PLAN FOR SELECT * FROM orders WHERE customer_id = 42;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +PREDICATE'));
```

```text
Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 1275100350

--------------------------------------------
| Id  | Operation         | Name   | Rows  |
--------------------------------------------
|   0 | SELECT STATEMENT  |        |   100 |
|*  1 |  TABLE ACCESS FULL| ORDERS |   100 |
--------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   1 - filter("CUSTOMER_ID"=42)

13 rows selected.
```

```sql
CREATE INDEX orders_customer_ix ON orders (customer_id);
EXPLAIN PLAN FOR SELECT * FROM orders WHERE customer_id = 42;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +PREDICATE'));
```

```text
Index created.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 3735722497

--------------------------------------------------------------------------
| Id  | Operation                           | Name               | Rows  |
--------------------------------------------------------------------------
|   0 | SELECT STATEMENT                    |                    |   100 |
|   1 |  TABLE ACCESS BY INDEX ROWID BATCHED| ORDERS             |   100 |
|*  2 |   INDEX RANGE SCAN                  | ORDERS_CUSTOMER_IX |   100 |
--------------------------------------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   2 - access("CUSTOMER_ID"=42)

14 rows selected.
```

`TABLE ACCESS FULL` читает все блоки таблицы. `INDEX RANGE SCAN` находит в дереве записи с нужным ключом, а `TABLE ACCESS BY INDEX ROWID` читает строки по адресам. Первичный ключ и `UNIQUE` получают индекс автоматически.

## Функция над столбцом

```sql
CREATE INDEX orders_email_ix ON orders (email);
EXPLAIN PLAN FOR SELECT id FROM orders WHERE UPPER(email) = 'USER42@EXAMPLE.COM';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
CREATE INDEX orders_email_up_ix ON orders (UPPER(email));
EXPLAIN PLAN FOR SELECT id FROM orders WHERE UPPER(email) = 'USER42@EXAMPLE.COM';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
```

```text
Index created.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 1275100350

------------------------------------
| Id  | Operation         | Name   |
------------------------------------
|   0 | SELECT STATEMENT  |        |
|*  1 |  TABLE ACCESS FULL| ORDERS |
------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   1 - filter(UPPER("EMAIL")='USER42@EXAMPLE.COM')

13 rows selected.

Index created.

Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 240280129

------------------------------------------------------------------
| Id  | Operation                           | Name               |
------------------------------------------------------------------
|   0 | SELECT STATEMENT                    |                    |
|   1 |  TABLE ACCESS BY INDEX ROWID BATCHED| ORDERS             |
|*  2 |   INDEX RANGE SCAN                  | ORDERS_EMAIL_UP_IX |
------------------------------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   2 - access(UPPER("EMAIL")='USER42@EXAMPLE.COM')

14 rows selected.
```

Индекс по `email` бесполезен для `UPPER(email)`: в дереве лежат исходные значения. Нужен индекс по тому же выражению (function-based index) или хранить значения уже приведёнными.

## Что запомнить

- Индекс даёт `ROWID`
- Порядок столбцов составного индекса решает всё
- Функция над столбцом отключает обычный индекс
- `NULL` не индексируются, если весь ключ `NULL`
- Clustering factor определяет цену диапазона
- Проверяйте план, а не наличие индекса

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Database Concepts: Indexes and Index-Organized Tables](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/indexes-and-index-organized-tables.html)
- [SQL Language Reference: CREATE INDEX](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-INDEX.html)
