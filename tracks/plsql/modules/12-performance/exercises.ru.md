---
title: "Упражнения: производительность PL/SQL"
lang: ru
track: plsql
kind: module
doc: exercises
slug: 12-performance
part: 3
tags: [plsql, performance, context-switch, result-cache, udf-pragma, nocopy, plsql-warnings]
status: draft
updated: 2026-12-16
---

# Упражнения: производительность PL/SQL

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Сравнить

Измерьте функцию в запросе и выражение.

<details><summary>Подсказка</summary>

`GET_TIME`.

</details>

<details><summary>Решение</summary>

```sql
DECLARE
  v_start PLS_INTEGER := DBMS_UTILITY.GET_TIME;
  v_n NUMBER;
BEGIN
  stats_pkg.g_calls := 0;
  SELECT COUNT(label_of(grp)) INTO v_n FROM t;
  DBMS_OUTPUT.PUT_LINE('function per row: ' || stats_pkg.g_calls || ' calls, '
    || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
  v_start := DBMS_UTILITY.GET_TIME;
  SELECT COUNT('group ' || grp) INTO v_n FROM t;
  DBMS_OUTPUT.PUT_LINE('expression in SQL: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
END;
/
```

</details>

## 2. Кэшировать

Сократите число вызовов функции.

<details><summary>Подсказка</summary>

Скалярный подзапрос.

</details>

<details><summary>Решение</summary>

```sql
DECLARE
  v_n NUMBER;
BEGIN
  stats_pkg.g_calls := 0;
  SELECT COUNT((SELECT label_of(t.grp) FROM dual)) INTO v_n FROM t;
  DBMS_OUTPUT.PUT_LINE('scalar subquery caching: ' || stats_pkg.g_calls || ' calls');
END;
/
```

</details>

## 3. `NOCOPY`

Покажите разницу поведения при ошибке.

<details><summary>Подсказка</summary>

`RAISE` внутри.

</details>

<details><summary>Решение</summary>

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

</details>
