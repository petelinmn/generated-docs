---
title: "Упражнения: транзакции и undo"
lang: ru
track: oracle
kind: module
doc: exercises
slug: 03-transactions-and-undo
part: 1
tags: [oracle, transaction, mvcc, undo, isolation-level, lock, deadlock, flashback]
status: draft
updated: 2026-12-16
---

# Упражнения: транзакции и undo

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Два сеанса

Откройте два окна SQL\*Plus и повторите опыт: незафиксированное изменение, чтение из другого сеанса, `COMMIT`.

<details><summary>Подсказка</summary>

Таблица `acc` из базовой теории.

</details>

<details><summary>Решение</summary>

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

## 2. Без ожидания

Сделайте так, чтобы второй сеанс не ждал занятую строку, а получил ошибку.

<details><summary>Подсказка</summary>

`NOWAIT`.

</details>

<details><summary>Решение</summary>

```sql
SELECT balance FROM acc WHERE id = 1 FOR UPDATE NOWAIT;
```

</details>

## 3. Чтение из прошлого

Покажите значение строки до изменения, уже после `COMMIT`.

<details><summary>Подсказка</summary>

`AS OF SCN`.

</details>

<details><summary>Решение</summary>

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
