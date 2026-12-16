---
title: "Динамический SQL: базовая теория"
lang: ru
track: plsql
kind: module
doc: basics
slug: 10-dynamic-sql
part: 2
tags: [plsql, dynamic-sql, execute-immediate, dbms-sql, sql-injection, bind-variable, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Динамический SQL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL внутри PL/SQL](../02-sql-in-plsql/basics.ru.md), [Курсоры](../03-cursors/basics.ru.md) · **Время:** ~3 ч

Модуль о том, как выполнять собранный SQL безопасно. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Данные примера

```sql
CREATE TABLE users_t (id NUMBER PRIMARY KEY, login VARCHAR2(30), secret VARCHAR2(30));
INSERT INTO users_t VALUES (1, 'ann', 'alpha');
INSERT INTO users_t VALUES (2, 'bob', 'bravo');
COMMIT;
```

```text
Table created.

1 row created.

1 row created.

Commit complete.
```

## `EXECUTE IMMEDIATE`

```sql
BEGIN
  EXECUTE IMMEDIATE 'CREATE TABLE notes (id NUMBER, body VARCHAR2(50))';
  EXECUTE IMMEDIATE 'INSERT INTO notes VALUES (:id, :body)' USING 1, 'first note';
  DBMS_OUTPUT.PUT_LINE('inserted: ' || SQL%ROWCOUNT);
END;
/
```

```text
inserted: 1

PL/SQL procedure successfully completed.
```

Статический SQL не позволяет DDL в PL/SQL — нужен динамический. `USING` передаёт значения, `INTO` и `RETURNING INTO` получают результат:

```sql
DECLARE
  v_login  users_t.login%TYPE;
  v_secret users_t.secret%TYPE;
BEGIN
  EXECUTE IMMEDIATE 'SELECT login FROM users_t WHERE id = :id' INTO v_login USING 2;
  EXECUTE IMMEDIATE 'UPDATE users_t SET secret = secret WHERE id = :id RETURNING secret INTO :s'
    USING 2 RETURNING INTO v_secret;
  DBMS_OUTPUT.PUT_LINE(v_login || ' ' || v_secret);
END;
/
```

```text
bob bravo

PL/SQL procedure successfully completed.
```

## SQL-инъекция

```sql
CREATE OR REPLACE PROCEDURE find_user(p_login VARCHAR2) IS
  v_cur SYS_REFCURSOR;
  v_row users_t%ROWTYPE;
BEGIN
  OPEN v_cur FOR 'SELECT * FROM users_t WHERE login = ''' || p_login || '''';
  LOOP
    FETCH v_cur INTO v_row;
    EXIT WHEN v_cur%NOTFOUND;
    DBMS_OUTPUT.PUT_LINE(v_row.login || ' / ' || v_row.secret);
  END LOOP;
  CLOSE v_cur;
END;
/
EXEC find_user('ann')
PROMPT -- malicious input:
EXEC find_user('x'' OR ''1''=''1')
```

```text
Procedure created.

ann / alpha

PL/SQL procedure successfully completed.

-- malicious input:
ann / alpha
bob / bravo

PL/SQL procedure successfully completed.
```

Ввод стал частью оператора и вернул все строки с секретами.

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

```text
Procedure created.

rows found: 1

PL/SQL procedure successfully completed.

rows found: 0

PL/SQL procedure successfully completed.
```

С переменной связывания ввод остаётся значением.

## Что запомнить

- Значения только через связывание
- Имена — белый список
- `DBMS_ASSERT` не заменяет проверку прав
- Статический SQL предпочтительнее
- DDL фиксирует транзакцию
- Литералы плодят курсоры

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Dynamic SQL](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/dynamic-sql.html)
- [PL/SQL Packages: DBMS_ASSERT](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_ASSERT.html)
- [PL/SQL Packages: DBMS_SQL](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_SQL.html)
