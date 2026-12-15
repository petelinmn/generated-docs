---
title: "Внутреннее устройство: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 15-internals
part: 3
tags: [ef-core, internals, expression-trees, iqueryable, model, detect-changes, snapshot, query-pipeline]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Внутреннее устройство: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [LINQ в C#](../../../csharp/modules/07-linq/overview.ru.md) и [запросы LINQ](../03-querying-with-linq/basics.ru.md). Код: [Ex02_Expressions.cs](code/Examples/Ex02_Expressions.cs).

## Лямбда — это код или данные

Одна и та же лямбда может стать делегатом (кодом) или деревом выражения (данными), в зависимости от типа:

```csharp
Func<Product, bool> func = p => p.Stock > 5;                 // code: can be called
Expression<Func<Product, bool>> expression = p => p.Stock > 5;  // data: can be read
expression.Body.ToString();   // "(p.Stock > 5)"
```

`DbSet<T>` реализует `IQueryable<T>`, и его методы (`Where`, `Select`) принимают `Expression<Func<...>>`. EF Core читает дерево, а не вызывает код — поэтому может перевести его в SQL.

## Func вместо Expression грузит всю таблицу

Если фильтр оказался делегатом, EF Core не может его перевести и фильтрация идёт в памяти. Проверено числом материализованных сущностей в трекере:

```csharp
Func<Product, bool> func = p => p.Stock > 5;
context.Products.AsEnumerable().Where(func).ToList();     // 6 entities loaded, 4 returned
context.Products.Where(p => p.Stock > 5).ToList();         // 4 entities loaded
```

Результат: `(6, 4)`. Подвох: переменная типа `Func` вместо `Expression` компилируется без ошибок и даёт тот же результат — но тянет всю таблицу.

## Построение запроса по частям

`IQueryable` накапливает вызовы в одно дерево, SQL уходит только при перечислении (`ToList`, `foreach`, `Count`). Поэтому запрос можно собирать в цикле:

```csharp
IQueryable<Product> query = context.Products;
if (onlyInStock) query = query.Where(p => p.Stock > 0);
query = query.OrderBy(p => p.Name);       // still nothing sent
query.ToList();                           // one command
```

## Динамический предикат

Когда имя свойства известно только во время выполнения, дерево строят вручную:

```csharp
ParameterExpression p = Expression.Parameter(typeof(Product), "p");
Expression body = Expression.GreaterThan(Expression.Property(p, property), Expression.Constant(value));
source.Where(Expression.Lambda<Func<Product, bool>>(body, p));
```

Для `Stock > 5` вернулись `["C# in Depth", "Robot", "Puzzle", "Cards"]` (проверено). Имя свойства из пользовательского ввода сверяйте с белым списком.

## Ошибка трансляции — во время выполнения

Метод вашего кода в запросе EF Core превратить в SQL не может:

```csharp
context.Products.Where(p => Local(p.Name)).ToList();   // static bool Local(string name) => name.Length > 3;
// InvalidOperationException: The LINQ expression '...' could not be translated.
```

Проверено: исключение со словами `could not be translated`. Исправление — выразить условие через трансляемые члены (`p.Name.Length > 3`) либо явно перейти в память через `AsEnumerable()`.

## Связанные материалы

- [Продвинутый уровень](advanced.ru.md): модель и сервисы.
- [Производительность](../13-performance/basics.ru.md): кэш запросов, `ToQueryString`.
- [LINQ в C#](../../../csharp/modules/07-linq/overview.ru.md).

## Источники

См. список ниже.

## Связанные материалы

- [Обзор](overview.ru.md), [продвинутая](advanced.ru.md), [экспертная](expert.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [LINQ в C#](../../../csharp/modules/07-linq/overview.ru.md)

## Источники

- [How Queries Work](https://learn.microsoft.com/en-us/ef/core/querying/how-query-works)
- [Expression trees](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/expression-trees/)
