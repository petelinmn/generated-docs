---
title: "Планы выполнения: базовая теория"
lang: ru
track: oracle
kind: module
doc: basics
slug: 05-execution-plans
part: 1
tags: [oracle, execution-plan, dbms-xplan, join, nested-loops, hash-join, cardinality]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Планы выполнения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Индексы](../04-indexes/basics.ru.md), [SQL: соединения](../../../sql/modules/03-joins/basics.ru.md) · **Время:** ~4 ч

Модуль о том, как получить план и прочитать его. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Данные примера

10 000 клиентов (10 из них в Перми) и 200 000 заказов, по 20 на клиента.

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

```text
Table created.

Table created.

10000 rows created.

200000 rows created.

Commit complete.

Index created.

PL/SQL procedure successfully completed.
```

## Получить план

```sql
EXPLAIN PLAN FOR
SELECT c.city, o.total FROM customers c JOIN orders o ON o.customer_id = c.id WHERE c.id = 7;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'TYPICAL'));
```

```text
Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 3169378954

-----------------------------------------------------------------------------------------------------------
| Id  | Operation                            | Name               | Rows  | Bytes | Cost (%CPU)| Time     |
-----------------------------------------------------------------------------------------------------------
|   0 | SELECT STATEMENT                     |                    |    20 |   360 |    23   (0)| 00:00:01 |
|   1 |  NESTED LOOPS                        |                    |    20 |   360 |    23   (0)| 00:00:01 |
|   2 |   TABLE ACCESS BY INDEX ROWID        | CUSTOMERS          |     1 |    10 |     2   (0)| 00:00:01 |
|*  3 |    INDEX UNIQUE SCAN                 | SYS_C008931        |     1 |       |     1   (0)| 00:00:01 |
|   4 |   TABLE ACCESS BY INDEX ROWID BATCHED| ORDERS             |    20 |   160 |    21   (0)| 00:00:01 |
|*  5 |    INDEX RANGE SCAN                  | ORDERS_CUSTOMER_IX |    20 |       |     1   (0)| 00:00:01 |
-----------------------------------------------------------------------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   3 - access("C"."ID"=7)
   5 - access("O"."CUSTOMER_ID"=7)

18 rows selected.
```

Читают изнутри наружу: сначала самый вложенный шаг. Здесь по первичному ключу находится один клиент, для него по индексу берутся заказы. `Rows` — оценка числа строк, `Cost` — условная стоимость, сравнимая только между планами одного запроса.

Звёздочка у `Id` означает, что у шага есть предикаты: `access` ограничивает поиск, `filter` отсеивает.

## Полные сканирования не зло

```sql
EXPLAIN PLAN FOR
SELECT c.city, SUM(o.total) FROM customers c JOIN orders o ON o.customer_id = c.id GROUP BY c.city;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +PREDICATE'));
```

```text
Explained.

PLAN_TABLE_OUTPUT
----------------------------------------------------------------------------------------------------------------------------------
Plan hash value: 1819830487

-------------------------------------------------
| Id  | Operation           | Name      | Rows  |
-------------------------------------------------
|   0 | SELECT STATEMENT    |           |     2 |
|   1 |  HASH GROUP BY      |           |     2 |
|*  2 |   HASH JOIN         |           |   200K|
|   3 |    TABLE ACCESS FULL| CUSTOMERS | 10000 |
|   4 |    TABLE ACCESS FULL| ORDERS    |   200K|
-------------------------------------------------

Predicate Information (identified by operation id):
---------------------------------------------------

   2 - access("O"."CUSTOMER_ID"="C"."ID")

16 rows selected.
```

Нужны все строки обеих таблиц, поэтому Oracle читает их целиком и соединяет хешем.

## Что запомнить

- План читают изнутри наружу
- `EXPLAIN PLAN` — оценка, курсор — факт
- Сравнивайте оценку с фактом
- Nested loops для малых наборов, hash для больших
- Полное сканирование бывает лучшим
- Оптимизатор переписывает запрос

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [SQL Tuning Guide: Generating and Displaying Execution Plans](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/generating-and-displaying-execution-plans.html)
- [SQL Tuning Guide: Joins](https://docs.oracle.com/en/database/oracle/oracle-database/26/tgsql/joins.html)
- [PL/SQL Packages: DBMS_XPLAN](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_XPLAN.html)
