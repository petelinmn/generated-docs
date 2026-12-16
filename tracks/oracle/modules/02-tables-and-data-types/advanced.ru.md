---
title: "Таблицы и типы данных: продвинутая теория"
lang: ru
track: oracle
kind: module
doc: advanced
slug: 02-tables-and-data-types
part: 1
tags: [oracle, data-types, null, sequence, identity, constraints, ddl, temporary-table]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Таблицы и типы данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Последовательности

```sql
CREATE SEQUENCE seq CACHE 20;
SELECT seq.NEXTVAL AS n FROM dual;
ROLLBACK;
SELECT seq.NEXTVAL AS n FROM dual;
SELECT seq.CURRVAL AS n FROM dual;
```

```text
Sequence created.

         N
----------
         1

Rollback complete.

         N
----------
         2

         N
----------
         2
```

`NEXTVAL` не откатывается вместе с транзакцией: номера идут с пропусками. `CACHE` ускоряет выдачу, но незанятые номера из кэша теряются при перезапуске. Последовательность гарантирует уникальность, а не непрерывность.

## DDL фиксирует транзакцию

```sql
CREATE TABLE tx (x NUMBER);
INSERT INTO tx VALUES (1);
CREATE TABLE other (y NUMBER);
ROLLBACK;
SELECT COUNT(*) AS rows_after_rollback FROM tx;
```

```text
Table created.

1 row created.

Table created.

Rollback complete.

ROWS_AFTER_ROLLBACK
-------------------
                  1
```

Перед выполнением DDL Oracle делает `COMMIT`. `ROLLBACK` после `CREATE TABLE` уже ничего не отменяет — в PostgreSQL, где DDL транзакционный, было бы иначе.

## Отложенные ограничения

```sql
CREATE TABLE parent (id NUMBER PRIMARY KEY);
CREATE TABLE child (id NUMBER PRIMARY KEY, parent_id NUMBER NOT NULL
  CONSTRAINT child_fk REFERENCES parent DEFERRABLE INITIALLY DEFERRED);
INSERT INTO child VALUES (1, 10);
INSERT INTO parent VALUES (10);
COMMIT;
SELECT COUNT(*) AS children FROM child;
```

```text
Table created.

Table created.

1 row created.

1 row created.

Commit complete.

  CHILDREN
----------
         1
```

`DEFERRABLE INITIALLY DEFERRED` переносит проверку на `COMMIT`: порядок вставки родителя и потомка становится неважен.

## Временные таблицы

```sql
CREATE GLOBAL TEMPORARY TABLE g (x NUMBER) ON COMMIT DELETE ROWS;
INSERT INTO g VALUES (1);
SELECT COUNT(*) AS before_commit FROM g;
COMMIT;
SELECT COUNT(*) AS after_commit FROM g;
```

```text
Table created.

1 row created.

BEFORE_COMMIT
-------------
            1

Commit complete.

AFTER_COMMIT
------------
           0
```

`GLOBAL TEMPORARY TABLE` — постоянное определение и личные данные каждого сеанса. `ON COMMIT DELETE ROWS` очищает их при фиксации, `ON COMMIT PRESERVE ROWS` — в конце сеанса.

## Новое в 23ai

```sql
SELECT VALIDATE_CONVERSION('12x' AS NUMBER) AS ok, CAST('12x' AS NUMBER DEFAULT -1 ON CONVERSION ERROR) AS v FROM dual;
CREATE TABLE IF NOT EXISTS bo (flag BOOLEAN);
CREATE TABLE IF NOT EXISTS bo (flag BOOLEAN);
INSERT INTO bo VALUES (TRUE), (FALSE), (NULL);
SELECT COUNT(*) AS true_rows FROM bo WHERE flag;
SELECT 1 + 1 AS two;
```

```text
        OK          V
---------- ----------
         0         -1

Table created.

Table created.

3 rows created.

 TRUE_ROWS
----------
         1

       TWO
----------
         2
```

В SQL появился тип `BOOLEAN`, `IF NOT EXISTS` в DDL и `SELECT` без `FROM dual`. `VALIDATE_CONVERSION` и `DEFAULT … ON CONVERSION ERROR` (они старше) проверяют преобразование без исключения.

## Частые ошибки

- Хранить даты и числа в `VARCHAR2`.
- Рассчитывать, что `''` и `NULL` различаются.
- Считать номера последовательности номерами документов без пропусков.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [SQL Language Reference: Data Types](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/Data-Types.html)
- [SQL Language Reference: Nulls](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/Nulls.html)
- [SQL Language Reference: constraint](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/constraint.html)
- [SQL Language Reference: CREATE TABLE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-TABLE.html)
- [SQL Language Reference: CREATE SEQUENCE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-SEQUENCE.html)
- [Database Concepts: Tables and Table Clusters](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/tables-and-table-clusters.html)
