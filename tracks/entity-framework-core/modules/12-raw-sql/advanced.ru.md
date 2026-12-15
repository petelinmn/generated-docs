---
title: "Сырой SQL: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 12-raw-sql
part: 2
tags: [ef-core, raw-sql, fromsql, sqlquery, executesql, sql-injection, keyless, views]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Сырой SQL: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Код: [Ex03_SqlQuery.cs](code/Examples/Ex03_SqlQuery.cs).

## SqlQuery: скаляры и DTO

```csharp
context.Database.SqlQuery<int>($"SELECT Stock AS Value FROM Products ORDER BY Id").ToArray();   // [10, 0, 7, 30, 5, 100]
```

Скалярный результат читается из столбца с именем `Value`. Для объектов вводят тип, не являющийся сущностью:

```csharp
public record CategoryTotal(string Category, decimal Total);
context.Database.SqlQuery<CategoryTotal>($"""
    SELECT c.Name AS Category, SUM(p.Price * p.Stock) AS Total
    FROM Products p JOIN Categories c ON c.Id = p.CategoryId GROUP BY c.Name ORDER BY c.Name
    """).ToArray();
// Books 450, Games 650, Toys 535
```

Типу не нужны ключ и регистрация в модели; столбцы сопоставляются по имени. Результат составляется с LINQ: `Where`, `OrderBy`, `Select`.

## ExecuteSql

```csharp
int rows = context.Database.ExecuteSql($"UPDATE Products SET Price = Price + 1 WHERE CategoryId = {id}");
```

Возвращает число затронутых строк (`2` для категории из двух товаров). **Трекер об этом не знает**: загруженный `robot.Price` остаётся `25`, а в базе `26` — как и у `ExecuteUpdate` ([сохранение данных](../04-saving-data/advanced.ru.md)). Для DDL и служебных команд `ExecuteSql` — штатный способ.

## Идентификаторы нельзя параметризовать

Имя столбца или таблицы, в отличие от значения, параметром не передать. Если оно приходит снаружи — проверяйте по белому списку:

```csharp
string[] allowed = ["Name", "Stock"];
if (!allowed.Contains(column)) throw new ArgumentException("column is not allowed");
context.Products.FromSqlRaw($"SELECT * FROM Products ORDER BY {column}").AsEnumerable().First();
```

Проверенные значения (`Stock`) проходят, `"Price; DROP TABLE Products"` — `ArgumentException`. Сортировку при этом выполняет сырой SQL, поэтому результат берут через `AsEnumerable()`: при составлении (`First()` → `LIMIT`) порядок из подзапроса документацией не гарантируется.

## Хранимые процедуры

`FromSql($"EXEC dbo.GetOrders {id}")` возвращает сущности (SQL Server), но составлять LINQ поверх процедуры нельзя: добавьте `.AsEnumerable()` перед фильтрами. SQLite хранимых процедур не имеет, поэтому в примерах они не запускались.

> ⚠️ Проверить: синтаксис вызова хранимых процедур описан по документации, на SQLite не запускался.

## Лучшие практики

- По умолчанию — LINQ; сырой SQL — осознанное исключение.
- Значения — параметры; идентификаторы — белый список.
- Сырой SQL в одном месте (репозиторий, класс запросов) и с тестом.
- DTO для отчётов вместо «сущности под отчёт».

## Частые ошибки

- ❌ `SqlQuery<int>` без `AS Value` → ✅ столбец должен называться `Value`.
- ❌ Читать объект после `ExecuteSql` без `Reload` → ✅ трекер устарел.
- ❌ Подставлять имя столбца из запроса пользователя → ✅ белый список.

## Связанные материалы

- [Обзор](overview.ru.md), [базовая](basics.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, продвинутая теория](../../../csharp/modules/15-ef-core/advanced.ru.md)
- [SQL](../../../sql/overview.ru.md)

## Источники

- [SQL Queries](https://learn.microsoft.com/en-us/ef/core/querying/sql-queries)
- [Executing SQL: ExecuteSql](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete)
