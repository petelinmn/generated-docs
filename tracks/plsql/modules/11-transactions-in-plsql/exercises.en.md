---
title: "Exercises: transactions in PL/SQL"
lang: en
track: plsql
kind: module
doc: exercises
slug: 11-transactions-in-plsql
part: 3
tags: [plsql, transaction, savepoint, autonomous-transaction, deadlock, optimistic-locking, retry]
status: draft
updated: 2026-12-16
---

# Exercises: transactions in PL/SQL

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Partial rollback

Process a list of debits, skipping the failed ones.

<details><summary>Hint</summary>

`SAVEPOINT`.

</details>

<details><summary>Solution</summary>

```sql
DECLARE
  TYPE t_num IS TABLE OF NUMBER;
  v_debits t_num := t_num(30, 500, 20);
BEGIN
  FOR i IN 1..v_debits.COUNT LOOP
    SAVEPOINT before_item;
    BEGIN
      UPDATE acc SET balance = balance + v_debits(i) WHERE id = 2;
      UPDATE acc SET balance = balance - v_debits(i) WHERE id = 1;
    EXCEPTION
      WHEN OTHERS THEN
        ROLLBACK TO before_item;
        DBMS_OUTPUT.PUT_LINE('item ' || i || ' skipped: ' || SQLCODE);
    END;
  END LOOP;
END;
/
SELECT id, balance FROM acc ORDER BY id;
ROLLBACK;
```

</details>

## 2. Retry

Repeat the transaction on ORA-08177 at most three times.

<details><summary>Hint</summary>

`EXCEPTION_INIT`.

</details>

<details><summary>Solution</summary>

```sql
DECLARE
  e_serialize EXCEPTION;
  PRAGMA EXCEPTION_INIT(e_serialize, -8177);
  v_attempt PLS_INTEGER := 0;

  PROCEDURE other_session IS
    PRAGMA AUTONOMOUS_TRANSACTION;
  BEGIN
    UPDATE acc SET balance = balance + 1 WHERE id = 2;
    COMMIT;
  END;

  PROCEDURE debit(p_amount NUMBER) IS
    v NUMBER;
  BEGIN
    SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
    SELECT balance INTO v FROM acc WHERE id = 2;
    IF v_attempt = 1 THEN
      other_session;  -- a concurrent change, only on the first attempt
    END IF;
    UPDATE acc SET balance = v - p_amount WHERE id = 2;
    COMMIT;
  END;
BEGIN
  LOOP
    v_attempt := v_attempt + 1;
    BEGIN
      debit(10);
      DBMS_OUTPUT.PUT_LINE('done on attempt ' || v_attempt);
      EXIT;
    EXCEPTION
      WHEN e_serialize THEN
        ROLLBACK;
        DBMS_OUTPUT.PUT_LINE('attempt ' || v_attempt || ' failed: ORA-08177');
        IF v_attempt >= 3 THEN RAISE; END IF;
    END;
  END LOOP;
END;
/
SELECT balance FROM acc WHERE id = 2;
```

</details>

## 3. Row version

Do not let another change be overwritten.

<details><summary>Hint</summary>

A condition on `version`.

</details>

<details><summary>Solution</summary>

```sql
DECLARE
  v_version acc.version%TYPE;
  PROCEDURE save(p_balance NUMBER, p_version NUMBER) IS
  BEGIN
    UPDATE acc SET balance = p_balance, version = version + 1
    WHERE id = 1 AND version = p_version;
    DBMS_OUTPUT.PUT_LINE(CASE SQL%ROWCOUNT WHEN 1 THEN 'saved' ELSE 'conflict: the row was changed' END);
  END;
BEGIN
  SELECT version INTO v_version FROM acc WHERE id = 1;
  save(150, v_version);
  save(200, v_version);
END;
/
ROLLBACK;
```

</details>
