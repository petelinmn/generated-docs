---
title: "Internals: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 15-internals
part: 3
tags: [ef-core, expression-trees, iqueryable, linq-translation, internals]
versions: "EF Core 11.0, .NET 11 (code verified on EF Core 10.0 and the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Internals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [03 · LINQ queries](../03-querying-with-linq/basics.en.md), [C# · LINQ](../../../csharp/modules/07-linq/overview.en.md) · **Time:** ~2 h

## What this module is about

In [module 03](../03-querying-with-linq/basics.en.md) queries were written in LINQ and executed by the database as SQL. Where does SQL come from when the code holds a C# lambda? The answer is expression trees: EF Core does not call your code but reads it as data. Understanding this mechanism explains why some queries work, others fail with "could not be translated" and others silently pull the whole table. This module explains the mechanism at the minimal level sufficient for everyday work.

The module answers these questions:

1. **What an expression tree is** and how it differs from a delegate.
2. **Why `Func` instead of `Expression` loads the whole table.**
3. **When a query runs** and how to build it in parts.
4. **How to build a predicate at run time.**
5. **What "the query could not be translated" means** and how to fix it.

After the module you can predict what a query turns into and find the typical cause of translation errors. The next step is [interceptors and auditing](../16-interceptors-and-auditing/basics.en.md).

## Preparation

The project from [module 01](../01-orm-and-dbcontext/basics.en.md#preparation) and the shop model are needed: [code/Examples/Shop.cs](code/Examples/Shop.cs) (shown in full in [module 03](../03-querying-with-linq/basics.en.md#preparation)). Put `Shop.cs` and `Ex02_Expressions.cs` next to `Program.cs`; tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). Each example gets a fresh database. The test data has 6 products, four of them with a stock above 5.

## The path of a query

An analogy: a letter to a translator. You write a query in C#, the database needs SQL. The translator (EF Core) cannot run your program instead of the database, so it reads the query as text and translates it. The "text" is an expression tree: a data structure describing what is called and with what. The C# compiler builds it from a lambda if the method takes `Expression<Func<...>>`.

```mermaid
flowchart LR
    L["LINQ query in C#"] --> E["Expression tree<br/>(data)"]
    E --> T["EF Core:<br/>translation and optimization"]
    T --> S["SQL command"]
    S --> DB[("Database")]
    DB --> M["Materialization:<br/>rows → objects"]
```

Each stage can be seen: the tree through `query.Expression`, the SQL through `ToQueryString()`, the commands through the log.

## A lambda is code or data

The same notation `p => p.Stock > 5` can become a delegate (code) or an expression tree (data), depending on the type it is assigned to. The file `Ex02_Expressions.cs`:

```csharp
// Example: why IQueryable takes expression trees, and how to build one by hand.
// Module: entity-framework-core/15-internals (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Expressions
{
    // A lambda is code (Func) or data (Expression<Func>). EF Core needs the data.
    public static (string delegateType, string expressionBody) Lambdas()
    {
        Func<Product, bool> func = p => p.Stock > 5;
        Expression<Func<Product, bool>> expression = p => p.Stock > 5;
        return (func.GetType().Name, expression.Body.ToString());
    }

    // The same filter as Func runs in memory after loading the whole table; as Expression it becomes SQL.
    public static (int rowsLoadedWithFunc, int rowsLoadedWithExpression) WhereTranslation(ShopDatabase db)
    {
        int Loaded(Func<ShopContext, IEnumerable<Product>> query)
        {
            int n = 0;
            using ShopContext c = db.CreateContext();
            // The tracker holds everything that was materialized.
            _ = query(c).ToList();
            n = c.ChangeTracker.Entries().Count();
            return n;
        }

        Func<Product, bool> func = p => p.Stock > 5;
        return (Loaded(c => c.Products.AsEnumerable().Where(func)), Loaded(c => c.Products.Where(p => p.Stock > 5)));
    }

    // Building a predicate at run time: p => p.<property> > value.
    public static IQueryable<Product> FilterBy(IQueryable<Product> source, string property, int value)
    {
        ParameterExpression p = Expression.Parameter(typeof(Product), "p");
        Expression body = Expression.GreaterThan(Expression.Property(p, property), Expression.Constant(value));
        return source.Where(Expression.Lambda<Func<Product, bool>>(body, p));
    }

    // A method EF Core cannot translate is an error at run time, not at compile time.
    public static bool UntranslatableFails(ShopDatabase db)
    {
        using ShopContext c = db.CreateContext();
        try
        {
            _ = c.Products.Where(p => Local(p.Name)).ToList();
            return false;
        }
        catch (InvalidOperationException e)
        {
            return e.Message.Contains("could not be translated");
        }
    }

    static bool Local(string name) => name.Length > 3;
}
```

A part of `Program.cs`:

```csharp
using Examples;

static ShopDatabase Fresh() => new();

Console.WriteLine(Expressions.Lambdas());
```

```text
(Func`2, (p.Stock > 5))
```

`Func<Product, bool>` is a delegate: ready compiled code that can be called but not "read". `Expression<Func<Product, bool>>` is a tree: it has a body (`Body`), printed as `(p.Stock > 5)`: the operation "greater than", on the left access to the property `Stock`, on the right the constant `5`. EF Core walks such a tree and picks a piece of SQL for each node. `DbSet<T>` implements `IQueryable<T>`, and its methods (`Where`, `Select`, `OrderBy`) take exactly `Expression<Func<...>>`: this is how a lambda in a query reaches EF Core as data.

## Func instead of Expression loads the whole table

If a filter turns out to be a delegate, EF Core cannot translate it and filtering happens in memory:

```csharp
using (var db = Fresh()) Console.WriteLine(Expressions.WhereTranslation(db));
```

```text
(6, 4)
```

The method counts the objects that got into the tracker. With a variable of type `Func` (after `AsEnumerable()`) all `6` products were loaded and `Where` ran in C#; with the lambda turned into an `Expression` only `4` were loaded because the condition `Stock > 5` went into SQL. The trap: a variable of type `Func` instead of `Expression` compiles without errors and gives the same result but pulls the whole table, which on a million rows means a million objects. The rule: declare filters that are passed as a separate variable or a method parameter as `Expression<Func<...>>`.

## Building a query in parts

`IQueryable` accumulates calls into one tree, and SQL is sent only on enumeration (`ToList`, `foreach`, `Count`): this is *deferred execution*, familiar from [module 03](../03-querying-with-linq/basics.en.md#deferred-execution). So a query can be assembled by conditions:

```csharp
using var db = Fresh();
int commands = 0;
using var context = db.CreateContext(_ => commands++);

bool onlyInStock = true;
IQueryable<Product> query = context.Products;
if (onlyInStock) query = query.Where(p => p.Stock > 0);
query = query.OrderBy(p => p.Name);                  // still nothing sent
Console.WriteLine($"after build: {commands}");
query.ToList();                                      // one command
Console.WriteLine($"after ToList: {commands}");
Console.WriteLine(query.Expression);
```

```text
after build: 0
after ToList: 1
[Microsoft.EntityFrameworkCore.Query.EntityQueryRootExpression].Where(p => (p.Stock > 0)).OrderBy(p => p.Name)
```

While the query was being assembled, there were no commands (`0`). The last line shows the accumulated tree: the root (`EntityQueryRootExpression`, the set of products), then `Where` and `OrderBy` added in call order. On `ToList()` the whole tree was translated into one command (`1`). An `if` branch at assembly time turns into different trees, not different queries: this is how list filters with optional conditions are built.

## A dynamic predicate

When a property name is known only at run time (sorting and filtering chosen by the user), the tree is built by hand. The method `FilterBy` assembles `p => p.<property> > value`:

```csharp
using var db = Fresh();
using var context = db.CreateContext();

var names = Expressions.FilterBy(context.Products, "Stock", 5).OrderBy(p => p.Id).Select(p => p.Name);
Console.WriteLine(string.Join(", ", names));
Console.WriteLine(Expressions.FilterBy(context.Products, "Stock", 5).ToQueryString());
```

```text
C# in Depth, Robot, Puzzle, Cards
SELECT "p"."Id", "p"."CategoryId", "p"."Name", "p"."Price", "p"."Stock"
FROM "Products" AS "p"
WHERE "p"."Stock" > 5
```

A tree built by hand is translated by EF Core exactly like one built by the compiler: the condition went into `WHERE`. The construction is checked at run time: a nonexistent property name (`"Nope"`) gives `ArgumentException: Instance property 'Nope' is not defined for type 'Examples.Product'`. A property name from user input must be checked against a whitelist: otherwise the user could pick any property, including internal ones.

## A translation error appears at run time

EF Core cannot turn a method of your code into SQL because the tree contains a call the provider knows nothing about. The compiler stays silent: the error shows at run time.

```csharp
using (var db = Fresh()) Console.WriteLine(Expressions.UntranslatableFails(db));
```

```text
True
```

The call `Where(p => Local(p.Name))` (the method `Local` checks the name length) ended with `InvalidOperationException` containing the words `could not be translated`. The full message hints at the way out: `The LINQ expression 'DbSet<Product>().Where(p => H.Local(p.Name))' could not be translated ... Either rewrite the query in a form that can be translated, or switch to client evaluation explicitly by inserting a call to 'AsEnumerable' ...`. There are two fixes:

1. Express the condition through what EF Core can translate: `p.Name.Length > 3`.
2. Switch to memory explicitly with `AsEnumerable()` before the problematic call (all rows up to that point will be loaded, so first filter in the database everything you can).

EF Core deliberately does not "guess" a translation silently: invisible client-side filtering would hide a performance problem.

## When to use

| Situation | What to take |
|---|---|
| A filter is passed to a method as a parameter | `Expression<Func<T, bool>>` |
| Query conditions depend on user input | assembly in parts (`IQueryable` + `if`) |
| The field name is known at run time | build an `Expression` by hand (with a whitelist) |
| The "could not be translated" error | rewrite with translatable members or `AsEnumerable()` |
| You need to know what will be sent to the database | `ToQueryString()`, `query.Expression`, the command log |
| Complex dynamics (filters on many fields) | predicate-building libraries or raw SQL ([module 12](../12-raw-sql/basics.en.md)) |

| Criterion | `Expression<Func<...>>` | `Func<...>` |
|---|---|---|
| What it is | a tree (data) | compiled code |
| Can be translated to SQL | yes | no |
| Where the condition runs | in the database | in memory, after loading |
| Speed on a big table | high | low (loads everything) |
| Allowed calls | only those the provider translates | any C# code |

Expression trees are used not only in EF Core: the same mechanism is used by ORMs (NHibernate, LINQ to SQL), LINQ providers for other sources and mapping libraries. In Python a similar role for queries is played by expression builders (SQLAlchemy), in Java by the Criteria API. The basics of LINQ are described in the [C#](../../../csharp/modules/07-linq/overview.en.md) track.

## Try it yourself

<details>
<summary>1. What does <code>WhereTranslation</code> return if the test data has no products with a stock above 5?</summary>

`(N, 0)`, where `N` is the number of products in the table: the `Func` version still loads all products (`N`), and the `Expression` version filters in the database and loads none.

</details>

<details>
<summary>2. Is the query run in the first line <code>var q = context.Products.Where(p =&gt; p.Stock &gt; 0);</code>?</summary>

No: `Where` only adds a condition to the tree, and until enumeration (`ToList`, `foreach`, `Count`) there are no commands: `after build: 0`.

</details>

<details>
<summary>3. How to fix a translation error if a method of your code is needed in the filter?</summary>

Either express the logic with translatable members (`p.Name.Length > 3`) or first filter in the database everything you can and switch to the client part through `AsEnumerable()`, knowing that the remaining rows will be loaded.

</details>

## Common beginner mistakes

- ❌ Declare a filter as `Func<T, bool>` and pass it to `Where` of an `IQueryable` source → ✅ `Expression<Func<T, bool>>`.
- ❌ Call your own methods inside a query → ✅ translatable members, or a filter after `AsEnumerable()`.
- ❌ Put `AsEnumerable()` at the start of a chain → ✅ after all the translatable filters.
- ❌ Build a predicate by a property name from input without checking → ✅ a whitelist of names.
- ❌ Expect the query to run on assignment → ✅ it runs on enumeration.
- ❌ Treat a translation error as an EF Core bug → ✅ it is a signal: the provider does not know such a call.

## Summary

- An EF Core query is an expression tree that EF Core reads and translates to SQL; it does not call your lambda.
- `Func` instead of `Expression` compiles but runs the filter in memory and loads the whole table.
- `IQueryable` accumulates calls into one tree and runs on enumeration; a query is convenient to assemble in parts.
- A tree can be built by hand (dynamic predicates), and property names are checked.
- Untranslatable calls give `InvalidOperationException` ("could not be translated") at run time.

**Next:** the context sees every query and every save. How to intervene in this process (keep an audit, change commands) is in [interceptors and auditing](../16-interceptors-and-auditing/basics.en.md).

## Related materials

- [Module overview](overview.en.md)
- Next level: [advanced](advanced.en.md): the model, metadata, internal services
- Before: [14 · Testing](../14-testing/basics.en.md)
- Next module: [16 · Interceptors and auditing](../16-interceptors-and-auditing/basics.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [C# · LINQ](../../../csharp/modules/07-linq/overview.en.md)

## Sources

- [How Queries Work](https://learn.microsoft.com/en-us/ef/core/querying/how-query-works)
- [Expression trees](https://learn.microsoft.com/en-us/dotnet/csharp/advanced-topics/expression-trees/)
