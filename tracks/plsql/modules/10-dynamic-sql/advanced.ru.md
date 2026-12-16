---
title: "Динамический SQL: продвинутая теория"
lang: ru
track: plsql
kind: module
doc: advanced
slug: 10-dynamic-sql
part: 2
tags: [plsql, dynamic-sql, execute-immediate, dbms-sql, sql-injection, bind-variable, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Динамический SQL: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Таблица `users_t` из базовой теории:

```sql
CREATE TABLE users_t (id NUMBER PRIMARY KEY, login VARCHAR2(30), secret VARCHAR2(30));
INSERT INTO users_t VALUES (1, 'ann', 'alpha');
INSERT INTO users_t VALUES (2, 'bob', 'bravo');
COMMIT;
```

## Имена нельзя связать

Переменные связывания заменяют значения, но не имена таблиц и столбцов.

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

```text
Function created.

2

PL/SQL procedure successfully completed.

ORA-44002: invalid object name

PL/SQL procedure successfully completed.
```

```sql
BEGIN
  DBMS_OUTPUT.PUT_LINE(DBMS_ASSERT.ENQUOTE_NAME('salary'));
  DBMS_OUTPUT.PUT_LINE(DBMS_ASSERT.SIMPLE_SQL_NAME('login'));
  DBMS_OUTPUT.PUT_LINE(DBMS_ASSERT.ENQUOTE_LITERAL('abc'));
  DBMS_OUTPUT.PUT_LINE(DBMS_ASSERT.SIMPLE_SQL_NAME('login; drop'));
EXCEPTION
  WHEN OTHERS THEN DBMS_OUTPUT.PUT_LINE(SUBSTR(SQLERRM, 1, 60));
END;
/
```

```text
"SALARY"
login
'abc'
ORA-44003: invalid SQL name

PL/SQL procedure successfully completed.
```

`DBMS_ASSERT` проверяет форму имени или существование объекта, но не то, **имеет ли пользователь право** к нему обращаться — для этого нужен белый список.

## Позиционное связывание

```sql
DECLARE
  v_n NUMBER;
BEGIN
  EXECUTE IMMEDIATE 'SELECT COUNT(*) FROM users_t WHERE id = :x OR id = :x' INTO v_n USING 1, 2;
  DBMS_OUTPUT.PUT_LINE('in SQL every placeholder takes its own value: ' || v_n);
  EXECUTE IMMEDIATE 'BEGIN :r := :x + :x; END;' USING OUT v_n, IN 5;
  DBMS_OUTPUT.PUT_LINE('in a PL/SQL block a name is bound once: ' || v_n);
END;
/
```

```text
in SQL every placeholder takes its own value: 2
in a PL/SQL block a name is bound once: 10

PL/SQL procedure successfully completed.
```

## `NULL`

```sql
DECLARE
  v_n NUMBER;
  v_null VARCHAR2(1);
BEGIN
  EXECUTE IMMEDIATE 'SELECT COUNT(*) FROM users_t WHERE :f IS NULL' INTO v_n USING v_null;
  DBMS_OUTPUT.PUT_LINE('count: ' || v_n);
END;
/
```

```text
count: 2

PL/SQL procedure successfully completed.
```

Литерал `NULL` в `USING` не разрешён; передают переменную.

## Частые ошибки

- Склейка значений «потому что это число или дата»: преобразование зависит от `NLS`-настроек и тоже может быть атакой.
- Динамический SQL там, где хватает статического: теряется проверка компилятором и зависимости.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Dynamic SQL](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/dynamic-sql.html)
- [PL/SQL Packages: DBMS_ASSERT](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_ASSERT.html)
- [PL/SQL Packages: DBMS_SQL](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_SQL.html)
