---
title: "Массовая обработка: продвинутая теория"
lang: ru
track: plsql
kind: module
doc: advanced
slug: 08-bulk-processing
part: 2
tags: [plsql, bulk-collect, forall, context-switch, save-exceptions, performance]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Массовая обработка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Таблицы `src` и `dst` из базовой теории:

```sql
CREATE TABLE src (id NUMBER PRIMARY KEY, amount NUMBER NOT NULL);
CREATE TABLE dst (id NUMBER PRIMARY KEY, amount NUMBER NOT NULL CHECK (amount >= 0));
INSERT INTO src SELECT level, MOD(level, 100) FROM dual CONNECT BY level <= 100000;
COMMIT;
```

## Ловушка `%NOTFOUND`

```sql
DECLARE
  CURSOR c_src IS SELECT id FROM src WHERE id <= 2500;
  TYPE t_ids IS TABLE OF src.id%TYPE;
  v_ids   t_ids;
  v_total PLS_INTEGER := 0;
BEGIN
  OPEN c_src;
  LOOP
    FETCH c_src BULK COLLECT INTO v_ids LIMIT 1000;
    EXIT WHEN c_src%NOTFOUND;  -- wrong: the last partial batch is lost
    v_total := v_total + v_ids.COUNT;
  END LOOP;
  CLOSE c_src;
  DBMS_OUTPUT.PUT_LINE('processed: ' || v_total || ' of 2500');
END;
/
```

```text
processed: 2000 of 2500

PL/SQL procedure successfully completed.
```

`%NOTFOUND` истинен, когда выборка вернула меньше строк, чем `LIMIT`, — вместе с непустой последней пачкой. Выходите по `EXIT WHEN v_ids.COUNT = 0` (как в базовом примере).

## Пустой результат

```sql
DECLARE
  TYPE t_ids IS TABLE OF src.id%TYPE;
  v_ids t_ids;
BEGIN
  SELECT id BULK COLLECT INTO v_ids FROM src WHERE id < 0;
  DBMS_OUTPUT.PUT_LINE('no exception, count = ' || v_ids.COUNT);
  FORALL i IN 1..v_ids.COUNT
    DELETE FROM dst WHERE id = v_ids(i);
  DBMS_OUTPUT.PUT_LINE('rows deleted = ' || SQL%ROWCOUNT);
END;
/
```

```text
no exception, count = 0
rows deleted = 0

PL/SQL procedure successfully completed.
```

`BULK COLLECT` не даёт `NO_DATA_FOUND`: проверяйте `COUNT`.

## Ошибка в пачке

```sql
DECLARE
  TYPE t_num IS TABLE OF NUMBER;
  v_ids     t_num := t_num(1, 2, 3, 4, 5);
  v_amounts t_num := t_num(10, -1, 30, -2, 50);
BEGIN
  FORALL i IN 1..v_amounts.COUNT
    INSERT INTO dst VALUES (v_ids(i), v_amounts(i));
EXCEPTION
  WHEN OTHERS THEN
    DBMS_OUTPUT.PUT_LINE('stopped: ' || SQLCODE);
    FOR r IN (SELECT COUNT(*) AS n FROM dst) LOOP
      DBMS_OUTPUT.PUT_LINE('rows left in dst: ' || r.n);
    END LOOP;
    ROLLBACK;
END;
/
```

```text
stopped: -2290
rows left in dst: 1

PL/SQL procedure successfully completed.
```

Без `SAVE EXCEPTIONS` первая ошибка прекращает `FORALL`. Изменения успешных итераций **остаются** в транзакции, пока вы не откатите.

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

```text
iteration 2: ORA-02290
iteration 4: ORA-02290
rows inserted: 3

PL/SQL procedure successfully completed.
```

`SAVE EXCEPTIONS` выполняет все итерации и в конце поднимает ORA-24381; номера и коды — в `SQL%BULK_EXCEPTIONS`.

## Частые ошибки

- `BULK COLLECT` всей большой таблицы без `LIMIT`.
- Обработчик ORA-24381, который не пишет, какие строки не прошли.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Bulk SQL and Bulk Binding](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
- [PL/SQL Language Reference: FORALL Statement](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/FORALL-statement.html)
