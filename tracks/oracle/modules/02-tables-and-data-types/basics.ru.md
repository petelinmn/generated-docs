---
title: "Таблицы и типы данных: базовая теория"
lang: ru
track: oracle
kind: module
doc: basics
slug: 02-tables-and-data-types
part: 1
tags: [oracle, data-types, null, sequence, identity, constraints, ddl, temporary-table]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Таблицы и типы данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Архитектура Oracle](../01-architecture/basics.ru.md) · **Время:** ~3 ч

Модуль о том, как выбрать типы и ограничения и где Oracle ведёт себя не так, как вы ждёте. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Числа

```sql
CREATE TABLE n (a NUMBER, b NUMBER(5,2), c NUMBER(3), d BINARY_DOUBLE);
INSERT INTO n VALUES (1234567.891, 123.456, 999, 0.1);
SELECT * FROM n;
INSERT INTO n (c) VALUES (1000);
SELECT 0.1 + 0.2 AS dec_sum, CASE WHEN 0.1d + 0.2d = 0.3d THEN 'equal' ELSE 'not equal' END AS bin_cmp FROM dual;
```

```text
Table created.

1 row created.

         A          B          C          D
---------- ---------- ---------- ----------
1234567.89     123.46        999   1.0E-001

INSERT INTO n (c) VALUES (1000)
                          *
ERROR at line 1:
ORA-01438: value 1000 greater than specified precision (3, 0) for column
Help: https://docs.oracle.com/error-help/db/ora-01438/

   DEC_SUM BIN_CMP
---------- ---------
        .3 not equal
```

`NUMBER` без параметров хранит любое число с точностью до 38 значащих цифр. `NUMBER(5,2)` — всего 5 цифр, из них 2 после точки: лишние знаки **округляются**, лишние целые разряды дают ошибку. `NUMBER` десятичный, поэтому `0.1 + 0.2` равно `0.3`; `BINARY_DOUBLE` — двоичный, и равенства нет.

## Строки и пустая строка

```sql
CREATE TABLE s (id NUMBER, v VARCHAR2(10));
INSERT INTO s VALUES (1, '');
INSERT INTO s VALUES (2, ' ');
SELECT id, NVL2(v, 'not null', 'NULL') AS state, LENGTH(v) AS len FROM s ORDER BY id;
SELECT COUNT(*) AS eq_empty FROM s WHERE v = '';
SELECT 'a' || NULL || 'b' AS concat_null FROM dual;
```

```text
Table created.

1 row created.

1 row created.

        ID STATE           LEN
---------- -------- ----------
         1 NULL
         2 not null          1

  EQ_EMPTY
----------
         0

CO
--
ab
```

Пустая строка `''` сохраняется как `NULL`. Поэтому `WHERE v = ''` не находит ничего, а конкатенация с `NULL` не даёт `NULL` — в отличие от большинства СУБД.

## Даты

```sql
SELECT DATE '2026-03-31' + 1 AS next_day,
       ADD_MONTHS(DATE '2026-02-28', 1) AS end_of_month,
       DATE '2026-03-31' - DATE '2026-03-01' AS days
FROM dual;
ALTER SESSION SET nls_date_format = 'YYYY-MM-DD HH24:MI:SS';
CREATE TABLE d (happened DATE);
INSERT INTO d VALUES (TO_DATE('2026-12-16 14:30', 'YYYY-MM-DD HH24:MI'));
SELECT happened FROM d;
SELECT COUNT(*) AS found FROM d WHERE happened = DATE '2026-12-16';
SELECT COUNT(*) AS found FROM d WHERE happened >= DATE '2026-12-16' AND happened < DATE '2026-12-17';
ALTER SESSION SET nls_date_format = 'YYYY-MM-DD';
```

```text
NEXT_DAY   END_OF_MON       DAYS
---------- ---------- ----------
2026-04-01 2026-03-31         30

Session altered.

Table created.

1 row created.

HAPPENED
-------------------
2026-12-16 14:30:00

     FOUND
----------
         0

     FOUND
----------
         1

Session altered.
```

`DATE` хранит дату **и время** до секунды. Сравнение `happened = DATE '2026-12-16'` ищет ровно полночь, поэтому за сутки пишут полуинтервал `>= … AND < …`. Разность двух `DATE` — число суток. `ADD_MONTHS` от последнего дня месяца даёт последний день месяца.

## Ключи и ограничения

```sql
CREATE TABLE orders (
  id NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  status VARCHAR2(10) DEFAULT 'new' NOT NULL,
  total NUMBER(10,2) CONSTRAINT orders_total_ck CHECK (total >= 0)
);
INSERT INTO orders (total) VALUES (10);
INSERT INTO orders (total) VALUES (-1);
INSERT INTO orders (total) VALUES (20);
SELECT id, status, total FROM orders ORDER BY id;
INSERT INTO orders (id, total) VALUES (100, 1);
```

```text
Table created.

1 row created.

INSERT INTO orders (total) VALUES (-1)
*
ERROR at line 1:
ORA-02290: check constraint (LEARN.ORDERS_TOTAL_CK) violated
Help: https://docs.oracle.com/error-help/db/ora-02290/

1 row created.

        ID STATUS          TOTAL
---------- ---------- ----------
         1 new                10
         3 new                20

INSERT INTO orders (id, total) VALUES (100, 1)
                    *
ERROR at line 1:
ORA-32795: cannot insert into a generated always identity column
Help: https://docs.oracle.com/error-help/db/ora-32795/
```

Ограничениям лучше давать имена: по `ORDERS_TOTAL_CK` сразу понятно, что нарушено. `GENERATED ALWAYS` не позволяет задать значение вручную.

## Что запомнить

- Пустая строка равна `NULL`
- `DATE` хранит время
- `NUMBER` — десятичный и точный
- DDL фиксирует транзакцию
- Последовательность не даёт непрерывной нумерации
- Правила данных держат в ограничениях

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [SQL Language Reference: Data Types](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/Data-Types.html)
- [SQL Language Reference: Nulls](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/Nulls.html)
- [SQL Language Reference: constraint](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/constraint.html)
- [SQL Language Reference: CREATE TABLE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-TABLE.html)
- [SQL Language Reference: CREATE SEQUENCE](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-SEQUENCE.html)
- [Database Concepts: Tables and Table Clusters](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/tables-and-table-clusters.html)
