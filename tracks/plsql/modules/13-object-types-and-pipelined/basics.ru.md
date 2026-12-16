---
title: "Объектные типы и конвейерные функции: базовая теория"
lang: ru
track: plsql
kind: module
doc: basics
slug: 13-object-types-and-pipelined
part: 3
tags: [plsql, object-type, pipelined-function, table-function, inheritance, no-data-needed]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Объектные типы и конвейерные функции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Коллекции и записи](../07-collections-and-records/basics.ru.md), [Пакеты](../06-packages/basics.ru.md) · **Время:** ~3 ч

Модуль о типах схемы и табличных функциях. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Объектный тип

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

```text
Type created.

Type body created.

15 EUR

PL/SQL procedure successfully completed.
```

Конструктор `money_t(10, 'EUR')` создаётся автоматически. `SELF` — текущий объект.

## Коллекция как таблица

```sql
CREATE TABLE price (item VARCHAR2(10), cost money_t);
INSERT INTO price VALUES ('pen', money_t(2, 'EUR'));
INSERT INTO price VALUES ('book', money_t(12, 'EUR'));
SELECT p.item, p.cost.show() AS shown, p.cost.amount AS amount FROM price p ORDER BY p.cost;
```

```text
Table created.

1 row created.

1 row created.

ITEM       SHOWN          AMOUNT
---------- ---------- ----------
pen        2 EUR               2
book       12 EUR             12
```

`MAP`-метод задаёт порядок объектов для `ORDER BY` и сравнений. Обращаются к методам и атрибутам в SQL через псевдоним таблицы.

```sql
CREATE OR REPLACE TYPE num_list AS TABLE OF NUMBER;
/
SELECT SUM(column_value) AS total FROM TABLE(num_list(1, 2, 3));
SELECT item FROM price p WHERE p.cost.amount MEMBER OF num_list(12, 99);
```

```text
Type created.

     TOTAL
----------
         6

ITEM
----------
book
```

## Что запомнить

- Тип — данные и методы
- Коллекция читается как таблица
- `PIPE ROW` не копит результат
- `NO_DATA_NEEDED` — не ошибка
- Есть одиночное наследование
- Типы трудно менять

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Object-Relational Developer's Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/adobj/index.html)
- [PL/SQL Language Reference: Pipelined and Parallel Table Functions](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
