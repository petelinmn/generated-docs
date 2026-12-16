---
title: "Тестирование и code review: экспертная теория"
lang: ru
track: plsql
kind: module
doc: expert
slug: 15-testing-and-code-review
part: 3
tags: [plsql, unit-testing, code-review, plscope, conditional-compilation, dependency, utplsql]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Тестирование и code review: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## PL/Scope: вопросы к коду

Нужные объекты:

```sql
CREATE OR REPLACE FUNCTION discount(p_total NUMBER) RETURN NUMBER IS
BEGIN
  IF p_total < 0 THEN
    RAISE_APPLICATION_ERROR(-20050, 'negative total');
  ELSIF p_total > 100 THEN
    RETURN p_total * 0.1;
  END IF;
  RETURN 0;
END;
/
```

```sql
CREATE TABLE orders_t (id NUMBER PRIMARY KEY, total NUMBER);
```

```sql
ALTER SESSION SET plscope_settings = 'IDENTIFIERS:ALL, STATEMENTS:ALL';
CREATE OR REPLACE PROCEDURE add_order(p_id NUMBER, p_total NUMBER) IS
  v_unused NUMBER;
BEGIN
  INSERT INTO orders_t VALUES (p_id, p_total - discount(p_total));
END;
/
SELECT d.name, d.line
FROM user_identifiers d
WHERE d.object_name = 'ADD_ORDER' AND d.type = 'VARIABLE' AND d.usage = 'DECLARATION'
  AND NOT EXISTS (SELECT 1 FROM user_identifiers u
                  WHERE u.signature = d.signature AND u.usage IN ('REFERENCE', 'ASSIGNMENT'));
SELECT type, line, full_text FROM user_statements WHERE object_name = 'ADD_ORDER';
```

```text
Session altered.

Procedure created.

NAME                                          LINE
--------------------------------------------- ----
V_UNUSED                                         2

TYPE              LINE FULL_TEXT
----------------- ---- --------------------------------------------------------------------------------
INSERT               4 INSERT INTO ORDERS_T VALUES (:B2 , :B1 - DISCOUNT(:B1 ))
```

PL/Scope сохраняет сведения об идентификаторах и операторах при компиляции: так находят неиспользуемые переменные, нарушения именования и все SQL в коде.

## Зависимости и невалидные объекты

```sql
SELECT name, type FROM user_dependencies WHERE referenced_name = 'DISCOUNT' ORDER BY name, type;
ALTER TABLE orders_t ADD (note VARCHAR2(10));
SELECT object_name, object_type, status FROM user_objects WHERE object_name = 'ADD_ORDER';
```

```text
NAME                                          TYPE
--------------------------------------------- -------------------
ADD_ORDER                                     PROCEDURE
TEST_DISCOUNT                                 PACKAGE BODY

Table altered.

OBJECT_NAME    OBJECT_TYPE  STATUS
-------------- ------------ ----------
ADD_ORDER      PROCEDURE    INVALID
```

```sql
EXEC add_order(2, 10)
SELECT line, SUBSTR(text, 1, 60) AS text FROM user_errors WHERE name = 'ADD_ORDER';
```

```text
BEGIN add_order(2, 10); END;

      *
ERROR at line 1:
ORA-06550: line 1, column 7:
PLS-00905: object LEARN.ADD_ORDER is invalid
ORA-06550: line 1, column 7:
PL/SQL: Statement ignored
Help: https://docs.oracle.com/error-help/db/ora-06550/

LINE TEXT
---- ------------------------------------------------------------
   4 PL/SQL: ORA-00947: not enough values
   4 PL/SQL: SQL Statement ignored
```

Изменение таблицы сделало процедуру невалидной; при вызове Oracle пытается перекомпилировать, и ошибка всплывает только тогда — здесь `INSERT` без списка столбцов перестал подходить. Всегда перечисляйте столбцы, а после миграции проверяйте `USER_OBJECTS` на `INVALID`.

## Порядок ревью

1. Транзакции: кто фиксирует, что при ошибке.
2. Исключения: нет ли глушения.
3. SQL: циклы, заменимые запросом; связывание.
4. Права: `AUTHID`, динамический SQL.
5. Сигнатуры: `%TYPE`, значения по умолчанию.
6. Тесты на границы и ошибки.

## Справочник

| Инструмент | Что находит |
|---|---|
| utPLSQL | поведение |
| `PLSQL_WARNINGS` | мёртвый код, `WHEN OTHERS` без `RAISE` |
| PL/Scope | неиспользуемое, имена, операторы |
| `USER_DEPENDENCIES` | что затронет изменение |
| `USER_OBJECTS.STATUS` | невалидные объекты |
| `USER_ERRORS` | ошибки компиляции |

| Что тестировать | Пример |
|---|---|
| границы | ровно 100 |
| `NULL` | неизвестная сумма |
| ошибки | отрицательное значение, код |
| побочные эффекты | строки в таблицах |
| пустой и множественный наборы | 0 и много строк |

## Подвохи

### Подвох 1. Тест ошибки, проходящий всегда

Если после вызова нет явного провала, а `WHEN OTHERS` принимает любой код, тест ничего не проверяет. Сравнивайте `SQLCODE`.

### Подвох 2. `NULL` в сравнении

`IF expected <> actual` не сработает при `NULL`: проверяйте его явно.

### Подвох 3. Состояние пакета

Переменные пакета живут в сеансе и переносятся между тестами.

## Чек-лист code review

- [ ] Есть тесты на границы, `NULL` и ошибки
- [ ] Тест откатывает свои изменения
- [ ] Тестируемый код не фиксирует
- [ ] Предупреждения компилятора пусты
- [ ] `INSERT` перечисляет столбцы
- [ ] После миграции нет `INVALID`

## Вопросы с собеседований

**1. Чем тестируют PL/SQL?**

<details><summary>Ответ</summary>

utPLSQL.

</details>

**2. Как изолировать тест?**

<details><summary>Ответ</summary>

`SAVEPOINT` и откат; не фиксировать в коде.

</details>

**3. Что такое PL/Scope?**

<details><summary>Ответ</summary>

Сведения об идентификаторах и операторах, собранные компилятором.

</details>

**4. Что такое условная компиляция?**

<details><summary>Ответ</summary>

Выбор кода флагами на этапе компиляции.

</details>

**5. Когда объект становится `INVALID`?**

<details><summary>Ответ</summary>

При изменении того, от чего он зависит.

</details>

**6. Подвох: перекомпиляция всегда успешна?**

<details><summary>Ответ</summary>

Нет; ошибка проявится при вызове.

</details>

**7. Как поймать `WHEN OTHERS THEN NULL`?**

<details><summary>Ответ</summary>

Предупреждения компилятора и ревью.

</details>

**8. Что проверять кроме возвращаемого значения?**

<details><summary>Ответ</summary>

Изменения в таблицах и коды ошибок.

</details>

**9. Где смотреть зависимости?**

<details><summary>Ответ</summary>

`USER_DEPENDENCIES`.

</details>

**10. Что мешает тестировать процедуру с `COMMIT`?**

<details><summary>Ответ</summary>

Изменения нельзя откатить.

</details>

## Шпаргалка

```text
test: arrange, call, assert, rollback
boundaries, NULL, errors
utPLSQL: --%suite, --%test, ut.expect(..).to_equal(..)
warnings + PL/Scope + INVALID check
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [PL/SQL Language Reference: PL/Scope and Conditional Compilation](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-language-fundamentals.html)
- [Database Development Guide: PL/Scope](https://docs.oracle.com/en/database/oracle/oracle-database/26/adfns/plscope.html)
- [utPLSQL](https://www.utplsql.org/utPLSQL/latest/)
