---
title: "Массовая обработка: экспертная теория"
lang: ru
track: plsql
kind: module
doc: expert
slug: 08-bulk-processing
part: 2
tags: [plsql, bulk-collect, forall, context-switch, save-exceptions, performance]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Массовая обработка: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Счётчики и `RETURNING`

```sql
INSERT INTO dst SELECT id, amount FROM src WHERE id <= 300;
DECLARE
  TYPE t_num IS TABLE OF NUMBER;
  v_amounts t_num := t_num(1, 2, 500);
  v_changed t_num;
BEGIN
  FORALL i IN 1..v_amounts.COUNT
    UPDATE dst SET amount = amount + 1000 WHERE amount = v_amounts(i)
    RETURNING id BULK COLLECT INTO v_changed;
  FOR i IN 1..v_amounts.COUNT LOOP
    DBMS_OUTPUT.PUT_LINE('value ' || v_amounts(i) || ': ' || SQL%BULK_ROWCOUNT(i) || ' rows');
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('ids returned: ' || v_changed.COUNT);
  ROLLBACK;
END;
/
```

```text
300 rows created.

value 1: 3 rows
value 2: 3 rows
value 500: 0 rows
ids returned: 6

PL/SQL procedure successfully completed.
```

`SQL%BULK_ROWCOUNT(i)` — строки каждой итерации, `RETURNING … BULK COLLECT` собирает значения изменённых строк.

## Разреженные коллекции

```sql
DECLARE
  TYPE t_num IS TABLE OF NUMBER;
  v_ids t_num := t_num(1, 2, 3, 4);
BEGIN
  v_ids.DELETE(2);
  FORALL i IN 1..v_ids.LAST
    INSERT INTO dst VALUES (v_ids(i), 0);
EXCEPTION
  WHEN OTHERS THEN
    DBMS_OUTPUT.PUT_LINE(SUBSTR(SQLERRM, 1, 100));
    ROLLBACK;
END;
/
```

```text
ORA-22160: element at index [2] does not exist

PL/SQL procedure successfully completed.
```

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

```text
inserted: 3

PL/SQL procedure successfully completed.
```

Диапазон `1..LAST` требует всех индексов. `INDICES OF` берёт существующие, `VALUES OF` — индексы из другой коллекции.

## Что делает движок

В `FORALL` PL/SQL передаёт SQL массив значений переменных связывания, и один курсор выполняется много раз без возврата между строками. Поэтому в `FORALL` разрешён только **один** DML-оператор (или `EXECUTE IMMEDIATE`, `MERGE`), а переменную цикла нельзя использовать вне индексирования коллекций. Обычный `FOR r IN (SELECT …)` оптимизатор PL/SQL уже читает пачками по 100 строк; DML внутри него пачками не становится.

## Справочник

| Конструкция | Что делает |
|---|---|
| `SELECT … BULK COLLECT INTO` | все строки в коллекцию |
| `FETCH … BULK COLLECT INTO … LIMIT n` | пачками по `n` |
| `FORALL i IN a..b` | DML для диапазона |
| `FORALL i IN INDICES OF c` | по существующим индексам |
| `FORALL i IN VALUES OF c` | по значениям коллекции индексов |
| `SAVE EXCEPTIONS` | не останавливаться на ошибке |
| `SQL%BULK_ROWCOUNT(i)` | строк в итерации |
| `SQL%BULK_EXCEPTIONS` | `ERROR_INDEX`, `ERROR_CODE` |

| Размер `LIMIT` | Обычно |
|---|---|
| 100–1000 | разумное начало |
| больше | растёт память, выигрыш мал |

## Подвохи

### Подвох 1. `EXIT WHEN %NOTFOUND` после пачки

Теряется последняя неполная пачка (пример выше).

### Подвох 2. Частичное выполнение

После ошибки без `SAVE EXCEPTIONS` успешные итерации не отменены сами по себе, если исключение перехвачено.

### Подвох 3. `ERROR_CODE` положительный

`SQL%BULK_EXCEPTIONS(j).ERROR_CODE` хранит 2290, а не -2290.

## Чек-лист code review

- [ ] Нельзя ли заменить одним SQL-оператором
- [ ] У `FETCH BULK COLLECT` есть `LIMIT`
- [ ] Выход по `COUNT = 0`
- [ ] Ошибки пачки разбираются по `SQL%BULK_EXCEPTIONS`
- [ ] Нет `COMMIT` внутри цикла без причины
- [ ] Пустая коллекция обрабатывается

## Пример code review 1: построчная загрузка с фиксацией

Плохой код: `INSERT` в цикле `FOR` и `COMMIT` после каждой строки.

```sql
BEGIN
  FOR r IN (SELECT id, amount FROM src) LOOP
    INSERT INTO dst VALUES (r.id, r.amount);
    COMMIT;
  END LOOP;
END;
/
```

Замечания ревьюера: переключение движков и фиксация на каждой строке; при ошибке в середине часть данных уже зафиксирована и повторный запуск упадёт на дубликатах.

Исправление — один оператор:

```sql
DECLARE
  v_start PLS_INTEGER := DBMS_UTILITY.GET_TIME;
BEGIN
  INSERT INTO dst SELECT id, amount FROM src;
  DBMS_OUTPUT.PUT_LINE('one SQL statement: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
  ROLLBACK;
END;
/
```

## Вопросы с собеседований

**1. Что такое переключение контекста?**

<details><summary>Ответ</summary>

Передача управления между движками PL/SQL и SQL.

</details>

**2. `BULK COLLECT` против цикла `FOR`?**

<details><summary>Ответ</summary>

Явный `BULK COLLECT` управляет пачкой; курсорный `FOR` уже читает по 100.

</details>

**3. Зачем `LIMIT`?**

<details><summary>Ответ</summary>

Ограничить память.

</details>

**4. Что делает `FORALL`?**

<details><summary>Ответ</summary>

Выполняет DML для множества значений одним обращением.

</details>

**5. Подвох: это цикл?**

<details><summary>Ответ</summary>

Нет: внутри ровно один оператор, произвольный код невозможен.

</details>

**6. Что будет при ошибке без `SAVE EXCEPTIONS`?**

<details><summary>Ответ</summary>

Выполнение прекращается; прошлые итерации остаются в транзакции.

</details>

**7. Где коды ошибок пачки?**

<details><summary>Ответ</summary>

`SQL%BULK_EXCEPTIONS`.

</details>

**8. `BULK COLLECT` без строк?**

<details><summary>Ответ</summary>

Пустая коллекция, без исключения.

</details>

**9. Когда не нужен PL/SQL?**

<details><summary>Ответ</summary>

Когда хватает `INSERT … SELECT`, `MERGE`, `UPDATE`.

</details>

**10. Как обработать разреженную коллекцию?**

<details><summary>Ответ</summary>

`INDICES OF`.

</details>

## Шпаргалка

```text
SQL first
FETCH c BULK COLLECT INTO v LIMIT 1000;
EXIT WHEN v.COUNT = 0;
FORALL i IN 1..v.COUNT SAVE EXCEPTIONS ...
ORA-24381 -> SQL%BULK_EXCEPTIONS
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [PL/SQL Language Reference: Bulk SQL and Bulk Binding](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-optimization-and-tuning.html)
- [PL/SQL Language Reference: FORALL Statement](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/FORALL-statement.html)
