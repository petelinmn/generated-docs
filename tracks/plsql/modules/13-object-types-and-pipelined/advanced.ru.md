---
title: "Объектные типы и конвейерные функции: продвинутая теория"
lang: ru
track: plsql
kind: module
doc: advanced
slug: 13-object-types-and-pipelined
part: 3
tags: [plsql, object-type, pipelined-function, table-function, inheritance, no-data-needed]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Объектные типы и конвейерные функции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Конвейерная функция

Тип коллекции:

```sql
CREATE OR REPLACE TYPE num_list AS TABLE OF NUMBER;
/
```

```sql
CREATE OR REPLACE FUNCTION numbers_up_to(p_n PLS_INTEGER) RETURN num_list PIPELINED IS
BEGIN
  FOR i IN 1..p_n LOOP
    DBMS_OUTPUT.PUT_LINE('producing ' || i);
    PIPE ROW (i);
  END LOOP;
  RETURN;
END;
/
SELECT column_value AS n FROM numbers_up_to(3);
```

```text
Function created.

         N
----------
         1
         2
         3

producing 1
producing 2
producing 3
```

`RETURN` пустой: строки уже отданы. (SQL\*Plus печатает `DBMS_OUTPUT` после результата запроса.)

## Досрочная остановка

```sql
CREATE OR REPLACE FUNCTION numbers_logged(p_n PLS_INTEGER) RETURN num_list PIPELINED IS
BEGIN
  FOR i IN 1..p_n LOOP
    PIPE ROW (i);
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('finished normally');
  RETURN;
EXCEPTION
  WHEN NO_DATA_NEEDED THEN
    DBMS_OUTPUT.PUT_LINE('the consumer stopped early: clean up here');
    RAISE;
END;
/
SELECT column_value AS n FROM numbers_logged(1000000) FETCH FIRST 2 ROWS ONLY;
```

```text
Function created.

         N
----------
         1
         2

the consumer stopped early: clean up here
```

Потребителю хватило двух строк: функция не произвела миллион. Внутри возникает `NO_DATA_NEEDED` — в обработчике закрывают курсоры и пробрасывают его.

## Строки-записи

Тип `money_t` и таблица из базовой теории:

```sql
CREATE OR REPLACE TYPE money_t AS OBJECT (
  amount   NUMBER,
  currency VARCHAR2(3),
  MEMBER FUNCTION show RETURN VARCHAR2,
  MEMBER FUNCTION add_money(p money_t) RETURN money_t,
  MAP MEMBER FUNCTION sort_key RETURN NUMBER
);
/
CREATE OR REPLACE TYPE BODY money_t AS
  MEMBER FUNCTION show RETURN VARCHAR2 IS
  BEGIN
    RETURN amount || ' ' || currency;
  END;
  MEMBER FUNCTION add_money(p money_t) RETURN money_t IS
  BEGIN
    IF p.currency <> SELF.currency THEN
      RAISE_APPLICATION_ERROR(-20030, 'currencies differ');
    END IF;
    RETURN money_t(SELF.amount + p.amount, SELF.currency);
  END;
  MAP MEMBER FUNCTION sort_key RETURN NUMBER IS
  BEGIN
    RETURN amount;
  END;
END;
/
DECLARE
  v_total money_t := money_t(10, 'EUR');
BEGIN
  v_total := v_total.add_money(money_t(5, 'EUR'));
  DBMS_OUTPUT.PUT_LINE(v_total.show);
END;
/
```

```sql
CREATE TABLE price (item VARCHAR2(10), cost money_t);
INSERT INTO price VALUES ('pen', money_t(2, 'EUR'));
INSERT INTO price VALUES ('book', money_t(12, 'EUR'));
SELECT p.item, p.cost.show() AS shown, p.cost.amount AS amount FROM price p ORDER BY p.cost;
```

```sql
CREATE OR REPLACE PACKAGE report_pkg IS
  TYPE t_row IS RECORD (item VARCHAR2(10), amount NUMBER);
  TYPE t_rows IS TABLE OF t_row;
  FUNCTION with_tax(p_rate NUMBER) RETURN t_rows PIPELINED;
END;
/
CREATE OR REPLACE PACKAGE BODY report_pkg IS
  FUNCTION with_tax(p_rate NUMBER) RETURN t_rows PIPELINED IS
    v t_row;
  BEGIN
    FOR r IN (SELECT p.item, p.cost.amount AS amount FROM price p ORDER BY p.item) LOOP
      v.item := r.item;
      v.amount := r.amount * (1 + p_rate);
      PIPE ROW (v);
    END LOOP;
    RETURN;
  END;
END;
/
SELECT * FROM report_pkg.with_tax(0.2);
```

```text
Package created.

Package body created.

ITEM           AMOUNT
---------- ----------
book             14.4
pen               2.4
```

Если тип записи объявлен в пакете, Oracle сам создаёт нужные типы SQL.

## Частые ошибки

- `WHEN OTHERS` в конвейерной функции, глушащий `NO_DATA_NEEDED`.
- Конвейерная функция там, где хватает представления.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Object-Relational Developer's Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/adobj/index.html)
- [PL/SQL Language Reference: Pipelined and Parallel Table Functions](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
