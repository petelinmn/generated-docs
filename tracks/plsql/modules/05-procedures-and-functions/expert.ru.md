---
title: "Процедуры и функции: экспертная теория"
lang: ru
track: plsql
kind: module
doc: expert
slug: 05-procedures-and-functions
part: 1
tags: [plsql, procedure, function, parameter-modes, authid, deterministic]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Процедуры и функции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Права: `AUTHID`

```sql
SELECT object_name, authid FROM user_procedures WHERE object_name IN ('YEARLY', 'RAISE_SALARY') AND procedure_name IS NULL ORDER BY 1;
CREATE OR REPLACE PROCEDURE whoami AUTHID CURRENT_USER IS
BEGIN
  DBMS_OUTPUT.PUT_LINE(SYS_CONTEXT('USERENV', 'CURRENT_USER'));
END;
/
SELECT object_name, authid FROM user_procedures WHERE object_name = 'WHOAMI';
```

```text
OBJECT_NAME    AUTHID
-------------- ------------
RAISE_SALARY   DEFINER
YEARLY         DEFINER

Procedure created.

OBJECT_NAME    AUTHID
-------------- ------------
WHOAMI         CURRENT_USER
```

`DEFINER` (по умолчанию) исполняет код с правами **владельца**: пользователь получает только `EXECUTE`, а доступа к таблицам не имеет — это основа API из процедур. Привилегии, выданные владельцу через роли, в таком коде не действуют. `CURRENT_USER` исполняет с правами вызывающего.

```sql
CREATE OR REPLACE FUNCTION yearly(p_salary NUMBER) RETURN NUMBER DETERMINISTIC IS
BEGIN
  RETURN p_salary * 12;
END;
/
SELECT name, yearly(salary) AS per_year FROM emp ORDER BY id;
```

```sql
CREATE OR REPLACE PROCEDURE raise_salary(
  p_id      IN  emp.id%TYPE,
  p_percent IN  NUMBER DEFAULT 10,
  p_new     OUT emp.salary%TYPE) IS
BEGIN
  UPDATE emp SET salary = salary * (1 + p_percent / 100) WHERE id = p_id
  RETURNING salary INTO p_new;
END;
/
DECLARE
  v NUMBER;
BEGIN
  raise_salary(1, p_new => v);
  DBMS_OUTPUT.PUT_LINE('default: ' || v);
  raise_salary(p_new => v, p_id => 2, p_percent => 50);
  DBMS_OUTPUT.PUT_LINE('named: ' || v);
  ROLLBACK;
END;
/
```

## `DETERMINISTIC`

```sql
CREATE TABLE calls (n NUMBER);
CREATE OR REPLACE FUNCTION slow_square(p NUMBER) RETURN NUMBER DETERMINISTIC IS
BEGIN
  DBMS_OUTPUT.PUT_LINE('computing ' || p);
  RETURN p * p;
END;
/
SELECT slow_square(3) AS a FROM dual CONNECT BY level <= 4;
```

```text
Table created.

Function created.

         A
----------
         9
         9
         9
         9

computing 3
```

Для четырёх строк с одним аргументом функция выполнилась один раз. `DETERMINISTIC` — ваше обещание, что результат зависит только от аргументов; Oracle вправе переиспользовать значение, но не обязан. Обещание, не соответствующее действительности, даёт неверные результаты.

## Локальные подпрограммы

```sql
DECLARE
  FUNCTION is_even(n PLS_INTEGER) RETURN BOOLEAN;
  FUNCTION is_odd(n PLS_INTEGER) RETURN BOOLEAN IS
  BEGIN
    RETURN n <> 0 AND is_even(n - 1);
  END;
  FUNCTION is_even(n PLS_INTEGER) RETURN BOOLEAN IS
  BEGIN
    RETURN n = 0 OR is_odd(n - 1);
  END;
BEGIN
  DBMS_OUTPUT.PUT_LINE(CASE WHEN is_even(10) THEN '10 is even' ELSE '10 is odd' END);
END;
/
```

```text
10 is even

PL/SQL procedure successfully completed.
```

Подпрограммы можно объявлять внутри блока; для взаимной рекурсии нужно предварительное объявление.

## Справочник

| Конструкция | Смысл |
|---|---|
| `CREATE OR REPLACE PROCEDURE p(a IN type DEFAULT x, b OUT type)` | процедура |
| `FUNCTION f(…) RETURN type` | функция |
| `DETERMINISTIC` | результат зависит только от аргументов |
| `RESULT_CACHE` | кэш результатов между сеансами |
| `PIPELINED` | табличная функция, см. [модуль 13](../13-object-types-and-pipelined/overview.ru.md) |
| `AUTHID DEFINER \| CURRENT_USER` | чьи права |
| `PARALLEL_ENABLE` | разрешить параллельное выполнение |
| `PRAGMA UDF` | оптимизация для вызова из SQL |

Тип параметра объявляется **без размера**: `VARCHAR2`, а не `VARCHAR2(10)`; размер задаёт вызывающий. Удобнее всего `%TYPE`.

Именованные аргументы работают и при вызове из SQL:

```sql
CREATE OR REPLACE FUNCTION bonus(p_salary NUMBER, p_rate NUMBER DEFAULT 0.1) RETURN NUMBER IS
BEGIN
  RETURN p_salary * p_rate;
END;
/
SELECT bonus(100) AS a, bonus(100, p_rate => 0.2) AS b FROM dual;
```

```text
Function created.

         A          B
---------- ----------
        10         20
```

## Подвохи

### Подвох 1. Путь без `RETURN`

Компилируется, но падает ORA-06503 именно на редком значении.

### Подвох 2. `OUT` не виден после ошибки

Значение переменной осталось старым (пример выше).

### Подвох 3. Функция на каждую строку запроса

Переключение контекста SQL ↔ PL/SQL для каждой строки. Простую логику пишите в SQL, иначе используйте `PRAGMA UDF` или SQL-макрос.

## Чек-лист code review

- [ ] У функции `RETURN` на всех путях
- [ ] Функция не имеет побочных эффектов
- [ ] Типы параметров через `%TYPE`
- [ ] `DETERMINISTIC` объявлен только там, где это правда
- [ ] Выбран и объяснён `AUTHID`
- [ ] Вызовы с несколькими параметрами используют имена

## Вопросы с собеседований

**1. Процедура против функции?**

<details><summary>Ответ</summary>

Функция возвращает значение и может участвовать в выражениях и SQL.

</details>

**2. Какие режимы параметров?**

<details><summary>Ответ</summary>

`IN`, `OUT`, `IN OUT`.

</details>

**3. Что такое definer rights?**

<details><summary>Ответ</summary>

Код исполняется с правами владельца.

</details>

**4. Действуют ли роли внутри definer-процедуры?**

<details><summary>Ответ</summary>

Нет, нужны прямые привилегии.

</details>

**5. Что означает `NOCOPY`?**

<details><summary>Ответ</summary>

Подсказка передавать `OUT`/`IN OUT` по ссылке.

</details>

**6. Подвох: что увидит вызывающий в `OUT` после исключения?**

<details><summary>Ответ</summary>

Старое значение.

</details>

**7. Можно ли функцию с `UPDATE` вызвать из `SELECT`?**

<details><summary>Ответ</summary>

Нет, ORA-14551.

</details>

**8. Зачем `DETERMINISTIC`?**

<details><summary>Ответ</summary>

Позволяет переиспользовать результат и создавать индексы по функции.

</details>

**9. Можно ли указать размер параметра?**

<details><summary>Ответ</summary>

Нет, только тип.

</details>

**10. Что такое перегрузка?**

<details><summary>Ответ</summary>

Одно имя с разными параметрами — только в пакетах и локально.

</details>

## Шпаргалка

```text
IN read-only, OUT starts NULL, IN OUT both
call by name: p(p_id => 1)
function: RETURN on every path, no side effects
AUTHID DEFINER (default) / CURRENT_USER
DETERMINISTIC is a promise
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [PL/SQL Language Reference: Subprograms](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-subprograms.html)
- [PL/SQL Language Reference: Invoker and Definer Rights](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-subprograms.html)
