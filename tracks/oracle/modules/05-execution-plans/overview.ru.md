---
title: "Планы выполнения"
lang: ru
track: oracle
kind: module
doc: overview
slug: 05-execution-plans
part: 1
levels: [1, 2, 3, 4]
tags: [oracle, execution-plan, dbms-xplan, join, nested-loops, hash-join, cardinality]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Планы выполнения

🌐 **Русский** · [English](overview.en.md)

## Коротко

План — дерево операций, которым Oracle выполнит запрос. `EXPLAIN PLAN` показывает **предполагаемый** план, `DBMS_XPLAN.DISPLAY_CURSOR` — тот, что выполнялся, вместе с фактическим числом строк. Главный приём чтения: сравнить оценку `E-Rows` с фактом `A-Rows`.

## Ключевые идеи

- План читают изнутри наружу
- `EXPLAIN PLAN` — оценка, курсор — факт
- Сравнивайте оценку с фактом
- Nested loops для малых наборов, hash для больших
- Полное сканирование бывает лучшим
- Оптимизатор переписывает запрос

## Минимальный пример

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

## Когда это нужно

- **Нужно:** любой разбор медленного запроса начинается с плана.
- **Помните:** план без фактических строк — половина картины.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | `EXPLAIN PLAN`, чтение дерева |
| [2. Продвинутая](advanced.ru.md) | фактический план, nested loops и hash join |
| [3. Экспертная](expert.ru.md) | курсоры, top-N, преобразования, вопросы |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Предыдущий модуль: индексы](../04-indexes/overview.ru.md)
- [Следующий модуль: оптимизатор и статистика](../06-optimizer-and-statistics/overview.ru.md)
- [SQL: планы запросов](../../../sql/modules/11-query-plans/overview.ru.md)
- [PostgreSQL: EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.ru.md)
- [Устройство баз данных: соединения и оптимизатор](../../../databases-internals/modules/09-joins-and-optimizer/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
