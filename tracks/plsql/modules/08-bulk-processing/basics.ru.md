---
title: "Массовая обработка: базовая теория"
lang: ru
track: plsql
kind: module
doc: basics
slug: 08-bulk-processing
part: 2
tags: [plsql, bulk-collect, forall, context-switch, save-exceptions, performance]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Массовая обработка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Коллекции и записи](../07-collections-and-records/basics.ru.md), [Курсоры](../03-cursors/basics.ru.md) · **Время:** ~3 ч

Модуль о `BULK COLLECT`, `FORALL` и ошибках в пачках. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Данные примера

```sql
CREATE TABLE src (id NUMBER PRIMARY KEY, amount NUMBER NOT NULL);
CREATE TABLE dst (id NUMBER PRIMARY KEY, amount NUMBER NOT NULL CHECK (amount >= 0));
INSERT INTO src SELECT level, MOD(level, 100) FROM dual CONNECT BY level <= 100000;
COMMIT;
```

```text
Table created.

Table created.

100000 rows created.

Commit complete.
```

## Построчно

```sql
DECLARE
  v_start PLS_INTEGER := DBMS_UTILITY.GET_TIME;
BEGIN
  FOR r IN (SELECT id, amount FROM src) LOOP
    INSERT INTO dst VALUES (r.id, r.amount);
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('row by row: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
  ROLLBACK;
END;
/
```

```text
row by row: 1.05 s

PL/SQL procedure successfully completed.
```

## Пачками

```sql
DECLARE
  CURSOR c_src IS SELECT id, amount FROM src;
  TYPE t_rows IS TABLE OF c_src%ROWTYPE;
  v_rows  t_rows;
  v_start PLS_INTEGER := DBMS_UTILITY.GET_TIME;
BEGIN
  OPEN c_src;
  LOOP
    FETCH c_src BULK COLLECT INTO v_rows LIMIT 1000;
    EXIT WHEN v_rows.COUNT = 0;
    FORALL i IN 1..v_rows.COUNT
      INSERT INTO dst VALUES v_rows(i);
  END LOOP;
  CLOSE c_src;
  DBMS_OUTPUT.PUT_LINE('bulk: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
  ROLLBACK;
END;
/
```

```text
bulk: .09 s

PL/SQL procedure successfully completed.
```

Та же работа заняла в разы меньше времени. `LIMIT` ограничивает пачку, чтобы коллекция не заняла всю память сеанса (PGA).

## Одним оператором

```sql
DECLARE
  v_start PLS_INTEGER := DBMS_UTILITY.GET_TIME;
BEGIN
  INSERT INTO dst SELECT id, amount FROM src;
  DBMS_OUTPUT.PUT_LINE('one SQL statement: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
  ROLLBACK;
END;
/
```

```text
one SQL statement: .06 s

PL/SQL procedure successfully completed.
```

Правило выбора: **сначала SQL**, затем `BULK COLLECT` + `FORALL`, и только потом построчный цикл.

## Что запомнить

- Переключения движков стоят времени
- Сначала SQL
- `BULK COLLECT` всегда с `LIMIT`
- Выход по `COUNT = 0`
- `FORALL` — один DML
- `SAVE EXCEPTIONS` собирает ошибки

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Bulk SQL and Bulk Binding](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
- [PL/SQL Language Reference: FORALL Statement](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/FORALL-statement.html)
