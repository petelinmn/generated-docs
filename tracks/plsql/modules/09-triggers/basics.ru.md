---
title: "Триггеры: базовая теория"
lang: ru
track: plsql
kind: module
doc: basics
slug: 09-triggers
part: 2
tags: [plsql, trigger, compound-trigger, mutating-table, instead-of, audit, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Триггеры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Исключения](../04-exceptions/basics.ru.md), [SQL внутри PL/SQL](../02-sql-in-plsql/basics.ru.md) · **Время:** ~3 ч

Модуль о видах триггеров, `:OLD`/`:NEW`, мутирующей таблице и составных триггерах. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Данные примера

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(30), dept NUMBER, salary NUMBER, updated DATE);
CREATE TABLE emp_audit (action VARCHAR2(1), emp_id NUMBER, old_salary NUMBER, new_salary NUMBER);
INSERT INTO emp VALUES (1, 'Ann', 10, 100, NULL);
INSERT INTO emp VALUES (2, 'Bob', 10, 200, NULL);
INSERT INTO emp VALUES (3, 'Cid', 20, 300, NULL);
COMMIT;
```

```text
Table created.

Table created.

1 row created.

1 row created.

1 row created.

Commit complete.
```

## `BEFORE`: поправить строку

```sql
CREATE OR REPLACE TRIGGER emp_bri
BEFORE INSERT OR UPDATE ON emp
FOR EACH ROW
BEGIN
  :NEW.name := INITCAP(TRIM(:NEW.name));
  :NEW.updated := DATE '2026-01-15';
END;
/
INSERT INTO emp (id, name, dept, salary) VALUES (4, '  dan  ', 20, 400);
SELECT id, name, updated FROM emp WHERE id = 4;
```

```text
Trigger created.

1 row created.

        ID NAME                                          UPDATED
---------- --------------------------------------------- ----------
         4 Dan                                           2026-01-15
```

`:NEW` — значения, которые будут записаны; в `BEFORE`-триггере их можно менять.

## `AFTER`: аудит

```sql
CREATE OR REPLACE TRIGGER emp_audit_trg
AFTER INSERT OR UPDATE OF salary OR DELETE ON emp
FOR EACH ROW
DECLARE
  v_action emp_audit.action%TYPE := 'D';
BEGIN
  IF INSERTING THEN v_action := 'I';
  ELSIF UPDATING THEN v_action := 'U';
  END IF;
  INSERT INTO emp_audit VALUES (v_action, NVL(:NEW.id, :OLD.id), :OLD.salary, :NEW.salary);
END;
/
UPDATE emp SET salary = salary + 10 WHERE dept = 10;
UPDATE emp SET name = 'Annie' WHERE id = 1;
DELETE FROM emp WHERE id = 4;
SELECT * FROM emp_audit ORDER BY emp_id;
```

```text
Trigger created.

2 rows updated.

1 row updated.

1 row deleted.

ACTION           EMP_ID OLD_SALARY NEW_SALARY
------------ ---------- ---------- ----------
U                     1        100        110
U                     2        200        210
D                     4        400
```

`:OLD` — прежние значения (при вставке `NULL`), `:NEW` — новые (при удалении `NULL`). `UPDATE OF salary` не сработал на изменении имени. `INSERTING`, `UPDATING`, `DELETING` — предикаты PL/SQL: в тексте SQL-оператора их использовать нельзя, поэтому действие сначала кладут в переменную.

## Триггер — часть транзакции

```sql
ROLLBACK;
SELECT COUNT(*) AS audit_rows FROM emp_audit;
```

```text
Rollback complete.

AUDIT_ROWS
----------
         0
```

Откат отменил и изменения, и записи аудита.

## Что запомнить

- Триггер запускается базой сам
- `:NEW` меняют только в `BEFORE`
- Это часть транзакции
- Мутацию решает compound
- Ограничения лучше триггеров
- Без фиксаций и глушения ошибок

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Triggers](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-triggers.html)
- [SQL Language Reference: CREATE TRIGGER](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-TRIGGER.html)
