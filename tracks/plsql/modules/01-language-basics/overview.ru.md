---
title: "Основы языка PL/SQL"
lang: ru
track: plsql
kind: module
doc: overview
slug: 01-language-basics
part: 1
levels: [1, 2, 3, 4]
tags: [plsql, block, variable, control-flow, null, compilation, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Основы языка PL/SQL

🌐 **Русский** · [English](overview.en.md)

## Коротко

PL/SQL — процедурный язык, который выполняется **внутри** базы Oracle: переменные, условия, циклы и исключения вокруг SQL. Единица программы — блок `DECLARE … BEGIN … EXCEPTION … END`. Он бывает анонимным или сохранённым (процедура, функция). Значения по умолчанию — `NULL`, а логика трёхзначная.

## Ключевые идеи

- Единица программы — блок
- Переменные по умолчанию `NULL`
- Логика трёхзначная
- `CASE`-оператор требует подходящей ветки
- Объект с ошибками получает `INVALID`
- Что решает SQL, не пишут циклом

## Минимальный пример

```sql
BEGIN
  DBMS_OUTPUT.PUT_LINE('Hello from PL/SQL');
END;
/
```

```text
Hello from PL/SQL

PL/SQL procedure successfully completed.
```

## Когда это нужно

- **Нужно:** логика рядом с данными, пакетная обработка, поддержка существующих систем на Oracle.
- **Не нужно:** то, что выражается одним SQL-оператором, — пишите SQL.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | блок, переменные, область видимости, условия и циклы |
| [2. Продвинутая](advanced.ru.md) | `NULL`, ошибки компиляции, типы |
| [3. Экспертная](expert.ru.md) | компиляция, предупреждения, условная компиляция, два примера ревью |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: SQL внутри PL/SQL](../02-sql-in-plsql/overview.ru.md)
- [Oracle: архитектура](../../../oracle/modules/01-architecture/overview.ru.md)
- [Oracle: таблицы и типы данных](../../../oracle/modules/02-tables-and-data-types/overview.ru.md)
- [PostgreSQL: функции (PL/pgSQL)](../../../postgresql/modules/07-views-functions/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
