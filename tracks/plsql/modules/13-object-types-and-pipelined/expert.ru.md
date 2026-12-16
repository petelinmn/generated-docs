---
title: "Объектные типы и конвейерные функции: экспертная теория"
lang: ru
track: plsql
kind: module
doc: expert
slug: 13-object-types-and-pipelined
part: 3
tags: [plsql, object-type, pipelined-function, table-function, inheritance, no-data-needed]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Объектные типы и конвейерные функции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Наследование

```sql
CREATE OR REPLACE TYPE shape_t AS OBJECT (
  name VARCHAR2(10),
  NOT INSTANTIABLE MEMBER FUNCTION area RETURN NUMBER,
  MEMBER FUNCTION describe RETURN VARCHAR2
) NOT INSTANTIABLE NOT FINAL;
/
CREATE OR REPLACE TYPE BODY shape_t AS
  MEMBER FUNCTION describe RETURN VARCHAR2 IS
  BEGIN
    RETURN name || ': area ' || SELF.area();
  END;
END;
/
CREATE OR REPLACE TYPE square_t UNDER shape_t (
  side NUMBER,
  OVERRIDING MEMBER FUNCTION area RETURN NUMBER
);
/
CREATE OR REPLACE TYPE BODY square_t AS
  OVERRIDING MEMBER FUNCTION area RETURN NUMBER IS
  BEGIN
    RETURN side * side;
  END;
END;
/
DECLARE
  v_shape shape_t := square_t('square', 3);
BEGIN
  DBMS_OUTPUT.PUT_LINE(v_shape.describe);
END;
/
```

```text
Type created.

Type body created.

Type created.

Type body created.

square: area 9

PL/SQL procedure successfully completed.
```

`NOT FINAL` разрешает подтипы, `NOT INSTANTIABLE` запрещает создавать сам тип, `OVERRIDING` заменяет метод. Переменная базового типа вызывает метод фактического типа.

## Зависимости

Тип и таблица:

```sql
CREATE OR REPLACE TYPE money_t AS OBJECT (
  amount   NUMBER,
  currency VARCHAR2(3),
  MEMBER FUNCTION show RETURN VARCHAR2,
  MEMBER FUNCTION add_money(p money_t) RETURN money_t,
  MAP MEMBER FUNCTION sort_key RETURN NUMBER
);
/
CREATE OR REPLACE TYPE BODY money_t AS
  MEMBER FUNCTION show RETURN VARCHAR2 IS
  BEGIN
    RETURN amount || ' ' || currency;
  END;
  MEMBER FUNCTION add_money(p money_t) RETURN money_t IS
  BEGIN
    IF p.currency <> SELF.currency THEN
      RAISE_APPLICATION_ERROR(-20030, 'currencies differ');
    END IF;
    RETURN money_t(SELF.amount + p.amount, SELF.currency);
  END;
  MAP MEMBER FUNCTION sort_key RETURN NUMBER IS
  BEGIN
    RETURN amount;
  END;
END;
/
DECLARE
  v_total money_t := money_t(10, 'EUR');
BEGIN
  v_total := v_total.add_money(money_t(5, 'EUR'));
  DBMS_OUTPUT.PUT_LINE(v_total.show);
END;
/
```

```sql
CREATE TABLE price (item VARCHAR2(10), cost money_t);
INSERT INTO price VALUES ('pen', money_t(2, 'EUR'));
INSERT INTO price VALUES ('book', money_t(12, 'EUR'));
SELECT p.item, p.cost.show() AS shown, p.cost.amount AS amount FROM price p ORDER BY p.cost;
```

```sql
CREATE OR REPLACE TYPE money_t AS OBJECT (amount NUMBER);
/
```

```text
CREATE OR REPLACE TYPE money_t AS OBJECT (amount NUMBER);
*
ERROR at line 1:
ORA-02303: Cannot DROP or REPLACE a type with type or table dependents.
Help: https://docs.oracle.com/error-help/db/ora-02303/
```

Тип, от которого зависят таблицы или другие типы, нельзя пересоздать: меняют через `ALTER TYPE … CASCADE`, и это сложнее изменения таблицы. Поэтому объектные столбцы в таблицах применяют редко; типы полезнее как интерфейс PL/SQL.

## Параллельные табличные функции

`PARALLEL_ENABLE` с `PARTITION p BY ANY` над `SYS_REFCURSOR` позволяет обрабатывать входной поток несколькими серверами.

## Справочник

| Конструкция | Смысл |
|---|---|
| `CREATE TYPE … AS OBJECT` | объектный тип |
| `MEMBER`, `STATIC` | метод объекта или типа |
| `MAP`, `ORDER MEMBER` | сравнение объектов |
| `CONSTRUCTOR FUNCTION` | свой конструктор |
| `UNDER` | подтип |
| `NOT FINAL`, `NOT INSTANTIABLE` | наследование, абстрактность |
| `AS TABLE OF`, `VARRAY` | коллекции схемы |
| `TABLE(…)` | коллекция как источник строк |
| `PIPELINED`, `PIPE ROW` | поток строк |
| `MEMBER OF`, `MULTISET UNION` | операции с коллекциями |

| Способ вернуть набор | Когда |
|---|---|
| представление | чистый SQL |
| SQL-макрос | переиспользуемый фрагмент запроса |
| `SYS_REFCURSOR` | результат клиенту |
| конвейерная функция | построчная логика, источник для SQL |

## Подвохи

### Подвох 1. Оптимизатор не знает размер

Для `TABLE(f())` число строк угадывается, план бывает неудачным.

### Подвох 2. `NO_DATA_NEEDED`

Это не ошибка; перехват через `OTHERS` без `RAISE` ломает поведение.

### Подвох 3. `NULL`-объект

Неинициализированный объект — `NULL`: вызов метода даст ошибку, обращение к атрибуту — `NULL` или ORA-06530 при присваивании.

## Чек-лист code review

- [ ] Тип действительно нужен, а не запись пакета
- [ ] Есть `MAP`/`ORDER`, если объекты сортируются
- [ ] Конвейерная функция не копит строки
- [ ] `NO_DATA_NEEDED` обрабатывается правильно
- [ ] Ресурсы закрываются при досрочной остановке
- [ ] Учтена сложность изменения типа

## Вопросы с собеседований

**1. Что такое объектный тип?**

<details><summary>Ответ</summary>

Тип схемы с атрибутами и методами.

</details>

**2. `MAP` против `ORDER` метода?**

<details><summary>Ответ</summary>

Ключ сортировки против сравнения двух объектов.

</details>

**3. Что такое табличная функция?**

<details><summary>Ответ</summary>

Функция, возвращающая коллекцию, читаемую как таблица.

</details>

**4. Что даёт `PIPELINED`?**

<details><summary>Ответ</summary>

Отдачу строк по мере готовности и экономию памяти.

</details>

**5. Что такое `NO_DATA_NEEDED`?**

<details><summary>Ответ</summary>

Сигнал, что потребителю хватит.

</details>

**6. Подвох: можно ли пересоздать тип, используемый в таблице?**

<details><summary>Ответ</summary>

Нет, ORA-02303.

</details>

**7. Есть ли наследование?**

<details><summary>Ответ</summary>

Да, одиночное, через `UNDER`.

</details>

**8. Что такое `SELF`?**

<details><summary>Ответ</summary>

Текущий экземпляр.

</details>

**9. Где объявить тип, чтобы использовать в SQL?**

<details><summary>Ответ</summary>

На уровне схемы.

</details>

**10. Когда не нужна конвейерная функция?**

<details><summary>Ответ</summary>

Когда задачу решает SQL.

</details>

## Шпаргалка

```text
CREATE TYPE t AS OBJECT (...) + TYPE BODY
CREATE TYPE list AS TABLE OF ...
SELECT * FROM TABLE(f());
PIPELINED: PIPE ROW(x); RETURN;
WHEN NO_DATA_NEEDED THEN cleanup; RAISE;
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Object-Relational Developer's Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/adobj/index.html)
- [PL/SQL Language Reference: Pipelined and Parallel Table Functions](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
