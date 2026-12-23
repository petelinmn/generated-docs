---
title: "Loading related data: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 07-loading-related-data
part: 2
tags: [ef-core, include, lazy-loading, explicit-loading, split-query, n-plus-one]
versions: "EF Core 11.0, .NET 11 (code verified on EF Core 10.0 and the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Loading related data: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [05 · Relationships](../05-relationships/basics.en.md), [03 · LINQ queries](../03-querying-with-linq/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 05](../05-relationships/basics.en.md) a customer got the navigation `Orders` and an order got `Customer`. But when a customer is loaded by a query from [module 03](../03-querying-with-linq/basics.en.md), its `Orders` collection is empty: EF Core does not fetch related rows until asked. This module explains how to ask and when.

The module answers these questions:

1. **Why a navigation is empty** and how to fix it with one query (`Include`).
2. **How eager loading differs from explicit and lazy loading** and which to choose.
3. **How to load only part of the related rows** (filtered `Include`).
4. **What the N+1 problem and the "cartesian explosion" are** and how to avoid them.

After the module you can load the graph "customer — orders — lines" in exactly the volume needed and predict the number of SQL commands. The next step is [change tracking](../08-change-tracking/basics.en.md).

## Preparation

The project from [module 01](../01-orm-and-dbcontext/basics.en.md#preparation) is needed, with the packages `Microsoft.EntityFrameworkCore.Sqlite` and (for lazy loading) `Microsoft.EntityFrameworkCore.Proxies`. The shop model (customers, orders, lines, products, categories and the `ShopDatabase` class that creates an in-memory database with test data) is shown in full in [module 03](../03-querying-with-linq/basics.en.md#preparation): the file `Shop.cs` is [code/Examples/Shop.cs](code/Examples/Shop.cs). Put `Shop.cs` and the four example files of this module next to `Program.cs`; tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder).

In the test data Ada has two orders, Linus two and Grace one; 5 orders in total. Each example gets a fresh database (`new ShopDatabase()`).

## Navigations do not load themselves

An analogy: a library catalog card. The card names the author, but reading the author's other books means walking to the shelf. A `Customer` object is such a card: it has the property `Orders`, but the orders themselves live in another table, and EF Core does not go for them unasked. Hidden queries are dangerous: an innocent property access would turn into a database call.

```csharp
using var context = db.CreateContext();
var ada = context.Customers.Single(c => c.Name == "Ada");
Console.WriteLine($"without Include: {ada.Orders.Count}");
```

```text
without Include: 0
```

Ada has two orders in the database, but the collection is empty: the query loaded only the row of the `Customers` table. This is not a bug but the default behaviour. There are three ways to ask for related data.

```mermaid
flowchart LR
    Q["Customer query"] --> E["Eager loading<br/>Include: together with the query"]
    Q --> X["Explicit loading<br/>Load(): later, on the code's decision"]
    Q --> L["Lazy loading<br/>proxies: on first access"]
```

| Way | How | When |
|---|---|---|
| Eager | `Include` in the query | almost always: the needed data is known in advance |
| Explicit | `Entry(e).Collection(...).Load()` | the decision is made later, after inspecting what was loaded |
| Lazy | proxies and `virtual`, loaded on access | with care: N+1 comes easily, see [advanced](advanced.en.md) |

## Include and ThenInclude

`Include` adds a related entity to the query. The file `Ex02_Include.cs` holds all examples of this section:

```csharp
// Example: Include, ThenInclude and how many commands each form sends.
// Module: entity-framework-core/07-loading-related-data (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class IncludeExamples
{
    // Counts the commands sent while the action runs.
    public static int CountCommands(ShopDatabase db, Action<ShopContext> action)
    {
        int count = 0;
        using ShopContext context = db.CreateContext(_ => count++);
        action(context);
        return count;
    }

    // One Include: one command with a join.
    public static (int orders, int commands) IncludeOrders(ShopDatabase db)
    {
        int orders = 0;
        int commands = CountCommands(db, c => orders = c.Customers.Include(x => x.Orders).Single(x => x.Name == "Ada").Orders.Count);
        return (orders, commands);
    }

    // ThenInclude goes one level deeper; still one command.
    public static (int lines, int commands) ThenIncludeLines(ShopDatabase db)
    {
        int lines = 0;
        int commands = CountCommands(db, c => lines = c.Customers
            .Include(x => x.Orders).ThenInclude(o => o.Lines)
            .Single(x => x.Name == "Ada").Orders.Sum(o => o.Lines.Count));
        return (lines, commands);
    }

    // A required reference is joined with INNER JOIN, so the products come with their category.
    public static string[] ProductsWithCategory(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        return context.Products.Include(p => p.Category).OrderBy(p => p.Id).Select(p => p.Category!.Name).Distinct().ToArray();
    }

    // Include after a projection is ignored: the shape is already decided by Select.
    public static bool IncludeIgnoredAfterSelect(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        var names = context.Customers.Include(c => c.Orders).Select(c => c.Name).ToList();
        return names.Count == 3;
    }

    // Fix-up joins what was loaded by separate queries on the same context.
    public static int FixupAcrossQueries(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Customer ada = context.Customers.Single(c => c.Name == "Ada");
        _ = context.Orders.Where(o => o.CustomerId == ada.Id).ToList();
        return ada.Orders.Count;
    }
}
```

The method `CountCommands` opens a context with a log and counts the commands sent: this shows not only the result but also the cost of the query. A part of `Program.cs`:

```csharp
using Examples;

static ShopDatabase Fresh() => new();

using (var db = Fresh())
{
    Console.WriteLine(IncludeExamples.IncludeOrders(db));
    Console.WriteLine(IncludeExamples.ThenIncludeLines(db));
    Console.WriteLine(string.Join(", ", IncludeExamples.ProductsWithCategory(db)));
    Console.WriteLine(IncludeExamples.IncludeIgnoredAfterSelect(db));
    Console.WriteLine(IncludeExamples.FixupAcrossQueries(db));
}
```

```text
(2, 1)
(3, 1)
Books, Toys, Games
True
2
```

Walk-through:

- `(2, 1)`: two orders of Ada are loaded and there is one command. The SQL of this query (available through `ToQueryString()`, see [module 03](../03-querying-with-linq/basics.en.md)):

```text
SELECT "c"."Id", "c"."City", "c"."Name", "o"."Id", "o"."CustomerId", "o"."PlacedAt", "o"."Status"
FROM "Customers" AS "c"
LEFT JOIN "Orders" AS "o" ON "c"."Id" = "o"."CustomerId"
WHERE "c"."Name" = 'Ada'
ORDER BY "c"."Id"
```

  `LEFT JOIN` is needed so that a customer without orders is still in the result. When the relationship is required (a product always has a category), EF Core uses `INNER JOIN`: this is how the query `context.Products.Include(p => p.Category)` works.
- `ThenInclude` goes one level deeper: `Customers → Orders → Lines`. The result `(3, 1)`: Ada's two orders hold three lines, and still one command.
- `Books, Toys, Games` are the categories that came together with the products.
- `IncludeIgnoredAfterSelect` returned `True`: `Include` before `Select` does not break the query, but it does not affect the result either. The projection decides which columns are needed, so the `Include` before it is ignored.
- `FixupAcrossQueries` returned `2`: the customer and the orders were loaded by two independent queries, yet the collection `ada.Orders` is filled. The context watches the loaded objects and links them by keys itself (this is *fix-up*, described in [module 05](../05-relationships/basics.en.md)). So the empty collection in the first example lasts only until the orders get into the context some other way.

Rules of `Include`:

- It works on the entities the query returns; after `Select` with a projection it is meaningless.
- Several `Include` calls per query are allowed: each adds its own branch of the graph.
- Each `Include` adds a `JOIN`, so load only what is really used.

## Filtered Include

Sometimes only part of the related rows is needed: for example, a customer's orders except new ones. `Include` accepts an expression with `Where`:

```csharp
using var context = db.CreateContext();
var customers = context.Customers
    .Include(c => c.Orders.Where(o => o.Status != OrderStatus.New))
    .OrderBy(c => c.Id)
    .ToList();
foreach (var c in customers)
    Console.WriteLine($"{c.Name}: {c.Orders.Count}");
```

```text
Ada: 2
Linus: 1
Grace: 1
```

None of Ada's orders is new, so she keeps two; one of Linus's two orders is new (`Status = New`), and only the other one got into the collection. Inside `Include`, `Where`, `OrderBy`, `Skip` and `Take` are allowed; the filter runs in the database, so extra rows are not transferred.

## Explicit loading

When the decision "are the orders needed" is made after the first query, they are loaded explicitly. The file `Ex03_Explicit.cs`:

```csharp
// Example: explicit loading with Entry().Collection()/Reference().
// Module: entity-framework-core/07-loading-related-data (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class ExplicitLoading
{
    public static (bool before, bool after, int count) LoadCollection(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Customer ada = context.Customers.Single(c => c.Name == "Ada");
        var entry = context.Entry(ada).Collection(c => c.Orders);
        bool before = entry.IsLoaded;
        entry.Load();
        return (before, entry.IsLoaded, ada.Orders.Count);
    }

    public static string? LoadReference(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.Single(p => p.Name == "Robot");
        context.Entry(robot).Reference(p => p.Category).Load();
        return robot.Category?.Name;
    }

    // Query() gives an IQueryable to count or filter without loading everything.
    public static (int shipped, int loaded) QueryTheCollection(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Customer ada = context.Customers.Single(c => c.Name == "Ada");
        int shipped = context.Entry(ada).Collection(c => c.Orders).Query().Count(o => o.Status == OrderStatus.Shipped);
        return (shipped, ada.Orders.Count);
    }
}
```

```csharp
using (var db = Fresh())
{
    Console.WriteLine(ExplicitLoading.LoadCollection(db));
    Console.WriteLine(ExplicitLoading.LoadReference(db));
    Console.WriteLine(ExplicitLoading.QueryTheCollection(db));
}
```

```text
(False, True, 2)
Toys
(1, 0)
```

Walk-through:

- `(False, True, 2)`: before `Load()` the flag `IsLoaded` is `False`, after it is `True`, and `ada.Orders` holds two orders. The load ran one query.
- `Toys` is the category loaded for the product `Robot` through `Reference(...).Load()`.
- `(1, 0)`: `Query()` returns an `IQueryable` over the related collection, so shipped orders can be counted (`1`) without loading them: `ada.Orders.Count` stayed `0`.

## Two traps: N+1 and the cartesian explosion

The file `Ex04_Split.cs` compares query variants:

```csharp
// Example: single query versus split query, and the N+1 problem.
// Module: entity-framework-core/07-loading-related-data (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex04"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class SplitExamples
{
    // Two collections through one customer: one command, but the rows multiply.
    public static (int commands, int orders) SingleQuery(ShopDatabase db)
    {
        int orders = 0;
        int commands = IncludeExamples.CountCommands(db, c => orders = c.Customers
            .Include(x => x.Orders).ThenInclude(o => o.Lines)
            .ToList().Sum(x => x.Orders.Count));
        return (commands, orders);
    }

    // AsSplitQuery: one command per included collection; same result, no multiplication.
    public static (int commands, int orders) SplitQuery(ShopDatabase db)
    {
        int orders = 0;
        int commands = IncludeExamples.CountCommands(db, c => orders = c.Customers
            .AsSplitQuery()
            .Include(x => x.Orders).ThenInclude(o => o.Lines)
            .ToList().Sum(x => x.Orders.Count));
        return (commands, orders);
    }

    // N+1: one query for the list, then one query per element.
    public static (int commands, int[] counts) NPlusOne(ShopDatabase db)
    {
        int[] counts = [];
        int commands = IncludeExamples.CountCommands(db, c =>
        {
            counts = c.Customers.OrderBy(x => x.Id).ToList()
                .Select(x => c.Orders.Count(o => o.CustomerId == x.Id)).ToArray();
        });
        return (commands, counts);
    }

    // The fix: let the database aggregate, a single command.
    public static (int commands, int[] counts) Aggregated(ShopDatabase db)
    {
        int[] counts = [];
        int commands = IncludeExamples.CountCommands(db, c =>
        {
            counts = c.Customers.OrderBy(x => x.Id).Select(x => x.Orders.Count).ToArray();
        });
        return (commands, counts);
    }
}
```

```csharp
using (var db = Fresh())
{
    Console.WriteLine(SplitExamples.SingleQuery(db));
    Console.WriteLine(SplitExamples.SplitQuery(db));
    var (n, counts) = SplitExamples.NPlusOne(db);
    Console.WriteLine($"{n} [{string.Join(",", counts)}]");
    (n, counts) = SplitExamples.Aggregated(db);
    Console.WriteLine($"{n} [{string.Join(",", counts)}]");
}
```

```text
(1, 5)
(3, 5)
4 [2,2,1]
1 [2,2,1]
```

Walk-through:

- **N+1.** `NPlusOne` returned 4 commands: one for the list of customers and one for each of the three customers. For 3 customers it is nothing, for 10,000 it is 10,001 database calls. This is a typical mistake: a loop with a query in its body. `Aggregated` gets the same numbers `[2,2,1]` with one command because the database does the counting.
- **Cartesian explosion.** `SingleQuery` runs one command: one `JOIN` brings customers, orders and lines. When an order has many lines and a customer has many orders, the result rows multiply: each customer row repeats for every combination of order and line. `AsSplitQuery()` (`SplitQuery`) splits the query into three commands (customers, orders, lines) without multiplication; the result is the same, 5 orders. The price is several database calls and possible inconsistency between them if the data changes. Details and choosing the mode are in [advanced](advanced.en.md#cartesian-explosion-and-assplitquery).

## Lazy loading and AutoInclude

The file `Ex05_LazyAndAuto.cs`:

```csharp
// Example: lazy loading with proxies and AutoInclude, each in a small context of its own.
// Module: entity-framework-core/07-loading-related-data (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex05"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

// Lazy-loading proxies need public virtual navigations.
public class Dept
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public virtual List<Emp> Emps { get; set; } = [];
}

public class Emp
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public int DeptId { get; set; }

    public virtual Dept? Dept { get; set; }
}

public class LazyContext(DbContextOptions<LazyContext> options) : DbContext(options)
{
    public DbSet<Dept> Depts => Set<Dept>();

    public DbSet<Emp> Emps => Set<Emp>();
}

// The same Category/Product classes as the shop, but Product.Category is always included.
public class AutoContext(DbContextOptions<AutoContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Product>().Navigation(p => p.Category).AutoInclude();
}

public static class LazyAndAuto
{
    static SqliteConnection Open()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        return connection;
    }

    // Every first access of a navigation sends its own query: 1 for the list + 1 per department.
    public static (int commands, int[] sizes) LazyLoop()
    {
        using SqliteConnection connection = Open();
        var seed = new DbContextOptionsBuilder<LazyContext>().UseSqlite(connection).Options;
        using (var setup = new LazyContext(seed))
        {
            setup.Database.EnsureCreated();
            setup.Depts.AddRange(
                new Dept { Name = "Dev", Emps = [new Emp { Name = "a" }, new Emp { Name = "b" }] },
                new Dept { Name = "Ops", Emps = [new Emp { Name = "c" }] });
            setup.SaveChanges();
        }

        int commands = 0;
        var options = new DbContextOptionsBuilder<LazyContext>().UseSqlite(connection)
            .UseLazyLoadingProxies()
            .LogTo(_ => commands++, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted])
            .Options;
        using var context = new LazyContext(options);
        int[] sizes = context.Depts.OrderBy(d => d.Id).ToList().Select(d => d.Emps.Count).ToArray();
        return (commands, sizes);
    }

    // Without proxies the same code sees empty collections and sends no extra queries.
    public static (int commands, int[] sizes) NoLazyLoop()
    {
        using SqliteConnection connection = Open();
        var seed = new DbContextOptionsBuilder<LazyContext>().UseSqlite(connection).Options;
        using (var setup = new LazyContext(seed))
        {
            setup.Database.EnsureCreated();
            setup.Depts.Add(new Dept { Name = "Dev", Emps = [new Emp { Name = "a" }] });
            setup.SaveChanges();
        }

        int commands = 0;
        var options = new DbContextOptionsBuilder<LazyContext>().UseSqlite(connection)
            .LogTo(_ => commands++, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted])
            .Options;
        using var context = new LazyContext(options);
        int[] sizes = context.Depts.ToList().Select(d => d.Emps.Count).ToArray();
        return (commands, sizes);
    }

    // AutoInclude loads the category with no Include; IgnoreAutoIncludes switches it off per query.
    public static (string? withAuto, string? ignored) AutoInclude()
    {
        using SqliteConnection connection = Open();
        var options = new DbContextOptionsBuilder<AutoContext>().UseSqlite(connection).Options;
        using var context = new AutoContext(options);
        context.Database.EnsureCreated();
        context.Products.Add(new Product { Name = "Kite", Category = new Category { Name = "Toys" } });
        context.SaveChanges();
        context.ChangeTracker.Clear();

        string? withAuto = context.Products.Single().Category?.Name;
        context.ChangeTracker.Clear();
        string? ignored = context.Products.IgnoreAutoIncludes().Single().Category?.Name;
        return (withAuto, ignored);
    }
}
```

```csharp
var (n, s) = LazyAndAuto.LazyLoop();
Console.WriteLine($"lazy {n} [{string.Join(",", s)}]");
(n, s) = LazyAndAuto.NoLazyLoop();
Console.WriteLine($"nolazy {n} [{string.Join(",", s)}]");
Console.WriteLine(LazyAndAuto.AutoInclude());
```

```text
lazy 3 [2,1]
nolazy 1 [0]
(Toys, )
```

Walk-through:

- `lazy 3 [2,1]`: with proxies (`UseLazyLoadingProxies`) the access `d.Emps.Count` sends a query itself. Two departments gave three commands (the list and one per department): the same N+1, only hidden. It needs the `Proxies` package and `virtual` navigations.
- `nolazy 1 [0]`: without proxies the same program makes no extra queries but sees empty collections. This is sometimes safer: the mistake shows at once instead of under load.
- `(Toys, )`: `AutoInclude()` in the model loads the category with every product without `Include`; `IgnoreAutoIncludes()` switches it off for a particular query (the second value is empty).

## When to use

| Scenario | What to take |
|---|---|
| A page shows a customer with orders | `Include` (one query) |
| Only orders matching a condition are needed | filtered `Include` |
| The decision to load depends on data | explicit `Load()` |
| Only a count or a sum is needed | an aggregate query without loading (`Select(c => c.Orders.Count)`) |
| A few columns from related tables | a `Select` projection without `Include` |
| A wide, nested graph (many collections) | `Include` + `AsSplitQuery()` |
| Lazy loading | only deliberately: prototypes where N+1 is not critical |

| Criterion | `Include` | Explicit loading | Lazy | `Select` projection |
|---|---|---|---|---|
| Number of commands | one (or several with split) | one per `Load` | one per access | one |
| Transparency | visible in the query | visible in the code | hidden | visible in the query |
| Extra data | whole entities | whole entities | whole entities | only the needed fields |
| N+1 risk | none | in a loop | high | none |

For read-only display a projection is almost always better than `Include`: fewer columns and no tracking. The principle "load related data explicitly" is common to ORMs: Hibernate and Django ORM solve the same problems with `fetch join` and `select_related`/`prefetch_related`; in [SQL](../../../sql/overview.en.md) it is a plain `JOIN`.

## Try it yourself

<details>
<summary>1. What happens if the <code>Single</code> is removed from the query with <code>Include(c =&gt; c.Orders)</code> and <code>ToList()</code> is called for all customers?</summary>

There is still one command (one `LEFT JOIN`), and every customer has orders loaded: two, two and one. A customer without orders would also be in the result with an empty collection, which is why `LEFT JOIN` is used.

</details>

<details>
<summary>2. How does the result of <code>FixupAcrossQueries</code> change if the second query is removed?</summary>

`ada.Orders.Count` becomes `0`: there are no orders in the context, and the navigation does not load itself. Fix-up works only for objects the context already tracks.

</details>

<details>
<summary>3. Why does <code>NPlusOne</code> give 4 commands and not 3?</summary>

One command loads the list of customers, then one for each of the three customers: 1 + 3. "N" is the number of customers, "1" is the query for the list.

</details>

## Common beginner mistakes

- ❌ Forget `Include` and wonder about an empty collection → ✅ load related data explicitly or design the needed fields.
- ❌ `Include` before `Select` → ✅ it gives nothing, take the projection as a whole.
- ❌ A query inside a loop over elements → ✅ one command with `Include` or an aggregate.
- ❌ `Include` for everything "just in case" → ✅ each `Include` is an extra `JOIN` and more data in memory.
- ❌ Count collection items with `Count()` after `Include` → ✅ if only the number is needed, count in the database.
- ❌ Turn on lazy loading "to make it work" → ✅ first understand how many commands will be sent.

## Summary

- Navigations are empty by default: EF Core makes no hidden queries.
- `Include` and `ThenInclude` load a graph with one query; a filtered `Include` limits the related rows.
- Explicit loading (`Load`) happens on the code's decision, `Query()` allows counting without loading.
- N+1 is a query in a loop; the cartesian explosion is cured with `AsSplitQuery()`.
- Lazy loading and `AutoInclude` hide loading and should be used deliberately.

**Next:** the context tracks loaded objects; how exactly, and what to do when tracking gets in the way or when you need to know what changed, is in [change tracking](../08-change-tracking/basics.en.md).

## Related materials

- [Module overview](overview.en.md)
- Next level: [advanced](advanced.en.md): N+1, split queries, lazy loading
- Before: [05 · Relationships](../05-relationships/basics.en.md)
- Next module: [08 · Change tracking](../08-change-tracking/basics.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [SQL — JOIN](../../../sql/overview.en.md)

## Sources

- [Loading Related Data](https://learn.microsoft.com/en-us/ef/core/querying/related-data/)
- [Eager loading](https://learn.microsoft.com/en-us/ef/core/querying/related-data/eager)
- [Explicit loading](https://learn.microsoft.com/en-us/ef/core/querying/related-data/explicit)
- [Lazy loading](https://learn.microsoft.com/en-us/ef/core/querying/related-data/lazy)
