---
title: "LINQ queries: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 03-querying-with-linq
part: 1
tags: [ef-core, linq, querying, iqueryable, deferred-execution, projection]
versions: "EF Core 11.0, .NET 11 (code verified on EF Core 10.0 and the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# LINQ queries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Modeling basics](../02-modeling-basics/basics.en.md), [C# · LINQ](../../../csharp/modules/07-linq/overview.en.md) · **Time:** ~2 h

## What this module is about

In [module 01](../01-orm-and-dbcontext/basics.en.md) data was written and read as a whole, and [module 02](../02-modeling-basics/basics.en.md) described what classes turn into. Real programs do not read everything: they select products cheaper than 25, a customer's orders, category names. This is done by **LINQ** queries (Language Integrated Query, queries built into C#): the methods `Where`, `Select`, `OrderBy` and others. EF Core translates them into SQL.

The module answers these questions:

1. **How to select, filter and sort data** with a LINQ query.
2. **What a projection is** and why it speeds up reading.
3. **Which operators run the query** and how they differ.
4. **When a query runs** (deferred execution) and why the result depends on it.

After the module you can write typical read queries and understand what runs in the database, when the query is sent and how much data comes back. The next step is [saving data](../04-saving-data/basics.en.md).

## Preparation

The project from [module 01](../01-orm-and-dbcontext/basics.en.md#preparation) is needed. All examples in the module use a small shop model: categories, products, customers, orders. The file `Shop.cs` contains the entities, the context and the `ShopDatabase` class, which creates an in-memory SQLite database and fills it with six products, three customers and five orders; it is shared by all examples:

```csharp
// Shared model for the examples: a small shop (categories, products, customers, orders) in in-memory SQLite.
// Module: entity-framework-core/03-querying-with-linq
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Category
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public List<Product> Products { get; set; } = [];
}

public class Product
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public int CategoryId { get; set; }

    public Category? Category { get; set; }
}

public class Customer
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? City { get; set; }

    public List<Order> Orders { get; set; } = [];
}

public enum OrderStatus
{
    New = 0,
    Paid = 1,
    Shipped = 2,
}

public class Order
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public DateTime PlacedAt { get; set; }

    public OrderStatus Status { get; set; }

    public List<OrderLine> Lines { get; set; } = [];
}

public class OrderLine
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}

public class ShopContext(DbContextOptions<ShopContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
}

// One open connection keeps the in-memory database alive; every test creates its own.
public sealed class ShopDatabase : IDisposable
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");

    public ShopDatabase()
    {
        _connection.Open();
        using ShopContext context = CreateContext();
        context.Database.EnsureCreated();
        Seed(context);
    }

    public ShopContext CreateContext(Action<string>? log = null)
    {
        DbContextOptionsBuilder<ShopContext> builder = new DbContextOptionsBuilder<ShopContext>().UseSqlite(_connection);
        if (log is not null)
        {
            builder.LogTo(log, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted]);
        }

        return new ShopContext(builder.Options);
    }

    static void Seed(ShopContext context)
    {
        var books = new Category { Name = "Books" };
        var toys = new Category { Name = "Toys" };
        var games = new Category { Name = "Games" };
        context.Categories.AddRange(books, toys, games);

        Product[] products =
        [
            new() { Name = "C# in Depth", Price = 45m, Stock = 10, Category = books },
            new() { Name = "EF Core in Action", Price = 50m, Stock = 0, Category = books },
            new() { Name = "Robot", Price = 25m, Stock = 7, Category = toys },
            new() { Name = "Puzzle", Price = 12m, Stock = 30, Category = toys },
            new() { Name = "Chess", Price = 30m, Stock = 5, Category = games },
            new() { Name = "Cards", Price = 5m, Stock = 100, Category = games },
        ];
        context.Products.AddRange(products);

        var ada = new Customer { Name = "Ada", City = "London" };
        var linus = new Customer { Name = "Linus", City = "Helsinki" };
        var grace = new Customer { Name = "Grace" };
        context.Customers.AddRange(ada, linus, grace);

        Order O(Customer c, int day, OrderStatus s, params (Product p, int q)[] lines) => new()
        {
            Customer = c,
            PlacedAt = new DateTime(2026, 1, day, 0, 0, 0, DateTimeKind.Utc),
            Status = s,
            Lines = lines.Select(l => new OrderLine { Product = l.p, Quantity = l.q, UnitPrice = l.p.Price }).ToList(),
        };

        context.Orders.AddRange(
            O(ada, 1, OrderStatus.Shipped, (products[0], 1), (products[3], 2)),
            O(ada, 5, OrderStatus.Paid, (products[2], 1)),
            O(linus, 3, OrderStatus.New, (products[4], 1), (products[5], 4)),
            O(linus, 9, OrderStatus.Shipped, (products[1], 1)),
            O(grace, 7, OrderStatus.Paid, (products[0], 2)));
        context.SaveChanges();
    }

    public void Dispose() => _connection.Dispose();
}
```

Put the files `Shop.cs`, `Ex02_Queries.cs` and `Ex03_Deferred.cs` next to `Program.cs`; ready-made versions are in [code/Examples/](code/Examples/), tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts and starts with the shared setup.

## A query is a description

An analogy: an order in a restaurant. The waiter writes the order on a slip and only then takes it to the kitchen; the dishes appear when the order is carried out. In LINQ the methods `Where` and `Select` write the order, and enumerating the result (`ToList()`, `foreach`, `Count()`) carries it out. That is why the type of such an expression is `IQueryable<T>`, not a list: it is a description of a query that the provider translates into SQL.

```mermaid
flowchart LR
    A["context.Products<br/>.Where(...).OrderBy(...)"] --> B["IQueryable:<br/>expression tree"]
    B -- "ToList(), Count(), foreach" --> C["Translation to SQL"]
    C --> D[("Database")]
    D --> E["Result: objects<br/>or values"]
```

## Query operators

The file `Ex02_Queries.cs` has the main queries and methods that show their SQL:

```csharp
// Example: the basic query operators and projections, with the SQL they produce.
// Module: entity-framework-core/03-querying-with-linq (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public record ProductCard(string Name, decimal Price, string Category);

public static class Queries
{
    // Filtering and ordering happen in the database; only the names come back.
    public static List<string> CheapInStock(ShopContext context, decimal maxPrice) =>
        context.Products
            .Where(p => p.Price <= maxPrice && p.Stock > 0)
            .OrderBy(p => p.Price)
            .Select(p => p.Name)
            .ToList();

    public static string CheapInStockSql(ShopContext context, decimal maxPrice) =>
        context.Products
            .Where(p => p.Price <= maxPrice && p.Stock > 0)
            .OrderBy(p => p.Price)
            .Select(p => p.Name)
            .ToQueryString();

    // A projection to a DTO: EF Core joins Categories itself and selects only the needed columns.
    public static List<ProductCard> Cards(ShopContext context) =>
        context.Products
            .OrderBy(p => p.Name)
            .Select(p => new ProductCard(p.Name, p.Price, p.Category!.Name))
            .ToList();

    public static string CardsSql(ShopContext context) =>
        context.Products
            .OrderBy(p => p.Name)
            .Select(p => new ProductCard(p.Name, p.Price, p.Category!.Name))
            .ToQueryString();

    // First / Single / Any / Count — the terminal operators that run the query.
    public static (string first, string single, bool any, int count) Terminals(ShopContext context) =>
    (
        context.Products.OrderBy(p => p.Price).First().Name,
        context.Products.Single(p => p.Name == "Chess").Name,
        context.Products.Any(p => p.Stock == 0),
        context.Products.Count(p => p.Price > 20)
    );

    // SingleOrDefault returns null for no row and throws for more than one.
    public static (string? none, string exception) SingleOrDefaultBehaviour(ShopContext context)
    {
        string? none = context.Products.SingleOrDefault(p => p.Name == "Nope")?.Name;
        try
        {
            _ = context.Products.SingleOrDefault(p => p.Price > 0);
            return (none, "no exception");
        }
        catch (InvalidOperationException)
        {
            return (none, nameof(InvalidOperationException));
        }
    }
}
```

`Where` sets the condition (`WHERE`), `OrderBy` and `ThenBy` the sorting (`ORDER BY`), `Select` which columns to return. A condition written in C# turns into SQL, and the value `maxPrice` goes as the **parameter** `@maxPrice`, not as part of the text. The beginning of `Program.cs`:

```csharp
using Examples;

using var db = new ShopDatabase();
using ShopContext context = db.CreateContext();

// 1. Where, OrderBy, Select.
Console.WriteLine("cheap in stock: " + string.Join(", ", Queries.CheapInStock(context, 25m)));
Console.WriteLine(Queries.CheapInStockSql(context, 25m));
```

```text
cheap in stock: Cards, Puzzle, Robot
.param set @maxPrice '25.0'

SELECT "p"."Name"
FROM "Products" AS "p"
WHERE ef_compare("p"."Price", @maxPrice) <= 0 AND "p"."Stock" > 0
ORDER BY "p"."Price" COLLATE EF_DECIMAL
```

Walk-through. Of the six products, three satisfy "price at most 25 and in stock", sorted by price: `Cards` (5), `Puzzle` (12), `Robot` (25). Only the `Name` column remained in the SQL because `Select` asked for names only. The function `ef_compare` and the `EF_DECIMAL` sort are a feature of the SQLite provider for `decimal` (SQLite has no such type); in SQL Server and PostgreSQL the comparison is written as a plain `<=`.

## Projections

A **projection** is a `Select` that returns not whole entities but the needed data: one field, a tuple or an object made for display (a DTO, data transfer object). If the category name of a product is needed, EF Core adds the `JOIN` over the navigation itself. The continuation of `Program.cs`:

```csharp
// 2. A projection to a DTO.
Console.WriteLine(Queries.CardsSql(context));
foreach (ProductCard card in Queries.Cards(context).Take(2)) Console.WriteLine(card);
```

```text
SELECT "p"."Name", "p"."Price", "c"."Name"
FROM "Products" AS "p"
INNER JOIN "Categories" AS "c" ON "p"."CategoryId" = "c"."Id"
ORDER BY "p"."Name"
ProductCard { Name = C# in Depth, Price = 45.0, Category = Books }
ProductCard { Name = Cards, Price = 5.0, Category = Games }
```

Walk-through. The query selects three columns instead of all and adds the `INNER JOIN` with the categories table itself; whole `Product` objects are not created. A projection reads less data, does not create **tracked** objects (the context does not remember them for saving, [module 08](../08-change-tracking/basics.en.md)) and is therefore faster: this is the main way to speed up reading. If the data is only needed for display, take a projection, not an entity.

## Operators that run the query

Some operators do not just extend the description but run the query and return a result:

| Operator | Result | When there are no rows / several |
|---|---|---|
| `ToList()` | a list | an empty list |
| `First()` / `FirstOrDefault()` | the first row | exception / `null` |
| `Single()` / `SingleOrDefault()` | the only row | exception / `null`; more than one: exception |
| `Any()` | `true`/`false` | |
| `Count()` | a number | |

The continuation of `Program.cs`:

```csharp
// 3. Operators that run the query.
var (first, single, any, count) = Queries.Terminals(context);
Console.WriteLine($"First by price: {first}, Single by name: {single}, Any(Stock == 0): {any}, Count(Price > 20): {count}");
var (none, exception) = Queries.SingleOrDefaultBehaviour(context);
Console.WriteLine($"SingleOrDefault for a missing name: {none ?? "null"}; for six rows: {exception}");
```

```text
First by price: Cards, Single by name: Chess, Any(Stock == 0): True, Count(Price > 20): 4
SingleOrDefault for a missing name: null; for six rows: InvalidOperationException
```

Walk-through. `First` after sorting by price returned the cheapest product; `Single` found the only `Chess`; `Any` answered that there is a product out of stock, and `Count` that four have a price above 20. `SingleOrDefault` returned `null` for a name that does not exist, but for a condition that all six rows match it threw `InvalidOperationException`: "single" means "exactly one". `Any` and `Count` run **in the database** (`EXISTS`, `COUNT`) and do not load rows. The choice of operator expresses intent: `First` is "any matching one, preferably the first in order", `Single` is "exactly one must match, otherwise the data is wrong".

## Deferred execution

A query runs when it is enumerated, not where it is described. The file `Ex03_Deferred.cs` counts the SQL commands sent, using the log from [module 01](../01-orm-and-dbcontext/basics.en.md#what-sql-goes-to-the-database):

```csharp
// Example: deferred execution — a query is only a description until it is enumerated.
// Module: entity-framework-core/03-querying-with-linq (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Deferred
{
    // Counts the SQL commands sent while a block runs.
    public static int CountCommands(ShopDatabase db, Action<ShopContext> work)
    {
        int count = 0;
        using ShopContext context = db.CreateContext(_ => count++);
        work(context);
        return count;
    }

    // Building the query sends nothing; enumerating it twice sends two commands.
    public static (int build, int onceEnumerated, int twiceEnumerated) Counts(ShopDatabase db)
    {
        int build = CountCommands(db, c => { IQueryable<Product> q = c.Products.Where(p => p.Price > 10); });
        int once = CountCommands(db, c => { _ = c.Products.Where(p => p.Price > 10).ToList(); });
        int twice = CountCommands(db, c =>
        {
            IQueryable<Product> q = c.Products.Where(p => p.Price > 10);
            _ = q.ToList();
            _ = q.Count();
        });
        return (build, once, twice);
    }

    // The query captures the variable, not its value: changing it before enumeration changes the result.
    public static (int first, int second) ClosureCapturesVariable(ShopContext context)
    {
        decimal limit = 10m;
        IQueryable<Product> query = context.Products.Where(p => p.Price > limit);
        int first = query.Count();
        limit = 40m;
        int second = query.Count();
        return (first, second);
    }

    // Filtering in memory after ToList() loads every row first.
    public static (int rowsLoaded, int result) FilterAfterToList(ShopContext context)
    {
        List<Product> all = context.Products.ToList();
        int result = all.Count(p => p.Price > 20);
        return (all.Count, result);
    }
}
```

The end of `Program.cs`:

```csharp
// 4. Deferred execution.
var (build, once, twice) = Deferred.Counts(db);
Console.WriteLine($"commands: build {build}, enumerate once {once}, enumerate twice {twice}");
var (firstCount, secondCount) = Deferred.ClosureCapturesVariable(context);
Console.WriteLine($"count before and after changing the variable: {firstCount}, {secondCount}");

// 5. Filtering after ToList.
var (loaded, result) = Deferred.FilterAfterToList(context);
Console.WriteLine($"filter after ToList: loaded {loaded} rows to keep {result}");
```

```text
commands: build 0, enumerate once 1, enumerate twice 2
count before and after changing the variable: 5, 2
filter after ToList: loaded 6 rows to keep 4
```

Walk-through. Building the query sent no commands (0). One `ToList()` sent one, and calling `ToList()` and then `Count()` on the same `IQueryable` sent two: **the result is not cached**, each enumeration goes to the database again; if the data is needed again, keep it in a list. The second line shows that a query captures the **variable**, not its value: `limit` was changed between two `Count()` calls, and the answer changed (5 products above 10 before, 2 above 40 after). The last line is a typical mistake: after `ToList()` the `Where` filter runs in memory, and to keep four needed rows all six were loaded from the database; on a real table of millions of rows this becomes a problem. Filter **before** `ToList()`.

## When to use

| Situation | What to take |
|---|---|
| Data is only needed for display (a list, a card, a report) | a `Select` projection into a DTO |
| Found objects must be changed and saved | load the entity, then [`SaveChanges`](../04-saving-data/basics.en.md) |
| Exactly one row is needed (by key or a unique field) | `Single` / `SingleOrDefault`, for a key `Find` |
| Any matching row is needed, preferably the first in order | `OrderBy` + `First` / `FirstOrDefault` |
| Check whether something exists | `Any`, not `Count() > 0` and not loading a list |
| Count | `Count`, `Sum`, `Average` in the database |
| The query is too complex for LINQ or needs a special database function | raw SQL ([module 12](../12-raw-sql/basics.en.md)) |

| Criterion | Query in the database (`IQueryable`) | Filter in memory (`IEnumerable` after `ToList`) |
|---|---|---|
| Where it runs | in the database | in the application |
| How much data is transferred | only what is needed | the whole selection before the filter |
| Uses indexes | yes | no |
| Allowed expressions | only those translatable to SQL | any C# code |
| Reuse | the query runs again each time | the data is already in memory |

What exactly EF Core can translate and what not, how `Contains`, grouping and paging work are in the [advanced theory](advanced.en.md). Related data (a product together with its orders) is read with the methods from [module 07](../07-loading-related-data/basics.en.md). LINQ itself in memory is [C# · LINQ](../../../csharp/modules/07-linq/overview.en.md), and the SQL language it turns into is the [SQL](../../../sql/overview.en.md) track.

## Try it yourself

<details>
<summary>1. What changes in the SQL of <code>CheapInStockSql</code> if <code>OrderBy</code> is removed?</summary>

The `ORDER BY` line disappears and the order of rows becomes undefined: the database returns them in any convenient order, in SQLite usually by key. The result of `First()` without sorting is therefore arbitrary; set a sort before `First` and before paging, always.

</details>

<details>
<summary>2. How many commands does <code>q.ToList(); q.ToList();</code> send, where <code>q = context.Products.Where(...)</code>?</summary>

Two. An `IQueryable` does not store the result, each enumeration sends a command again. If the data is needed twice, keep the list in a variable and use it.

</details>

<details>
<summary>3. What does <code>Count(p => p.Price &gt; limit)</code> return the second time if <code>limit</code> is changed between the calls?</summary>

A different result: the lambda captures the variable `limit`, not its value at the moment the query is created, and reads the current one on each execution. In the example `limit` was changed from 10 to 40 and the number of products fell from 5 to 2. To fix the value, copy it into a separate variable before building the query.

</details>

## Common beginner mistakes

- ❌ Calling `ToList()` and only then `Where` → ✅ filter before `ToList()`: otherwise the whole table is loaded into memory (in the example 6 rows were loaded to keep 4).
- ❌ Enumerating one `IQueryable` several times, believing the result is cached → ✅ each time is a new command: keep the result in a list.
- ❌ `First()` without `OrderBy` → ✅ without sorting the "first" row is undefined.
- ❌ `Single()` where several rows are allowed → ✅ use `First`.
- ❌ Loading whole entities just for display → ✅ take a projection.
- ❌ `Count() > 0` to check existence → ✅ `Any()`.

## Summary

- A LINQ query in EF Core is a description (`IQueryable`) that is translated into SQL and runs when enumerated.
- `Where`, `OrderBy`, `Select` become `WHERE`, `ORDER BY` and a column list; values go as parameters.
- A projection reads less data and creates no tracked objects, so it suits "for display" reading.
- The operators `ToList`, `First`, `Single`, `Any`, `Count` run the query; `Any` and `Count` execute in the database.
- The result is not cached, variables in a query are read at execution, and filtering must happen before `ToList()`.

**Next:** reading is covered, and now writing is needed. [Saving data](../04-saving-data/basics.en.md) covers `Add`, `Update`, `Remove`, `SaveChanges` and bulk operations.

## Related materials

- [Module overview](overview.en.md)
- Next level: [advanced theory](advanced.en.md): what translates, `Contains`, composed queries, paging, grouping
- Before: [02 · Modeling basics](../02-modeling-basics/basics.en.md)
- Next module: [04 · Saving data](../04-saving-data/basics.en.md)
- [C# · LINQ](../../../csharp/modules/07-linq/overview.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [SQL: SELECT](../../../sql/overview.en.md)

## Sources

- [Querying Data](https://learn.microsoft.com/en-us/ef/core/querying/)
- [How Queries Work](https://learn.microsoft.com/en-us/ef/core/querying/how-query-works)
- [Client vs. Server Evaluation](https://learn.microsoft.com/en-us/ef/core/querying/client-eval)
