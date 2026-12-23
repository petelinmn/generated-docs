---
title: "Interceptors and auditing: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 16-interceptors-and-auditing
part: 3
tags: [ef-core, interceptors, audit, soft-delete, savechanges-interceptor, global-query-filters]
versions: "EF Core 11.0, .NET 11 (code verified on EF Core 10.0 and the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Interceptors and auditing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Saving data](../04-saving-data/basics.en.md), [08 · Change tracking](../08-change-tracking/basics.en.md) · **Time:** ~2 h

## What this module is about

Many applications have rules that must hold on every save: every row has a creation and modification time, deleted records are marked rather than erased, every change goes into a log. If these are implemented in each place that calls `SaveChanges`, the rule will surely be forgotten in one of a hundred places. This module shows how to state such a rule once with an interceptor and how EF Core applies it to all saves.

The module answers these questions:

1. **What an interceptor is** and how to attach it.
2. **How to stamp creation and modification times** automatically.
3. **How to implement soft delete** (a mark instead of `DELETE`).
4. **How to keep an audit log** in the same transaction as the data.
5. **What an interceptor does not intercept.**

After the module you can move cross-cutting save rules out of application code into one place. The next step is [patterns and architecture](../17-patterns-and-architecture/basics.en.md).

## Preparation

The project from [module 01](../01-orm-and-dbcontext/basics.en.md#preparation) with the package `Microsoft.EntityFrameworkCore.Sqlite` is needed. Put the files `Mem.cs`, `Notes.cs`, `Interceptors.cs`, `Ex01_Interceptors.cs` and `Ex02_CommandsAndEvents.cs` from [code/Examples/](code/Examples/) next to `Program.cs`; tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). The model is notes (`Note`) that are audited, soft-deleted and owned by a tenant. The helper `Mem<TContext>` creates an in-memory SQLite database and accepts extra option configuration (to attach interceptors):

```csharp
// Helper: a context over a private in-memory SQLite database that lives as long as the helper.
// Module: entity-framework-core/16-interceptors-and-auditing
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

The model:

```csharp
// Shared model for the examples: notes that are audited, soft-deleted and owned by a tenant.
// Module: entity-framework-core/16-interceptors-and-auditing
using Microsoft.EntityFrameworkCore;

namespace Examples;

public interface IAuditable
{
    DateTime CreatedAt { get; set; }

    DateTime UpdatedAt { get; set; }
}

public interface ISoftDeletable
{
    bool IsDeleted { get; set; }

    DateTime? DeletedAt { get; set; }
}

public interface ITenantOwned
{
    string TenantId { get; set; }
}

// The context tells interceptors which tenant is current.
public interface ITenantContext
{
    string TenantId { get; }
}

public class Note : IAuditable, ISoftDeletable, ITenantOwned
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }

    public string TenantId { get; set; } = "t1";
}

public class AuditEntry
{
    public int Id { get; set; }

    public required string Entity { get; set; }

    public string? Key { get; set; }

    public required string Action { get; set; }

    public string Changes { get; set; } = "";
}

public class NotesContext(DbContextOptions<NotesContext> options) : DbContext(options), ITenantContext
{
    // A filter may read instance members of the context: EF turns them into query parameters.
    public string TenantId { get; set; } = "t1";

    public DbSet<Note> Notes => Set<Note>();

    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Note>(b =>
        {
            b.HasQueryFilter("Tenant", n => n.TenantId == TenantId);
            b.HasQueryFilter("SoftDelete", n => !n.IsDeleted);
        });
    }
}

// A clock the tests can move: interceptors take TimeProvider instead of DateTime.UtcNow.
public sealed class ManualClock(DateTimeOffset start) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = start;

    public override DateTimeOffset GetUtcNow() => Now;
}
```

The properties `CreatedAt`/`UpdatedAt`, `IsDeleted`/`DeletedAt` and `TenantId` are described by interfaces, so that one interceptor works with all entities that implement them. `ManualClock` is a controllable clock: interceptors take the time from `TimeProvider`, not from `DateTime.UtcNow`, because otherwise the result cannot be checked by a test.

## What an interceptor is

An analogy: a customs post on a road. Every car passes through it, and the inspector may stamp, inspect the cargo or refuse passage. The driver does not have to remember the post: it always stands on the road. An **interceptor** is a class whose methods EF Core calls itself at a certain moment: before and after saving, when a command runs, when a connection opens. It is registered once in the context options:

```csharp
optionsBuilder.AddInterceptors(new AuditStampInterceptor(TimeProvider.System));
```

```mermaid
flowchart LR
    A["context.SaveChanges()"] --> I1["Interceptor:<br/>SavingChanges"]
    I1 --> C["EF Core builds and<br/>sends commands"]
    C --> I2["Interceptor:<br/>SavedChanges"]
    I2 --> R["Return to the code"]
```

For saving the base class is `SaveChangesInterceptor`. The method `SavingChanges` is called before writing, `SavedChanges` after; each has an asynchronous pair (`SavingChangesAsync`). Through `eventData.Context` the interceptor gets the context and its `ChangeTracker` ([module 08](../08-change-tracking/basics.en.md)): this is how it sees all objects about to be written.

The file `Interceptors.cs` holds all interceptors of the module, the file `Ex01_Interceptors.cs` the examples of their use:

```csharp
// Interceptors used by the examples: audit stamps, soft delete, audit log, tenant stamp, command tag, read-only guard.
// Module: entity-framework-core/16-interceptors-and-auditing
using System.Data.Common;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Examples;

// Fills CreatedAt/UpdatedAt for every IAuditable entity being saved.
public sealed class AuditStampInterceptor(TimeProvider clock) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Stamp(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Stamp(eventData.Context);
        return ValueTask.FromResult(result);
    }

    void Stamp(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        DateTime now = clock.GetUtcNow().UtcDateTime;
        foreach (var entry in context.ChangeTracker.Entries<IAuditable>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }
    }
}

// The same stamping, but only the synchronous method is overridden: SaveChangesAsync is not intercepted.
public sealed class SyncOnlyStampInterceptor(TimeProvider clock) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        foreach (var entry in eventData.Context!.ChangeTracker.Entries<IAuditable>().Where(e => e.State == EntityState.Added))
        {
            entry.Entity.CreatedAt = clock.GetUtcNow().UtcDateTime;
        }

        return result;
    }
}

// Turns Remove into an UPDATE that sets IsDeleted.
public sealed class SoftDeleteInterceptor(TimeProvider clock) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Convert(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Convert(eventData.Context);
        return ValueTask.FromResult(result);
    }

    void Convert(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        foreach (var entry in context.ChangeTracker.Entries<ISoftDeletable>().Where(e => e.State == EntityState.Deleted))
        {
            entry.State = EntityState.Modified;
            entry.Entity.IsDeleted = true;
            entry.Entity.DeletedAt = clock.GetUtcNow().UtcDateTime;
        }
    }
}

// Writes one AuditEntry per changed Note in the same SaveChanges, so both succeed or fail together.
public sealed class AuditLogInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Log(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Log(eventData.Context);
        return ValueTask.FromResult(result);
    }

    static void Log(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        List<AuditEntry> entries = [];
        foreach (var entry in context.ChangeTracker.Entries<Note>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            {
                string changes = entry.State switch
                {
                    EntityState.Added => $"Title={entry.Property(n => n.Title).CurrentValue}",
                    EntityState.Deleted => $"Title={entry.Property(n => n.Title).OriginalValue}",
                    _ => string.Join(", ", entry.Properties
                        .Where(p => p.IsModified && !Equals(p.OriginalValue, p.CurrentValue))
                        .Select(p => $"{p.Metadata.Name}: {Show(p.OriginalValue)} -> {Show(p.CurrentValue)}")),
                };

                // The key of an Added row is not known yet (generated by the database).
                string? key = entry.State == EntityState.Added ? null : entry.Entity.Id.ToString();
                entries.Add(new AuditEntry { Entity = nameof(Note), Key = key, Action = entry.State.ToString(), Changes = changes });
            }
        }

        context.Set<AuditEntry>().AddRange(entries);
    }

    // Culture-independent text, so the audit trail reads the same on every server.
    static string Show(object? value) => value is null ? "null" : Convert.ToString(value, CultureInfo.InvariantCulture)!;
}

// Sets TenantId on new rows from the context, so application code cannot forget it.
public sealed class TenantStampInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        if (eventData.Context is ITenantContext tenant)
        {
            foreach (var entry in eventData.Context.ChangeTracker.Entries<ITenantOwned>().Where(e => e.State == EntityState.Added))
            {
                entry.Entity.TenantId = tenant.TenantId;
            }
        }

        return result;
    }
}

// Appends a comment to every query so the DBA can tell where it came from; records the final text.
public sealed class CommandTagInterceptor(string tag) : DbCommandInterceptor
{
    public List<string> Commands { get; } = [];

    public override InterceptionResult<DbDataReader> ReaderExecuting(
        DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
    {
        command.CommandText = $"-- source: {tag}{Environment.NewLine}{command.CommandText}";
        Commands.Add(command.CommandText);
        return result;
    }

    // INSERT, UPDATE and DELETE (SaveChanges, ExecuteUpdate) go through ExecuteNonQuery, not through the reader.
    public override InterceptionResult<int> NonQueryExecuting(
        DbCommand command, CommandEventData eventData, InterceptionResult<int> result)
    {
        command.CommandText = $"-- source: {tag}{Environment.NewLine}{command.CommandText}";
        Commands.Add(command.CommandText);
        return result;
    }
}

// Cancels SaveChanges without an error: the caller gets 0 rows and nothing is written.
public sealed class ReadOnlyInterceptor : SaveChangesInterceptor
{
    public bool Enabled { get; set; } = true;

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        => Enabled ? InterceptionResult<int>.SuppressWithResult(0) : result;
}

// Counts saves. One instance is registered once and serves every context built from those options.
public sealed class SaveCounterInterceptor : SaveChangesInterceptor
{
    int _count;

    public int Count => _count;

    // Interlocked: several contexts may save at the same time through the same instance.
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Interlocked.Increment(ref _count);
        return result;
    }
}
```

```csharp
// Example: SaveChanges interceptors - audit stamps, soft delete, audit log, tenant stamp, read-only guard.
// Module: entity-framework-core/16-interceptors-and-auditing (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex01"
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Examples;

public static class SaveInterceptorExamples
{
    public static readonly DateTimeOffset Start = new(2026, 1, 1, 10, 0, 0, TimeSpan.Zero);

    public static Mem<NotesContext> Db(params IInterceptor[] interceptors)
        => new(o => new NotesContext(o), b => b.AddInterceptors(interceptors));

    // CreatedAt is set once, UpdatedAt on every change.
    public static (DateTime created, DateTime updated) Stamps()
    {
        var clock = new ManualClock(Start);
        using var db = Db(new AuditStampInterceptor(clock));
        using NotesContext context = db.Create();
        var note = new Note { Title = "first" };
        context.Notes.Add(note);
        context.SaveChanges();

        clock.Now = Start.AddDays(1);
        note.Title = "second";
        context.SaveChanges();
        return (note.CreatedAt, note.UpdatedAt);
    }

    // Remove() becomes UPDATE ... SET IsDeleted = 1; the global filter hides the row.
    public static (string[] visible, string[] all, bool deletedFlag) SoftDelete()
    {
        var clock = new ManualClock(Start);
        using var db = Db(new SoftDeleteInterceptor(clock));
        using NotesContext context = db.Create();
        context.Notes.AddRange(new Note { Title = "keep" }, new Note { Title = "drop" });
        context.SaveChanges();

        Note drop = context.Notes.Single(n => n.Title == "drop");
        context.Notes.Remove(drop);
        context.SaveChanges();

        string[] visible = context.Notes.OrderBy(n => n.Id).Select(n => n.Title).ToArray();
        string[] all = context.Notes.IgnoreQueryFilters(["SoftDelete"]).OrderBy(n => n.Id).Select(n => n.Title).ToArray();
        return (visible, all, drop.IsDeleted);
    }

    // The audit rows are written by the same SaveChanges as the data they describe.
    public static string[] AuditLog()
    {
        var clock = new ManualClock(Start);
        using var db = Db(new SoftDeleteInterceptor(clock), new AuditStampInterceptor(clock), new AuditLogInterceptor());
        using NotesContext context = db.Create();
        var note = new Note { Title = "draft" };
        context.Notes.Add(note);
        context.SaveChanges();

        clock.Now = Start.AddHours(1);
        note.Title = "final";
        context.SaveChanges();

        context.Notes.Remove(note);
        context.SaveChanges();
        return context.AuditEntries.OrderBy(a => a.Id).AsEnumerable().Select(a => $"{a.Action} {a.Key ?? "-"} {a.Changes}").ToArray();
    }

    // Each context stamps its own tenant and sees only its rows.
    public static (string[] t1, string[] t2, string[] everyone, string stamped) Tenants()
    {
        using var db = Db(new TenantStampInterceptor());
        using (NotesContext a = db.Create())
        {
            a.TenantId = "t1";
            a.Notes.AddRange(new Note { Title = "a1" }, new Note { Title = "a2" });
            a.SaveChanges();
        }

        using (NotesContext b = db.Create())
        {
            b.TenantId = "t2";
            b.Notes.Add(new Note { Title = "b1" });
            b.SaveChanges();
        }

        using NotesContext reader = db.Create();
        reader.TenantId = "t1";
        string[] t1 = reader.Notes.OrderBy(n => n.Id).Select(n => n.Title).ToArray();
        reader.TenantId = "t2";
        // Same context, new tenant: the filter value is re-read for each query.
        string[] t2 = reader.Notes.OrderBy(n => n.Id).Select(n => n.Title).ToArray();
        string[] everyone = reader.Notes.IgnoreQueryFilters(["Tenant"]).OrderBy(n => n.Id).Select(n => n.Title).ToArray();
        return (t1, t2, everyone, reader.Notes.IgnoreQueryFilters().Single(n => n.Title == "b1").TenantId);
    }

    // SuppressWithResult cancels the save: no exception, no row.
    public static (int returned, int rows) ReadOnly()
    {
        using var db = Db(new ReadOnlyInterceptor());
        using NotesContext context = db.Create();
        context.Notes.Add(new Note { Title = "blocked" });
        int returned = context.SaveChanges();
        return (returned, context.Notes.IgnoreQueryFilters().Count());
    }

    // Overriding only the sync method leaves SaveChangesAsync unintercepted.
    public static async Task<(bool syncStamped, bool asyncStamped)> SyncOnlyMissesAsync()
    {
        var clock = new ManualClock(Start);
        using var db = Db(new SyncOnlyStampInterceptor(clock));
        using NotesContext context = db.Create();
        var viaSync = new Note { Title = "sync" };
        context.Notes.Add(viaSync);
        context.SaveChanges();

        var viaAsync = new Note { Title = "async" };
        context.Notes.Add(viaAsync);
        await context.SaveChangesAsync();
        return (viaSync.CreatedAt != default, viaAsync.CreatedAt != default);
    }
}
```

## Timestamps

The interceptor `AuditStampInterceptor` goes through all `IAuditable` objects in the tracker: for new ones it sets `CreatedAt` and `UpdatedAt`, for changed ones only `UpdatedAt`. A part of `Program.cs`:

```csharp
using Examples;

var (created, updated) = SaveInterceptorExamples.Stamps();
Console.WriteLine($"{created:yyyy-MM-dd HH:mm} / {updated:yyyy-MM-dd HH:mm}");
```

```text
2026-01-01 10:00 / 2026-01-02 10:00
```

The method `Stamps` adds a note at 10:00 on January 1 and changes its title the next day: `CreatedAt` stayed at the first date, `UpdatedAt` moved to the second. The application code does not mention the stamps: `Add` and `SaveChanges` are enough. The time comes from `TimeProvider` (in the test it is `ManualClock`), so the result is repeatable.

## Soft delete

**Soft delete** means that instead of `DELETE` a row is marked with the flag `IsDeleted`: the data stays for recovery and history. The interceptor `SoftDeleteInterceptor` turns the state `Deleted` into `Modified` and sets the flag and the time:

```csharp
entry.State = EntityState.Modified;
entry.Entity.IsDeleted = true;
entry.Entity.DeletedAt = now;
```

So that marked rows do not get into ordinary queries, a **global query filter** is attached to the entity: a condition EF Core adds to every query on this entity. In `NotesContext` it is `HasQueryFilter("SoftDelete", n => !n.IsDeleted)` (the details of filters are in the [expert theory of module 11](../11-advanced-modeling/expert.en.md)).

```csharp
var (visible, all, flag) = SaveInterceptorExamples.SoftDelete();
Console.WriteLine($"[{string.Join(", ", visible)}] [{string.Join(", ", all)}] {flag}");
```

```text
[keep] [keep, drop] True
```

After `Remove` an ordinary query returned `[keep]`: the deleted note is hidden by the filter. A query with `IgnoreQueryFilters(["SoftDelete"])` returned both notes: the row is in place. The flag `IsDeleted` of the object is `True`. For the application code it all looks like an ordinary deletion.

## Audit log

An **audit log** is a table that records who changed what and when. If it is written by a separate call after `SaveChanges`, mismatches are possible: the data was saved but the record of it was not (or the other way round). The interceptor `AuditLogInterceptor` adds `AuditEntry` records to the context during `SavingChanges`, so they go with **the same save command, in the same transaction** ([module 10](../10-transactions/basics.en.md)): either the data and the log together, or nothing.

```csharp
foreach (var line in SaveInterceptorExamples.AuditLog())
    Console.WriteLine(line);
```

```text
Added - Title=draft
Modified 1 Title: draft -> final, UpdatedAt: 01/01/2026 10:00:00 -> 01/01/2026 11:00:00
Modified 1 DeletedAt: null -> 01/01/2026 11:00:00, IsDeleted: False -> True
```

Walk-through: three saves gave three records. The addition does not know the key (`-`): the database issues it only after the write. The edit shows which properties changed and how (`Title: draft -> final`), including the service `UpdatedAt`. The deletion is recorded as a modification: the soft-delete interceptor ran first and turned `Deleted` into `Modified` (the order of registering interceptors matters). Values are formatted independently of the server's regional settings (`CultureInfo.InvariantCulture`), so the log reads the same everywhere.

## Tenants, protection and commands

The same technique solves other cross-cutting tasks. The method `Tenants` shows **multitenancy**: several customers (tenants) share one database, and each sees only its own rows. The interceptor `TenantStampInterceptor` sets `TenantId` from the context on new rows, and the global filter `n.TenantId == TenantId` hides foreign ones:

```csharp
var t = SaveInterceptorExamples.Tenants();
Console.WriteLine($"[{string.Join(", ", t.t1)}] [{string.Join(", ", t.t2)}] [{string.Join(", ", t.everyone)}] {t.stamped}");
```

```text
[a1, a2] [b1] [a1, a2, b1] t2
```

Tenant `t1` sees its two notes, `t2` one; without the filter all three are visible, and `b1` has the tenant `t2` stamped. `ReadOnlyInterceptor` returns `SuppressWithResult(0)`: the save is cancelled without an exception (the result `(0, 0)`: `SaveChanges` returned `0` and there are no rows in the database); this is how a "read-only" mode is made. Finally, `CommandTagInterceptor` (from `Ex02_CommandsAndEvents.cs`) appends a comment about the source to every command, so the database administrator can see where a query came from: `(1, True, -- source: learn-app)`.

## What an interceptor does not always do

An interceptor fires only on the paths it covers. Two typical traps:

```csharp
Console.WriteLine(await SaveInterceptorExamples.SyncOnlyMissesAsync());
Console.WriteLine(CommandAndEventExamples.ExecuteUpdateBypass());
```

```text
(True, False)
(False, 1)
```

- `(True, False)`: the interceptor `SyncOnlyStampInterceptor` overrides only the synchronous `SavingChanges`. The stamp was set on `SaveChanges()` and **was not set** on `await SaveChangesAsync()`. The rule: override both the synchronous and the asynchronous versions.
- `(False, 1)`: `ExecuteUpdate` does not go through `SaveChanges`, so the stamp interceptor was not called (`False`: `UpdatedAt` did not change), while the command interceptor fired (`1` `UPDATE` command). Bulk operations must be handled separately (in SQL or through a command interceptor): see [expert](expert.en.md).

An interceptor is registered for the context options as a whole, not for individual queries; one instance serves all contexts built from those options, so its state must be thread-safe.

## When to use

| Scenario | What to take |
|---|---|
| `CreatedAt`/`UpdatedAt` stamps on all tables | `SaveChangesInterceptor` + an interface |
| "Deleted" records must be recoverable | soft delete: an interceptor + a global filter |
| A "who changed what" log | an interceptor writing in the same transaction |
| Several customers in one database | `TenantId` + a filter + an interceptor |
| Logging, comments, command retries | `DbCommandInterceptor` |
| A one-off rule in one place | ordinary code, no interceptor needed |
| Behaviour must hold in SQL scripts and outside the application too | database triggers |

| Criterion | EF Core interceptor | DB trigger | Code in a service |
|---|---|---|---|
| Where it lives | in the application | in the database | in the application, in every place |
| Sees changes made outside the application | no | yes | no |
| Covers `ExecuteUpdate` / raw SQL | no (for `SaveChanges`) | yes | no |
| Versioning and testing | with the code | separate, harder | with the code |
| Risk of forgetting the rule | low | none | high |

Similar techniques in other technologies: `SaveChanges` events in Entity Framework 6, `@PrePersist`/`@PreUpdate` in JPA, middleware and signals (`post_save`) in Django.

## Try it yourself

<details>
<summary>1. What happens if <code>AuditStampInterceptor</code> is registered and <code>ExecuteUpdate</code> is called for notes?</summary>

The stamps are not updated: `ExecuteUpdate` bypasses `SaveChanges`, and `SavingChanges` is not called (the result of `ExecuteUpdateBypass` is `False`). The time must be set right in the command's `SetProperty`.

</details>

<details>
<summary>2. What does <code>SaveChanges()</code> return with <code>ReadOnlyInterceptor</code> if one note is added?</summary>

`0`, with no exception: `SuppressWithResult(0)` cancels the save. The note does not reach the database (`(0, 0)`).

</details>

<details>
<summary>3. Why does the audit entry of an added record have no key?</summary>

The key is issued by the database on insert, and the interceptor works before it: at the moment of `SavingChanges` the new note's `Id` is still `0`. To record the key, the log is completed after the save (`SavedChanges`) or a key issued by the application (for example, a `Guid`) is used.

</details>

## Common beginner mistakes

- ❌ Override only `SavingChanges` without `SavingChangesAsync` → ✅ implement both versions.
- ❌ Take the time from `DateTime.UtcNow` inside an interceptor → ✅ `TimeProvider`, so that a test can replace the clock.
- ❌ Keep mutable state in an interceptor without protection → ✅ one instance serves many contexts: use `Interlocked` or make it stateless.
- ❌ Expect an interceptor to fire on `ExecuteUpdate` → ✅ handle bulk operations separately.
- ❌ Soft delete without a global filter → ✅ otherwise "deleted" rows get into queries.
- ❌ Write the audit log with a separate `SaveChanges` → ✅ in the same save, so the data and the log are consistent.

## Summary

- An interceptor is a class EF Core calls itself before and after saving, when running commands and at other points; it is registered once in the context options.
- `SaveChangesInterceptor` lets you change objects in the tracker before writing: timestamps, soft delete, a log, a tenant.
- An audit log added in `SavingChanges` is saved in one transaction with the data.
- An interceptor does not see `ExecuteUpdate`/`ExecuteDelete`, nor the synchronous path if the asynchronous one is not overridden.
- The time is taken from `TimeProvider`, and the state of an interceptor is made safe for parallel contexts.

**Next:** cross-cutting rules are moved out of application code. How to organize the application code itself around `DbContext` (repositories, aggregates, layer boundaries) is in [patterns and architecture](../17-patterns-and-architecture/basics.en.md).

## Related materials

- [Module overview](overview.en.md)
- Next level: [advanced](advanced.en.md): audit log, tenants, commands, events
- Before: [15 · Internals](../15-internals/basics.en.md)
- Next module: [17 · Patterns and architecture](../17-patterns-and-architecture/basics.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)

## Sources

- [Interceptors](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/interceptors)
- [Global query filters](https://learn.microsoft.com/en-us/ef/core/querying/filters)
