---
title: "Основы языка PL/SQL: продвинутая теория"
lang: ru
track: plsql
kind: module
doc: advanced
slug: 01-language-basics
part: 1
tags: [plsql, block, variable, control-flow, null, compilation, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Основы языка PL/SQL: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## `NULL` в условиях

```sql
DECLARE
  v_a NUMBER;
BEGIN
  IF v_a = 1 THEN DBMS_OUTPUT.PUT_LINE('equal');
  ELSIF v_a <> 1 THEN DBMS_OUTPUT.PUT_LINE('different');
  ELSE DBMS_OUTPUT.PUT_LINE('unknown');
  END IF;
  CASE v_a
    WHEN 1 THEN DBMS_OUTPUT.PUT_LINE('one');
    WHEN 2 THEN DBMS_OUTPUT.PUT_LINE('two');
  END CASE;
END;
/
```

```text
unknown
DECLARE
*
ERROR at line 1:
ORA-06592: CASE not found while executing CASE statement
ORA-06512: at line 11
Help: https://docs.oracle.com/error-help/db/ora-06592/
```

Сравнение с `NULL` даёт «неизвестно», поэтому не сработали ни `=`, ни `<>`. Оператор `CASE` без `ELSE`, не нашедший ветки, бросает ORA-06592, а **выражение** `CASE` в той же ситуации вернуло бы `NULL`.

## Ошибки компиляции

```sql
CREATE OR REPLACE PROCEDURE broken IS
BEGIN
  undeclared := 1;
END;
/
SHOW ERRORS
SELECT status FROM user_objects WHERE object_name = 'BROKEN';
```

```text
Warning: Procedure created with compilation errors.

Errors for PROCEDURE BROKEN:

LINE/COL ERROR
-------- -----------------------------------------------------------------
3/3      PL/SQL: Statement ignored
3/3      PLS-00201: identifier 'UNDECLARED' must be declared

STATUS
-------
INVALID
```

Сохранённый объект с ошибками всё равно создаётся, но получает статус `INVALID`. Причину показывают `SHOW ERRORS` и представление `USER_ERRORS`. Скрипт развёртывания обязан это проверять.

## Типы

```sql
DECLARE
  v_small VARCHAR2(3);
  v_int   PLS_INTEGER := 2147483647;
BEGIN
  BEGIN
    v_int := v_int + 1;
  EXCEPTION WHEN OTHERS THEN DBMS_OUTPUT.PUT_LINE(SQLERRM);
  END;
  BEGIN
    v_small := 'abcd';
  EXCEPTION WHEN OTHERS THEN DBMS_OUTPUT.PUT_LINE(SQLERRM);
  END;
  DBMS_OUTPUT.PUT_LINE('7/2=' || 7/2);
END;
/
```

```text
ORA-01426: numeric overflow
ORA-06502: PL/SQL: value or conversion error: character string buffer too small
7/2=3.5

PL/SQL procedure successfully completed.
```

`PLS_INTEGER` — быстрый целый тип с фиксированным диапазоном и переполнением. Длина `VARCHAR2` проверяется при присваивании. Деление целых даёт дробь, а не целое.

## Частые ошибки

- `IF x = NULL` вместо `IF x IS NULL`.
- `CASE` без `ELSE`.
- `VARCHAR2(100)` «с запасом» вместо `%TYPE` (см. [модуль 02](../02-sql-in-plsql/basics.ru.md)).

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Overview](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/overview.html)
- [PL/SQL Language Reference: Language Fundamentals](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-language-fundamentals.html)
- [PL/SQL Language Reference: Data Types](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-data-types.html)
- [PL/SQL Language Reference: Control Statements](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-control-statements.html)
- [PL/SQL Language Reference: Optimization and Tuning](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
