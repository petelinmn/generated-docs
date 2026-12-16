---
title: "Курсоры: экспертная теория"
lang: ru
track: plsql
kind: module
doc: expert
slug: 03-cursors
part: 1
tags: [plsql, cursor, cursor-for-loop, ref-cursor, for-update, open-cursors, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Курсоры: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Выборка пачками

```sql
CREATE TABLE t (id NUMBER);
INSERT INTO t SELECT level FROM dual CONNECT BY level <= 1000;
COMMIT;
```

```text
Table created.

1000 rows created.

Commit complete.
```

```sql
DECLARE
  v_n NUMBER := 0;
  v_id NUMBER;
  CURSOR c IS SELECT id FROM t open_fetch_q;
BEGIN
  FOR r IN (SELECT id FROM t for_loop_q) LOOP
    v_n := v_n + 1;
  END LOOP;
  OPEN c;
  LOOP
    FETCH c INTO v_id;
    EXIT WHEN c%NOTFOUND;
  END LOOP;
  CLOSE c;
END;
/
SELECT sql_text, executions, fetches, rows_processed FROM v$sql
WHERE (sql_text LIKE 'SELECT ID FROM T FOR%' OR sql_text LIKE 'SELECT ID FROM T OPEN%')
  AND parsing_schema_name = 'LEARN'
ORDER BY 1;
```

```text
PL/SQL procedure successfully completed.

SQL_TEXT                         EXECUTIONS    FETCHES ROWS_PROCESSED
-------------------------------- ---------- ---------- --------------
SELECT ID FROM T FOR_LOOP_Q               1         11           1000
SELECT ID FROM T OPEN_FETCH_Q             1       1001           1000
```

На тысяче строк цикл `FOR` сделал 11 обращений за строками, а `OPEN`/`FETCH` — 1001: при `PLSQL_OPTIMIZE_LEVEL` 2 (значение по умолчанию) компилятор читает в цикле `FOR` по 100 строк. Изменения внутри цикла всё равно идут по одной — для них есть `FORALL`.

## Предел открытых курсоров

```sql
DECLARE
  v_opened PLS_INTEGER := 0;
  PROCEDURE open_one IS
    v_rc SYS_REFCURSOR;
  BEGIN
    OPEN v_rc FOR SELECT id FROM t;
    v_opened := v_opened + 1;
    open_one;  -- the outer cursors are still open
  END;
BEGIN
  open_one;
EXCEPTION WHEN OTHERS THEN
  DBMS_OUTPUT.PUT_LINE(SUBSTR(SQLERRM, 1, 44));
  DBMS_OUTPUT.PUT_LINE('opened before the error: ' || v_opened);
END;
/
```

```text
ORA-01000: maximum open cursors for session
opened before the error: 297

PL/SQL procedure successfully completed.
```

Каждый незакрытый курсор занимает память сеанса; предел задаёт параметр `OPEN_CURSORS` (на стенде 300). ORA-01000 в приложении почти всегда означает утечку: курсор или statement не закрыт.

## Справочник

| Вид | Объявление | Кто открывает и закрывает |
|---|---|---|
| неявный | любой DML, `SELECT INTO` | Oracle |
| цикл по запросу | `FOR r IN (SELECT …)` | цикл |
| цикл по курсору | `FOR r IN c(p)` | цикл |
| явный | `CURSOR c(p type) IS SELECT …` | вы |
| переменная курсора | `v SYS_REFCURSOR; OPEN v FOR …` | открывающий и читающий |

| Ошибка | Причина |
|---|---|
| ORA-01001 `INVALID_CURSOR` | `FETCH` или `CLOSE` неоткрытого |
| ORA-06511 `CURSOR_ALREADY_OPEN` | повторный `OPEN` |
| ORA-01000 | превышен `OPEN_CURSORS` |
| ORA-01002 | выборка вне последовательности, например после `COMMIT` при `FOR UPDATE` |

Значения атрибутов в пограничных случаях:

```sql
DECLARE
  CURSOR c IS SELECT id FROM t WHERE id <= 2;
BEGIN
  OPEN c;
  DBMS_OUTPUT.PUT_LINE(CASE WHEN c%NOTFOUND IS NULL THEN 'before the first fetch %NOTFOUND is NULL' END);
  CLOSE c;
END;
/
```

```text
before the first fetch %NOTFOUND is NULL

PL/SQL procedure successfully completed.
```

```sql
BEGIN
  FOR r IN (SELECT id FROM t WHERE id <= 3) LOOP
    NULL;
  END LOOP;
  DBMS_OUTPUT.PUT_LINE('SQL%ROWCOUNT after loop: ' || NVL(TO_CHAR(SQL%ROWCOUNT), 'NULL'));
  UPDATE t SET id = id WHERE id <= 3;
  COMMIT;
  DBMS_OUTPUT.PUT_LINE('after commit: ' || SQL%ROWCOUNT);
END;
/
```

```text
SQL%ROWCOUNT after loop: NULL
after commit: 0

PL/SQL procedure successfully completed.
```

## Подвохи

### Подвох 1. `%NOTFOUND` равен `NULL` до первой выборки

Из справочника: `EXIT WHEN c%NOTFOUND`, поставленный до `FETCH`, не выйдет из цикла и не сообщит об ошибке на первом проходе.

### Подвох 2. `SQL%ROWCOUNT` не описывает явный цикл

После цикла `FOR` по запросу он `NULL`, после `COMMIT` — 0. Считайте строки сами или читайте счётчик сразу после DML.

### Подвох 3. Последняя строка обрабатывается дважды

Если обработка стоит между `FETCH` и `EXIT WHEN` (пример ревью 1).

## Чек-лист code review

- [ ] Там, где хватает одного SQL-оператора, цикла нет
- [ ] Простое чтение — цикл `FOR`, а не `OPEN`/`FETCH`
- [ ] Явный курсор закрывается на всех путях, включая исключения
- [ ] `EXIT WHEN` стоит сразу после `FETCH`
- [ ] Нет `COMMIT` внутри цикла по курсору
- [ ] Для возвращаемого `REF CURSOR` ясно, кто его закрывает

## Пример code review 1: обработка до проверки `%NOTFOUND`

Плохой код (таблица `item` с ценами 10 и 20):

```sql
CREATE TABLE item (id NUMBER PRIMARY KEY, price NUMBER(8,2));
INSERT INTO item VALUES (1, 10);
INSERT INTO item VALUES (2, 20);
COMMIT;
DECLARE
  CURSOR c IS SELECT id, price FROM item ORDER BY id;
  r c%ROWTYPE;
  v_total NUMBER := 0;
BEGIN
  OPEN c;
  LOOP
    FETCH c INTO r;
    v_total := v_total + r.price;
    EXIT WHEN c%NOTFOUND;
  END LOOP;
  CLOSE c;
  DBMS_OUTPUT.PUT_LINE('total=' || v_total);
END;
/
```

```text
Table created.

1 row created.

1 row created.

Commit complete.

total=50

PL/SQL procedure successfully completed.
```

Замечания: сумма 50 вместо 30 — последняя строка посчитана дважды; весь цикл заменяется агрегатом.

Исправленный код:

```sql
DECLARE
  v_total NUMBER;
BEGIN
  SELECT COALESCE(SUM(price), 0) INTO v_total FROM item;
  DBMS_OUTPUT.PUT_LINE('total=' || v_total);
END;
/
```

```text
total=30

PL/SQL procedure successfully completed.
```

## Пример code review 2: построчный `UPDATE` с `COMMIT`

Плохой код:

```sql
BEGIN
  FOR r IN (SELECT id FROM item) LOOP
    UPDATE item SET price = price * 1.1 WHERE id = r.id;
    COMMIT;
  END LOOP;
END;
/
SELECT id, price FROM item ORDER BY id;
```

```text
PL/SQL procedure successfully completed.

        ID      PRICE
---------- ----------
         1         11
         2         22
```

Замечания: переключение контекста на каждой строке; `COMMIT` в цикле — сбой посередине оставит половину цен поднятыми, а долгая выборка рискует получить ORA-01555.

Исправленный код:

```sql
UPDATE item SET price = price * 1.1;
SELECT id, price FROM item ORDER BY id;
ROLLBACK;
```

```text
2 rows updated.

        ID      PRICE
---------- ----------
         1       12.1
         2       24.2

Rollback complete.
```

## Вопросы с собеседований

**1. Явный или неявный курсор?**

<details><summary>Ответ</summary>

Явный объявлен и управляется кодом; неявный Oracle создаёт для каждого SQL-оператора.

</details>

**2. Почему цикл `FOR` обычно лучше?**

<details><summary>Ответ</summary>

Короче, не забывает `CLOSE`, читает пачками по 100 строк.

</details>

**3. Что такое `REF CURSOR`?**

<details><summary>Ответ</summary>

Переменная-ссылка на открытый курсор; позволяет вернуть результат.

</details>

**4. Чем `SYS_REFCURSOR` отличается от своего типа `REF CURSOR`?**

<details><summary>Ответ</summary>

Это готовый слаботипизированный тип; свой тип с `RETURN` проверяет форму строки при компиляции.

</details>

**5. Видит ли курсор изменения после `OPEN`?**

<details><summary>Ответ</summary>

Нет, результат соответствует моменту открытия.

</details>

**6. Что делает `WHERE CURRENT OF`?**

<details><summary>Ответ</summary>

Изменяет строку, только что прочитанную курсором с `FOR UPDATE`.

</details>

**7. Подвох: чему равен `c%NOTFOUND` до первого `FETCH`?**

<details><summary>Ответ</summary>

`NULL`.

</details>

**8. Откуда берётся ORA-01000?**

<details><summary>Ответ</summary>

Курсоры не закрывают.

</details>

**9. Что быстрее: цикл с `UPDATE` или один `UPDATE`?**

<details><summary>Ответ</summary>

Один оператор: нет переключений контекста на каждой строке.

</details>

**10. Можно ли делать `COMMIT` в цикле по курсору `FOR UPDATE`?**

<details><summary>Ответ</summary>

Нет: следующий `FETCH` даст ORA-01002.

</details>

## Шпаргалка

```text
FOR r IN (SELECT ...) LOOP ... END LOOP;   -- default choice
OPEN -> FETCH -> EXIT WHEN %NOTFOUND -> CLOSE
FOR UPDATE + WHERE CURRENT OF
SYS_REFCURSOR returns a result set
one SQL statement beats a loop
no COMMIT inside the loop
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [PL/SQL Language Reference: Static SQL (cursors)](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/static-sql.html)
- [PL/SQL Language Reference: Processing Query Result Sets](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/processing-query-result-sets.html)
- [PL/SQL Language Reference: Cursor Variables](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/cursor-variables.html)
- [Database Reference: OPEN_CURSORS](https://docs.oracle.com/en/database/oracle/oracle-database/26/refrn/OPEN_CURSORS.html)
- [Database Reference: PLSQL_OPTIMIZE_LEVEL](https://docs.oracle.com/en/database/oracle/oracle-database/26/refrn/PLSQL_OPTIMIZE_LEVEL.html)
