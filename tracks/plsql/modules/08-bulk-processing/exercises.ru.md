---
title: "Упражнения: массовая обработка"
lang: ru
track: plsql
kind: module
doc: exercises
slug: 08-bulk-processing
part: 2
tags: [plsql, bulk-collect, forall, context-switch, save-exceptions, performance]
status: draft
updated: 2026-12-16
---

# Упражнения: массовая обработка

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Пачками

Перенесите `src` в `dst` пачками по 1000.

<details><summary>Подсказка</summary>

`LIMIT`, `COUNT = 0`.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. Ошибки

Вставьте все допустимые значения и перечислите плохие.

<details><summary>Подсказка</summary>

`SAVE EXCEPTIONS`.

</details>

<details><summary>Решение</summary>

```sql
DECLARE
  TYPE t_num IS TABLE OF NUMBER;
  v_ids     t_num := t_num(1, 2, 3, 4, 5);
  v_amounts t_num := t_num(10, -1, 30, -2, 50);
  e_bulk EXCEPTION;
  PRAGMA EXCEPTION_INIT(e_bulk, -24381);
BEGIN
  FORALL i IN 1..v_amounts.COUNT SAVE EXCEPTIONS
    INSERT INTO dst VALUES (v_ids(i), v_amounts(i));
EXCEPTION
  WHEN e_bulk THEN
    FOR j IN 1..SQL%BULK_EXCEPTIONS.COUNT LOOP
      DBMS_OUTPUT.PUT_LINE('iteration ' || SQL%BULK_EXCEPTIONS(j).ERROR_INDEX
        || ': ORA-' || LPAD(SQL%BULK_EXCEPTIONS(j).ERROR_CODE, 5, '0'));
    END LOOP;
    FOR r IN (SELECT COUNT(*) AS n FROM dst) LOOP
      DBMS_OUTPUT.PUT_LINE('rows inserted: ' || r.n);
    END LOOP;
    ROLLBACK;
END;
/
```

</details>

## 3. Дыры

Выполните `FORALL` по разреженной коллекции.

<details><summary>Подсказка</summary>

`INDICES OF`.

</details>

<details><summary>Решение</summary>

```sql
DECLARE
  TYPE t_num IS TABLE OF NUMBER;
  v_ids t_num := t_num(1, 2, 3, 4);
BEGIN
  v_ids.DELETE(2);
  FORALL i IN INDICES OF v_ids
    INSERT INTO dst VALUES (v_ids(i), 0);
  DBMS_OUTPUT.PUT_LINE('inserted: ' || SQL%ROWCOUNT);
  ROLLBACK;
END;
/
```

</details>
