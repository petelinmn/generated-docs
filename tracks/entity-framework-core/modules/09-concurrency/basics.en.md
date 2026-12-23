---
title: "Concurrency: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 09-concurrency
part: 2
tags: [ef-core, concurrency, optimistic-concurrency, concurrency-token, lost-update]
versions: "EF Core 11.0, .NET 11 (code verified on EF Core 10.0 and the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Concurrency: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Saving data](../04-saving-data/basics.en.md), [08 · Change tracking](../08-change-tracking/basics.en.md) · **Time:** ~2 h

## What this module is about

[Module 08](../08-change-tracking/basics.en.md) showed that a context keeps a copy of the data and does not know that another user changed the row. While an application serves one user, this goes unnoticed. In a web service two operations on one row are normal, and without protection one of them silently overwrites the other. This module shows how EF Core detects such a collision and what to do afterwards.

The module answers these questions:

1. **What a lost update is** and why it is dangerous.
2. **What optimistic concurrency is** and what a concurrency token is.
3. **What a conflict looks like** in code and in SQL.
4. **How to resolve it**: take the database data, keep your own, or merge.

After the module you can protect a changeable row from lost updates and handle a conflict. The next step is [transactions](../10-transactions/basics.en.md): how to join several operations so that they run completely or not at all.

## Preparation

The project from [module 01](../01-orm-and-dbcontext/basics.en.md#preparation) with the package `Microsoft.EntityFrameworkCore.Sqlite` is needed. The model of this module is bank accounts: the file `Bank.cs` ([code/Examples/Bank.cs](code/Examples/Bank.cs)) contains the entities `Account` and `Ticket`, the context `BankContext` and the class `BankDatabase`, which creates an in-memory database with two accounts (`Ada`: 100, `Linus`: 50) and one ticket. Put `Bank.cs`, `Ex02_Conflict.cs` and `Ex03_Resolution.cs` next to `Program.cs`; tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). Each example gets a fresh database.

```csharp
// Model for the concurrency module: accounts guarded by concurrency tokens.
// Module: entity-framework-core/09-concurrency
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Account
{
    public int Id { get; set; }

    public required string Owner { get; set; }

    // A concurrency token: every UPDATE/DELETE adds "AND Balance = <original value>" to its WHERE.
    public decimal Balance { get; set; }

    public string? Note { get; set; }
}

// SQLite has no automatic row version, so this entity keeps its own counter that the application bumps.
public class Ticket
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public int Version { get; set; }
}

public class BankContext(DbContextOptions<BankContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();

    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>().Property(a => a.Balance).IsConcurrencyToken();
        modelBuilder.Entity<Ticket>().Property(t => t.Version).IsConcurrencyToken();
    }
}

public sealed class BankDatabase : IDisposable
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");

    public BankDatabase()
    {
        _connection.Open();
        using BankContext context = CreateContext();
        context.Database.EnsureCreated();
        context.Accounts.AddRange(new Account { Owner = "Ada", Balance = 100m }, new Account { Owner = "Linus", Balance = 50m });
        context.Tickets.Add(new Ticket { Title = "Bug", Version = 1 });
        context.SaveChanges();
    }

    public BankContext CreateContext(Action<string>? log = null)
    {
        DbContextOptionsBuilder<BankContext> builder = new DbContextOptionsBuilder<BankContext>().UseSqlite(_connection);
        if (log is not null)
        {
            builder.LogTo(log, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted]);
        }

        return new BankContext(builder.Options);
    }

    public decimal BalanceOf(string owner)
    {
        using BankContext context = CreateContext();
        return context.Accounts.Single(a => a.Owner == owner).Balance;
    }

    public void Dispose() => _connection.Dispose();
}
```

## The lost update

An analogy: two editors edit one article on copies of the file. The first adds a paragraph and saves; the second, not seeing it, fixes a typo and saves their whole copy: the first one's paragraph is gone. The same happens with data: two users opened one account with a balance of 100; the first added 10, the second 20. Each read `100`, the first wrote `110`, the second `120`, and the second `UPDATE` overwrote the first change. The correct total is `130`. Such an error is called a **lost update**; it raises no exceptions and is invisible in the log.

```mermaid
sequenceDiagram
    participant A as User A
    participant DB as Database
    participant B as User B
    A->>DB: read balance (100)
    B->>DB: read balance (100)
    A->>DB: write 110
    B->>DB: write 120 (overwrites 110)
```

There are two approaches. **Pessimistic**: lock the row for the time the user works; the others wait. **Optimistic**: do not lock, but at write time check whether the row has changed since it was read. EF Core supports the second out of the box: locks held while a human works scale badly, and in most systems conflicts are rare.

## The concurrency token

The property by which EF Core checks "the row has not changed" is called a **concurrency token**. In `Bank.cs` it is `Balance`:

```csharp
modelBuilder.Entity<Account>().Property(a => a.Balance).IsConcurrencyToken();
// or [ConcurrencyCheck] on the property
```

On update EF Core remembers the token value read from the database and adds it to the `WHERE` condition. The file `Ex02_Conflict.cs`:

```csharp
// Example: a lost update that EF Core detects with a concurrency token.
// Module: entity-framework-core/09-concurrency (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class Conflict
{
    // Two users load the same account; the second save fails because the balance changed under it.
    public static (string exception, decimal balance) SecondWriterFails(BankDatabase db)
    {
        using BankContext first = db.CreateContext();
        using BankContext second = db.CreateContext();
        Account a1 = first.Accounts.Single(a => a.Owner == "Ada");
        Account a2 = second.Accounts.Single(a => a.Owner == "Ada");

        a1.Balance += 10;
        first.SaveChanges();

        a2.Balance += 20;
        string name;
        try
        {
            second.SaveChanges();
            name = "none";
        }
        catch (DbUpdateConcurrencyException)
        {
            name = nameof(DbUpdateConcurrencyException);
        }

        return (name, db.BalanceOf("Ada"));
    }

    // The token joins the WHERE clause: this is how the conflict is noticed.
    public static string UpdateSql(BankDatabase db)
    {
        var log = new List<string>();
        using BankContext context = db.CreateContext(log.Add);
        Account ada = context.Accounts.Single(a => a.Owner == "Ada");
        ada.Balance += 1;
        log.Clear();
        context.SaveChanges();
        return string.Join(' ', log.Single().Split('\n').Skip(1).Select(l => l.Trim()));
    }

    // The token is checked for every UPDATE of the row: changing only another column conflicts as well.
    public static (bool failed, string? note) NonTokenColumn(BankDatabase db)
    {
        using BankContext first = db.CreateContext();
        using BankContext second = db.CreateContext();
        Account a1 = first.Accounts.Single(a => a.Owner == "Ada");
        Account a2 = second.Accounts.Single(a => a.Owner == "Ada");

        a1.Balance += 10;
        first.SaveChanges();

        a2.Note = "vip";
        bool failed = false;
        try
        {
            second.SaveChanges();
        }
        catch (DbUpdateConcurrencyException)
        {
            failed = true;
        }

        using BankContext fresh = db.CreateContext();
        return (failed, fresh.Accounts.Single(a => a.Owner == "Ada").Note);
    }
}
```

A part of `Program.cs`:

```csharp
using Examples;

static BankDatabase Fresh() => new();

using (var db = Fresh()) Console.WriteLine(Conflict.SecondWriterFails(db));
using (var db = Fresh()) Console.WriteLine(Conflict.UpdateSql(db));
using (var db = Fresh()) Console.WriteLine(Conflict.NonTokenColumn(db));
```

```text
(DbUpdateConcurrencyException, 110.0)
Executed DbCommand (0ms) [Parameters=[@p1='?' (DbType = Int32), @p0='?' (DbType = Decimal), @p2='?' (DbType = Decimal)], CommandType='Text', CommandTimeout='30'] UPDATE "Accounts" SET "Balance" = @p0 WHERE "Id" = @p1 AND "Balance" = @p2 RETURNING 1;
(True, )
```

Walk-through:

- `(DbUpdateConcurrencyException, 110.0)`. Both contexts read `100`. The first wrote `110`. The second tried to write `120`, but the condition `WHERE "Balance" = 100` matches nothing: the row already holds `110`. **0 rows** were affected, and EF Core threw `DbUpdateConcurrencyException`. The database holds `110`: nothing was lost silently.
- The second line shows the command: `UPDATE "Accounts" SET "Balance" = @p0 WHERE "Id" = @p1 AND "Balance" = @p2`. The parameter `@p2` is the original token value. This is how the conflict is detected: if somebody else changed the row, `WHERE` does not find it.
- `(True, )`: the second writer changed only `Note`, not `Balance`, yet a conflict still occurred, and the note was not saved (empty). The token is part of the `WHERE` of **any** `UPDATE` and `DELETE` of this row, not only those that change the token itself.

When the database has no suitable automatic version counter, any property can be a token. In SQL Server a `rowversion` column (`[Timestamp]`) is usually added for this; the server increases it on every write. SQLite has no such column, so in `Bank.cs` the entity `Ticket` keeps its own counter `Version`, which the application increases by hand (see [advanced](advanced.en.md)).

## What to do with the exception

The exception is not a failure but a normal situation: "the data changed while you were editing it". You must decide whose data wins. Three basic strategies (details in [advanced](advanced.en.md)):

| Strategy | What happens | When |
|---|---|---|
| Database wins | drop your edits, re-read the row (`Reload`) | the user just has to see fresh data and retry |
| Client wins | accept the database values as the originals and write yours over them | the user has the last word, others' edits do not matter |
| Merge | apply your delta to the current database value | balances, counters: both edits matter |

The simplest strategy, database wins, from `Ex03_Resolution.cs`:

```csharp
// Simulates a competitor that changes the balance between our read and our write.
static void Competitor(BankDatabase db, decimal delta)
{
    using BankContext other = db.CreateContext();
    other.Accounts.Single(a => a.Owner == "Ada").Balance += delta;
    other.SaveChanges();
}

// Database wins: drop our change and take the current row.
public static decimal DatabaseWins(BankDatabase db)
{
    using BankContext context = db.CreateContext();
    Account ada = context.Accounts.Single(a => a.Owner == "Ada");
    ada.Balance += 20;
    Competitor(db, 10);
    try
    {
        context.SaveChanges();
    }
    catch (DbUpdateConcurrencyException e)
    {
        e.Entries.Single().Reload();
    }

    return ada.Balance;
}
```

```csharp
using (var db = Fresh()) Console.WriteLine(Resolution.DatabaseWins(db));
```

```text
110.0
```

While `context` held the account at `100` and added `20`, a competitor wrote `110`. `SaveChanges` threw the exception, `e.Entries` holds the entry that caused it, and `Reload` (from [module 08](../08-change-tracking/basics.en.md#re-reading-an-object-reload)) replaced the values with the database data: `110`, our `+20` is dropped. In a real application the user is then shown a message "the data changed, please retry".

## When to use

| Scenario | What to take |
|---|---|
| Users edit the same rows (profile, document, order) | optimistic concurrency with a token |
| Balance, stock, counter: the sum of all changes is needed | an atomic update in SQL (`ExecuteUpdate`) or a merge on retry |
| Conflicts are almost never | optimistic: does not lock, does not slow down |
| Conflicts are constant and a retry is expensive | pessimistic locks (`SELECT ... FOR UPDATE`) through [raw SQL](../12-raw-sql/basics.en.md) |
| The row is never edited concurrently (a reference table) | no token needed |

| Criterion | Optimistic (token) | Pessimistic (lock) | Atomic `UPDATE` |
|---|---|---|---|
| Blocks others | no | yes, while the work lasts | for one command |
| Detects the conflict | yes, by an exception | does not occur, but others wait | does not occur |
| Suits long operations (a form in a browser) | yes | no | no |
| Needs handling | exception and a strategy | timeouts, deadlocks | none |
| Support in EF Core | built in | through raw SQL | `ExecuteUpdate` |

The general question of transaction isolation and locks is in [module 10](../10-transactions/basics.en.md) and in the [SQL](../../../sql/overview.en.md) track; the same idea "check the version on write" exists in HTTP as the `ETag` and `If-Match` headers.

## Try it yourself

<details>
<summary>1. What happens if <code>IsConcurrencyToken()</code> is removed from <code>Balance</code> and <code>SecondWriterFails</code> is repeated?</summary>

There is no exception: the `UPDATE` has only `WHERE "Id" = @p1`, affects one row, and the second writer silently writes `120`. The first balance is overwritten: this is the lost update.

</details>

<details>
<summary>2. The first context changes <code>Note</code>, the second changes <code>Balance</code>. Is there a conflict?</summary>

No. The first `UPDATE ... SET Note ... WHERE Balance = 100` passes and does not change `Balance`, so the second `UPDATE ... SET Balance ... WHERE Balance = 100` also finds the row (a run gave the balance `105`, no conflict). A conflict would occur only if somebody managed to change `Balance` before the second write.

</details>

<details>
<summary>3. What does <code>Reload</code> do in the "database wins" strategy if a competitor deleted the row?</summary>

The row cannot be re-read because it does not exist: `GetDatabaseValues()` returns `null`, and `Reload` of a deleted row turns the object `Detached`. So the conflict-handling code must treat "row deleted" separately ([advanced](advanced.en.md)).

</details>

## Common beginner mistakes

- ❌ Not set a token and get lost updates → ✅ add it to the changeable data (balance, version, row version).
- ❌ Catch the exception and repeat the write "as is" → ✅ decide whose data wins, or re-read and apply the change again.
- ❌ Assume the token protects only its own column → ✅ it is checked on any `UPDATE`/`DELETE` of the row.
- ❌ Show the user "error 500" on a conflict → ✅ say the data changed and offer a retry.
- ❌ Use a token for heavily loaded counters → ✅ an atomic `UPDATE` computed in SQL.

## Summary

- A lost update is a silent loss of another's edit when a row is changed at the same time.
- Optimistic concurrency does not lock; it checks on write that the row has not changed.
- A concurrency token (`IsConcurrencyToken`, `[ConcurrencyCheck]`, `rowversion`) goes into the `WHERE` of every `UPDATE` and `DELETE` of the row.
- A conflict is `DbUpdateConcurrencyException`: 0 affected rows; the database keeps the result of the winning writer.
- Resolution is a conscious choice: database wins, client wins or merge.

**Next:** EF Core already saves several changes at once in one transaction. How to manage it yourself, join several `SaveChanges` and choose an isolation level is in [transactions](../10-transactions/basics.en.md).

## Related materials

- [Module overview](overview.en.md)
- Next level: [advanced](advanced.en.md): resolution strategies, `rowversion`, retry
- Before: [08 · Change tracking](../08-change-tracking/basics.en.md)
- Next module: [10 · Transactions](../10-transactions/basics.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [C# · Concurrency (threads and synchronization)](../../../csharp/modules/18-concurrency/overview.en.md)

## Sources

- [Handling Concurrency Conflicts](https://learn.microsoft.com/en-us/ef/core/saving/concurrency)
- [Concurrency Tokens](https://learn.microsoft.com/en-us/ef/core/modeling/concurrency)
