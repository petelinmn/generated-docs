---
title: "Триггеры"
lang: ru
track: plsql
kind: module
doc: overview
slug: 09-triggers
part: 2
levels: [1, 2, 3, 4]
tags: [plsql, trigger, compound-trigger, mutating-table, instead-of, audit, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Триггеры

🌐 **Русский** · [English](overview.en.md)

## Коротко

Триггер — код, который база запускает сама при изменении таблицы. Он может поправить значения до записи (`BEFORE … FOR EACH ROW`), записать аудит после (`AFTER`) или сделать представление изменяемым (`INSTEAD OF`). Триггеры действуют незаметно для автора запроса, поэтому их держат короткими и без фиксаций.

## Ключевые идеи

- Триггер запускается базой сам
- `:NEW` меняют только в `BEFORE`
- Это часть транзакции
- Мутацию решает compound
- Ограничения лучше триггеров
- Без фиксаций и глушения ошибок

## Минимальный пример

```sql
CREATE TABLE emp (id NUMBER PRIMARY KEY, name VARCHAR2(30), dept NUMBER, salary NUMBER, updated DATE);
CREATE TABLE emp_audit (action VARCHAR2(1), emp_id NUMBER, old_salary NUMBER, new_salary NUMBER);
INSERT INTO emp VALUES (1, 'Ann', 10, 100, NULL);
INSERT INTO emp VALUES (2, 'Bob', 10, 200, NULL);
INSERT INTO emp VALUES (3, 'Cid', 20, 300, NULL);
COMMIT;
```

```sql
CREATE OR REPLACE TRIGGER emp_bri
BEFORE INSERT OR UPDATE ON emp
FOR EACH ROW
BEGIN
  :NEW.name := INITCAP(TRIM(:NEW.name));
  :NEW.updated := DATE '2026-01-15';
END;
/
INSERT INTO emp (id, name, dept, salary) VALUES (4, '  dan  ', 20, 400);
SELECT id, name, updated FROM emp WHERE id = 4;
```

```text
Trigger created.

1 row created.

        ID NAME                                          UPDATED
---------- --------------------------------------------- ----------
         4 Dan                                           2026-01-15
```

## Когда это нужно

- **Нужно:** аудит и инварианты, которые не выразить ограничениями.
- **Не нужно:** то, что умеют ограничения, `DEFAULT` и код приложения.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | `BEFORE`, `AFTER`, `:OLD`/`:NEW` |
| [2. Продвинутая](advanced.ru.md) | уровни, мутация, compound, `INSTEAD OF` |
| [3. Экспертная](expert.ru.md) | порядок, состояние, справочник |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: массовая обработка](../08-bulk-processing/overview.ru.md)
- [Следующий модуль: динамический SQL](../10-dynamic-sql/overview.ru.md)
- [Транзакции в PL/SQL](../11-transactions-in-plsql/overview.ru.md)
- [PostgreSQL: функции и триггеры](../../../postgresql/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
