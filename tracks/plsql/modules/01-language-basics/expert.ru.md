---
title: "Основы языка PL/SQL: экспертная теория"
lang: ru
track: plsql
kind: module
doc: expert
slug: 01-language-basics
part: 1
tags: [plsql, block, variable, control-flow, null, compilation, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Основы языка PL/SQL: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Что происходит при компиляции

Исходный текст хранится в словаре, компилятор PL/SQL строит из него байт-код (режим `INTERPRETED`) или машинный код (`NATIVE`). SQL внутри блока выполняет SQL-движок, процедурные операторы — PL/SQL-движок; переход между ними называется переключением контекста.

```sql
SELECT name, value FROM v$parameter WHERE name IN ('plsql_code_type', 'plsql_optimize_level', 'plsql_warnings') ORDER BY name;
```

```text
NAME                       VALUE
-------------------------- --------------------
plsql_code_type            INTERPRETED
plsql_optimize_level       2
plsql_warnings             DISABLE:ALL
```

```sql
CREATE OR REPLACE PROCEDURE greet(p_name VARCHAR2) IS
BEGIN
  DBMS_OUTPUT.PUT_LINE('Hi, ' || p_name);
END;
/
SELECT line, RTRIM(text, CHR(10)) AS text FROM user_source WHERE name = 'GREET' ORDER BY line;
EXEC greet('Oracle')
```

```text
Procedure created.

LINE TEXT
---- ------------------------------------------------------------
   1 PROCEDURE greet(p_name VARCHAR2) IS
   2 BEGIN
   3   DBMS_OUTPUT.PUT_LINE('Hi, ' || p_name);
   4 END;

Hi, Oracle

PL/SQL procedure successfully completed.
```

## Предупреждения

```sql
ALTER SESSION SET plsql_warnings = 'ENABLE:ALL';
CREATE OR REPLACE PROCEDURE warned IS
  v NUMBER;
BEGIN
  IF FALSE THEN
    v := 1;
  END IF;
EXCEPTION WHEN OTHERS THEN NULL;
END;
/
SHOW ERRORS
ALTER SESSION SET plsql_warnings = 'DISABLE:ALL';
```

```text
Session altered.

SP2-0804: Procedure created with compilation warningsHelp: https://docs.oracle.com/error-help/db/sp2-0804/

Errors for PROCEDURE WARNED:

LINE/COL ERROR
-------- -----------------------------------------------------------------
1/1      PLW-05018: unit WARNED omitted optional AUTHID clause; default
         value DEFINER used

5/5      PLW-06002: Unreachable code
7/16     PLW-06002: Unreachable code
7/16     PLW-06009: procedure "WARNED" OTHERS handler does not end in
         RAISE

Session altered.
```

`PLSQL_WARNINGS` включает подсказки компилятора: недостижимый код, `WHEN OTHERS` без `RAISE`, пропущенный `AUTHID`. Это бесплатный статический анализ.

## Условная компиляция

```sql
ALTER SESSION SET plsql_ccflags = 'debug:TRUE';
BEGIN
  $IF $$debug $THEN
    DBMS_OUTPUT.PUT_LINE('debug build, line ' || $$PLSQL_LINE);
  $ELSE
    DBMS_OUTPUT.PUT_LINE('release build');
  $END
END;
/
```

```text
Session altered.

debug build, line 3

PL/SQL procedure successfully completed.
```

Директивы `$IF` обрабатываются до компиляции: выключенная ветка в код не попадает. `$$PLSQL_LINE` и `$$PLSQL_UNIT` удобны для журналов.

## Справочник

| Конструкция | Синтаксис |
|---|---|
| блок | `[DECLARE …] BEGIN … [EXCEPTION …] END;` |
| константа | `name CONSTANT type := value;` |
| тип по столбцу и строке | `tab.col%TYPE`, `tab%ROWTYPE` |
| условие | `IF … THEN … ELSIF … ELSE … END IF;` |
| `CASE`-оператор | `CASE x WHEN a THEN …; ELSE …; END CASE;` |
| циклы | `LOOP`, `WHILE cond LOOP`, `FOR i IN [REVERSE] a..b LOOP` … `END LOOP;` |
| управление | `EXIT [label] [WHEN …]`, `CONTINUE [label] [WHEN …]`, `GOTO` |
| пустой оператор | `NULL;` |

| Тип | Особенность |
|---|---|
| `NUMBER` | десятичный, как в SQL |
| `PLS_INTEGER`, `BINARY_INTEGER` | 32-битный целый, быстрый, переполнение — ORA-01426 |
| `SIMPLE_INTEGER` | без `NULL` и без проверки переполнения |
| `BOOLEAN` | `TRUE`, `FALSE`, `NULL` |
| `VARCHAR2(n)` | до 32767 байт в PL/SQL |

Присваивание дробного числа целому типу и пустой диапазон цикла:

```sql
DECLARE
  v_int PLS_INTEGER;
BEGIN
  v_int := 2.5;
  DBMS_OUTPUT.PUT_LINE('2.5 -> ' || v_int);
  v_int := -2.5;
  DBMS_OUTPUT.PUT_LINE('-2.5 -> ' || v_int);
  FOR i IN 1..0 LOOP DBMS_OUTPUT.PUT_LINE('never'); END LOOP;
  FOR i IN 3..1 LOOP DBMS_OUTPUT.PUT_LINE('never'); END LOOP;
  DBMS_OUTPUT.PUT_LINE('0.5 = ' || 0.5);
END;
/
```

```text
2.5 -> 3
-2.5 -> -3
0.5 = .5

PL/SQL procedure successfully completed.
```

Цикл `FOR i IN 3..1` не выполняется ни разу: для обратного порядка нужен `REVERSE 1..3`.

## Подвохи

### Подвох 1. Три значения вместо двух

Пустая строка равна `NULL`, а `NOT NULL` остаётся `NULL`, поэтому выполняется ветка `ELSE`.

```sql
DECLARE
  v_a VARCHAR2(10) := '';
  v_b BOOLEAN;
BEGIN
  DBMS_OUTPUT.PUT_LINE(CASE WHEN v_a IS NULL THEN 'empty string is NULL' ELSE 'not null' END);
  IF NOT v_b THEN DBMS_OUTPUT.PUT_LINE('not b'); ELSE DBMS_OUTPUT.PUT_LINE('else branch'); END IF;
  DBMS_OUTPUT.PUT_LINE('[' || 'a' || v_a || 'b' || ']');
END;
/
```

```text
empty string is NULL
else branch
[ab]

PL/SQL procedure successfully completed.
```

### Подвох 2. Оператор `CASE` падает, выражение — нет

Из продвинутой теории: ORA-06592 при отсутствии подходящей ветки и `ELSE`.

### Подвох 3. `SET SERVEROUTPUT OFF`

Приложение, как правило, не читает буфер `DBMS_OUTPUT`. «Залогированная» так ошибка исчезает без следа (пример ревью 2).

## Чек-лист code review

- [ ] Нет сравнений `= NULL` и `<> NULL`, ветка для `NULL` продумана
- [ ] У каждого `CASE` есть `ELSE`
- [ ] У функции `RETURN` на всех путях
- [ ] Магические числа вынесены в именованные константы
- [ ] Нет `WHEN OTHERS` без `RAISE`
- [ ] После развёртывания нет объектов `INVALID`; предупреждения просмотрены

## Пример code review 1: функция без учёта `NULL`

Плохой код:

```sql
CREATE OR REPLACE FUNCTION shipping(p_total NUMBER) RETURN NUMBER IS
  v_cost NUMBER;
BEGIN
  IF p_total < 100 THEN v_cost := 10; END IF;
  IF p_total >= 100 THEN v_cost := 0; END IF;
  RETURN v_cost;
END;
/
SELECT NVL(TO_CHAR(shipping(NULL)), 'NULL') AS cost FROM dual;
```

```text
Function created.

COST
------
NULL
```

Замечания: два независимых `IF` вместо одного решения; при `NULL` не срабатывает ни один, и функция молча возвращает `NULL` — дальше он «заразит» всю сумму заказа; числа без имён.

Исправленный код:

```sql
CREATE OR REPLACE FUNCTION shipping(p_total NUMBER) RETURN NUMBER IS
  c_free_from CONSTANT NUMBER := 100;
  c_fee       CONSTANT NUMBER := 10;
BEGIN
  IF p_total IS NULL THEN
    RAISE_APPLICATION_ERROR(-20001, 'order total is required');
  END IF;
  RETURN CASE WHEN p_total >= c_free_from THEN 0 ELSE c_fee END;
END;
/
SELECT shipping(50) AS small, shipping(100) AS big FROM dual;
SELECT shipping(NULL) FROM dual;
```

```text
Function created.

     SMALL        BIG
---------- ----------
        10          0

SELECT shipping(NULL) FROM dual
       *
ERROR at line 1:
ORA-20001: order total is required
ORA-06512: at "LEARN.SHIPPING", line 6
```

## Пример code review 2: проглоченная ошибка

Плохой код:

```sql
CREATE TABLE audit_log (msg VARCHAR2(10));
CREATE OR REPLACE PROCEDURE write_log(p_msg VARCHAR2) IS
BEGIN
  INSERT INTO audit_log VALUES (p_msg);
EXCEPTION WHEN OTHERS THEN
  DBMS_OUTPUT.PUT_LINE('error: ' || SQLERRM);
END;
/
SET SERVEROUTPUT OFF
EXEC write_log('a message that is too long')
SELECT COUNT(*) AS logged FROM audit_log;
SET SERVEROUTPUT ON SIZE UNLIMITED
```

```text
Table created.

Procedure created.

PL/SQL procedure successfully completed.

    LOGGED
----------
         0
```

Замечания: блок «выполнился успешно», а строки нет. `WHEN OTHERS` без `RAISE` превращает любую ошибку в тишину, а сообщение уходит в буфер, который никто не читает.

Исправленный код — обработчик просто убран:

```sql
CREATE OR REPLACE PROCEDURE write_log(p_msg VARCHAR2) IS
BEGIN
  INSERT INTO audit_log VALUES (p_msg);
END;
/
EXEC write_log('a message that is too long')
```

```text
Procedure created.

BEGIN write_log('a message that is too long'); END;

*
ERROR at line 1:
ORA-12899: value too large for column "LEARN"."AUDIT_LOG"."MSG" (actual: 26, maximum: 10)
ORA-06512: at "LEARN.WRITE_LOG", line 3
ORA-06512: at line 1
Help: https://docs.oracle.com/error-help/db/ora-12899/
```

## Вопросы с собеседований

**1. Из чего состоит блок?**

<details><summary>Ответ</summary>

`DECLARE` (необязательно), `BEGIN`, `EXCEPTION` (необязательно), `END;`.

</details>

**2. Чем анонимный блок отличается от процедуры?**

<details><summary>Ответ</summary>

Анонимный не хранится в базе и не имеет имени; процедуру компилируют один раз и вызывают по имени.

</details>

**3. Значение неинициализированной переменной?**

<details><summary>Ответ</summary>

`NULL`.

</details>

**4. `PLS_INTEGER` против `NUMBER`?**

<details><summary>Ответ</summary>

`PLS_INTEGER` быстрее (аппаратная арифметика), но ограничен 32 битами.

</details>

**5. Что делает `/` в SQL\*Plus?**

<details><summary>Ответ</summary>

Отправляет буфер с блоком на выполнение.

</details>

**6. Подвох: что выведет `IF v <> 1` при `v IS NULL`?**

<details><summary>Ответ</summary>

Ветка не выполнится: результат «неизвестно».

</details>

**7. Оператор и выражение `CASE` без подходящей ветки?**

<details><summary>Ответ</summary>

Оператор бросает ORA-06592, выражение возвращает `NULL`.

</details>

**8. Что будет с процедурой, в которой ошибка компиляции?**

<details><summary>Ответ</summary>

Объект создан со статусом `INVALID`; ошибки в `USER_ERRORS`.

</details>

**9. Где выполняется PL/SQL?**

<details><summary>Ответ</summary>

На сервере, в PL/SQL-движке; SQL из него передаётся SQL-движку.

</details>

**10. Что такое условная компиляция?**

<details><summary>Ответ</summary>

Директивы `$IF … $END`, отбирающие код до компиляции.

</details>

## Шпаргалка

```text
DECLARE ... BEGIN ... EXCEPTION ... END;  then /
:= assign,  = compare,  IS NULL
ELSIF (not ELSEIF)
CASE statement without ELSE -> ORA-06592
FOR i IN 1..n (counter is declared by the loop)
SET SERVEROUTPUT ON
SHOW ERRORS / USER_ERRORS
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [PL/SQL Language Reference: Overview](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/overview.html)
- [PL/SQL Language Reference: Language Fundamentals](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-language-fundamentals.html)
- [PL/SQL Language Reference: Data Types](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-data-types.html)
- [PL/SQL Language Reference: Control Statements](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-control-statements.html)
- [PL/SQL Language Reference: Optimization and Tuning](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
