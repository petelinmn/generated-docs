---
title: "SQL внутри PL/SQL"
lang: ru
track: plsql
kind: module
doc: overview
slug: 02-sql-in-plsql
part: 1
levels: [1, 2, 3, 4]
tags: [plsql, select-into, dml, merge, sql-rowcount, type-attribute, transaction, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# SQL внутри PL/SQL

🌐 **Русский** · [English](overview.en.md)

## Коротко

DML и `SELECT … INTO` пишутся прямо в коде. `SELECT INTO` обязан вернуть **ровно одну** строку, результат DML виден через `SQL%ROWCOUNT`, а типы переменных берут из таблицы через `%TYPE` и `%ROWTYPE`. Главная ловушка — переменная с именем столбца: побеждает столбец.

## Ключевые идеи

- `SELECT INTO` — ровно одна строка
- Типы берите через `%TYPE`
- Результат DML — в `SQL%ROWCOUNT`
- Столбец побеждает переменную с тем же именем
- Транзакцией управляет вызывающий
- Один оператор лучше «проверил и изменил»

## Минимальный пример

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), dept VARCHAR2(10), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 'dev', 100);
INSERT INTO emp VALUES (2, 'Bob', 'dev', 90);
INSERT INTO emp VALUES (3, 'Eve', 'ops', 80);
COMMIT;
```

```sql
DECLARE
  v_name emp.name%TYPE;
  v_row  emp%ROWTYPE;
BEGIN
  SELECT name INTO v_name FROM emp WHERE id = 1;
  SELECT * INTO v_row FROM emp WHERE id = 2;
  DBMS_OUTPUT.PUT_LINE(v_name || ', ' || v_row.name || ' earns ' || v_row.salary);
END;
/
```

```text
Ann, Bob earns 90

PL/SQL procedure successfully completed.
```

## Когда это нужно

- **Нужно:** любому коду на PL/SQL, который читает и меняет таблицы.
- **Помните:** набор строк обрабатывают одним оператором, а не циклом.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | `SELECT INTO`, `%TYPE`, DML и `SQL%ROWCOUNT` |
| [2. Продвинутая](advanced.ru.md) | имена, `MERGE`, точки сохранения |
| [3. Экспертная](expert.ru.md) | инвалидация, атомарность, `NO_DATA_FOUND` из SQL, два примера ревью |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: основы языка](../01-language-basics/overview.ru.md)
- [Следующий модуль: курсоры](../03-cursors/overview.ru.md)
- [SQL: изменение данных](../../../sql/modules/05-data-modification/overview.ru.md)
- [Oracle: транзакции и undo](../../../oracle/modules/03-transactions-and-undo/overview.ru.md)
- [Oracle: таблицы и типы данных](../../../oracle/modules/02-tables-and-data-types/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
