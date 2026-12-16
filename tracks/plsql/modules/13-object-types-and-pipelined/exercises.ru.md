---
title: "Упражнения: объектные типы и конвейерные функции"
lang: ru
track: plsql
kind: module
doc: exercises
slug: 13-object-types-and-pipelined
part: 3
tags: [plsql, object-type, pipelined-function, table-function, inheritance, no-data-needed]
status: draft
updated: 2026-12-16
---

# Упражнения: объектные типы и конвейерные функции

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Свой тип

Создайте денежный тип со сложением.

<details><summary>Подсказка</summary>

Конструктор по умолчанию.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. Конвейер

Верните числа 1..n потоком.

<details><summary>Подсказка</summary>

`PIPE ROW`.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. Досрочная остановка

Обработайте случай, когда читают две строки.

<details><summary>Подсказка</summary>

`NO_DATA_NEEDED`.

</details>

<details><summary>Решение</summary>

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

</details>
