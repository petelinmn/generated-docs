---
title: "Сырой SQL"
lang: ru
track: entity-framework-core
kind: module
doc: overview
slug: 12-raw-sql
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, raw-sql, fromsql, sqlquery, executesql, sql-injection, keyless, views]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Сырой SQL

🌐 **Русский** · [English](overview.en.md)

## Коротко

LINQ покрывает большую часть запросов, но не всё: сложные отчёты, специфичные функции СУБД, хранимые процедуры. Для этого есть `FromSql` (сущности), `SqlQuery<T>` (скаляры и DTO) и `ExecuteSql` (команды). Главное правило — параметры вместо конкатенации: интерполированная строка `FromSql($"...{x}")` безопасна, `FromSqlRaw("..." + x)` — нет.

## Ключевые идеи

- **`FromSql`** возвращает сущности и составляется с LINQ: `Where`, `OrderBy`, `Include`.
- **Интерполяция — параметры:** значения из `{...}` превращаются в параметры `@p0`.
- **`FromSqlRaw` + конкатенация — SQL-инъекция.**
- **`Database.SqlQuery<T>`** — скаляры (столбец `Value`) и DTO без сущности.
- **`ExecuteSql`** — `INSERT`/`UPDATE`/`DELETE`/DDL; возвращает число строк, трекер не затрагивает.
- **Представления:** бесключевая сущность `HasNoKey().ToView(...)`.
- **Функции БД:** `[DbFunction]`, `EF.Functions` — вызовы функций прямо в LINQ.

## Минимальный пример

```csharp
int min = 7;
var names = context.Products
    .FromSql($"SELECT * FROM Products WHERE Stock >= {min}")   // parameter @p0
    .OrderBy(p => p.Name)                                      // composed on top
    .Select(p => p.Name).ToArray();
```

## Когда использовать и когда нет

- ✅ Отчёты с оконными функциями, CTE, специфичными возможностями СУБД.
- ✅ Хранимые процедуры и представления, уже существующие в базе.
- ❌ Всё, что выражается LINQ: сырой SQL привязывает код к СУБД.
- ❌ Конкатенация строк из пользовательского ввода.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | `FromSql`, параметры, составление с LINQ, инъекции |
| [2. Продвинутая](advanced.ru.md) | `SqlQuery<T>`, `ExecuteSql`, белый список идентификаторов |
| [3. Экспертная](expert.ru.md) | представления, функции БД, подвохи (десятичные на SQLite), вопросы с собеседований, чек-лист code review |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/) | `code/Examples/` и `code/Solutions/` |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/`  |

## Связанные материалы

- Дальше: [13 · Производительность](../13-performance/overview.ru.md)
- Предыдущий модуль: [Продвинутое моделирование](../11-advanced-modeling/overview.ru.md)
- [SQL](../../../sql/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
