---
title: "Основы языка PL/SQL: базовая теория"
lang: ru
track: plsql
kind: module
doc: basics
slug: 01-language-basics
part: 1
tags: [plsql, block, variable, control-flow, null, compilation, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Основы языка PL/SQL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL: выборка](../../../sql/modules/02-select/basics.ru.md) · **Время:** ~3 ч

Модуль о блоке, переменных и управляющих конструкциях. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Первый блок

```sql
BEGIN
  DBMS_OUTPUT.PUT_LINE('Hello from PL/SQL');
END;
/
```

```text
Hello from PL/SQL

PL/SQL procedure successfully completed.
```

Блок заканчивается `END;`, а строка с одной косой чертой `/` в SQL\*Plus отправляет его на выполнение. `DBMS_OUTPUT` пишет в буфер сеанса: без `SET SERVEROUTPUT ON` вывода не видно.

## Переменные

```sql
DECLARE
  c_rate   CONSTANT NUMBER := 0.2;
  v_price  NUMBER(8,2) := 100;
  v_total  NUMBER(8,2);
  v_note   VARCHAR2(20);
  v_count  PLS_INTEGER NOT NULL := 0;
BEGIN
  v_total := v_price * (1 + c_rate);
  DBMS_OUTPUT.PUT_LINE('total=' || v_total);
  DBMS_OUTPUT.PUT_LINE('note is ' || CASE WHEN v_note IS NULL THEN 'NULL' ELSE v_note END);
  v_count := v_count + 1;
  DBMS_OUTPUT.PUT_LINE('count=' || v_count);
END;
/
```

```text
total=120
note is NULL
count=1

PL/SQL procedure successfully completed.
```

Неинициализированная переменная равна `NULL`. `CONSTANT` и `NOT NULL` требуют значения при объявлении. Присваивание — `:=`, сравнение — `=`.

## Область видимости

```sql
<<outer_block>>
DECLARE
  v_x NUMBER := 1;
BEGIN
  DECLARE
    v_x NUMBER := 2;
  BEGIN
    DBMS_OUTPUT.PUT_LINE('inner=' || v_x || ' outer=' || outer_block.v_x);
  END;
END;
/
```

```text
inner=2 outer=1

PL/SQL procedure successfully completed.
```

Вложенный блок видит переменные внешнего; одноимённая переменная их перекрывает. Доступ к внешней — через метку блока.

## Условия и циклы

```sql
DECLARE
  v_i PLS_INTEGER := 0;
BEGIN
  FOR i IN REVERSE 1..3 LOOP
    DBMS_OUTPUT.PUT('for ' || i || '; ');
  END LOOP;
  DBMS_OUTPUT.NEW_LINE;
  LOOP
    v_i := v_i + 1;
    CONTINUE WHEN v_i = 2;
    EXIT WHEN v_i > 4;
    DBMS_OUTPUT.PUT('loop ' || v_i || '; ');
  END LOOP;
  DBMS_OUTPUT.NEW_LINE;
  WHILE v_i > 3 LOOP
    v_i := v_i - 1;
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('after while: ' || v_i);
END;
/
```

```text
for 3; for 2; for 1;
loop 1; loop 3; loop 4;
after while: 3

PL/SQL procedure successfully completed.
```

`ELSIF` пишется без второй `E`. `FOR` объявляет свой счётчик сам; `CONTINUE WHEN` и `EXIT WHEN` управляют циклом.

## Что запомнить

- Единица программы — блок
- Переменные по умолчанию `NULL`
- Логика трёхзначная
- `CASE`-оператор требует подходящей ветки
- Объект с ошибками получает `INVALID`
- Что решает SQL, не пишут циклом

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Overview](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/overview.html)
- [PL/SQL Language Reference: Language Fundamentals](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-language-fundamentals.html)
- [PL/SQL Language Reference: Data Types](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-data-types.html)
- [PL/SQL Language Reference: Control Statements](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-control-statements.html)
- [PL/SQL Language Reference: Optimization and Tuning](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
