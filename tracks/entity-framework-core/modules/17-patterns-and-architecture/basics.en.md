---
title: "Patterns and architecture: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 17-patterns-and-architecture
part: 3
tags: [ef-core, repository, unit-of-work, aggregate, ddd, backing-field]
versions: "EF Core 11.0, .NET 11 (code verified on EF Core 10.0 and the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Patterns and architecture: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Saving data](../04-saving-data/basics.en.md), [10 · Transactions](../10-transactions/basics.en.md) · **Time:** ~2 h

## What this module is about

As an application grows, the question arises where data access code should live and who is responsible for domain rules. Is a "repository" needed on top of `DbContext`? Where to put the check "an empty cart cannot be checked out"? How does EF Core work with classes that have no public setters? This module gives basic answers: `DbContext` already implements a "unit of work" ([module 04](../04-saving-data/basics.en.md)), a repository is justified for an aggregate root, and domain rules live in the aggregate itself. General patterns outside EF Core are described in the track [Data access patterns](../../../software-design/modules/09-data-access-patterns/overview.en.md).

The module answers these questions:

1. **What a unit of work and a repository are** and which of them EF Core already has.
2. **When a repository is useful** and when it is an extra layer.
3. **What an aggregate is** and how it protects domain rules.
4. **How EF Core saves and reads a class with closed state.**

After the module you can design a data access layer without extra abstractions and keep domain rules in it. The next step is [migrations in production](../18-migrations-in-production/basics.en.md).

## Preparation

The project from [module 01](../01-orm-and-dbcontext/basics.en.md#preparation) with the package `Microsoft.EntityFrameworkCore.Sqlite` is needed. Put the files `Mem.cs`, `Domain.cs` and `Ex01_AggregateAndRepository.cs` from [code/Examples/](code/Examples/) next to `Program.cs`; tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). The running example of the module is a shopping cart (`Cart`) with lines (`CartLine`). The helper `Mem<TContext>` creates an in-memory SQLite database and accepts option configuration (the same as in [module 16](../16-interceptors-and-auditing/basics.en.md#preparation)):

```csharp
// Helper: a context over a private in-memory SQLite database that lives as long as the helper.
// Module: entity-framework-core/17-patterns-and-architecture
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public sealed class Mem<TContext> : IDisposable where TContext : DbContext
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");
    readonly Func<DbContextOptions<TContext>, TContext> _factory;
    readonly Action<DbContextOptionsBuilder<TContext>>? _configure;

    public Mem(Func<DbContextOptions<TContext>, TContext> factory, Action<DbContextOptionsBuilder<TContext>>? configure = null)
    {
        _factory = factory;
        _configure = configure;
        _connection.Open();
        using TContext context = Create();
        context.Database.EnsureCreated();
    }

    public TContext Create(Action<string>? log = null)
    {
        var builder = new DbContextOptionsBuilder<TContext>().UseSqlite(_connection);
        if (log is not null)
        {
            builder.LogTo(log, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted]);
        }

        _configure?.Invoke(builder);
        return _factory(builder.Options);
    }

    // The columns of a table, in order.
    public string[] Columns(string table)
    {
        using TContext context = Create();
        return context.Database.SqlQueryRaw<string>($"SELECT name AS \"Value\" FROM pragma_table_info('{table}') ORDER BY cid").ToArray();
    }

    public string[] Tables()
    {
        using TContext context = Create();
        return context.Database.SqlQueryRaw<string>("SELECT name AS \"Value\" FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%' ORDER BY name").ToArray();
    }

    public void Dispose() => _connection.Dispose();
}
```

The file `Domain.cs` holds the whole model of the module; for the basic level `Cart`, `CartLine`, `CartContext`, the repository and the commit counter `CommitCounter` matter. The other classes (`DomainEventInterceptor`, `Spec<T>`) are for the advanced level.

```csharp
// Shared model: a Cart aggregate with a private collection, invariants and domain events.
// Module: entity-framework-core/17-patterns-and-architecture
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Examples;

public enum CartStatus
{
    Open = 0,
    CheckedOut = 1,
}

public sealed record CartCheckedOut(string Customer, decimal Total);

public interface IEventSource
{
    IReadOnlyList<object> Events { get; }

    void ClearEvents();
}

// The aggregate root: all changes go through its methods, so the invariants hold.
public class Cart : IEventSource
{
    readonly List<CartLine> _lines = [];
    readonly List<object> _events = [];

    Cart()
    {
    }

    public Cart(string customer)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customer);
        Customer = customer;
    }

    public int Id { get; private set; }

    public string Customer { get; private set; } = "";

    public CartStatus Status { get; private set; }

    // AsReadOnly: a plain `_lines` could be cast back to List<CartLine> and modified from outside.
    public IReadOnlyList<CartLine> Lines => _lines.AsReadOnly();

    public IReadOnlyList<object> Events => _events;

    public decimal Total => _lines.Sum(l => l.Quantity * l.UnitPrice);

    public void AddItem(string sku, int quantity, decimal unitPrice)
    {
        if (Status != CartStatus.Open)
        {
            throw new InvalidOperationException("The cart is already checked out.");
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        CartLine? existing = _lines.SingleOrDefault(l => l.Sku == sku);
        if (existing is null)
        {
            _lines.Add(new CartLine(sku, quantity, unitPrice));
        }
        else
        {
            existing.Increase(quantity);
        }
    }

    public void CheckOut()
    {
        if (_lines.Count == 0)
        {
            throw new InvalidOperationException("An empty cart cannot be checked out.");
        }

        Status = CartStatus.CheckedOut;
        _events.Add(new CartCheckedOut(Customer, Total));
    }

    public void ClearEvents() => _events.Clear();
}

public class CartLine
{
    CartLine()
    {
    }

    internal CartLine(string sku, int quantity, decimal unitPrice)
    {
        Sku = sku;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public int Id { get; private set; }

    public int CartId { get; private set; }

    public string Sku { get; private set; } = "";

    public int Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    internal void Increase(int by) => Quantity += by;
}

public class CartContext(DbContextOptions<CartContext> options) : DbContext(options)
{
    // Only the root has a DbSet: lines are reached through the aggregate.
    public DbSet<Cart> Carts => Set<Cart>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cart>(b =>
        {
            b.Ignore(c => c.Events);
            b.Ignore(c => c.Total);
            b.HasMany(c => c.Lines).WithOne().HasForeignKey(l => l.CartId);
            b.Navigation(c => c.Lines).HasField("_lines").UsePropertyAccessMode(PropertyAccessMode.Field);
        });
        modelBuilder.Entity<CartLine>().ToTable("CartLines");
    }
}

// A repository per aggregate root: it speaks the language of the domain, not of IQueryable.
public interface ICartRepository
{
    Cart? Find(int id);

    IReadOnlyList<Cart> OpenCartsOf(string customer);

    void Add(Cart cart);
}

public sealed class CartRepository(CartContext context) : ICartRepository
{
    public Cart? Find(int id) => context.Carts.Include(c => c.Lines).SingleOrDefault(c => c.Id == id);

    public IReadOnlyList<Cart> OpenCartsOf(string customer)
        => context.Carts.Include(c => c.Lines).Where(c => c.Customer == customer && c.Status == CartStatus.Open).ToList();

    public void Add(Cart cart) => context.Carts.Add(cart);
}

// Collects the events of saved aggregates and hands them over only after a successful commit.
public sealed class DomainEventInterceptor(List<object> sink) : SaveChangesInterceptor
{
    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        Dispatch(eventData.Context);
        return result;
    }

    public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        Dispatch(eventData.Context);
        return ValueTask.FromResult(result);
    }

    void Dispatch(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        foreach (var entry in context.ChangeTracker.Entries<IEventSource>().ToList())
        {
            sink.AddRange(entry.Entity.Events);
            entry.Entity.ClearEvents();
        }
    }
}

// A specification: a named, reusable query condition that can be tested by itself.
public sealed class Spec<T>(Expression<Func<T, bool>> criteria, params Expression<Func<T, object>>[] includes) where T : class
{
    public Expression<Func<T, bool>> Criteria => criteria;

    public IQueryable<T> Apply(IQueryable<T> source)
    {
        IQueryable<T> query = source.Where(criteria);
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return query;
    }

    // Rebind the second parameter to the first so the two bodies can be joined into one lambda.
    public Spec<T> And(Spec<T> other)
    {
        ParameterExpression parameter = criteria.Parameters[0];
        Expression right = new ParameterRebinder(other.Criteria.Parameters[0], parameter).Visit(other.Criteria.Body);
        return new Spec<T>(Expression.Lambda<Func<T, bool>>(Expression.AndAlso(criteria.Body, right), parameter));
    }

    sealed class ParameterRebinder(ParameterExpression from, ParameterExpression to) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => node == from ? to : base.VisitParameter(node);
    }
}

// Counts committed transactions: one SaveChanges is one commit, however many aggregates it carries.
public sealed class CommitCounter : DbTransactionInterceptor
{
    public int Commits { get; private set; }

    public override void TransactionCommitted(System.Data.Common.DbTransaction transaction, TransactionEndEventData eventData)
        => Commits++;
}
```

## Unit of work and repository

An analogy: a warehouse and a storekeeper. A **unit of work** is a "waybill" by which all changes are posted at once: while it is open, changes accumulate, and on closing either all are posted or none. A **repository** is the "storekeeper" who knows how to find and put away goods and hides the warehouse's structure from the others.

```mermaid
flowchart LR
    S["Service"] --> R1["CartRepository"]
    S --> R2["Another repository"]
    R1 --> C["DbContext<br/>(unit of work)"]
    R2 --> C
    C -- "SaveChanges:<br/>one transaction" --> DB[("Database")]
```

`DbContext` already implements a unit of work: changes accumulate in the tracker ([module 08](../08-change-tracking/basics.en.md)), and `SaveChanges` sends them in one transaction ([module 10](../10-transactions/basics.en.md)). `DbSet<T>` already looks like a repository: it is the entry to queries of a type plus `Add` and `Remove`. So a generic `IRepository<T>` with the methods `GetAll`, `Add`, `Save` adds almost nothing but hides `Include`, projections and bulk operations, that is, the most valuable parts of EF Core.

The file `Ex01_AggregateAndRepository.cs`:

```csharp
// Example: an aggregate with invariants, mapped through a backing field; repository + Unit of Work on one DbContext.
// Module: entity-framework-core/17-patterns-and-architecture (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex01"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class AggregateExamples
{
    public static Mem<CartContext> Db(params Microsoft.EntityFrameworkCore.Diagnostics.IInterceptor[] interceptors)
        => new(o => new CartContext(o), b => b.AddInterceptors(interceptors));

    // The invariants live in the aggregate: repeated AddItem merges lines, bad input is refused.
    public static (int lines, int quantity, decimal total) Merge()
    {
        var cart = new Cart("Ada");
        cart.AddItem("book", 1, 45m);
        cart.AddItem("book", 2, 45m);
        cart.AddItem("pen", 3, 2m);
        return (cart.Lines.Count, cart.Lines.Single(l => l.Sku == "book").Quantity, cart.Total);
    }

    public static string[] Refusals()
    {
        var cart = new Cart("Ada");
        List<string> errors = [];
        try { cart.AddItem("book", 0, 45m); } catch (ArgumentOutOfRangeException) { errors.Add("zero quantity"); }
        try { cart.CheckOut(); } catch (InvalidOperationException e) { errors.Add(e.Message); }
        cart.AddItem("book", 1, 45m);
        cart.CheckOut();
        try { cart.AddItem("pen", 1, 2m); } catch (InvalidOperationException e) { errors.Add(e.Message); }
        return errors.ToArray();
    }

    // EF fills the private collection through the backing field; the public view is read-only.
    public static (int lines, bool isReadOnlyView, CartStatus status) RoundTrip()
    {
        using var db = Db();
        using (CartContext context = db.Create())
        {
            var cart = new Cart("Ada");
            cart.AddItem("book", 2, 45m);
            cart.AddItem("pen", 1, 2m);
            cart.CheckOut();
            context.Carts.Add(cart);
            context.SaveChanges();
        }

        using CartContext reader = db.Create();
        Cart loaded = new CartRepository(reader).Find(1)!;
        return (loaded.Lines.Count, loaded.Lines is not List<CartLine>, loaded.Status);
    }

    // The context is the Unit of Work: two repositories over it are saved by one SaveChanges, in one transaction.
    public static (int commits, int carts) UnitOfWork()
    {
        var counter = new CommitCounter();
        using var db = Db(counter);
        using CartContext context = db.Create();
        var carts = new CartRepository(context);
        var a = new Cart("Ada");
        a.AddItem("book", 1, 45m);
        var b = new Cart("Linus");
        b.AddItem("pen", 2, 2m);
        carts.Add(a);
        carts.Add(b);
        int before = counter.Commits;
        context.SaveChanges();
        int commits = counter.Commits - before;
        return (commits, context.Carts.Count());
    }

    // Domain events reach the handler only after the commit.
    public static (int beforeSave, int afterSave, string payload) Events()
    {
        List<object> published = [];
        using var db = Db(new DomainEventInterceptor(published));
        using CartContext context = db.Create();
        var cart = new Cart("Ada");
        cart.AddItem("book", 2, 45m);
        cart.CheckOut();
        context.Carts.Add(cart);
        int before = published.Count;
        context.SaveChanges();
        var e = (CartCheckedOut)published.Single();
        return (before, published.Count, $"{e.Customer} {e.Total}");
    }

    // A specification is a value: two of them combine into one SQL condition.
    public static (string[] names, string sql) Specifications()
    {
        using var db = Db();
        using CartContext context = db.Create();
        foreach (var (customer, checkedOut) in new[] { ("Ada", false), ("Ada", true), ("Linus", false) })
        {
            var cart = new Cart(customer);
            cart.AddItem("x", 1, 1m);
            if (checkedOut)
            {
                cart.CheckOut();
            }

            context.Carts.Add(cart);
        }

        context.SaveChanges();
        var open = new Spec<Cart>(c => c.Status == CartStatus.Open);
        var ofAda = new Spec<Cart>(c => c.Customer == "Ada");
        IQueryable<Cart> query = open.And(ofAda).Apply(context.Carts);
        return (query.Select(c => c.Customer + c.Id).ToArray(), query.ToQueryString().Split('\n').Last(l => l.Contains("WHERE")).Trim());
    }
}
```

The method `UnitOfWork` creates two carts, puts them into the context through the repository and calls `SaveChanges` once. The counter `CommitCounter` (a transaction interceptor, like the one from [module 16](../16-interceptors-and-auditing/basics.en.md)) counts commits:

```csharp
using Examples;

Console.WriteLine(AggregateExamples.UnitOfWork());
```

```text
(1, 2)
```

One commit (`1`) for two carts (`2` in the table): all the context's changes went in one transaction, however many objects and repositories took part.

## A repository per aggregate

A justified repository is not "per table" but per aggregate root. It speaks the language of the domain and hides query details:

```csharp
public interface ICartRepository
{
    Cart? Find(int id);
    IReadOnlyList<Cart> OpenCartsOf(string customer);
    void Add(Cart cart);
}
```

What such an interface gives: the query with `Include` is written once; the calling code knows nothing about EF Core; in tests the repository can be replaced. The filter runs in the database:

```csharp
using var db = AggregateExamples.Db();
// ... three carts saved: Ada, Ada, Linus ...
using var context = db.Create();
var mine = new CartRepository(context).OpenCartsOf("Ada");
Console.WriteLine($"found {mine.Count}, tracked carts {context.ChangeTracker.Entries<Cart>().Count()}");
```

```text
found 2, tracked carts 2
```

The query "Ada's carts" loaded only Ada's two carts, not all three. The variant with `GetAll().Where(...)` (a generic repository returning the whole table) would find the same two, but the tracker would hold `3` carts: the filter moved into memory ([module 13](../13-performance/basics.en.md)). A repository does not "protect from EF Core" but packages the aggregate's typical queries.

## An aggregate with invariants

An **aggregate** is a group of related objects that changes as a whole through a single object, the **aggregate root**. The root itself keeps the rules (**invariants**): conditions that must always hold. Here the root is `Cart`, and `CartLine` objects change only through it: `AddItem`, `CheckOut`.

```csharp
var (lines, quantity, total) = AggregateExamples.Merge();
Console.WriteLine($"({lines}, {quantity}, {total})");
Console.WriteLine(string.Join(" | ", AggregateExamples.Refusals()));
```

```text
(2, 3, 141)
zero quantity | An empty cart cannot be checked out. | The cart is already checked out.
```

Walk-through:

- `(2, 3, 141)`: a repeated `AddItem("book", ...)` merged the lines: the cart has 2 lines (`book` and `pen`), `book` is 3 items (1 + 2), the total is `3·45 + 3·2 = 141`.
- The second line shows three refusals: a zero quantity; checking out an empty cart; adding to an already checked-out cart. The root checks all the rules itself, and they cannot be bypassed because `Cart` has no public setters: the state can be changed only by methods.

If rules are scattered across services, they are easy to break from a new place. An aggregate makes the rule part of the type.

## How EF Core works with closed state

An aggregate with closed setters and a private collection is saved and read by EF Core without extra code; only the mapping needs configuration:

- **Closed setters** (`private set`) are used by EF Core when reading from the database.
- **A private parameterless constructor** is needed for EF Core to create the object; the public constructor with parameters stays for application code.
- **A collection behind a field.** The public property returns `IReadOnlyList`, and EF Core fills the private field `_lines`: `HasField("_lines").UsePropertyAccessMode(PropertyAccessMode.Field)` (see `OnModelCreating` in `CartContext`). If a `List` were exposed directly, all checks could be bypassed from outside by adding a line past `AddItem`.
- **Only the root in `DbSet`.** Lines are reached through the aggregate, so the context has no `DbSet<CartLine>`; the table `CartLines` is set through `ToTable`.
- **Computed and service properties** (`Total`, `Events`) are excluded from the model with `Ignore`.

```csharp
Console.WriteLine(AggregateExamples.RoundTrip());
```

```text
(2, True, CheckedOut)
```

The cart was written in one context and read in another: `2` lines and the status `CheckedOut` came back. The second value `True` shows that the public list of lines cannot be cast to `List<CartLine>` and changed from outside.

## When to use

| Scenario | What to take |
|---|---|
| A small application, simple queries | `DbContext` directly in services |
| Complex domain rules | aggregates with invariants |
| The same complex query is needed in several places | a repository per aggregate root (or an extension method) |
| Data access must be replaceable in unit tests of business logic | a repository interface (check queries on a database, [module 14](../14-testing/basics.en.md)) |
| Reads for screens, reports | projections and separate read queries (CQRS, [advanced](advanced.en.md)) |
| A "repository per table" with `GetAll`/`Save` | not needed: it is `DbSet` under another name |

| Criterion | `DbContext` directly | Generic repository | Repository per aggregate |
|---|---|---|---|
| Amount of code | minimal | an extra layer | an interface per root |
| Hides EF Core | no | partly, loses features | yes, in domain language |
| Complex queries | in the service | awkward | inside the repository |
| Replacement in tests | through a database | through an interface | through an interface |
| When justified | simple cases | almost never | DDD, complex logic |

More on the patterns is in the tracks [Data access patterns](../../../software-design/modules/09-data-access-patterns/overview.en.md) and [Domain-driven design](../../../software-design/modules/11-domain-driven-design/overview.en.md).

## Try it yourself

<details>
<summary>1. How many commits does <code>UnitOfWork</code> give if <code>SaveChanges()</code> is called after every <code>carts.Add(...)</code>?</summary>

`2`: each save is a separate transaction (checked by a run). This is why `SaveChanges` is called once at the end of an operation, not after every `Add`.

</details>

<details>
<summary>2. What happens if <code>Lines</code> is made a public <code>List&lt;CartLine&gt;</code>?</summary>

Any code can add a line directly, bypassing `AddItem` and its checks (a positive quantity, the cart's status). EF Core will still work, but the invariants stop being a guarantee. This is why only a read view (`AsReadOnly()`) is exposed.

</details>

<details>
<summary>3. Why does <code>Cart</code> have a private parameterless constructor if there is a public one with <code>customer</code>?</summary>

EF Core creates objects when reading from the database and cannot choose values for the parameters of the public constructor. A private parameterless constructor is visible to EF Core but not to application code, so a cart without a customer cannot be created.

</details>

## Common beginner mistakes

- ❌ A generic `IRepository<T>` with `GetAll` on top of `DbContext` → ✅ a repository per aggregate root, or `DbContext` directly.
- ❌ `SaveChanges()` in every repository method → ✅ it is called by the code that owns the operation (the unit of work).
- ❌ Public setters on entities with rules → ✅ closed setters and methods with checks.
- ❌ A public mutable collection in an aggregate → ✅ `IReadOnlyList` + a field.
- ❌ A separate `DbSet` for every child entity of an aggregate → ✅ only the root.
- ❌ Hide `IQueryable` behind a repository → ✅ methods with clear names that return ready results.

## Summary

- `DbContext` is a unit of work, `DbSet<T>` is a repository; extra wrappers often only hide EF Core's features.
- A repository is justified per aggregate root and speaks the language of the domain.
- An aggregate keeps invariants: changes only through the root's methods, no public setters or mutable collections.
- EF Core works with closed setters, a private constructor and a collection field after `HasField` is configured.
- One save is one transaction; the boundary of an operation is set by the code that calls `SaveChanges`.

**Next:** the database schema changes together with the model. How to roll such changes out to production safely is in [migrations in production](../18-migrations-in-production/basics.en.md).

## Related materials

- [Module overview](overview.en.md)
- Next level: [advanced](advanced.en.md): specifications, domain events, CQRS, Dapper next to EF Core
- Before: [16 · Interceptors and auditing](../16-interceptors-and-auditing/basics.en.md)
- Next module: [18 · Migrations in production](../18-migrations-in-production/basics.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [Data access patterns](../../../software-design/modules/09-data-access-patterns/overview.en.md)
- [Domain-driven design](../../../software-design/modules/11-domain-driven-design/overview.en.md)

## Sources

- [Implementing the infrastructure persistence layer with Entity Framework Core](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-implementation-entity-framework-core)
- [Backing fields](https://learn.microsoft.com/en-us/ef/core/modeling/backing-field)
