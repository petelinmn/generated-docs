---
title: "Exercises: exceptions"
lang: en
track: plsql
kind: module
doc: exercises
slug: 04-exceptions
part: 1
tags: [plsql, exception, raise-application-error, autonomous-transaction, error-handling, code-review]
status: draft
updated: 2026-12-16
---

# Exercises: exceptions

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Catch by name

Handle a `CHECK` violation with a named exception.

<details><summary>Hint</summary>

`PRAGMA EXCEPTION_INIT(…, -2290)`.

</details>

<details><summary>Solution</summary>

```sql
DECLARE
  e_check EXCEPTION;
  PRAGMA EXCEPTION_INIT(e_check, -2290);
BEGIN
  UPDATE acc SET balance = balance - 500 WHERE id = 1;
EXCEPTION
  WHEN e_check THEN DBMS_OUTPUT.PUT_LINE('balance cannot be negative');
END;
/
```

</details>

## 2. A batch with errors

Process a list of amounts so that one failure does not stop the others.

<details><summary>Hint</summary>

A nested block in a loop.

</details>

<details><summary>Solution</summary>

```sql
DECLARE
  TYPE t_amounts IS TABLE OF NUMBER;
  v_amounts t_amounts := t_amounts(10, 500, 5);
BEGIN
  FOR i IN 1..v_amounts.COUNT LOOP
    BEGIN
      UPDATE acc SET balance = balance - v_amounts(i) WHERE id = 1;
      DBMS_OUTPUT.PUT_LINE('item ' || i || ' done');
    EXCEPTION
      WHEN OTHERS THEN DBMS_OUTPUT.PUT_LINE('item ' || i || ' failed: ' || SQLCODE);
    END;
  END LOOP;
  ROLLBACK;
END;
/
```

</details>

## 3. A log

Write an error to a table so that it survives `ROLLBACK`.

<details><summary>Hint</summary>

`PRAGMA AUTONOMOUS_TRANSACTION`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE error_log (created TIMESTAMP DEFAULT SYSTIMESTAMP, code NUMBER, message VARCHAR2(200));
CREATE OR REPLACE PROCEDURE log_error(p_code NUMBER, p_message VARCHAR2) IS
  PRAGMA AUTONOMOUS_TRANSACTION;
BEGIN
  INSERT INTO error_log (code, message) VALUES (p_code, SUBSTR(p_message, 1, 200));
  COMMIT;
END;
/
BEGIN
  UPDATE acc SET balance = balance - 10 WHERE id = 1;
  UPDATE acc SET balance = balance - 500 WHERE id = 2;
  COMMIT;
EXCEPTION
  WHEN OTHERS THEN
    ROLLBACK;
    log_error(SQLCODE, SQLERRM);
END;
/
SELECT code, SUBSTR(message, 1, 40) AS message FROM error_log;
SELECT id, balance FROM acc ORDER BY id;
```

</details>
