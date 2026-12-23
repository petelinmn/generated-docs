---
title: "Change tracking: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 08-change-tracking
part: 2
tags: [ef-core, change-tracking, asnotracking, identity-resolution, find, reload]
versions: "EF Core 11.0, .NET 11 (code verified on EF Core 10.0 and the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Change tracking: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Saving data](../04-saving-data/basics.en.md), [07 · Loading related data](../07-loading-related-data/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 04](../04-saving-data/basics.en.md) the context "knew" which objects had changed, and `SaveChanges` sent only the needed commands. The *change tracker* is responsible for this: the part of `DbContext` that stores all loaded and added objects together with their original values. This module opens the tracker: what lies in it, which rules it introduces (one object per row) and when it is worth switching off.

The module answers these questions:

1. **What exactly the tracker stores** and how to see it.
2. **Why a repeated query returns the same object** and does not overwrite unsaved edits.
3. **How `Find` differs from a query.**
4. **When to use `AsNoTracking`** and what stops working with it.
5. **How to re-read an object from the database** (`Reload`).

After the module you can control what is tracked and explain why the data in memory sometimes diverges from the database. The next step is [concurrency](../09-concurrency/basics.en.md): what to do when the divergence is caused by another user.

## Preparation

The project from [module 01](../01-orm-and-dbcontext/basics.en.md#preparation) and the shop model from [module 03](../03-querying-with-linq/basics.en.md#preparation) are needed: the file `Shop.cs` is [code/Examples/Shop.cs](code/Examples/Shop.cs). Put `Shop.cs`, `Ex02_Identity.cs` and `Ex04_NoTracking.cs` next to `Program.cs`; tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). Each example gets a fresh database (`new ShopDatabase()`). The test data has 6 products; the product `Robot` costs `25`.

## The tracker as a desk

An analogy: an editor's desk. Every manuscript taken from the archive lies on the desk together with a copy "as it was". The editor edits the manuscript, and at the end of the day compares the edits with the copies and decides what to send back to the archive. The tracker is the desk: for every loaded entity it stores an *entry* (`EntityEntry`) with a state and a snapshot of the original values. Everything `SaveChanges` does rests on comparing the current value with the original.

```mermaid
flowchart LR
    DB[("Database")] -- "query" --> R["Object"]
    R --> T["Tracker:<br/>object + original values + state"]
    T -- "SaveChanges:<br/>compare and send the difference" --> DB
```

The file `Ex02_Identity.cs`:

```csharp
// Example: the tracker, identity resolution and what lives in ChangeTracker.Entries().
// Module: entity-framework-core/08-change-tracking (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Identity
{
    // Every entity returned by a tracking query is registered in the tracker.
    public static (int tracked, int noTracking) EntriesAfterQuery(ShopDatabase db)
    {
        using ShopContext a = db.CreateContext();
        _ = a.Products.ToList();
        using ShopContext b = db.CreateContext();
        _ = b.Products.AsNoTracking().ToList();
        return (a.ChangeTracker.Entries().Count(), b.ChangeTracker.Entries().Count());
    }

    // Identity resolution: the same row is always the same object within one context.
    public static (bool sameInstance, bool otherContext) SameRowTwice(ShopDatabase db)
    {
        using ShopContext a = db.CreateContext();
        Product first = a.Products.Single(p => p.Name == "Robot");
        Product second = a.Products.Single(p => p.Name == "Robot");
        using ShopContext b = db.CreateContext();
        Product third = b.Products.Single(p => p.Name == "Robot");
        return (ReferenceEquals(first, second), ReferenceEquals(first, third));
    }

    // A tracking query does not overwrite values you already changed in memory.
    public static (decimal price, decimal original) QueryDoesNotOverwrite(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.Single(p => p.Name == "Robot");
        robot.Price = 99m;
        Product again = context.Products.Single(p => p.Name == "Robot");
        return (again.Price, context.Entry(again).Property(p => p.Price).OriginalValue);
    }

    // Find looks in the tracker first: the second call sends no command.
    public static int FindCommands(ShopDatabase db)
    {
        int commands = 0;
        using ShopContext context = db.CreateContext(_ => commands++);
        _ = context.Products.Find(1);
        _ = context.Products.Find(1);
        return commands;
    }

    public static Dictionary<EntityState, int> StatesAfterEdits(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        List<Product> products = context.Products.OrderBy(p => p.Id).ToList();
        products[0].Price += 1;
        context.Products.Remove(products[1]);
        context.Products.Add(new Product { Name = "New", CategoryId = 1 });
        context.ChangeTracker.DetectChanges();
        return context.ChangeTracker.Entries().GroupBy(e => e.State).ToDictionary(g => g.Key, g => g.Count());
    }
}
```

A part of `Program.cs`:

```csharp
using Examples;

static ShopDatabase Fresh() => new();

using (var db = Fresh())
{
    Console.WriteLine(Identity.EntriesAfterQuery(db));
    Console.WriteLine(Identity.SameRowTwice(db));
    Console.WriteLine(Identity.QueryDoesNotOverwrite(db));
    Console.WriteLine(Identity.FindCommands(db));
    var states = Identity.StatesAfterEdits(db);
    Console.WriteLine(string.Join(", ", states.OrderBy(k => k.Key).Select(k => $"{k.Key}: {k.Value}")));
}
```

```text
(6, 0)
(True, False)
(99, 25.0)
1
Unchanged: 4, Deleted: 1, Modified: 1, Added: 1
```

Walk-through, line by line:

- `(6, 0)`: after an ordinary query the tracker holds 6 entries, one per product; a query with `AsNoTracking()` left none.
- `(True, False)`: **identity**. Within one context a table row is one object: two queries for `Robot` returned a reference to the same instance (`True`). The second query still goes to the database, but sees that an object with this key already exists and returns it. In another context the object is different (`False`): each context has its own tracker.
- `(99, 25.0)`: a consequence of identity. After `robot.Price = 99m` a repeated read returned the same object with price `99`, while the original value in the tracker stayed `25`. **A repeated query does not overwrite unsaved changes** and does not refresh the object with data from the database.
- `1`: `Find(1)` first looks for the object in the tracker and goes to the database only if it is not there. Two calls, one command. `Find` works by key only; a query by another property always goes to the database.
- `Unchanged: 4, Deleted: 1, Modified: 1, Added: 1`: 6 products were loaded, one has a changed price, one is deleted, one is added. The states were determined by `DetectChanges` (called automatically before `SaveChanges` and on request); from this set `SaveChanges` builds `INSERT`, `UPDATE` and `DELETE`. The states are described in [module 04](../04-saving-data/basics.en.md#entity-states).

The content of the tracker can be seen without code: `context.ChangeTracker.DebugView.ShortView` prints a line per entry, for example `Product {Id: 3} Modified FK {CategoryId: 2}`.

## When the tracker notices changes

The assignment `robot.Price = 99m` is ordinary C# code: the tracker gets no notification about it. It learns about changes when it compares the current property values with the original snapshots itself. EF Core runs this comparison (`DetectChanges`) automatically before `SaveChanges()`, before access to `ChangeTracker.Entries()` and in some other places. So the state `Modified` appears not at the moment of assignment but at the next check, and extra comparisons in a big graph cost time: on thousands of objects the tracker visibly slows the code. This is one more reason to read data without tracking and to keep the context short.

## Re-reading an object: Reload

Identity means the data in memory may become stale: if another user changed the row, a repeated query does not update the object. `Reload` exists for this:

```csharp
using Examples;

using var db = new ShopDatabase();
using var a = db.CreateContext();
var robot = a.Products.Single(p => p.Name == "Robot");

// Another context changes the same row and saves it.
using (var b = db.CreateContext())
{
    b.Products.Single(p => p.Name == "Robot").Price = 40m;
    b.SaveChanges();
}

Console.WriteLine($"seen {robot.Price}");
a.Products.Single(p => p.Name == "Robot");   // a query does not refresh the object
Console.WriteLine($"after requery {robot.Price}");
a.Entry(robot).Reload();                      // overwrites the values from the database
Console.WriteLine($"after reload {robot.Price}, state {a.Entry(robot).State}");
```

```text
seen 25.0
after requery 25.0
after reload 40.0, state Unchanged
```

Context `b` wrote `40`, but context `a` still sees `25`, even after a repeated query. `Reload` reads the row again, replaces both the current and the original values and returns the state `Unchanged`: unsaved edits of that object are lost. What to do when two users edit one row at the same time is covered by the [next module](../09-concurrency/basics.en.md).

## AsNoTracking

Tracking costs memory (an entry and a snapshot per object) and time. When the objects are needed only for reading (a page, a report, an API response), the tracker is not needed. The method `AsNoTracking()` switches it off for one query. An excerpt of `Ex04_NoTracking.cs` (the whole file is [code/Examples/Ex04_NoTracking.cs](code/Examples/Ex04_NoTracking.cs), tracker events are in [advanced](advanced.en.md)):

```csharp
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class NoTracking
{
    // Changing an untracked entity does nothing: SaveChanges sees no changes.
    public static (int saved, decimal inDatabase) ChangingUntrackedIsIgnored(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        Product robot = context.Products.AsNoTracking().Single(p => p.Name == "Robot");
        robot.Price = 99m;
        int saved = context.SaveChanges();
        using ShopContext fresh = db.CreateContext();
        return (saved, fresh.Products.Single(p => p.Name == "Robot").Price);
    }

    // The context-wide default can be switched: queries then do not track unless asked with AsTracking.
    public static (int plain, int asTracking) DefaultBehavior(ShopDatabase db)
    {
        using ShopContext context = db.CreateContext();
        context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        _ = context.Products.ToList();
        int plain = context.ChangeTracker.Entries().Count();
        _ = context.Products.AsTracking().ToList();
        return (plain, context.ChangeTracker.Entries().Count());
    }
}
```

```csharp
Console.WriteLine(NoTracking.ChangingUntrackedIsIgnored(db));
Console.WriteLine(NoTracking.DefaultBehavior(db));
```

```text
(0, 25.0)
(0, 6)
```

Walk-through:

- `(0, 25.0)`: the price of an `AsNoTracking` object is changed in memory, but `SaveChanges` returned `0` and the database still holds `25`. The context knows nothing about such an object and sends nothing, with no error, which is a trap. The rule: **reading, without the tracker; changing, with it**.
- `(0, 6)`: the mode can be switched for the whole context through `ChangeTracker.QueryTrackingBehavior`. Then an ordinary query does not track (`0` entries), and `AsTracking()` turns tracking on selectively (`6`). A common technique is a "read-only" context in a reporting service.

`AsNoTracking` has a price: without the tracker there is no identity, and the same customer in ten orders is materialized ten times as ten different objects. When both are needed there is `AsNoTrackingWithIdentityResolution()`; the comparison is in [advanced](advanced.en.md).

## When to use

| Scenario | What to take |
|---|---|
| Read data and hand it to a client (API, report) | `AsNoTracking()` |
| Load, change, save | an ordinary query (with the tracker) |
| Find by key, possibly already loaded | `Find` |
| The data in memory may be stale | `Reload` or a new context |
| A service only reads | `QueryTrackingBehavior.NoTracking` on the context |
| Change without loading | `Update`/`Attach` or `ExecuteUpdate` ([module 04](../04-saving-data/basics.en.md)) |

| Criterion | With the tracker | `AsNoTracking` |
|---|---|---|
| Memory and time | more (an entry and a snapshot per object) | less |
| Changes are saved | yes | no |
| One object per row | yes | no (unless `WithIdentityResolution`) |
| Data freshness | goes stale until `Reload` | every query is independent |
| Suits | commands that change data | queries that read data |

The same principle elsewhere: Hibernate and JPA call the tracker the "first-level cache" (session cache), and Dapper has no tracker at all: you must say what changed yourself (comparison in [module 01](../01-orm-and-dbcontext/basics.en.md#when-to-use)).

## Try it yourself

<details>
<summary>1. What does <code>SaveChanges()</code> return if a product is loaded with an ordinary query and its price is assigned the value it already has?</summary>

`0`. The tracker compares the current value with the original; they are equal, the object stays `Unchanged`, and no command is sent.

</details>

<details>
<summary>2. Two calls of <code>Products.Find(1)</code> in a row: how many commands? And two calls of <code>Products.Single(p =&gt; p.Id == 1)</code>?</summary>

One command for `Find` (the second call takes the object from the tracker), two for `Single`: a query always goes to the database, although it returns the same object.

</details>

<details>
<summary>3. What happens to unsaved edits of an object if <code>Reload()</code> is called for it?</summary>

They are lost: the values are replaced by data from the database and the state becomes `Unchanged`.

</details>

## Common beginner mistakes

- ❌ Change entities loaded through `AsNoTracking` and expect them to be saved → ✅ load with the tracker or use `Update`/`Attach`.
- ❌ One context for the whole application → ✅ a context per unit of work (a request, an operation): otherwise the tracker grows and the data goes stale.
- ❌ Expect a repeated query to refresh an already loaded object → ✅ `Reload` or a new context.
- ❌ Use `Find` to search by a non-key field → ✅ `Find` only by key; anything else is a query.
- ❌ Leave the tracker on in "read-only" queries → ✅ `AsNoTracking()`.

## Summary

- For every object the tracker stores a state and the original values; `SaveChanges` sends the difference between current and original.
- Within a context a table row is one object; a repeated query does not overwrite unsaved changes.
- `Find` looks in the tracker first, then in the database; `Reload` re-reads an object from the database.
- `AsNoTracking()` saves resources, but objects without tracking are not saved.
- The rule: reading, without the tracker; changing, with it.

**Next:** the tracker sees only changes within its own context. What happens when another user changes the row at the same time is shown in [concurrency](../09-concurrency/basics.en.md).

## Related materials

- [Module overview](overview.en.md)
- Next level: [advanced](advanced.en.md): property values, `SetValues`, events
- Before: [07 · Loading related data](../07-loading-related-data/basics.en.md)
- Next module: [09 · Concurrency](../09-concurrency/basics.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)

## Sources

- [Change Tracking in EF Core](https://learn.microsoft.com/en-us/ef/core/change-tracking/)
- [Tracking vs. No-Tracking Queries](https://learn.microsoft.com/en-us/ef/core/querying/tracking)
- [Accessing Tracked Entities](https://learn.microsoft.com/en-us/ef/core/change-tracking/entity-entries)
