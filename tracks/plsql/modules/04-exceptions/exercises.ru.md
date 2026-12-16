---
title: "Упражнения: исключения"
lang: ru
track: plsql
kind: module
doc: exercises
slug: 04-exceptions
part: 1
tags: [plsql, exception, raise-application-error, autonomous-transaction, error-handling, code-review]
status: draft
updated: 2026-12-16
---

# Упражнения: исключения

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Поймать по имени

Обработайте нарушение `CHECK` именованным исключением.

<details><summary>Подсказка</summary>

`PRAGMA EXCEPTION_INIT(…, -2290)`.

</details>

<details><summary>Решение</summary>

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

## 2. Пакет с ошибками

Обработайте список сумм так, чтобы одна неудача не прерывала остальные.

<details><summary>Подсказка</summary>

Вложенный блок в цикле.

</details>

<details><summary>Решение</summary>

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

## 3. Журнал

Запишите ошибку в таблицу так, чтобы она пережила `ROLLBACK`.

<details><summary>Подсказка</summary>

`PRAGMA AUTONOMOUS_TRANSACTION`.

</details>

<details><summary>Решение</summary>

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
