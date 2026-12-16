---
title: "Курсоры"
lang: ru
track: plsql
kind: module
doc: overview
slug: 03-cursors
part: 1
levels: [1, 2, 3, 4]
tags: [plsql, cursor, cursor-for-loop, ref-cursor, for-update, open-cursors, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Курсоры

🌐 **Русский** · [English](overview.en.md)

## Коротко

Курсор — указатель на результат запроса. Обычно хватает цикла `FOR r IN (SELECT …)`: он сам открывает, читает и закрывает курсор. Явные курсоры (`OPEN`, `FETCH`, `CLOSE`) нужны для тонкого управления, `REF CURSOR` — чтобы вернуть результат вызывающему. Построчная обработка — последнее средство после одного SQL-оператора.

## Ключевые идеи

- Цикл `FOR` — выбор по умолчанию
- Явный курсор: `OPEN`, `FETCH`, проверка, `CLOSE`
- `REF CURSOR` возвращает результат
- Курсор видит данные на момент `OPEN`
- Незакрытые курсоры приводят к ORA-01000
- Один SQL-оператор лучше цикла

## Минимальный пример

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(20), dept VARCHAR2(10), salary NUMBER(8,2));
INSERT INTO emp VALUES (1, 'Ann', 'dev', 100);
INSERT INTO emp VALUES (2, 'Bob', 'dev', 90);
INSERT INTO emp VALUES (3, 'Eve', 'ops', 80);
COMMIT;
```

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

## Когда это нужно

- **Нужно:** когда строки приходится обрабатывать по одной или отдавать результат клиенту.
- **Не нужно:** изменение множества строк по правилу — это один `UPDATE` или `MERGE`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | цикл по запросу, явный курсор, атрибуты |
| [2. Продвинутая](advanced.ru.md) | `%NOTFOUND`, `FOR UPDATE`, `REF CURSOR`, снимок |
| [3. Экспертная](expert.ru.md) | выборка пачками, `OPEN_CURSORS`, два примера ревью |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: SQL внутри PL/SQL](../02-sql-in-plsql/overview.ru.md)
- [Oracle: транзакции и undo](../../../oracle/modules/03-transactions-and-undo/overview.ru.md)
- [Oracle: архитектура](../../../oracle/modules/01-architecture/overview.ru.md)
- [SQL: SQL в приложениях](../../../sql/modules/16-sql-in-applications/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
