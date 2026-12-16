---
title: "Динамический SQL: экспертная теория"
lang: ru
track: plsql
kind: module
doc: expert
slug: 10-dynamic-sql
part: 2
tags: [plsql, dynamic-sql, execute-immediate, dbms-sql, sql-injection, bind-variable, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Динамический SQL: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Курсоры и разбор

```sql
DECLARE
  v_n NUMBER;
BEGIN
  FOR i IN 1..100 LOOP
    EXECUTE IMMEDIATE 'SELECT /* lit */ COUNT(*) FROM users_t WHERE id = ' || i INTO v_n;
    EXECUTE IMMEDIATE 'SELECT /* bnd */ COUNT(*) FROM users_t WHERE id = :id' INTO v_n USING i;
  END LOOP;
  FOR r IN (SELECT REGEXP_SUBSTR(sql_text, 'lit|bnd') AS kind, COUNT(*) AS cursors
            FROM v$sql
            WHERE sql_text LIKE 'SELECT /* lit */%' OR sql_text LIKE 'SELECT /* bnd */%'
            GROUP BY REGEXP_SUBSTR(sql_text, 'lit|bnd') ORDER BY 1) LOOP
    DBMS_OUTPUT.PUT_LINE(r.kind || ': ' || r.cursors || ' cursors');
  END LOOP;
END;
/
```

```text
bnd: 1 cursors
lit: 100 cursors

PL/SQL procedure successfully completed.
```

Литералы дали сотню разных курсоров и жёстких разборов, переменная связывания — один.

## `DBMS_SQL`: неизвестные столбцы

```sql
DECLARE
  v_cur   INTEGER := DBMS_SQL.OPEN_CURSOR;
  v_cols  DBMS_SQL.DESC_TAB;
  v_count INTEGER;
  v_value VARCHAR2(100);
  v_line  VARCHAR2(200);
  v_rc    INTEGER;
BEGIN
  DBMS_SQL.PARSE(v_cur, 'SELECT * FROM users_t ORDER BY id', DBMS_SQL.NATIVE);
  DBMS_SQL.DESCRIBE_COLUMNS(v_cur, v_count, v_cols);
  FOR i IN 1..v_count LOOP
    DBMS_SQL.DEFINE_COLUMN(v_cur, i, v_value, 100);
    v_line := v_line || v_cols(i).col_name || ' ';
  END LOOP;
  DBMS_OUTPUT.PUT_LINE(v_line);
  v_rc := DBMS_SQL.EXECUTE(v_cur);
  WHILE DBMS_SQL.FETCH_ROWS(v_cur) > 0 LOOP
    v_line := NULL;
    FOR i IN 1..v_count LOOP
      DBMS_SQL.COLUMN_VALUE(v_cur, i, v_value);
      v_line := v_line || v_value || ' ';
    END LOOP;
    DBMS_OUTPUT.PUT_LINE(v_line);
  END LOOP;
  DBMS_SQL.CLOSE_CURSOR(v_cur);
END;
/
```

```text
ID LOGIN SECRET
1 ann alpha
2 bob bravo

PL/SQL procedure successfully completed.
```

`DBMS_SQL` нужен, когда число или типы столбцов и параметров неизвестны заранее. `DBMS_SQL.TO_REFCURSOR` и `TO_CURSOR_NUMBER` переводят курсор между двумя формами.

## Права

Динамический SQL разбирается во время выполнения. В процедуре с правами владельца (definer's rights) роли не действуют: нужны прямые права, а выполняется всё с правами владельца — инъекция в такой процедуре особенно опасна. `AUTHID CURRENT_USER` выполняет с правами вызывающего.

DDL в PL/SQL неявно фиксирует транзакцию.

## Справочник

| Задача | Средство |
|---|---|
| один оператор, известные параметры | `EXECUTE IMMEDIATE` |
| много строк | `OPEN cur FOR … USING`, `BULK COLLECT INTO` |
| массовый DML | `FORALL` + `EXECUTE IMMEDIATE` |
| неизвестные столбцы | `DBMS_SQL` |

| `DBMS_ASSERT` | Проверяет |
|---|---|
| `SIMPLE_SQL_NAME` | простое имя |
| `QUALIFIED_SQL_NAME` | имя с квалификаторами |
| `SQL_OBJECT_NAME` | объект существует |
| `SCHEMA_NAME` | схема существует |
| `ENQUOTE_NAME` | заключает в двойные кавычки |
| `ENQUOTE_LITERAL` | заключает в апострофы |

| Что | Способ |
|---|---|
| значение | переменная связывания |
| имя объекта | белый список + `DBMS_ASSERT` |
| `ASC`/`DESC`, оператор | выбор из перечня в коде |

## Подвохи

### Подвох 1. Повтор имени параметра

В динамическом SQL связывание позиционное: каждое вхождение требует значения. В динамическом блоке PL/SQL имя связывается один раз.

### Подвох 2. Нет зависимостей

Удаление или изменение таблицы не делает процедуру невалидной: ошибка проявится при выполнении.

### Подвох 3. DDL фиксирует транзакцию

`EXECUTE IMMEDIATE 'CREATE …'` делает неявный `COMMIT`.

## Чек-лист code review

- [ ] Значения — только через `USING`
- [ ] Имена объектов из белого списка и проверены
- [ ] Нет склейки дат и чисел
- [ ] Динамический SQL действительно нужен
- [ ] Учтены права и `AUTHID`
- [ ] Текст оператора можно залогировать без секретов

## Пример code review 1: поиск со склейкой условия

Плохой код:

```sql
CREATE OR REPLACE PROCEDURE find_user(p_login VARCHAR2) IS
  v_cur SYS_REFCURSOR;
  v_row users_t%ROWTYPE;
BEGIN
  OPEN v_cur FOR 'SELECT * FROM users_t WHERE login = ''' || p_login || '''';
  LOOP
    FETCH v_cur INTO v_row;
    EXIT WHEN v_cur%NOTFOUND;
    DBMS_OUTPUT.PUT_LINE(v_row.login || ' / ' || v_row.secret);
  END LOOP;
  CLOSE v_cur;
END;
/
EXEC find_user('ann')
PROMPT -- malicious input:
EXEC find_user('x'' OR ''1''=''1')
```

Замечания ревьюера: ввод вставляется в текст оператора; выводится секрет; курсор не закроется при исключении; каждый логин — новый курсор.

Исправление — связывание (а здесь динамический SQL вообще не нужен, достаточно статического):

```sql
CREATE OR REPLACE PROCEDURE find_user(p_login VARCHAR2) IS
  v_cur SYS_REFCURSOR;
  v_row users_t%ROWTYPE;
  v_n   PLS_INTEGER := 0;
BEGIN
  OPEN v_cur FOR 'SELECT * FROM users_t WHERE login = :login' USING p_login;
  LOOP
    FETCH v_cur INTO v_row;
    EXIT WHEN v_cur%NOTFOUND;
    v_n := v_n + 1;
  END LOOP;
  CLOSE v_cur;
  DBMS_OUTPUT.PUT_LINE('rows found: ' || v_n);
END;
/
EXEC find_user('ann')
EXEC find_user('x'' OR ''1''=''1')
```

```text
Procedure created.

rows found: 1

PL/SQL procedure successfully completed.

rows found: 0

PL/SQL procedure successfully completed.
```

## Вопросы с собеседований

**1. Когда нужен динамический SQL?**

<details><summary>Ответ</summary>

DDL, переменные имена, переменный набор условий.

</details>

**2. `EXECUTE IMMEDIATE` против `DBMS_SQL`?**

<details><summary>Ответ</summary>

Простой и быстрый против гибкого для неизвестной структуры.

</details>

**3. Как предотвратить инъекцию?**

<details><summary>Ответ</summary>

Переменные связывания и проверка имён.

</details>

**4. Можно ли связать имя таблицы?**

<details><summary>Ответ</summary>

Нет.

</details>

**5. Что проверяет `DBMS_ASSERT.SQL_OBJECT_NAME`?**

<details><summary>Ответ</summary>

Что объект существует.

</details>

**6. Подвох: достаточно ли этого для безопасности?**

<details><summary>Ответ</summary>

Нет: существующая таблица может быть чужой или секретной.

</details>

**7. Как связываются повторяющиеся имена?**

<details><summary>Ответ</summary>

В SQL по позициям, в блоке PL/SQL по именам.

</details>

**8. Как передать `NULL`?**

<details><summary>Ответ</summary>

Через неинициализированную переменную.

</details>

**9. Чем плохи литералы для производительности?**

<details><summary>Ответ</summary>

Жёсткий разбор на каждое значение.

</details>

**10. Что с транзакцией после динамического DDL?**

<details><summary>Ответ</summary>

Она зафиксирована.

</details>

## Шпаргалка

```text
EXECUTE IMMEDIATE stmt INTO v USING a, b;
OPEN cur FOR stmt USING a;
values: binds; names: whitelist + DBMS_ASSERT
unknown columns: DBMS_SQL
DDL commits
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [PL/SQL Language Reference: Dynamic SQL](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/dynamic-sql.html)
- [PL/SQL Packages: DBMS_ASSERT](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_ASSERT.html)
- [PL/SQL Packages: DBMS_SQL](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_SQL.html)
