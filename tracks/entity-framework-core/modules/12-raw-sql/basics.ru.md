---
title: "Сырой SQL: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 12-raw-sql
part: 2
tags: [ef-core, raw-sql, fromsql, sqlquery, executesql, sql-injection, keyless, views]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Сырой SQL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [запросы LINQ](../03-querying-with-linq/basics.ru.md). Код: [Ex02_FromSql.cs](code/Examples/Ex02_FromSql.cs).

## FromSql

```csharp
int min = 7;
var names = context.Products
    .FromSql($"SELECT * FROM Products WHERE Stock >= {min}")
    .OrderBy(p => p.Name).Select(p => p.Name).ToArray();
// ["C# in Depth", "Cards", "Puzzle", "Robot"]
```

Интерполированная строка не склеивается: `{min}` становится параметром `@p0`. Итоговая команда (проверено):

```sql
SELECT "e"."Name" FROM ( SELECT * FROM Products WHERE Stock >= @p0 ) AS "e" ORDER BY "e"."Name"
```

## Составление с LINQ

Результат `FromSql` — обычный `IQueryable`: EF Core оборачивает ваш SQL в подзапрос и добавляет остальное:

```sql
SELECT ... FROM ( SELECT * FROM Products ) AS "e" WHERE "e"."Stock" > 0 ORDER BY "e"."Price" COLLATE "EF_DECIMAL"
```

Работает и `Include`: `FromSql(...).Include(p => p.Category)` — при условии, что SQL возвращает все столбцы сущности. Если столбцов не хватает (`SELECT Id, Name ...`), материализация падает с `InvalidOperationException` (проверено).

Ограничения: SQL должен быть запросом `SELECT` (не хранимой процедурой с составлением), столбцы должны совпадать с именами свойств, `ORDER BY` внутри подзапроса не гарантируется документацией — сортировку делайте в LINQ.

## SQL-инъекция

```csharp
string evil = "x' OR '1'='1";
context.Products.FromSqlRaw("SELECT * FROM Products WHERE Name = '" + evil + "'").Count();  // 6 — everything
context.Products.FromSql($"SELECT * FROM Products WHERE Name = {evil}").Count();              // 0
```

Конкатенация даёт `6` — ввод разорвал строковый литерал. Интерполяция даёт `0` — значение ушло параметром. Правило: **значения — только параметрами**. Если нужен `FromSqlRaw`, передавайте параметры явно:

```csharp
context.Products.FromSqlRaw("SELECT * FROM Products WHERE CategoryId = @category", new SqliteParameter("@category", 1));
```

## Частые ошибки

- ❌ `FromSqlRaw($"...{x}")` — интерполяция, но через Raw: это та же конкатенация → ✅ `FromSql($"...")`.
- ❌ `SELECT *` с лишними или недостающими столбцами → ✅ перечислите нужные.
- ❌ Ожидать, что `ORDER BY` в сыром SQL переживёт составление → ✅ сортируйте в LINQ.

## Связанные материалы

- [Обзор](overview.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [SQL](../../../sql/overview.ru.md)

## Источники

- [SQL Queries](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries)
- [Querying: raw SQL and parameters](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries#passing-parameters)
