---
title: "Migrations in production: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 18-migrations-in-production
part: 3
tags: [ef-core, migrations, production, expand-contract, idempotent-script, migration-bundle]
versions: "EF Core 11.0, .NET 11 (code verified on EF Core 10.0 and the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Migrations in production: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Migrations](../06-migrations/basics.en.md), [10 · Transactions](../10-transactions/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 06](../06-migrations/basics.en.md) migrations were applied with `dotnet ef database update` on a developer's machine: the database is a test one, and stopping it is no problem. In production everything is different. The database is changed by a deployment pipeline, not a person; several application instances run at once; the database holds millions of rows; a mistake costs money. This module shows how to apply migrations safely and how to change the schema without stopping the application.

The module answers these questions:

1. **How production differs** from a development environment as far as migrations go.
2. **In which ways migrations are applied** and which to choose.
3. **How to check a migration before the rollout** (a script, a list of applied ones).
4. **How to rename a column without stopping** the application (expand/contract).
5. **What providers cannot do** and why checking must happen on the target DBMS.

After the module you can roll out a schema change without losing data or stopping the service. This is the last module of the track; next come its [quiz](quiz.en.md) and [exercises](exercises.en.md).

## Preparation

The project from [module 01](../01-orm-and-dbcontext/basics.en.md#preparation) with the package `Microsoft.EntityFrameworkCore.Sqlite` is needed. Put the files `Schema.cs` and `Ex01_ExpandContract.cs` from [code/Examples/](code/Examples/) next to `Program.cs`; tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). The migrations in `Schema.cs` are written by hand (so as not to depend on the `dotnet ef` tool) and change the table `Customers`: they rename the column `Name` to `FullName`. The migration code reads like the generated one from [module 06](../06-migrations/basics.en.md): `Up` applies the change, `Down` reverts it. All contexts of the different "application versions" work on a shared connection, imitating one live database:

```csharp
// Schema used by the examples: hand-written migrations for a Customers table that renames Name to FullName.
// Module: entity-framework-core/18-migrations-in-production
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Examples;

// The context the migrations belong to; its model describes the final schema.
public class SchemaContext(DbContextOptions<SchemaContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
}

public class Customer
{
    public int Id { get; set; }

    public required string FullName { get; set; }
}

// Stage 1 application: knows only Name.
public class OldAppContext(DbContextOptions<OldAppContext> options) : DbContext(options)
{
    public DbSet<OldCustomer> Customers => Set<OldCustomer>();
}

public class OldCustomer
{
    public int Id { get; set; }

    public required string Name { get; set; }
}

// Stage 2 application (the "expand" release): writes both columns.
public class BridgeAppContext(DbContextOptions<BridgeAppContext> options) : DbContext(options)
{
    public DbSet<BridgeCustomer> Customers => Set<BridgeCustomer>();
}

public class BridgeCustomer
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? FullName { get; set; }
}

public static class Ids
{
    public const string Create = "20260101000000_Create";
    public const string Expand = "20260102000000_AddFullName";
    public const string Contract = "20260103000000_DropName";
}

[DbContext(typeof(SchemaContext))]
[Migration(Ids.Create)]
public class M001_Create : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
        => migrationBuilder.CreateTable(
            name: "Customers",
            columns: table => new
            {
                Id = table.Column<int>(nullable: false).Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(nullable: false),
            },
            constraints: table => table.PrimaryKey("PK_Customers", c => c.Id));

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable("Customers");
}

// Expand: add the new column as nullable (cheap, old code keeps working) and copy the data.
[DbContext(typeof(SchemaContext))]
[Migration(Ids.Expand)]
public class M002_AddFullName : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(name: "FullName", table: "Customers", nullable: true);
        migrationBuilder.Sql("UPDATE Customers SET FullName = Name");
    }

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropColumn("FullName", "Customers");
}

// Contract: remove the old column once no running version reads it.
[DbContext(typeof(SchemaContext))]
[Migration(Ids.Contract)]
public class M003_DropName : Migration
{
    // The EF Core SQLite provider needs the model to rebuild a table for DropColumn; these hand-written
    // migrations have none, so the provider-specific statement is written directly.
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.Sql("ALTER TABLE Customers DROP COLUMN Name");

    // Down cannot bring the data back: it only restores the column's shape.
    protected override void Down(MigrationBuilder migrationBuilder)
        => migrationBuilder.AddColumn<string>(name: "Name", table: "Customers", nullable: false, defaultValue: "");
}

// A database that lives as long as the helper; contexts of every stage share its connection.
public sealed class MigratedDb : IDisposable
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");

    public MigratedDb() => _connection.Open();

    public SqliteConnection Connection => _connection;

    public SchemaContext Schema()
    {
        return new SchemaContext(new DbContextOptionsBuilder<SchemaContext>().UseSqlite(_connection).Options);
    }

    public TContext App<TContext>() where TContext : DbContext
        => (TContext)Activator.CreateInstance(typeof(TContext), new DbContextOptionsBuilder<TContext>().UseSqlite(_connection).Options)!;

    // Migrate up (or down) to a target migration; null means the latest.
    public void MigrateTo(string? target)
    {
        using SchemaContext context = Schema();
        IMigrator migrator = context.GetService<IMigrator>();
        migrator.Migrate(target);
    }

    public string[] Columns()
    {
        using SchemaContext context = Schema();
        return context.Database.SqlQueryRaw<string>("SELECT name AS \"Value\" FROM pragma_table_info('Customers') ORDER BY cid").ToArray();
    }

    public void Dispose() => _connection.Dispose();
}
```

## What makes production different

An analogy: road repair. On an empty street (development) you can close the traffic, dig it up and pave it. On a highway (production) repair goes lane by lane, letting traffic pass, and the detour scheme is checked beforehand. For migrations this means four differences:

- **Automation.** The database is changed by a rollout pipeline with a separate account, not by a person with a laptop.
- **Pre-checking.** The change is reviewed in advance (a script), not "seen along the way".
- **Parallel versions.** During a rollout the old and the new application versions work with one database at the same time.
- **Ability to fix.** A plan for rollback or "fixing forward" is needed in case of a mistake.

## Ways to apply migrations

| Way | When | Command or call |
|---|---|---|
| A migration bundle | an automatic rollout | `dotnet ef migrations bundle --output artifacts/efbundle`, run `efbundle --connection "..."` |
| An SQL script | review, editing or handing to a DBA is needed | `dotnet ef migrations script --idempotent --output artifacts/migrations.sql` |
| `dotnet ef database update` | development | not suitable for managing production |
| `Migrate()` at application start | prototypes; in production with care | `context.Database.Migrate()` |

A bundle is an executable with the migrations: it is built at the build stage and run at the rollout stage, needing neither sources nor the SDK. An idempotent script checks the table `__EFMigrationsHistory` for what is already applied and runs only what is missing: the same script is safe to run again. The EF Core documentation advises not to run migrations from the entry point of every application replica (two replicas would start changing the schema simultaneously) and to apply them with a separate account that has rights on the schema, not with the account of the application itself, which should have minimal rights.

## A script between two migrations

A script that can be read before the rollout is built between two migrations: `dotnet ef migrations script AddNewTables AddAuditTable`; if `from` is newer than `to`, the result is a rollback script. The service `IMigrator` does the same in code. The file `Ex01_ExpandContract.cs`:

```csharp
// Example: a zero-downtime rename (expand, migrate, contract), the cost of Down, and scripts.
// Module: entity-framework-core/18-migrations-in-production (basics, advanced, expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ex01"
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Examples;

public static class ExpandContractExamples
{
    // Three releases against one live database: old app, bridge app, new app.
    public static (string[] afterExpand, string[] oldAppSees, string[] newAppSees, string[] afterContract) RenameColumn()
    {
        using var db = new MigratedDb();
        db.MigrateTo(Ids.Create);
        using (OldAppContext old = db.App<OldAppContext>())
        {
            old.Customers.Add(new OldCustomer { Name = "Ada" });
            old.SaveChanges();
        }

        // Expand: the old release is still running and does not notice the new column.
        db.MigrateTo(Ids.Expand);
        string[] afterExpand = db.Columns();
        using (OldAppContext old = db.App<OldAppContext>())
        {
            old.Customers.Add(new OldCustomer { Name = "Linus" });
            old.SaveChanges();
        }

        // The bridge release writes both columns, so new rows are complete in both.
        using (BridgeAppContext bridge = db.App<BridgeAppContext>())
        {
            bridge.Customers.Add(new BridgeCustomer { Name = "Grace", FullName = "Grace" });
            bridge.SaveChanges();
        }

        string[] oldAppSees;
        using (OldAppContext old = db.App<OldAppContext>())
        {
            oldAppSees = old.Customers.OrderBy(c => c.Id).Select(c => c.Name).ToArray();
        }

        // Rows the old release wrote after the migration still need the copy: a second backfill.
        using (BridgeAppContext bridge = db.App<BridgeAppContext>())
        {
            bridge.Customers.Where(c => c.FullName == null).ExecuteUpdate(s => s.SetProperty(c => c.FullName, c => c.Name));
        }

        // Contract: the old columns go away only after the old release is retired.
        db.MigrateTo(Ids.Contract);
        string[] afterContract = db.Columns();
        using SchemaContext schema = db.Schema();
        string[] newAppSees = schema.Customers.OrderBy(c => c.Id).Select(c => c.FullName).ToArray();
        return (afterExpand, oldAppSees, newAppSees, afterContract);
    }

    // Contracting too early breaks the release that is still running.
    public static string ContractTooEarly()
    {
        using var db = new MigratedDb();
        db.MigrateTo(null);
        using OldAppContext old = db.App<OldAppContext>();
        try
        {
            _ = old.Customers.ToList();
            return "no error";
        }
        catch (Microsoft.Data.Sqlite.SqliteException e)
        {
            return e.Message;
        }
    }

    // Down brings back the column's shape, not its data.
    public static (string[] before, string[] after) DownLosesData()
    {
        using var db = new MigratedDb();
        db.MigrateTo(Ids.Expand);
        using (SchemaContext context = db.Schema())
        {
            context.Database.ExecuteSql($"INSERT INTO Customers (Name, FullName) VALUES ('Ada', 'Ada')");
        }

        string[] before = ReadName(db);
        db.MigrateTo(Ids.Contract);
        db.MigrateTo(Ids.Expand);
        return (before, ReadName(db));
    }

    static string[] ReadName(MigratedDb db)
    {
        using SchemaContext context = db.Schema();
        return context.Database.SqlQueryRaw<string>("SELECT Name AS \"Value\" FROM Customers").ToArray();
    }

    // The migration list: what is applied and what is pending.
    public static (string[] applied, string[] pending) Status()
    {
        using var db = new MigratedDb();
        db.MigrateTo(Ids.Expand);
        using SchemaContext context = db.Schema();
        return (context.Database.GetAppliedMigrations().ToArray(), context.Database.GetPendingMigrations().ToArray());
    }

    // The script between two migrations: what a DBA would review before the release.
    public static string[] ScriptBetween()
    {
        using var db = new MigratedDb();
        using SchemaContext context = db.Schema();
        IMigrator migrator = context.GetService<IMigrator>();
        string script = migrator.GenerateScript(Ids.Create, Ids.Contract);
        return script.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0 && !l.StartsWith("--")).ToArray();
    }

    // Not every provider can write an idempotent script.
    public static string IdempotentOnSqlite()
    {
        using var db = new MigratedDb();
        using SchemaContext context = db.Schema();
        IMigrator migrator = context.GetService<IMigrator>();
        try
        {
            migrator.GenerateScript(Ids.Create, Ids.Expand, MigrationsSqlGenerationOptions.Idempotent);
            return "generated";
        }
        catch (NotSupportedException e)
        {
            return e.Message;
        }
    }
}
```

A part of `Program.cs`:

```csharp
using Examples;

foreach (var line in ExpandContractExamples.ScriptBetween())
    Console.WriteLine(line);
```

```text
BEGIN TRANSACTION;
ALTER TABLE "Customers" ADD "FullName" TEXT NULL;
UPDATE Customers SET FullName = Name
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20260102000000_AddFullName', '<EF Core version>');
COMMIT;
BEGIN TRANSACTION;
ALTER TABLE Customers DROP COLUMN Name
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20260103000000_DropName', '<EF Core version>');
COMMIT;
```

Walk-through. The script between the migrations `Create` and `DropName` holds two migrations, each wrapped in its own transaction ([module 10](../10-transactions/basics.en.md)): if one fails to apply, only it is rolled back. The `INSERT INTO "__EFMigrationsHistory"` lines record the applied migration (`<EF Core version>` is the package version; yours will differ); a person reads such a script before the rollout. Empty lines and comments are omitted from the output.

## Which migrations are applied

Before and after a rollout it is useful to know the state of the database:

```csharp
var (applied, pending) = ExpandContractExamples.Status();
Console.WriteLine($"[{string.Join(", ", applied)}] [{string.Join(", ", pending)}]");
```

```text
[20260101000000_Create, 20260102000000_AddFullName] [20260103000000_DropName]
```

`GetAppliedMigrations()` returned the applied ones (`Create`, `AddFullName`), `GetPendingMigrations()` the pending one (`DropName`). The list of pending migrations helps decide whether anything has to be run.

## Renaming a column without stopping

A plain rename (`RenameColumn`) is dangerous in production: during a rollout the old application version still reads `Name` while the new one already expects `FullName`. If the column is renamed with one migration, one of the versions will certainly break. The safe path is called **expand/contract**: the change is split into several compatible steps, each of which works with both the old and the new application version.

```mermaid
flowchart LR
    A["Release 1: expand<br/>add FullName,<br/>copy the data"] --> B["Release 2: bridge<br/>the application writes<br/>both columns"] --> C["Release 3: contract<br/>drop Name when<br/>the old version is gone"]
```

The method `RenameColumn` plays all three releases on one database:

```csharp
var (afterExpand, oldAppSees, newAppSees, afterContract) = ExpandContractExamples.RenameColumn();
Console.WriteLine($"[{string.Join(", ", afterExpand)}]");
Console.WriteLine($"[{string.Join(", ", oldAppSees)}]");
Console.WriteLine($"[{string.Join(", ", newAppSees)}]");
Console.WriteLine($"[{string.Join(", ", afterContract)}]");
```

```text
[Id, Name, FullName]
[Ada, Linus, Grace]
[Ada, Linus, Grace]
[Id, FullName]
```

Walk-through, line by line:

1. `[Id, Name, FullName]`: after the first migration (**expand**) the table has both columns: `FullName` was added as optional (`NULL`), which is a cheap operation, and the old application version does not notice it. The data was copied with `UPDATE Customers SET FullName = Name`.
2. `[Ada, Linus, Grace]`: the old version still sees all three rows through `Name`, including the one added by the bridge version (`Grace`): the bridge version writes **both** columns.
3. `[Ada, Linus, Grace]`: the new version reads the same names from `FullName`. The row `Linus` was added by the old application after the copy, so its `FullName` was empty; it was fixed by a repeated data transfer (`ExecuteUpdate` with the condition `FullName == null`).
4. `[Id, FullName]`: in the third step (**contract**) the old column `Name` was dropped when the old version is no longer running.

If `Name` is dropped too early, while the old version still runs, it breaks at once:

```csharp
Console.WriteLine(ExpandContractExamples.ContractTooEarly());
```

```text
SQLite Error 1: 'no such column: c.Name'.
```

Now about rollback. The `Down` method of the migration `DropName` brings back the shape of the column but not the data:

```csharp
var (before, after) = ExpandContractExamples.DownLosesData();
Console.WriteLine($"[{string.Join(", ", before)}] [{string.Join(", ", after)}]");
```

```text
[Ada] []
```

Before the rollback `Name` held `Ada`. After `DropName` and the return through `Down` the column came back but with the default value: instead of `Ada` it holds an empty string (`[]` in the output is one element `""`). The database no longer has the original data. So a rollback that drops columns cannot be considered a data rollback: a backup is made before such migrations, and production is more often fixed with a new migration forward.

## Capabilities depend on the provider

An idempotent script is not supported by SQLite:

```csharp
Console.WriteLine(ExpandContractExamples.IdempotentOnSqlite());
```

```text
Generating idempotent scripts for migrations is not currently supported for SQLite. See https://go.microsoft.com/fwlink/?LinkId=723262 for more information and examples.
```

Other providers have their own capabilities; check the provider's documentation. So checking migrations only on SQLite does not replace checking on the target server (see [testing](../14-testing/basics.en.md)): types, locks during `ALTER TABLE` and DDL transaction support differ between DBMSs.

## When to use

| Situation | What to take |
|---|---|
| An automatic rollout in a pipeline | a migration bundle as a separate step |
| A DBA must review the changes | an idempotent SQL script |
| Local development, test databases | `dotnet ef database update` |
| A prototype with one replica | `Migrate()` at start (deliberately) |
| Renaming or dropping a column under live load | expand/contract over several releases |
| A big table, a long operation | batches and maintenance windows ([advanced](advanced.en.md)) |
| The service may be stopped during the rollout | one migration and a stop (simpler) |

| Criterion | Bundle | SQL script | `Migrate()` at start |
|---|---|---|---|
| SDK needed on the server | no | no | no (application code) |
| Can be reviewed before the rollout | no | yes | no |
| Automation | high | medium | high |
| Race risk between replicas | none (one run) | none | yes |
| Rights | a separate account | a separate one | the application account (excessive rights) |

Different deployment approaches (blue/green, staged rollouts) are described in the [CI/CD](../../../cicd/modules/11-deployment-strategies/overview.en.md) track; why schema and code are rolled out separately is in the [system design](../../../system-design/overview.en.md) track. In Django and Rails the same steps are called "safe migrations", and tools like Flyway and Liquibase play this role for scripts in the Java world.

## Try it yourself

<details>
<summary>1. What happens if <code>contract</code> (dropping <code>Name</code>) is run in the same release as <code>expand</code>?</summary>

The old application version, which still works during the rollout, accesses `Name` and fails with "no such column" (as in `ContractTooEarly`). Expand and contract are split across releases precisely so that the old version is gone between them.

</details>

<details>
<summary>2. Why is <code>Migrate()</code> in <code>Main</code> dangerous with several replicas?</summary>

All replicas start almost simultaneously and try to apply the same migrations in parallel: races and locks are possible. Besides, the application has to be given rights to change the schema. It is better to apply migrations as a separate pipeline step (a bundle or a script) before the replicas start.

</details>

<details>
<summary>3. Why is a script made idempotent?</summary>

An idempotent script checks `__EFMigrationsHistory` for which migrations are already applied and skips them: it is safe to run on any database and repeatedly, whatever its current state. The SQLite provider does not support such scripts.

</details>

## Common beginner mistakes

- ❌ `Migrate()` in `Main` with several replicas → ✅ a separate rollout step: a bundle or a script.
- ❌ Rename or drop a column with one migration while the old version runs → ✅ expand/contract.
- ❌ Apply migrations with the application account → ✅ a separate account with rights on the schema.
- ❌ Treat `Down` as a backup → ✅ it reverts the shape but not the data: a backup before the rollout.
- ❌ Check migrations only on SQLite when production uses another DBMS → ✅ a run on the target DBMS.
- ❌ Not read the script before a rollout → ✅ read the SQL: it shows blocking operations.

## Summary

- In production migrations are applied by the pipeline: a bundle or an idempotent script, with a separate account.
- `database update` is for development, `Migrate()` at start is a deliberate compromise for prototypes.
- A script between migrations and the lists of applied and pending ones allow checking a change before the rollout.
- Dangerous schema changes (rename, drop) follow the expand/contract scheme over several releases.
- `Down` returns the shape but not the data; providers differ in capabilities, so checking is done on the target DBMS.

**Next:** the track is complete. Reinforce the material in the [quiz](quiz.en.md) and [exercises](exercises.en.md) of this module, while [advanced](advanced.en.md) covers filling big tables in batches and automatic checking of migrations.

## Related materials

- [Module overview](overview.en.md)
- Next level: [advanced](advanced.en.md): expand/contract over three releases, batches, checking migrations
- Before: [17 · Patterns and architecture](../17-patterns-and-architecture/basics.en.md)
- [06 · Migrations](../06-migrations/basics.en.md)
- [C# · EF Core, basics](../../../csharp/modules/15-ef-core/basics.en.md)
- [Deployment strategies](../../../cicd/modules/11-deployment-strategies/overview.en.md)

## Sources

- [Applying migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying)
- [Managing migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/managing)
