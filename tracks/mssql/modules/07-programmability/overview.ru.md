---
title: "Процедуры, функции и триггеры"
lang: ru
track: mssql
kind: module
doc: overview
slug: 07-programmability
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,stored-procedure,function,trigger,error-handling,sql-injection]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Процедуры, функции и триггеры

🌐 **Русский** · [English](overview.en.md)

## Коротко

T-SQL позволяет держать код рядом с данными: процедуры, функции и триггеры.

## Ключевые идеи

- Процедура — действия, функция — часть запроса.
- Триггер срабатывает на инструкцию.
- Динамический SQL — только с параметрами.
- Табличная переменная не откатывается.

## Минимальный пример

```sql
CREATE PROCEDURE all_products AS SELECT id, name FROM p;
```

## Когда применять, а когда нет

- ✅ Операции над большими объёмами рядом с данными, ограничение прав.
- ❌ Сложная предметная логика, спрятанная в триггерах.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | процедуры и функции |
| [2. Продвинутая теория](advanced.ru.md) | ошибки, TVP, триггеры, инъекции |
| [3. Экспертная теория](expert.ru.md) | кэш планов, временные объекты, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5–6. Код и тесты | `/learn mssql 07 level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [транзакции](../06-transactions/overview.ru.md)
- Дальше: [JSON и XML](../08-json-xml/overview.ru.md)
- Аналог: [PostgreSQL: представления и функции](../../../postgresql/modules/07-views-functions/overview.ru.md)
