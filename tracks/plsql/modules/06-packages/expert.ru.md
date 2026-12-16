---
title: "Пакеты: экспертная теория"
lang: ru
track: plsql
kind: module
doc: expert
slug: 06-packages
part: 2
tags: [plsql, package, encapsulation, package-state, overloading, dependency]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Пакеты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Зависимости

Код, вызывающий пакет, зависит от **спецификации**, а не от тела.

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

```sql
CREATE OR REPLACE PROCEDURE uses_api IS
BEGIN
  DBMS_OUTPUT.PUT_LINE(emp_api.total);
END;
/
CREATE OR REPLACE PACKAGE BODY emp_api IS
  PROCEDURE raise_salary(p_id emp.id%TYPE, p_percent NUMBER) IS BEGIN NULL; END;
  FUNCTION total RETURN NUMBER IS BEGIN RETURN 0; END;
END emp_api;
/
SELECT object_name, object_type, status FROM user_objects WHERE object_name IN ('USES_API', 'EMP_API') ORDER BY 1, 2;
CREATE OR REPLACE PACKAGE emp_api IS
  c_max_raise CONSTANT NUMBER := 60;
  e_too_much EXCEPTION;
  PROCEDURE raise_salary(p_id emp.id%TYPE, p_percent NUMBER);
  FUNCTION total RETURN NUMBER;
END emp_api;
/
SELECT object_name, object_type, status FROM user_objects WHERE object_name IN ('USES_API', 'EMP_API') ORDER BY 1, 2;
```

```text
Procedure created.

Package body created.

OBJECT_NAME    OBJECT_TYPE  STATUS
-------------- ------------ -------
EMP_API        PACKAGE      VALID
EMP_API        PACKAGE BODY VALID
USES_API       PROCEDURE    VALID

Package created.

OBJECT_NAME    OBJECT_TYPE  STATUS
-------------- ------------ -------
EMP_API        PACKAGE      VALID
EMP_API        PACKAGE BODY INVALID
USES_API       PROCEDURE    VALID
```

Замена тела не тронула вызывающую процедуру. Изменение спецификации сделало тело `INVALID` (в этой версии процедура, не использующая изменённое, осталась `VALID`: Oracle отслеживает зависимости детально).

## `SERIALLY_REUSABLE`

```sql
CREATE OR REPLACE PACKAGE once IS
  PRAGMA SERIALLY_REUSABLE;
  g NUMBER := 0;
END;
/
BEGIN once.g := 10; DBMS_OUTPUT.PUT_LINE(once.g); END;
/
BEGIN DBMS_OUTPUT.PUT_LINE(once.g); END;
/
```

```text
Package created.

10

PL/SQL procedure successfully completed.

0

PL/SQL procedure successfully completed.
```

Директива заставляет состояние жить только в пределах одного вызова сервера: экономит память при тысячах сеансов и устраняет «протекание» значений.

## Справочник

| Где объявлено | Видимость | Время жизни |
|---|---|---|
| спецификация | всем с `EXECUTE` | сессия |
| тело | только пакет | сессия |
| внутри подпрограммы | только она | вызов |

| Возможность | Замечание |
|---|---|
| перегрузка | различие по числу, порядку или семействам типов; не по типу возврата |
| предварительное объявление | для взаимных вызовов внутри тела |
| курсоры в спецификации | общий курсор на сессию; легко забыть закрыть |
| `ACCESSIBLE BY` | кто имеет право вызывать |

| Ошибка | Причина |
|---|---|
| ORA-04068 | состояние пакета отброшено после перекомпиляции |
| PLS-00302 | имя не объявлено в спецификации |
| PLS-00307 | неоднозначный вызов перегруженной подпрограммы |

## Подвохи

### Подвох 1. `ROLLBACK` не откатывает переменные

Счётчик остался равен 2 после отката.

### Подвох 2. Состояние теряется при развёртывании

В работающих сеансах после замены тела с переменными возможна ORA-04068 на первом вызове; клиент должен повторить.

### Подвох 3. Публичная переменная

Любой может изменить. Отдавайте доступ функциями, а переменную держите в теле.

## Чек-лист code review

- [ ] В спецификации только необходимое
- [ ] Нет публичных изменяемых переменных
- [ ] Состояние пакета не зависит от конкретного соединения пула
- [ ] Перегрузки не создают неоднозначностей
- [ ] Блок инициализации не падает
- [ ] Пакет объединяет одну предметную область

## Вопросы с собеседований

**1. Зачем пакет?**

<details><summary>Ответ</summary>

Группировка, скрытие реализации, меньше инвалидаций, состояние и перегрузка.

</details>

**2. Что видно снаружи?**

<details><summary>Ответ</summary>

Только объявленное в спецификации.

</details>

**3. Когда выполняется блок инициализации?**

<details><summary>Ответ</summary>

При первом обращении в сеансе.

</details>

**4. Сколько живут переменные пакета?**

<details><summary>Ответ</summary>

Всю сессию.

</details>

**5. Подвох: откатывает ли `ROLLBACK` переменные пакета?**

<details><summary>Ответ</summary>

Нет.

</details>

**6. Что такое ORA-04068?**

<details><summary>Ответ</summary>

Состояние пакета отброшено из-за перекомпиляции.

</details>

**7. Зачем разделять спецификацию и тело?**

<details><summary>Ответ</summary>

Менять реализацию без инвалидации зависимых.

</details>

**8. Можно ли перегрузить по типу результата?**

<details><summary>Ответ</summary>

Нет.

</details>

**9. Что такое `SERIALLY_REUSABLE`?**

<details><summary>Ответ</summary>

Состояние на один вызов сервера.

</details>

**10. Чем пакетная функция отличается в SQL?**

<details><summary>Ответ</summary>

Подчиняется тем же ограничениям: без изменения данных в запросе.

</details>

## Шпаргалка

```text
specification = public API, body = implementation
package variables live per session, ignore ROLLBACK
recompiling a body keeps callers valid
overload by parameters, not by return type
initialization block runs once per session
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [PL/SQL Language Reference: Packages](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-packages.html)
