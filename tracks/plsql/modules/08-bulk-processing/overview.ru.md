---
title: "Массовая обработка"
lang: ru
track: plsql
kind: module
doc: overview
slug: 08-bulk-processing
part: 2
levels: [1, 2, 3, 4]
tags: [plsql, bulk-collect, forall, context-switch, save-exceptions, performance]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Массовая обработка

🌐 **Русский** · [English](overview.en.md)

## Коротко

Каждый SQL-оператор внутри PL/SQL — переключение между движками PL/SQL и SQL. Цикл по строкам делает их тысячи. `BULK COLLECT` читает строки в коллекцию пачками, `FORALL` отправляет DML для всей пачки за одно переключение. А если работу можно записать одним SQL-оператором, он быстрее обоих.

## Ключевые идеи

- Переключения движков стоят времени
- Сначала SQL
- `BULK COLLECT` всегда с `LIMIT`
- Выход по `COUNT = 0`
- `FORALL` — один DML
- `SAVE EXCEPTIONS` собирает ошибки

## Минимальный пример

```sql
CREATE TABLE src (id NUMBER PRIMARY KEY, amount NUMBER NOT NULL);
CREATE TABLE dst (id NUMBER PRIMARY KEY, amount NUMBER NOT NULL CHECK (amount >= 0));
INSERT INTO src SELECT level, MOD(level, 100) FROM dual CONNECT BY level <= 100000;
COMMIT;
```

```sql
DECLARE
  CURSOR c_src IS SELECT id, amount FROM src;
  TYPE t_rows IS TABLE OF c_src%ROWTYPE;
  v_rows  t_rows;
  v_start PLS_INTEGER := DBMS_UTILITY.GET_TIME;
BEGIN
  OPEN c_src;
  LOOP
    FETCH c_src BULK COLLECT INTO v_rows LIMIT 1000;
    EXIT WHEN v_rows.COUNT = 0;
    FORALL i IN 1..v_rows.COUNT
      INSERT INTO dst VALUES v_rows(i);
  END LOOP;
  CLOSE c_src;
  DBMS_OUTPUT.PUT_LINE('bulk: ' || (DBMS_UTILITY.GET_TIME - v_start) / 100 || ' s');
  ROLLBACK;
END;
/
```

```text
bulk: .09 s

PL/SQL procedure successfully completed.
```

## Когда это нужно

- **Нужно:** обработка тысяч строк с логикой PL/SQL между чтением и записью.
- **Не нужно:** если хватает одного SQL-оператора.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | построчно, пачками, одним оператором |
| [2. Продвинутая](advanced.ru.md) | ловушки `LIMIT`, ошибки пачки |
| [3. Экспертная](expert.ru.md) | счётчики, разреженные коллекции, устройство |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: коллекции и записи](../07-collections-and-records/overview.ru.md)
- [Следующий модуль: триггеры](../09-triggers/overview.ru.md)
- [Производительность PL/SQL](../12-performance/overview.ru.md)
- [Entity Framework Core: массовые операции](../../../entity-framework-core/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
