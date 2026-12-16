---
title: "Исключения: базовая теория"
lang: ru
track: plsql
kind: module
doc: basics
slug: 04-exceptions
part: 1
tags: [plsql, exception, raise-application-error, autonomous-transaction, error-handling, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Исключения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL внутри PL/SQL](../02-sql-in-plsql/basics.ru.md) · **Время:** ~3 ч

Модуль о том, как ошибки возникают, перехватываются и долетают до вызывающего. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Данные примера

```sql
CREATE TABLE acc (id NUMBER PRIMARY KEY, balance NUMBER(10,2) NOT NULL CHECK (balance >= 0));
INSERT INTO acc VALUES (1, 100);
INSERT INTO acc VALUES (2, 50);
COMMIT;
```

```text
Table created.

1 row created.

1 row created.

Commit complete.
```

## Предопределённые исключения

```sql
DECLARE
  v_balance acc.balance%TYPE;
BEGIN
  SELECT balance INTO v_balance FROM acc WHERE id = 99;
EXCEPTION
  WHEN NO_DATA_FOUND THEN DBMS_OUTPUT.PUT_LINE('no account');
  WHEN TOO_MANY_ROWS THEN DBMS_OUTPUT.PUT_LINE('duplicate account');
END;
/
```

```text
no account

PL/SQL procedure successfully completed.
```

## Свои исключения и `RAISE_APPLICATION_ERROR`

```sql
DECLARE
  e_insufficient EXCEPTION;
  PRAGMA EXCEPTION_INIT(e_insufficient, -20010);
BEGIN
  BEGIN
    RAISE_APPLICATION_ERROR(-20010, 'insufficient funds');
  EXCEPTION
    WHEN e_insufficient THEN
      DBMS_OUTPUT.PUT_LINE('code ' || SQLCODE || ': ' || SQLERRM);
  END;
END;
/
```

```text
code -20010: ORA-20010: insufficient funds

PL/SQL procedure successfully completed.
```

`RAISE_APPLICATION_ERROR` принимает номер от −20999 до −20000 и текст — так об ошибке узнаёт клиент. `PRAGMA EXCEPTION_INIT` связывает имя с номером, чтобы ловить ошибку по имени.

## Ошибки Oracle по имени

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

```text
balance cannot be negative

PL/SQL procedure successfully completed.
```

## Распространение

```sql
DECLARE
  PROCEDURE inner_step IS
  BEGIN
    DBMS_OUTPUT.PUT_LINE('inner starts');
    RAISE VALUE_ERROR;
  END;
BEGIN
  BEGIN
    inner_step;
    DBMS_OUTPUT.PUT_LINE('not printed');
  END;
  DBMS_OUTPUT.PUT_LINE('not printed either');
EXCEPTION
  WHEN VALUE_ERROR THEN DBMS_OUTPUT.PUT_LINE('caught outside');
END;
/
```

```text
inner starts
caught outside

PL/SQL procedure successfully completed.
```

Оставшиеся операторы блока не выполняются: управление уходит наружу, пока не найдётся обработчик.

## Что запомнить

- Исключение прерывает блок и поднимается выше
- Коды приложения: −20999…−20000
- Ловите конкретные исключения
- `OTHERS` обязан пробрасывать
- Журнал — автономной транзакцией
- Пойманная ошибка не откатывает прошлые операторы

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Error Handling](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-error-handling.html)
- [PL/SQL Packages: DBMS_UTILITY](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_UTILITY.html)
