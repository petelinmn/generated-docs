---
title: "Таблицы и типы данных"
lang: ru
track: oracle
kind: module
doc: overview
slug: 02-tables-and-data-types
part: 1
levels: [1, 2, 3, 4]
tags: [oracle, data-types, null, sequence, identity, constraints, ddl, temporary-table]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Таблицы и типы данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

Основные типы Oracle — `NUMBER`, `VARCHAR2`, `DATE`, `TIMESTAMP`, а с версии 23ai ещё и `BOOLEAN` в SQL. Главные отличия от других СУБД: **пустая строка равна `NULL`**, `DATE` хранит время, DDL фиксирует транзакцию. Ключи получают из identity-столбцов или последовательностей, а правильность данных держат ограничения.

## Ключевые идеи

- Пустая строка равна `NULL`
- `DATE` хранит время
- `NUMBER` — десятичный и точный
- DDL фиксирует транзакцию
- Последовательность не даёт непрерывной нумерации
- Правила данных держат в ограничениях

## Минимальный пример

```sql
CREATE TABLE s (id NUMBER, v VARCHAR2(10));
INSERT INTO s VALUES (1, '');
INSERT INTO s VALUES (2, ' ');
SELECT id, NVL2(v, 'not null', 'NULL') AS state, LENGTH(v) AS len FROM s ORDER BY id;
SELECT COUNT(*) AS eq_empty FROM s WHERE v = '';
SELECT 'a' || NULL || 'b' AS concat_null FROM dual;
```

```text
Table created.

1 row created.

1 row created.

        ID STATE           LEN
---------- -------- ----------
         1 NULL
         2 not null          1

  EQ_EMPTY
----------
         0

CO
--
ab
```

## Когда это нужно

- **Нужно:** при проектировании схемы и переносе приложения с другой СУБД.
- **Внимание при переносе:** `NULL` и пустая строка, `DATE`, транзакционность DDL.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | числа, строки, даты, ключи и ограничения |
| [2. Продвинутая](advanced.ru.md) | последовательности, DDL, отложенные ограничения, новое в 23ai |
| [3. Экспертная](expert.ru.md) | преобразования, `NULL`, справочник типов, ревью схемы |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Предыдущий модуль: архитектура](../01-architecture/overview.ru.md)
- [Следующий модуль: транзакции и undo](../03-transactions-and-undo/overview.ru.md)
- [SQL: DDL и ограничения](../../../sql/modules/06-ddl-and-constraints/overview.ru.md)
- [SQL: диалекты](../../../sql/modules/15-dialects/overview.ru.md)
- [PL/SQL: SQL внутри PL/SQL](../../../plsql/modules/02-sql-in-plsql/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
