---
title: "Exercises: transactions and undo"
lang: en
track: oracle
kind: module
doc: exercises
slug: 03-transactions-and-undo
part: 1
tags: [oracle, transaction, mvcc, undo, isolation-level, lock, deadlock, flashback]
status: draft
updated: 2026-12-16
---

# Exercises: transactions and undo

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Two sessions

Open two SQL\*Plus windows and repeat the experiment: an uncommitted change, a read from the other session, `COMMIT`.

<details><summary>Hint</summary>

The `acc` table from the basics.

</details>

<details><summary>Solution</summary>

```text
A> UPDATE acc SET balance = 50 WHERE id = 1;
   -- 1 row(s)
A> SELECT balance FROM acc WHERE id = 1;
   -- 50
B> SELECT balance FROM acc WHERE id = 1;
   -- 100
A> COMMIT;
   -- ok
B> SELECT balance FROM acc WHERE id = 1;
   -- 50
```

</details>

## 2. No waiting

Make the second session get an error instead of waiting for a busy row.

<details><summary>Hint</summary>

`NOWAIT`.

</details>

<details><summary>Solution</summary>

```sql
SELECT balance FROM acc WHERE id = 1 FOR UPDATE NOWAIT;
```

</details>

## 3. Reading the past

Show the value of a row before the change, after the `COMMIT`.

<details><summary>Hint</summary>

`AS OF SCN`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE acc (id NUMBER PRIMARY KEY, balance NUMBER);
INSERT INTO acc VALUES (1, 100);
COMMIT;
-- a table that has just been created cannot be read "in the past" (ORA-01466)
BEGIN
  DBMS_SESSION.SLEEP(10);
END;
/
DECLARE
  v_scn  NUMBER;
  v_now  NUMBER;
  v_past NUMBER;
BEGIN
  SELECT current_scn INTO v_scn FROM v$database;
  UPDATE acc SET balance = 0 WHERE id = 1;
  COMMIT;
  SELECT balance INTO v_now FROM acc WHERE id = 1;
  SELECT balance INTO v_past FROM acc AS OF SCN v_scn WHERE id = 1;
  DBMS_OUTPUT.PUT_LINE('now=' || v_now || ' past=' || v_past);
END;
/
```

</details>
