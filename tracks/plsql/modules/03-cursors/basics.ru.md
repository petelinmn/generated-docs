---
title: "Курсоры: базовая теория"
lang: ru
track: plsql
kind: module
doc: basics
slug: 03-cursors
part: 1
tags: [plsql, cursor, cursor-for-loop, ref-cursor, for-update, open-cursors, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Курсоры: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL внутри PL/SQL](../02-sql-in-plsql/basics.ru.md) · **Время:** ~3 ч

Модуль о чтении многих строк. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Данные примера

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), dept VARCHAR2(10), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 'dev', 100);
INSERT INTO emp VALUES (2, 'Bob', 'dev', 90);
INSERT INTO emp VALUES (3, 'Eve', 'ops', 80);
COMMIT;
```

```text
Table created.

1 row created.

1 row created.

1 row created.

Commit complete.
```

## Цикл по запросу

```sql
BEGIN
  FOR r IN (SELECT dept, COUNT(*) AS n, SUM(salary) AS total FROM emp GROUP BY dept ORDER BY dept) LOOP
    DBMS_OUTPUT.PUT_LINE(r.dept || ': ' || r.n || ' people, ' || r.total);
  END LOOP;
END;
/
```

```text
dev: 2 people, 190
ops: 1 people, 80

PL/SQL procedure successfully completed.
```

Курсор открывается, читается и закрывается сам, переменная `r` объявляется циклом.

## Явный курсор

```sql
DECLARE
  CURSOR c_emp(p_dept emp.dept%TYPE) IS
    SELECT name, salary FROM emp WHERE dept = p_dept ORDER BY name;
  v_emp c_emp%ROWTYPE;
BEGIN
  OPEN c_emp('dev');
  LOOP
    FETCH c_emp INTO v_emp;
    EXIT WHEN c_emp%NOTFOUND;
    DBMS_OUTPUT.PUT_LINE(c_emp%ROWCOUNT || '. ' || v_emp.name || ' ' || v_emp.salary);
  END LOOP;
  CLOSE c_emp;
END;
/
```

```text
1. Ann 100
2. Bob 90

PL/SQL procedure successfully completed.
```

Порядок: `OPEN`, `FETCH` в цикле, выход по `%NOTFOUND`, `CLOSE`. У курсора могут быть параметры.

| Атрибут | Значение |
|---|---|
| `%FOUND` / `%NOTFOUND` | вернул ли строку последний `FETCH` |
| `%ROWCOUNT` | сколько строк уже прочитано |
| `%ISOPEN` | открыт ли курсор |

## Что запомнить

- Цикл `FOR` — выбор по умолчанию
- Явный курсор: `OPEN`, `FETCH`, проверка, `CLOSE`
- `REF CURSOR` возвращает результат
- Курсор видит данные на момент `OPEN`
- Незакрытые курсоры приводят к ORA-01000
- Один SQL-оператор лучше цикла

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [PL/SQL Language Reference: Static SQL (cursors)](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/static-sql.html)
- [PL/SQL Language Reference: Processing Query Result Sets](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/processing-query-result-sets.html)
- [PL/SQL Language Reference: Cursor Variables](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/cursor-variables.html)
- [Database Reference: OPEN_CURSORS](https://docs.oracle.com/en/database/oracle/oracle-database/26/refrn/OPEN_CURSORS.html)
- [Database Reference: PLSQL_OPTIMIZE_LEVEL](https://docs.oracle.com/en/database/oracle/oracle-database/26/refrn/PLSQL_OPTIMIZE_LEVEL.html)
