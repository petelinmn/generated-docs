---
title: "Исключения: экспертная теория"
lang: ru
track: plsql
kind: module
doc: expert
slug: 04-exceptions
part: 1
tags: [plsql, exception, raise-application-error, autonomous-transaction, error-handling, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Исключения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Атомарность оператора и блока

Упавший SQL-оператор откатывается целиком, но предыдущие операторы блока остаются в транзакции. Если исключение вышло за пределы внешнего вызова, Oracle откатывает всё, что вызов сделал. Если его поймали — изменения сохраняются, и судьбу транзакции решает код.

## Стек ошибок

```sql
BEGIN
  RAISE_APPLICATION_ERROR(-20001, 'first');
EXCEPTION
  WHEN OTHERS THEN
    RAISE_APPLICATION_ERROR(-20002, 'second');
END;
/
BEGIN
  RAISE_APPLICATION_ERROR(-20001, 'first');
EXCEPTION
  WHEN OTHERS THEN
    RAISE_APPLICATION_ERROR(-20002, 'second', TRUE);
END;
/
```

```text
BEGIN
*
ERROR at line 1:
ORA-20002: second
ORA-06512: at line 5

BEGIN
*
ERROR at line 1:
ORA-20002: second
ORA-06512: at line 5
ORA-20001: first
ORA-06512: at line 2
```

Третий аргумент `TRUE` у `RAISE_APPLICATION_ERROR` сохраняет исходную ошибку в стеке. Без него причина теряется.

## Область видимости имени

```sql
BEGIN
  DECLARE
    e_local EXCEPTION;
  BEGIN
    RAISE e_local;
  END;
EXCEPTION
  WHEN OTHERS THEN DBMS_OUTPUT.PUT_LINE('outside it is only OTHERS: ' || SQLCODE || ' ' || SQLERRM);
END;
/
```

```text
outside it is only OTHERS: 1 User-Defined Exception

PL/SQL procedure successfully completed.
```

Локально объявленное исключение за пределами блока не имеет имени и ловится только `OTHERS`: `SQLCODE` 1, `User-Defined Exception`.

## Справочник

| Исключение | Код | Когда |
|---|---|---|
| `NO_DATA_FOUND` | ORA-01403 | `SELECT INTO` без строк, обращение к отсутствующему элементу |
| `TOO_MANY_ROWS` | ORA-01422 | `SELECT INTO` вернул несколько |
| `DUP_VAL_ON_INDEX` | ORA-00001 | нарушена уникальность |
| `ZERO_DIVIDE` | ORA-01476 | деление на ноль |
| `VALUE_ERROR` | ORA-06502 | преобразование или длина |
| `INVALID_NUMBER` | ORA-01722 | преобразование в SQL |
| `CURSOR_ALREADY_OPEN`, `INVALID_CURSOR` | ORA-06511, ORA-01001 | работа с курсором |
| `CASE_NOT_FOUND` | ORA-06592 | `CASE` без ветки |
| `COLLECTION_IS_NULL`, `SUBSCRIPT_BEYOND_COUNT` | ORA-06531, ORA-06533 | коллекции |

| Средство | Назначение |
|---|---|
| `SQLCODE`, `SQLERRM` | код и текст внутри обработчика |
| `DBMS_UTILITY.FORMAT_ERROR_STACK` | весь стек ошибок |
| `DBMS_UTILITY.FORMAT_ERROR_BACKTRACE` | строки, где возникла |
| `RAISE;` | пробросить дальше |
| `PRAGMA AUTONOMOUS_TRANSACTION` | независимая транзакция, например журнал |

В SQL-операторе `SQLCODE` и `SQLERRM` напрямую использовать нельзя — сначала присвойте переменной или передайте параметром.

## Подвохи

### Подвох 1. `WHEN OTHERS THEN NULL`

Ошибка исчезает, а транзакция остаётся наполовину выполненной. Компилятор с `PLSQL_WARNINGS` предупреждает PLW-06009.

### Подвох 2. Обработчик с `COMMIT`

Фиксирует половину операции: в примере ревью деньги появились из ничего.

### Подвох 3. Обработчик `WHEN NO_DATA_FOUND` ловит не то

Если в блоке несколько `SELECT INTO`, обработчик не знает, какой из них упал. Оборачивайте каждый в свой блок.

## Чек-лист code review

- [ ] Нет `WHEN OTHERS` без `RAISE` или `RAISE_APPLICATION_ERROR`
- [ ] Обработчики не делают `COMMIT`
- [ ] Ожидаемые ошибки ловятся по имени, а не через `OTHERS`
- [ ] В журнал попадают стек и backtrace
- [ ] Коды −20000…−20999 не дублируются и описаны в одном месте
- [ ] Переиспользуемая процедура не откатывает чужую транзакцию

## Пример code review 1: перевод денег с «защитой» от ошибок

Плохой код (на счетах 100 и 50):

```sql
CREATE TABLE acc (id NUMBER PRIMARY KEY, balance NUMBER(10,2) NOT NULL CHECK (balance >= 0));
INSERT INTO acc VALUES (1, 100);
INSERT INTO acc VALUES (2, 50);
COMMIT;
```

```sql
CREATE OR REPLACE PROCEDURE transfer(p_from NUMBER, p_to NUMBER, p_amount NUMBER) IS
BEGIN
  UPDATE acc SET balance = balance + p_amount WHERE id = p_to;
  UPDATE acc SET balance = balance - p_amount WHERE id = p_from;
  COMMIT;
EXCEPTION
  WHEN OTHERS THEN
    COMMIT;
END;
/
EXEC transfer(1, 2, 500)
SELECT id, balance FROM acc ORDER BY id;
```

```text
Procedure created.

PL/SQL procedure successfully completed.

        ID    BALANCE
---------- ----------
         1        100
         2        550
```

Замечания: списание не прошло из-за `CHECK`, но обработчик зафиксировал уже сделанное зачисление — на втором счёте 550, на первом по-прежнему 100. Вызывающий считает, что всё хорошо.

Исправленный код: без обработчика и без `COMMIT`.

```sql
UPDATE acc SET balance = CASE id WHEN 1 THEN 100 ELSE 50 END;
COMMIT;
CREATE OR REPLACE PROCEDURE transfer(p_from NUMBER, p_to NUMBER, p_amount NUMBER) IS
  PROCEDURE move(p_id NUMBER, p_delta NUMBER) IS
  BEGIN
    UPDATE acc SET balance = balance + p_delta WHERE id = p_id;
    IF SQL%ROWCOUNT = 0 THEN
      RAISE_APPLICATION_ERROR(-20011, 'no account ' || p_id);
    END IF;
  END;
BEGIN
  move(p_to, p_amount);
  move(p_from, -p_amount);
END;
/
EXEC transfer(1, 2, 500)
SELECT id, balance FROM acc ORDER BY id;
```

```text
2 rows updated.

Commit complete.

Procedure created.

BEGIN transfer(1, 2, 500); END;

*
ERROR at line 1:
ORA-02290: check constraint (LEARN.SYS_C008944) violated
ORA-06512: at "LEARN.TRANSFER", line 4
ORA-06512: at "LEARN.TRANSFER", line 11
ORA-06512: at line 1
Help: https://docs.oracle.com/error-help/db/ora-02290/

        ID    BALANCE
---------- ----------
         1        100
         2         50
```

Ошибка дошла до вызывающего, а балансы не изменились: весь вызов откатился.

## Вопросы с собеседований

**1. Что происходит после исключения в блоке?**

<details><summary>Ответ</summary>

Остаток секции пропускается, ищется обработчик здесь и выше.

</details>

**2. Диапазон кодов `RAISE_APPLICATION_ERROR`?**

<details><summary>Ответ</summary>

От −20999 до −20000.

</details>

**3. Зачем `PRAGMA EXCEPTION_INIT`?**

<details><summary>Ответ</summary>

Дать имя коду ошибки, чтобы ловить её явно.

</details>

**4. Где не поймать ошибку объявления переменной?**

<details><summary>Ответ</summary>

В обработчике того же блока.

</details>

**5. Чем `SQLERRM` отличается от backtrace?**

<details><summary>Ответ</summary>

Текст ошибки против места, где она возникла.

</details>

**6. Подвох: сохраняются ли изменения, если исключение поймано?**

<details><summary>Ответ</summary>

Да: откатывается только упавший оператор.

</details>

**7. Как записать ошибку в таблицу, если транзакция откатывается?**

<details><summary>Ответ</summary>

Автономной транзакцией.

</details>

**8. Чем опасен `WHEN OTHERS`?**

<details><summary>Ответ</summary>

Скрывает и неожиданные ошибки, включая нехватку ресурсов.

</details>

**9. Что делает `RAISE;`?**

<details><summary>Ответ</summary>

Пробрасывает текущее исключение с тем же стеком.

</details>

**10. Может ли исключение, объявленное локально, поймать внешний блок по имени?**

<details><summary>Ответ</summary>

Нет, только через `OTHERS`.

</details>

## Шпаргалка

```text
BEGIN ... EXCEPTION WHEN name THEN ... END;
RAISE_APPLICATION_ERROR(-20000..-20999, msg, TRUE)
PRAGMA EXCEPTION_INIT(name, code)
WHEN OTHERS -> log + RAISE
declaration errors go to the outer block
autonomous transaction for error log
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [PL/SQL Language Reference: Error Handling](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-error-handling.html)
- [PL/SQL Packages: DBMS_UTILITY](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_UTILITY.html)
