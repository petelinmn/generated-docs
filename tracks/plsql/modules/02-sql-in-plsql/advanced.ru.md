---
title: "SQL внутри PL/SQL: продвинутая теория"
lang: ru
track: plsql
kind: module
doc: advanced
slug: 02-sql-in-plsql
part: 1
tags: [plsql, select-into, dml, merge, sql-rowcount, type-attribute, transaction, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# SQL внутри PL/SQL: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Имена переменных

```sql
DECLARE
  id NUMBER := 1;
  v_count NUMBER;
BEGIN
  SELECT COUNT(*) INTO v_count FROM emp WHERE id = id;
  DBMS_OUTPUT.PUT_LINE('bad name: ' || v_count || ' rows');
END;
/
DECLARE
  p_id NUMBER := 1;
  v_count NUMBER;
BEGIN
  SELECT COUNT(*) INTO v_count FROM emp WHERE id = p_id;
  DBMS_OUTPUT.PUT_LINE('prefixed: ' || v_count || ' rows');
END;
/
```

```text
bad name: 3 rows

PL/SQL procedure successfully completed.

prefixed: 1 rows

PL/SQL procedure successfully completed.
```

Внутри SQL-оператора имя сначала ищется среди столбцов. `WHERE id = id` сравнивает столбец с самим собой. Правило именования: параметры `p_`, переменные `v_`.

## MERGE

Таблица `emp` из базовой теории:

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), dept VARCHAR2(10), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 'dev', 100);
INSERT INTO emp VALUES (2, 'Bob', 'dev', 90);
INSERT INTO emp VALUES (3, 'Eve', 'ops', 80);
COMMIT;
```

```sql
BEGIN
  MERGE INTO emp t
  USING (SELECT 3 AS id, 'Eve' AS name, 'ops' AS dept, 95 AS salary FROM dual
         UNION ALL SELECT 4, 'Dan', 'ops', 70 FROM dual) s
  ON (t.id = s.id)
  WHEN MATCHED THEN UPDATE SET t.salary = s.salary
  WHEN NOT MATCHED THEN INSERT VALUES (s.id, s.name, s.dept, s.salary);
  DBMS_OUTPUT.PUT_LINE('merged ' || SQL%ROWCOUNT);
  COMMIT;
END;
/
SELECT id, name, salary FROM emp ORDER BY id;
```

```text
merged 2

PL/SQL procedure successfully completed.

        ID NAME                           SALARY
---------- -------------------------- ----------
         1 Ann                               100
         2 Bob                                90
         3 Eve                                95
         4 Dan                                70
```

Один оператор вместо «проверить и вставить или обновить».

## Точки сохранения

```sql
BEGIN
  INSERT INTO emp VALUES (5, 'Kim', 'qa', 60);
  SAVEPOINT before_second;
  BEGIN
    INSERT INTO emp VALUES (1, 'Dup', 'qa', 60);
  EXCEPTION WHEN DUP_VAL_ON_INDEX THEN
    ROLLBACK TO before_second;
    DBMS_OUTPUT.PUT_LINE('duplicate skipped');
  END;
  COMMIT;
END;
/
SELECT COUNT(*) AS employees FROM emp;
```

```text
duplicate skipped

PL/SQL procedure successfully completed.

 EMPLOYEES
----------
         5
```

`ROLLBACK TO` отменяет только изменения после точки; транзакция и остальные изменения остаются.

## Функции только для SQL

```sql
DECLARE
  v_x VARCHAR2(10);
BEGIN
  v_x := DECODE(1, 1, 'yes', 'no');
END;
/
```

```text
  v_x := DECODE(1, 1, 'yes', 'no');
         *
ERROR at line 4:
ORA-06550: line 4, column 10:
PLS-00204: function or pseudo-column 'DECODE' may be used inside a SQL statement only
ORA-06550: line 4, column 3:
PL/SQL: Statement ignored
Help: https://docs.oracle.com/error-help/db/ora-06550/
```

`DECODE`, агрегаты и аналитические функции доступны в SQL-операторах, но не в процедурных выражениях. В PL/SQL пишут `CASE`.

## Частые ошибки

- `SELECT COUNT(*)` «чтобы проверить», а потом `SELECT INTO`: два запроса и гонка между ними.
- `COMMIT` внутри процедуры, которую вызывают из чужой транзакции.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Static SQL](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/static-sql.html)
- [PL/SQL Language Reference: Data Types](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-data-types.html)
- [PL/SQL Language Reference: Error Handling](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-error-handling.html)
- [PL/SQL Language Reference: Language Fundamentals (name resolution)](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-language-fundamentals.html)
