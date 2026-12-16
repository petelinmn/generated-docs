---
title: "Упражнения: динамический SQL"
lang: ru
track: plsql
kind: module
doc: exercises
slug: 10-dynamic-sql
part: 2
tags: [plsql, dynamic-sql, execute-immediate, dbms-sql, sql-injection, bind-variable, code-review]
status: draft
updated: 2026-12-16
---

# Упражнения: динамический SQL

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Динамический DML

Создайте таблицу и вставьте строку через связывание.

<details><summary>Подсказка</summary>

`USING`.

</details>

<details><summary>Решение</summary>

```sql
BEGIN
  EXECUTE IMMEDIATE 'CREATE TABLE notes (id NUMBER, body VARCHAR2(50))';
  EXECUTE IMMEDIATE 'INSERT INTO notes VALUES (:id, :body)' USING 1, 'first note';
  DBMS_OUTPUT.PUT_LINE('inserted: ' || SQL%ROWCOUNT);
END;
/
```

</details>

## 2. Без инъекции

Перепишите поиск пользователя безопасно.

<details><summary>Подсказка</summary>

`OPEN … FOR … USING`.

</details>

<details><summary>Решение</summary>

```sql
CREATE OR REPLACE PROCEDURE find_user(p_login VARCHAR2) IS
  v_cur SYS_REFCURSOR;
  v_row users_t%ROWTYPE;
  v_n   PLS_INTEGER := 0;
BEGIN
  OPEN v_cur FOR 'SELECT * FROM users_t WHERE login = :login' USING p_login;
  LOOP
    FETCH v_cur INTO v_row;
    EXIT WHEN v_cur%NOTFOUND;
    v_n := v_n + 1;
  END LOOP;
  CLOSE v_cur;
  DBMS_OUTPUT.PUT_LINE('rows found: ' || v_n);
END;
/
EXEC find_user('ann')
EXEC find_user('x'' OR ''1''=''1')
```

</details>

## 3. Подсчёт по имени

Посчитайте строки таблицы, имя которой передано.

<details><summary>Подсказка</summary>

`DBMS_ASSERT`.

</details>

<details><summary>Решение</summary>

```sql
CREATE OR REPLACE FUNCTION count_rows(p_table VARCHAR2) RETURN NUMBER IS
  v_n NUMBER;
BEGIN
  EXECUTE IMMEDIATE 'SELECT COUNT(*) FROM ' || DBMS_ASSERT.SQL_OBJECT_NAME(p_table) INTO v_n;
  RETURN v_n;
END;
/
EXEC DBMS_OUTPUT.PUT_LINE(count_rows('users_t'))
BEGIN
  DBMS_OUTPUT.PUT_LINE(count_rows('users_t WHERE 1 = 0'));
EXCEPTION
  WHEN OTHERS THEN DBMS_OUTPUT.PUT_LINE(SUBSTR(SQLERRM, 1, 60));
END;
/
```

</details>
