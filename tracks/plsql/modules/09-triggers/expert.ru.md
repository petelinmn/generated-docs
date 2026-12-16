---
title: "Триггеры: экспертная теория"
lang: ru
track: plsql
kind: module
doc: expert
slug: 09-triggers
part: 2
tags: [plsql, trigger, compound-trigger, mutating-table, instead-of, audit, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Триггеры: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Порядок срабатывания

1. `BEFORE` на оператор.
2. Для каждой строки: `BEFORE … FOR EACH ROW`, изменение, `AFTER … FOR EACH ROW`.
3. `AFTER` на оператор.

Порядок между триггерами одного уровня не определён, пока не задан `FOLLOWS` или `PRECEDES`.

## Включение и состояние

```sql
ALTER TRIGGER emp_audit_trg DISABLE;
SELECT trigger_name, trigger_type, status FROM user_triggers ORDER BY trigger_name;
ALTER TRIGGER emp_audit_trg ENABLE;
```

```text
Trigger altered.

TRIGGER_NAME     TRIGGER_TYPE       STATUS
---------------- ------------------ --------
EMP_AUDIT_TRG    AFTER EACH ROW     DISABLED
EMP_BRI          BEFORE EACH ROW    ENABLED
EMP_VIEW_INS     INSTEAD OF         ENABLED

Trigger altered.
```

Триггер с ошибкой компиляции создаётся всё равно и **ломает любой DML** по таблице с ORA-04098. После `CREATE` проверяйте `SHOW ERRORS` или `USER_ERRORS`.

## Что ещё бывает

Триггеры на DDL (`ON SCHEMA`) и на события базы (`AFTER LOGON`). `MERGE` запускает триггеры вставки и изменения по фактическим действиям; прямая загрузка (`APPEND`) при включённых триггерах выполняется обычным путём.

## Справочник

| Время | Уровень | Типичное применение |
|---|---|---|
| `BEFORE` | строка | значения по правилам, ключи |
| `AFTER` | строка | аудит |
| `BEFORE`/`AFTER` | оператор | запрет по времени, сводные проверки |
| `INSTEAD OF` | строка представления | изменяемые представления |
| compound | все четыре | обход мутации, пакетный аудит |

| Переменная | Вставка | Изменение | Удаление |
|---|---|---|---|
| `:OLD` | `NULL` | прежнее | прежнее |
| `:NEW` | новое | новое | `NULL` |

| Вместо триггера | Средство |
|---|---|
| значение по умолчанию | `DEFAULT`, identity |
| проверка строки | `CHECK` |
| связь таблиц | `FOREIGN KEY` |
| вычисляемый столбец | virtual column |
| аудит доступа | Unified Auditing |

## Подвохи

### Подвох 1. Автономный аудит

Триггер с `AUTONOMOUS_TRANSACTION` фиксирует запись, даже если изменение откатят (пример ревью).

### Подвох 2. Невалидный триггер

Любой DML по таблице падает с ORA-04098.

### Подвох 3. Повторное срабатывание

Оператор может быть перезапущен сервером (write consistency), и строчный триггер сработает дважды: побочные эффекты вне транзакции удвоятся.

## Чек-лист code review

- [ ] Нельзя ли заменить ограничением или `DEFAULT`
- [ ] Нет `COMMIT` и автономных транзакций ради бизнес-данных
- [ ] Нет `WHEN OTHERS THEN NULL`
- [ ] Тело короткое, логика в пакете
- [ ] Учтены многострочные операторы и мутация
- [ ] Нет внешних побочных эффектов

## Пример code review 1: аудит, который врёт

Плохой код:

```sql
CREATE OR REPLACE TRIGGER emp_log
AFTER UPDATE OF salary ON emp
FOR EACH ROW
DECLARE
  PRAGMA AUTONOMOUS_TRANSACTION;
BEGIN
  INSERT INTO emp_audit VALUES ('U', :NEW.id, :OLD.salary, :NEW.salary);
  COMMIT;
EXCEPTION
  WHEN OTHERS THEN NULL;
END;
/
ALTER TRIGGER emp_audit_trg DISABLE;
UPDATE emp SET salary = 999 WHERE id = 1;
ROLLBACK;
SELECT salary FROM emp WHERE id = 1;
SELECT action, emp_id, new_salary FROM emp_audit;
```

```text
Trigger created.

Trigger altered.

1 row updated.

Rollback complete.

    SALARY
----------
       100

ACTION           EMP_ID NEW_SALARY
------------ ---------- ----------
U                     1        999
```

Замечания ревьюера: изменение откатили, а аудит говорит, что зарплата стала 999; `WHEN OTHERS THEN NULL` скрывает сбои записи; нет отсева строк без изменения.

Исправление:

```sql
DELETE FROM emp_audit;
COMMIT;
CREATE OR REPLACE TRIGGER emp_log
AFTER UPDATE OF salary ON emp
FOR EACH ROW
WHEN (NEW.salary <> OLD.salary)
BEGIN
  INSERT INTO emp_audit VALUES ('U', :NEW.id, :OLD.salary, :NEW.salary);
END;
/
UPDATE emp SET salary = 999 WHERE id = 1;
ROLLBACK;
SELECT COUNT(*) AS audit_rows FROM emp_audit;
```

```text
1 row deleted.

Commit complete.

Trigger created.

1 row updated.

Rollback complete.

AUDIT_ROWS
----------
         0
```

## Вопросы с собеседований

**1. Строчный против операторного?**

<details><summary>Ответ</summary>

На каждую строку против одного раза на оператор.

</details>

**2. Что такое `:OLD` и `:NEW`?**

<details><summary>Ответ</summary>

Прежние и новые значения строки.

</details>

**3. Когда можно менять `:NEW`?**

<details><summary>Ответ</summary>

В `BEFORE`-строчном триггере.

</details>

**4. Что такое мутирующая таблица?**

<details><summary>Ответ</summary>

Таблица в процессе изменения, которую строчный триггер не может читать (ORA-04091).

</details>

**5. Как обойти?**

<details><summary>Ответ</summary>

Составным триггером.

</details>

**6. Подвох: сработает ли операторный триггер при нуле строк?**

<details><summary>Ответ</summary>

Да.

</details>

**7. Для чего `INSTEAD OF`?**

<details><summary>Ответ</summary>

Изменять через представление.

</details>

**8. Можно ли `COMMIT` в триггере?**

<details><summary>Ответ</summary>

Нет, только в автономной транзакции, что обычно ошибка.

</details>

**9. В каком порядке идут два триггера одного вида?**

<details><summary>Ответ</summary>

Не определён без `FOLLOWS`/`PRECEDES`.

</details>

**10. Чем плохи триггеры?**

<details><summary>Ответ</summary>

Скрытая логика и неожиданные эффекты.

</details>

## Шпаргалка

```text
BEFORE row: change :NEW
AFTER row: audit (:OLD, :NEW)
INSERTING/UPDATING/DELETING: PL/SQL only
ORA-04091 -> compound trigger
no COMMIT, no WHEN OTHERS THEN NULL
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [PL/SQL Language Reference: Triggers](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-triggers.html)
- [SQL Language Reference: CREATE TRIGGER](https://docs.oracle.com/en/database/oracle/oracle-database/26/sqlrf/CREATE-TRIGGER.html)
