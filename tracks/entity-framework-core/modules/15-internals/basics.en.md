---
title: "Internals: basics"
lang: en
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

# Internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [LINQ in C#](../../../csharp/modules/07-linq/overview.en.md) and [LINQ queries](../03-querying-with-linq/basics.en.md). Code: [Ex02_Expressions.cs](code/Examples/Ex02_Expressions.cs).

## A lambda is code or data

The same lambda can become a delegate (code) or an expression tree (data), depending on the type:

```csharp
Func<Product, bool> func = p => p.Stock > 5;                 // code: can be called
Expression<Func<Product, bool>> expression = p => p.Stock > 5;  // data: can be read
expression.Body.ToString();   // "(p.Stock > 5)"
```

`DbSet<T>` implements `IQueryable<T>`, and its methods (`Where`, `Select`) take `Expression<Func<...>>`. EF Core reads the tree rather than calling code — that is why it can turn it into SQL.

## Func instead of Expression loads the whole table

If the filter turned out to be a delegate, EF Core cannot translate it and filtering happens in memory. Checked by the number of materialized entities in the tracker:

```csharp
Func<Product, bool> func = p => p.Stock > 5;
context.Products.AsEnumerable().Where(func).ToList();     // 6 entities loaded, 4 returned
context.Products.Where(p => p.Stock > 5).ToList();         // 4 entities loaded
```

The result: `(6, 4)`. The catch: a variable of type `Func` instead of `Expression` compiles without errors and gives the same result — but pulls the whole table.

## Building a query in parts

`IQueryable` accumulates calls into one tree, and SQL goes out only on enumeration (`ToList`, `foreach`, `Count`). So a query can be assembled step by step:

```csharp
IQueryable<Product> query = context.Products;
if (onlyInStock) query = query.Where(p => p.Stock > 0);
query = query.OrderBy(p => p.Name);       // still nothing sent
query.ToList();                           // one command
```

## A dynamic predicate

When a property name is known only at run time, build the tree by hand:

```csharp
ParameterExpression p = Expression.Parameter(typeof(Product), "p");
Expression body = Expression.GreaterThan(Expression.Property(p, property), Expression.Constant(value));
source.Where(Expression.Lambda<Func<Product, bool>>(body, p));
```

For `Stock > 5` it returned `["C# in Depth", "Robot", "Puzzle", "Cards"]` (checked). Check a property name from user input against a whitelist.

## A translation error happens at run time

EF Core cannot turn a method of your code in a query into SQL:

```csharp
context.Products.Where(p => Local(p.Name)).ToList();   // static bool Local(string name) => name.Length > 3;
// InvalidOperationException: The LINQ expression '...' could not be translated.
```

Checked: an exception with the words `could not be translated`. The fix is to express the condition with translatable members (`p.Name.Length > 3`) or to move to memory explicitly with `AsEnumerable()`.

## Related materials

- [Advanced level](advanced.en.md): the model and services.
- [Performance](../13-performance/basics.en.md): the query cache, `ToQueryString`.
- [LINQ in C#](../../../csharp/modules/07-linq/overview.en.md).

## Sources

See the list below.

## Related materials

- [Overview](overview.en.md), [advanced](advanced.en.md), [expert](expert.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [LINQ in C#](../../../csharp/modules/07-linq/overview.en.md)

## Sources

- [How Queries Work](https://learn.microsoft.com/en-us/ef/core/querying/how-query-works)
- [Expression trees](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/expression-trees/)
