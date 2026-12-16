---
title: "Коллекции и записи: экспертная теория"
lang: ru
track: plsql
kind: module
doc: expert
slug: 07-collections-and-records
part: 2
tags: [plsql, collection, associative-array, nested-table, varray, record, multiset]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Коллекции и записи: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Операции над множествами

```sql
CREATE OR REPLACE TYPE t_ids AS TABLE OF NUMBER;
/
DECLARE
  v_ids t_ids := t_ids(2, 1);
BEGIN
  FOR r IN (SELECT e.name FROM emp e JOIN TABLE(v_ids) x ON x.COLUMN_VALUE = e.id ORDER BY e.name) LOOP
    DBMS_OUTPUT.PUT_LINE(r.name);
  END LOOP;
  FOR r IN (SELECT name FROM emp WHERE id MEMBER OF v_ids AND dept = 'dev') LOOP
    DBMS_OUTPUT.PUT_LINE('member: ' || r.name);
  END LOOP;
END;
/
```

```sql
DECLARE
  a t_ids := t_ids(1, 2, 2, 3);
  b t_ids := t_ids(2, 3, 4);
  PROCEDURE show(p_title VARCHAR2, p t_ids) IS
    s VARCHAR2(100);
  BEGIN
    FOR i IN 1..p.COUNT LOOP s := s || p(i) || ' '; END LOOP;
    DBMS_OUTPUT.PUT_LINE(p_title || ': ' || s);
  END;
BEGIN
  show('union', a MULTISET UNION b);
  show('union distinct', a MULTISET UNION DISTINCT b);
  show('intersect', a MULTISET INTERSECT b);
  show('except', a MULTISET EXCEPT b);
  show('set', SET(a));
  DBMS_OUTPUT.PUT_LINE(CASE WHEN t_ids(1,2) = t_ids(2,1) THEN 'equal regardless of order' ELSE 'different' END);
END;
/
```

```text
union: 1 2 2 3 2 3 4
union distinct: 1 2 3 4
intersect: 2 3
except: 1 2
set: 1 2 3
equal regardless of order

PL/SQL procedure successfully completed.
```

`MULTISET`-операции и сравнение nested tables не учитывают порядок. Для них нужен тип nested table.

## Присваивание копирует

```sql
DECLARE
  TYPE t IS TABLE OF NUMBER;
  a t := t(1, 2);
  b t;
BEGIN
  b := a;
  b(1) := 100;
  DBMS_OUTPUT.PUT_LINE(a(1) || ' ' || b(1));
END;
/
```

```text
1 100

PL/SQL procedure successfully completed.
```

Коллекции передаются по значению: большая коллекция в параметре `IN OUT` копируется, помогает `NOCOPY`. Память коллекций берётся из PGA.

## Итераторы 21c+

```sql
DECLARE
  TYPE t IS TABLE OF PLS_INTEGER INDEX BY PLS_INTEGER;
  v t := t(10 => 1, 20 => 2);
BEGIN
  FOR i IN INDICES OF v LOOP
    DBMS_OUTPUT.PUT_LINE('index ' || i);
  END LOOP;
  FOR x IN VALUES OF v LOOP
    DBMS_OUTPUT.PUT_LINE('value ' || x);
  END LOOP;
END;
/
```

```text
index 10
index 20
value 1
value 2

PL/SQL procedure successfully completed.
```

`INDICES OF` и `VALUES OF` обходят разреженные коллекции без `FIRST`/`NEXT`.

## Справочник

| Свойство | Ассоциативный массив | Nested table | `VARRAY` |
|---|---|---|---|
| Ключ | `PLS_INTEGER` или строка | 1, 2, … | 1, 2, … |
| Инициализация | не нужна | конструктор | конструктор |
| Дыры | да | после `DELETE` | нет |
| Тип схемы и столбец таблицы | нет | да | да |
| Предел | нет | нет | задан |

| Метод | Действие |
|---|---|
| `COUNT`, `FIRST`, `LAST`, `PRIOR`, `NEXT` | навигация |
| `EXISTS(i)` | есть ли элемент |
| `EXTEND(n)`, `TRIM(n)` | изменить размер (не для ассоциативных) |
| `DELETE`, `DELETE(i)`, `DELETE(a, b)` | удалить |
| `LIMIT` | предел `VARRAY` |

| Запись | Объявление |
|---|---|
| по строке таблицы | `r tab%ROWTYPE` |
| своя | `TYPE t IS RECORD (…)` |
| вставка и изменение | `INSERT INTO tab VALUES r`, `UPDATE tab SET ROW = r` |

## Подвохи

### Подвох 1. Разреженная коллекция и цикл `1..COUNT`

Пропускает последние элементы или падает `NO_DATA_FOUND`.

### Подвох 2. `NULL`-коллекция

Неинициализированная nested table: `EXTEND` даёт `COLLECTION_IS_NULL`.

### Подвох 3. `MULTISET UNION` сохраняет дубли

Для объединения без повторов нужен `DISTINCT`.

## Чек-лист code review

- [ ] Тип коллекции выбран по задаче: словарь, список, ограниченный список
- [ ] Обход учитывает дыры
- [ ] Коллекции инициализированы
- [ ] Размер ограничен: коллекция не загружает всю таблицу в PGA
- [ ] Крупные параметры с `NOCOPY` обоснованы
- [ ] Списки в SQL передаются типом схемы

## Вопросы с собеседований

**1. Три вида коллекций?**

<details><summary>Ответ</summary>

Ассоциативный массив, nested table, `VARRAY`.

</details>

**2. Какие можно хранить в таблице?**

<details><summary>Ответ</summary>

Nested table и `VARRAY` со схемным типом.

</details>

**3. Какой инициализировать не нужно?**

<details><summary>Ответ</summary>

Ассоциативный массив.

</details>

**4. Как проверить наличие элемента?**

<details><summary>Ответ</summary>

`EXISTS(i)`.

</details>

**5. Подвох: что выдаст `v_a(1)` для пустого ассоциативного массива?**

<details><summary>Ответ</summary>

`NO_DATA_FOUND`.

</details>

**6. Что делает `DELETE(2)` с nested table?**

<details><summary>Ответ</summary>

Оставляет дыру, `COUNT` уменьшается.

</details>

**7. Как передать список в `IN`?**

<details><summary>Ответ</summary>

Схемный тип и `TABLE(…)` или `MEMBER OF`.

</details>

**8. Где живут коллекции?**

<details><summary>Ответ</summary>

В PGA сеанса.

</details>

**9. Чем запись отличается от объекта?**

<details><summary>Ответ</summary>

Нет методов и наследования, только поля.

</details>

**10. Сравнимы ли nested tables?**

<details><summary>Ответ</summary>

Да, на равенство, без учёта порядка.

</details>

## Шпаргалка

```text
assoc array: key->value, PL/SQL only
nested table: list, can be a schema type
VARRAY(n): bounded list
EXISTS before access; sparse -> FIRST/NEXT or INDICES OF
TABLE(coll) uses a collection in SQL
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [PL/SQL Language Reference: Collections and Records](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-collections-and-records.html)
