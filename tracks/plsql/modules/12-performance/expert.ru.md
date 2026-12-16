---
title: "Производительность PL/SQL: экспертная теория"
lang: ru
track: plsql
kind: module
doc: expert
slug: 12-performance
part: 3
tags: [plsql, performance, context-switch, result-cache, udf-pragma, nocopy, plsql-warnings]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Производительность PL/SQL: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## `NOCOPY`

```sql
DECLARE
  TYPE t_list IS TABLE OF VARCHAR2(10) INDEX BY PLS_INTEGER;
  v_list t_list;
  PROCEDURE by_value(p IN OUT t_list) IS
  BEGIN
    p(1) := 'changed';
    RAISE VALUE_ERROR;
  END;
  PROCEDURE by_reference(p IN OUT NOCOPY t_list) IS
  BEGIN
    p(1) := 'changed';
    RAISE VALUE_ERROR;
  END;
BEGIN
  v_list(1) := 'original';
  BEGIN by_value(v_list); EXCEPTION WHEN VALUE_ERROR THEN NULL; END;
  DBMS_OUTPUT.PUT_LINE('IN OUT after an exception: ' || v_list(1));
  BEGIN by_reference(v_list); EXCEPTION WHEN VALUE_ERROR THEN NULL; END;
  DBMS_OUTPUT.PUT_LINE('IN OUT NOCOPY after an exception: ' || v_list(1));
END;
/
```

```text
IN OUT after an exception: original
IN OUT NOCOPY after an exception: changed

PL/SQL procedure successfully completed.
```

`IN OUT` передаётся копированием туда и обратно, поэтому при исключении у вызывающего остаётся прежнее значение. `NOCOPY` передаёт по ссылке: без копий, но изменения видны даже после ошибки. Это подсказка, компилятор вправе её не выполнить.

## Предупреждения компилятора

```sql
ALTER SESSION SET plsql_warnings = 'ENABLE:ALL';
CREATE OR REPLACE PROCEDURE noisy(p_list IN OUT VARCHAR2) IS
BEGIN
  IF FALSE THEN
    DBMS_OUTPUT.PUT_LINE('never');
  END IF;
EXCEPTION
  WHEN OTHERS THEN NULL;
END;
/
SELECT line, attribute, SUBSTR(text, 1, 60) AS text FROM user_errors WHERE name = 'NOISY' ORDER BY sequence;
ALTER SESSION SET plsql_warnings = 'DISABLE:ALL';
```

```text
Session altered.

SP2-0804: Procedure created with compilation warningsHelp: https://docs.oracle.com/error-help/db/sp2-0804/

LINE ATTRIBUTE TEXT
---- --------- ------------------------------------------------------------
   1 WARNING   PLW-07203: parameter 'P_LIST' may benefit from use of the NO
   1 WARNING   PLW-05018: unit NOISY omitted optional AUTHID clause; defaul
   7 WARNING   PLW-06009: procedure "NOISY" OTHERS handler does not end in
   7 WARNING   PLW-06002: Unreachable code
   4 WARNING   PLW-06002: Unreachable code

Session altered.
```

## Уровень оптимизации и вид кода

```sql
SELECT name, plsql_optimize_level AS lvl, plsql_code_type AS code_type FROM user_plsql_object_settings WHERE name = 'LABEL_OF';
```

```text
NAME                                                 LVL CODE_TYPE
--------------------------------------------- ---------- ------------
LABEL_OF                                               2 INTERPRETED
```

`PLSQL_OPTIMIZE_LEVEL = 2` (по умолчанию) переставляет и убирает лишний код, 3 ещё и встраивает подпрограммы. `PLSQL_CODE_TYPE = NATIVE` компилирует в машинный код: ускоряет вычисления, но не SQL.

> ⚠️ Проверить: нативная компиляция в учебном образе Free lite не запускается (ORA-06590, нет прав на каталог разделяемой памяти), поэтому выигрыш от неё не измерен.

## Профилирование

`DBMS_HPROF` строит иерархический профиль: сколько времени в каждой подпрограмме и в SQL; `DBMS_PROFILER` — построчный. Оба требуют отдельных прав и таблиц результатов.

## Справочник

| Приём | Помогает, когда | Цена |
|---|---|---|
| переписать на SQL | построчная логика | — |
| `BULK COLLECT`, `FORALL` | много строк с PL/SQL | память |
| подзапрос `(SELECT f(x) FROM dual)` | мало разных входов | читаемость |
| `DETERMINISTIC` | чистая функция | неверный результат, если не чистая |
| `RESULT_CACHE` | частое чтение, редкие изменения | память SGA, блокировки кэша |
| `PRAGMA UDF` | функция для SQL | из PL/SQL может стать медленнее |
| `NOCOPY` | большие коллекции `IN OUT` | частичные изменения при ошибке |
| `NATIVE` | тяжёлые вычисления | компиляция |

| Инструмент | Что даёт |
|---|---|
| `DBMS_UTILITY.GET_TIME` | сотые доли секунды |
| `DBMS_HPROF` | профиль по подпрограммам |
| `PLSQL_WARNINGS` | подсказки при компиляции |
| `V$SQL` | вклад запросов |

## Подвохи

### Подвох 1. Число вызовов функции не гарантировано

SQL может вызвать её больше или меньше раз, чем строк; не стройте на этом побочные эффекты.

### Подвох 2. `DETERMINISTIC` — обещание

Oracle не проверяет; функция, читающая таблицу, даст устаревшие значения в индексе и кэше.

### Подвох 3. Замеры на пустом кэше

Первый запуск включает разбор и чтение с диска: повторяйте измерения.

## Чек-лист code review

- [ ] Есть измерение до и после
- [ ] Нет запросов в цикле, заменимых SQL
- [ ] Функции в `WHERE` и `SELECT` оправданы
- [ ] `RESULT_CACHE` только для подходящих данных
- [ ] `NOCOPY` не нарушает поведение при ошибке
- [ ] Предупреждения компилятора разобраны

## Вопросы с собеседований

**1. Где PL/SQL обычно теряет время?**

<details><summary>Ответ</summary>

В переключениях с SQL.

</details>

**2. Что делает `PRAGMA UDF`?**

<details><summary>Ответ</summary>

Удешевляет вызов функции из SQL.

</details>

**3. `RESULT_CACHE` против `DETERMINISTIC`?**

<details><summary>Ответ</summary>

Общий кэш с инвалидацией против обещания о чистоте.

</details>

**4. Что такое кэш скалярного подзапроса?**

<details><summary>Ответ</summary>

Повторное использование результата по входу внутри запроса.

</details>

**5. Почему `PLS_INTEGER` быстрее?**

<details><summary>Ответ</summary>

Аппаратная арифметика.

</details>

**6. Подвох: `NOCOPY` только ускоряет?**

<details><summary>Ответ</summary>

Нет, меняет поведение при исключении.

</details>

**7. Ускорит ли `NATIVE` запросы?**

<details><summary>Ответ</summary>

Нет, только код PL/SQL.

</details>

**8. Как профилировать?**

<details><summary>Ответ</summary>

`DBMS_HPROF`.

</details>

**9. Что такое уровень оптимизации 3?**

<details><summary>Ответ</summary>

Добавляет встраивание подпрограмм.

</details>

**10. С чего начать?**

<details><summary>Ответ</summary>

Измерить и найти самое дорогое.

</details>

## Шпаргалка

```text
measure first
SQL > bulk > row by row
cache: scalar subquery, RESULT_CACHE
PRAGMA UDF for functions called from SQL
NOCOPY changes error behaviour
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [PL/SQL Language Reference: Optimization and Tuning](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
- [PL/SQL Packages: DBMS_HPROF](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_HPROF.html)
