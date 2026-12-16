---
title: "Exercises: pL/SQL language basics"
lang: en
track: plsql
kind: module
doc: exercises
slug: 01-language-basics
part: 1
tags: [plsql, block, variable, control-flow, null, compilation, code-review]
status: draft
updated: 2026-12-16
---

# Exercises: pL/SQL language basics

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Sum of even numbers

Compute the sum of even numbers from 1 to 100 with a loop.

<details><summary>Hint</summary>

`MOD(i, 2) = 0`.

</details>

<details><summary>Solution</summary>

```sql
DECLARE
  v_sum PLS_INTEGER := 0;
BEGIN
  FOR i IN 1..100 LOOP
    CONTINUE WHEN MOD(i, 2) <> 0;
    v_sum := v_sum + i;
  END LOOP;
  DBMS_OUTPUT.PUT_LINE(v_sum);  -- 2550
END;
/
```

</details>

## 2. A robust function

Write a delivery cost calculation that never returns `NULL` silently.

<details><summary>Hint</summary>

`RAISE_APPLICATION_ERROR`.

</details>

<details><summary>Solution</summary>

```sql
CREATE OR REPLACE FUNCTION shipping(p_total NUMBER) RETURN NUMBER IS
  c_free_from CONSTANT NUMBER := 100;
  c_fee       CONSTANT NUMBER := 10;
BEGIN
  IF p_total IS NULL THEN
    RAISE_APPLICATION_ERROR(-20001, 'order total is required');
  END IF;
  RETURN CASE WHEN p_total >= c_free_from THEN 0 ELSE c_fee END;
END;
/
SELECT shipping(50) AS small, shipping(100) AS big FROM dual;
SELECT shipping(NULL) FROM dual;
```

</details>

## 3. Deployment check

Create a procedure with an error and find the reason.

<details><summary>Hint</summary>

`SHOW ERRORS`.

</details>

<details><summary>Solution</summary>

```sql
CREATE OR REPLACE PROCEDURE broken IS
BEGIN
  undeclared := 1;
END;
/
SHOW ERRORS
SELECT status FROM user_objects WHERE object_name = 'BROKEN';
```

</details>
