---
title: "Индексы"
lang: ru
track: oracle
kind: module
doc: overview
slug: 04-indexes
part: 1
levels: [1, 2, 3, 4]
tags: [oracle, index, b-tree, composite-index, function-based-index, clustering-factor, execution-plan, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Индексы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Основной индекс Oracle — B-дерево: по нему находят `ROWID` и читают строку. Индекс помогает, когда нужна малая часть строк, а его полезность зависит от **clustering factor**. Составной индекс начинают со столбцов равенства, функцию над столбцом обслуживает индекс по выражению, а строки из одних `NULL` в B-дерево не попадают.

## Ключевые идеи

- Индекс даёт `ROWID`
- Порядок столбцов составного индекса решает всё
- Функция над столбцом отключает обычный индекс
- `NULL` не индексируются, если весь ключ `NULL`
- Clustering factor определяет цену диапазона
- Проверяйте план, а не наличие индекса

## Минимальный пример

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

## Когда это нужно

- **Нужно:** выборка малой доли строк, соединения, уникальность.
- **Не нужно:** маленькие таблицы и запросы, читающие почти всё.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | B-tree, доступ по `ROWID`, индекс по выражению |
| [2. Продвинутая](advanced.ru.md) | составные индексы, `NULL`, частичная уникальность |
| [3. Экспертная](expert.ru.md) | clustering factor, виды индексов, ревью |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: планы выполнения](../05-execution-plans/overview.ru.md)
- [SQL: индексы](../../../sql/modules/10-indexes/overview.ru.md)
- [PostgreSQL: индексы](../../../postgresql/modules/05-indexes/overview.ru.md)
- [Устройство баз данных: B-деревья](../../../databases-internals/modules/02-btree/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
