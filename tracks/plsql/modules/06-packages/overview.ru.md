---
title: "Пакеты"
lang: ru
track: plsql
kind: module
doc: overview
slug: 06-packages
part: 2
levels: [1, 2, 3, 4]
tags: [plsql, package, encapsulation, package-state, overloading, dependency]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Пакеты

🌐 **Русский** · [English](overview.en.md)

## Коротко

Пакет объединяет связанные типы, переменные и подпрограммы. **Спецификация** — публичный интерфейс, **тело** — реализация; скрытое в теле снаружи недоступно. Переменные пакета живут всю сессию, тело можно менять, не ломая зависимый код, а имена подпрограмм можно перегружать.

## Ключевые идеи

- Спецификация — контракт
- Приватное живёт в теле
- Состояние — на сеанс и без отката
- Замена тела не ломает вызывающих
- Имена можно перегружать
- Инициализация — один раз за сессию

## Минимальный пример

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 100);
INSERT INTO emp VALUES (2, 'Bob', 90);
COMMIT;
CREATE OR REPLACE PACKAGE emp_api IS
  c_max_raise CONSTANT NUMBER := 50;
  e_too_much EXCEPTION;
  PROCEDURE raise_salary(p_id emp.id%TYPE, p_percent NUMBER);
  FUNCTION total RETURN NUMBER;
END emp_api;
/
```

```text
Table created.

1 row created.

1 row created.

Commit complete.

Package created.
```

```sql
CREATE OR REPLACE PACKAGE BODY emp_api IS
  PROCEDURE check_percent(p_percent NUMBER) IS  -- private: not in the specification
  BEGIN
    IF p_percent > c_max_raise THEN
      RAISE e_too_much;
    END IF;
  END;

  PROCEDURE raise_salary(p_id emp.id%TYPE, p_percent NUMBER) IS
  BEGIN
    check_percent(p_percent);
    UPDATE emp SET salary = salary * (1 + p_percent / 100) WHERE id = p_id;
  END;

  FUNCTION total RETURN NUMBER IS
    v NUMBER;
  BEGIN
    SELECT SUM(salary) INTO v FROM emp;
    RETURN v;
  END;
END emp_api;
/
BEGIN
  emp_api.raise_salary(1, 10);
  DBMS_OUTPUT.PUT_LINE('total ' || emp_api.total);
  emp_api.raise_salary(1, 80);
EXCEPTION
  WHEN emp_api.e_too_much THEN DBMS_OUTPUT.PUT_LINE('raise is above ' || emp_api.c_max_raise);
END;
/
ROLLBACK;
```

```text
Package body created.

total 200
raise is above 50

PL/SQL procedure successfully completed.

Rollback complete.
```

## Когда это нужно

- **Нужно:** почти всегда вместо отдельных процедур.
- **Осторожно:** состояние в приложениях с пулом соединений.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | спецификация, тело, приватные элементы |
| [2. Продвинутая](advanced.ru.md) | состояние, перегрузка, инициализация |
| [3. Экспертная](expert.ru.md) | зависимости, `SERIALLY_REUSABLE`, вопросы |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: процедуры и функции](../05-procedures-and-functions/overview.ru.md)
- [Следующий модуль: коллекции и записи](../07-collections-and-records/overview.ru.md)
- [Oracle: архитектура](../../../oracle/modules/01-architecture/overview.ru.md)
- [Проектирование программ](../../../software-design/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
