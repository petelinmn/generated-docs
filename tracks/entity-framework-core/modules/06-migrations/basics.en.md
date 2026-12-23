---
title: "Migrations: basics"
lang: en
track: entity-framework-core
kind: module
doc: basics
slug: 06-migrations
part: 1
tags: [ef-core, migrations, dotnet-ef, schema, database-update]
versions: "EF Core 11.0, .NET 11 (code and commands verified on EF Core 10.0 and the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Migrations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [02 · Modeling basics](../02-modeling-basics/basics.en.md), [05 · Relationships](../05-relationships/basics.en.md) · **Time:** ~2 h

## What this module is about

In [module 01](../01-orm-and-dbcontext/basics.en.md) the schema was created by the `EnsureCreated()` method. It is fine for tests but cannot change an existing database: if a property is added to a class, `EnsureCreated` does nothing because the database already exists. Real applications live for years, and the schema changes along with the code while the **data must be kept**. This is what **migrations** are for: a step-by-step history of schema changes stored together with the code.

The module answers these questions:

1. **What a migration is** and which files it consists of.
2. **How to create and apply a migration** with the `dotnet ef` tool and from code.
3. **How EF Core knows what is already applied** (the history table).
4. **How to roll back a migration** and how to put data changes into it.

After the module you can drive the database schema from code: add a property to a class, get a migration, apply it, look at the SQL and roll it back. The next step is [loading related data](../07-loading-related-data/basics.en.md): reading again, but now along the relationships from [module 05](../05-relationships/basics.en.md).

## Preparation

A .NET SDK is required. Create a console project with the SQLite provider and the `Microsoft.EntityFrameworkCore.Design` package, which the `dotnet ef` tool needs, and install the tool itself into the project as a local one (its version must match the EF Core version):

```bash
dotnet new console -o blog
cd blog
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet new tool-manifest
dotnet tool install dotnet-ef
```

The project `dotnet ef` runs from must be executable (like this one) or be given with `--startup-project`. The first version of the model is a blog with one class, `Post`. The tool also needs to know how to create the context at design time, and it cannot create a `DbContext` that takes options in its constructor. A **design-time factory** `IDesignTimeDbContextFactory<T>` serves that purpose. The file `Blog.cs`:

```csharp
using Microsoft.EntityFrameworkCore;

public class Post
{
    public int Id { get; set; }

    public required string Title { get; set; }
}

public class BlogContext(DbContextOptions<BlogContext> options) : DbContext(options)
{
    public DbSet<Post> Posts => Set<Post>();
}

// Used only by the dotnet-ef tool to create the context at design time.
public class BlogContextFactory : Microsoft.EntityFrameworkCore.Design.IDesignTimeDbContextFactory<BlogContext>
{
    public BlogContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<BlogContext>().UseSqlite("DataSource=blog.db").Options);
}
```

The ready-made files with migrations and tests for the part about code are in [code/Examples/](code/Examples/) and [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). A detailed step-by-step scenario (from an empty terminal to cleanup) is given here as commands and output.

## What a migration is

An analogy: a git commit log, but for the database schema. Each commit is a small step ("create a table", "add a column"), and the sequence of all steps brings an empty database to the current schema. A migration consists of three parts:

- a **migration class** with the methods `Up` (apply the change) and `Down` (undo it);
- a **model snapshot** (`BlogContextModelSnapshot.cs`): a description of the model after the last migration; EF Core computes the difference from it when creating the next one;
- a **record in the history table** `__EFMigrationsHistory`, which appears in the database after applying.

```mermaid
flowchart LR
    A["Model changed<br/>(a C# class)"] --> B["dotnet ef migrations add"]
    B --> C["Migration file<br/>Up / Down"]
    C --> D["dotnet ef database update"]
    D --> E[("Database: schema +<br/>__EFMigrationsHistory")]
```

## Creating a migration

The first migration creates the table for the current model:

```bash
dotnet ef migrations add Initial
```

```text
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
```

Three files appeared in the `Migrations` folder: `20261223165305_Initial.cs` (the migration class), `20261223165305_Initial.Designer.cs` (auxiliary) and `BlogContextModelSnapshot.cs` (the snapshot). The file name starts with a timestamp: migrations are ordered by it. The `Up` method describes creating the table, and `Down` dropping it:

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.CreateTable(
        name: "Posts",
        columns: table => new
        {
            Id = table.Column<int>(type: "INTEGER", nullable: false)
                .Annotation("Sqlite:Autoincrement", true),
            Title = table.Column<string>(type: "TEXT", nullable: false)
        },
        constraints: table =>
        {
            table.PrimaryKey("PK_Posts", x => x.Id);
        });
}

protected override void Down(MigrationBuilder migrationBuilder)
{
    migrationBuilder.DropTable(
        name: "Posts");
}
```

Now the model changes: the property `public int Views { get; set; }` is added to `Post`, and a second migration is created:

```bash
dotnet ef migrations add AddViews
```

EF Core compared the model with the snapshot and recorded only the difference:

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.AddColumn<int>(
        name: "Views",
        table: "Posts",
        type: "INTEGER",
        nullable: false,
        defaultValue: 0);
}

protected override void Down(MigrationBuilder migrationBuilder)
{
    migrationBuilder.DropColumn(
        name: "Views",
        table: "Posts");
}
```

The `NOT NULL` column got the default value `0` for existing rows: without it the database could not add a column to a non-empty table. **Always read the generated migration**: the tool guesses the intent from the difference, and a property rename may be understood as "drop the column and create a new one", that is, data loss.

## Applying

The list of migrations shows which are not applied yet:

```bash
dotnet ef migrations list
```

```text
20261223165305_Initial (Pending)
20261223165330_AddViews (Pending)
```

`database update` applies them:

```bash
dotnet ef database update
```

```text
Applying migration '20261223165305_Initial'.
Applying migration '20261223165330_AddViews'.
Done.
```

The database `blog.db` did not exist before, and the command created it by running both migrations in order. If `dotnet ef migrations list` is called again there will be no `(Pending)` marks. What exactly will be sent to the database can be seen in advance as a script:

```bash
dotnet ef migrations script
```

```text
CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" TEXT NOT NULL CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
    "ProductVersion" TEXT NOT NULL
);

BEGIN TRANSACTION;
CREATE TABLE "Posts" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Posts" PRIMARY KEY AUTOINCREMENT,
    "Title" TEXT NOT NULL
);

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261223165305_Initial', '10.0.0');

COMMIT;

BEGIN TRANSACTION;
ALTER TABLE "Posts" ADD "Views" INTEGER NOT NULL DEFAULT 0;

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261223165330_AddViews', '10.0.0');

COMMIT;
```

The script shows everything: the history table `__EFMigrationsHistory` (one row per applied migration, with the EF Core `ProductVersion`), the schema itself and a history record after each migration, and each migration runs in its own transaction. By the history table EF Core decides what is applied and what is not. Scripts are needed when the production database is changed not by the application but by an administrator or a release process ([advanced theory](advanced.en.md#sql-scripts)).

## Rolling back

To return to a previous migration, `database update` gets its name:

```bash
dotnet ef database update Initial
```

```text
Reverting migration '20261223165330_AddViews'.
Done.
```

The `Down` method of `AddViews` ran: the `Views` column was dropped with its data. Now `dotnet ef migrations list` shows `AddViews (Pending)`. If a migration is **not applied** yet and is not needed, the `remove` command removes it (and also reverts the model snapshot):

```bash
dotnet ef migrations remove
```

```text
Removing migration '20261223165330_AddViews'.
Reverting the model snapshot.
Done.
```

Never delete a migration file by hand: the model snapshot would stay the same and the next migration would be wrong. An applied migration should not be edited; create a new one instead.

## Applying from code

Migrations can also be applied from the program, without `dotnet ef`, with the `Database.Migrate()` method. The repository's `Blog.cs` extends the first version (the `Views` property), and `Ex02_Migrate.cs` shows working with migrations through the API; the migrations themselves are in the `Migrations` folder next to them. The `Blog.cs` of the project in the `code/` directory:

```csharp
// Model for the migrations module: a tiny blog, versioned through migrations.
// Module: entity-framework-core/06-migrations
using Microsoft.EntityFrameworkCore;

namespace Examples;

public class Post
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public int Views { get; set; }
}

public class BlogContext(DbContextOptions<BlogContext> options) : DbContext(options)
{
    public DbSet<Post> Posts => Set<Post>();
}

// Used only by the dotnet-ef tool to create the context at design time.
public class BlogContextFactory : Microsoft.EntityFrameworkCore.Design.IDesignTimeDbContextFactory<BlogContext>
{
    public BlogContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<BlogContext>().UseSqlite("DataSource=design.db").Options);
}
```

The file `Ex02_Migrate.cs`:

```csharp
// Example: applying, listing and rolling back migrations through the API.
// Module: entity-framework-core/06-migrations (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Ex02"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Examples;

// A fresh in-memory database per instance: one open connection keeps it alive.
public sealed class BlogDatabase : IDisposable
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");

    public BlogDatabase() => _connection.Open();

    public BlogContext CreateContext() =>
        new(new DbContextOptionsBuilder<BlogContext>().UseSqlite(_connection).Options);

    public void Dispose() => _connection.Dispose();
}

public static class MigrateExamples
{
    // Before Migrate everything is pending; after it nothing is.
    public static (int pendingBefore, int pendingAfter, int applied) PendingAndApplied(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        int before = context.Database.GetPendingMigrations().Count();
        context.Database.Migrate();
        return (before, context.Database.GetPendingMigrations().Count(), context.Database.GetAppliedMigrations().Count());
    }

    // The history table stores one row per applied migration.
    public static string[] HistoryRows(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        context.Database.Migrate();
        return context.Database
            .SqlQueryRaw<string>("SELECT \"MigrationId\" AS \"Value\" FROM \"__EFMigrationsHistory\" ORDER BY 1")
            .AsEnumerable()
            .Select(id => id[(id.IndexOf('_') + 1)..])
            .ToArray();
    }

    // Migrate(target) goes both ways: forward to a given migration or back (running Down).
    public static (string[] columnsAtInitial, string[] columnsAfter) MigrateToTarget(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        IMigrator migrator = context.GetService<IMigrator>();
        string initial = context.Database.GetMigrations().First();
        migrator.Migrate(initial);
        string[] atInitial = Columns(context);
        migrator.Migrate();
        return (atInitial, Columns(context));
    }

    // Rolling back to "0" removes every table created by the migrations.
    public static (int tablesBefore, int tablesAfter) RollbackEverything(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        context.Database.Migrate();
        int before = Tables(context);
        context.GetService<IMigrator>().Migrate("0");
        return (before, Tables(context));
    }

    // The data migration (raw SQL inside Up) ran on rows that existed before it.
    public static int[] DataMigrationBackfills(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        IMigrator migrator = context.GetService<IMigrator>();
        string addViews = context.Database.GetMigrations().ElementAt(1);
        migrator.Migrate(addViews);
        context.Database.ExecuteSqlRaw("INSERT INTO \"Posts\" (\"Title\") VALUES ('hello'), ('hi')");
        migrator.Migrate();
        return context.Posts.OrderBy(p => p.Title).Select(p => p.Views).ToArray();
    }

    static string[] Columns(BlogContext context) =>
        context.Database.SqlQueryRaw<string>("SELECT name AS \"Value\" FROM pragma_table_info('Posts') ORDER BY cid").ToArray();

    static int Tables(BlogContext context) =>
        context.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS \"Value\" FROM sqlite_master WHERE type = 'table' AND name = 'Posts'").Single();
}
```

This project has three migrations: `Initial`, `AddViews` and `BackfillViews`. The third contains a **data migration**: SQL inside `Up` that fills in values for rows that already exist:

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    // Data migration: give existing posts a starting value.
    migrationBuilder.Sql("UPDATE \"Posts\" SET \"Views\" = length(\"Title\")");
}
```

The following `Program.cs` runs all the methods (put the `Migrations` folder next to `Blog.cs`):

```csharp
using Examples;

// 1. Everything is pending until Migrate runs.
using (var db = new BlogDatabase())
{
    var (pendingBefore, pendingAfter, applied) = MigrateExamples.PendingAndApplied(db);
    Console.WriteLine($"pending before {pendingBefore}, after {pendingAfter}, applied {applied}");
}

// 2. The history table.
using (var db = new BlogDatabase())
{
    Console.WriteLine("history: " + string.Join(", ", MigrateExamples.HistoryRows(db)));
}

// 3. Going to a given migration and back.
using (var db = new BlogDatabase())
{
    var (atInitial, after) = MigrateExamples.MigrateToTarget(db);
    Console.WriteLine($"columns at Initial: {string.Join(", ", atInitial)}");
    Console.WriteLine($"columns after Migrate: {string.Join(", ", after)}");
}

// 4. Rolling back everything.
using (var db = new BlogDatabase())
{
    var (before, afterRollback) = MigrateExamples.RollbackEverything(db);
    Console.WriteLine($"Posts table before rollback: {before}, after: {afterRollback}");
}

// 5. A data migration changes rows that already exist.
using (var db = new BlogDatabase())
{
    Console.WriteLine("views after the data migration: " + string.Join(", ", MigrateExamples.DataMigrationBackfills(db)));
}
```

```text
pending before 3, after 0, applied 3
history: Initial, AddViews, BackfillViews
columns at Initial: Id, Title
columns after Migrate: Id, Title, Views
Posts table before rollback: 1, after: 0
views after the data migration: 5, 2
```

Walk-through:

- Before `Migrate()` all three migrations are pending (`GetPendingMigrations`), after it none, and three are applied.
- The history table has one row per migration: `Initial`, `AddViews`, `BackfillViews`.
- `IMigrator.Migrate(target)` can go both forward and back: at the `Initial` migration `Posts` has only `Id`, `Title`; after another `Migrate()` it is `Id`, `Title`, `Views` again.
- The target `"0"` rolls everything back, including dropping tables: the `Posts` table is gone.
- The data migration ran over existing rows: before it the table held the records `hello` and `hi`, after it `Views` equals the title length (5 and 2).

## When to use

| Situation | What to take |
|---|---|
| The application lives long and the schema changes with the code | migrations |
| Tests and one-off examples where the schema is created anew each time | `EnsureCreated()` |
| Production deployment is controlled by an administrator | an SQL script from `dotnet ef migrations script` |
| Migrations are applied automatically at deployment | a migration bundle or a CI/CD step ([advanced theory](advanced.en.md#bundles)) |
| A small application, one instance | `Database.Migrate()` at startup |
| The application runs in several instances | a separate deployment step, not a call from each instance's code |
| The schema is owned by another team and you only read | do not keep migrations, describe only the model |

| Criterion | EF Core migrations | `EnsureCreated` | Manual SQL scripts (Flyway, DbUp) |
|---|---|---|---|
| Changing an existing database | yes | no | yes |
| Description of changes | generated from the model | none | written by hand |
| Rollback | `Down` | none | depends on the script |
| Control over SQL | via script and manual edits | none | full |
| Tied to the model in code | yes | yes | no |
| Suits | the main scenario | tests and prototypes | teams where the schema is a separate artifact |

`EnsureCreated` must not be used together with migrations: a database created the first way has no history table. Teamwork, migration conflicts and production deployment are covered in the [advanced theory](advanced.en.md#teamwork) and in [module 18](../18-migrations-in-production/basics.en.md). The schema, types and constraints themselves are in the [SQL](../../../sql/overview.en.md) and [PostgreSQL](../../../postgresql/overview.en.md) tracks.

## Try it yourself

<details>
<summary>1. What happens if the property <code>Title</code> is renamed to <code>Name</code> and a migration is created?</summary>

The tool will most likely create `DropColumn("Title")` and `AddColumn("Name")`, meaning the column's data is lost: from the model difference it cannot know it is the same field. Before applying, replace the two operations with `migrationBuilder.RenameColumn(name: "Title", table: "Posts", newName: "Name")` and check the rest of the migration.

</details>

<details>
<summary>2. What does <code>dotnet ef migrations list</code> show after <code>dotnet ef database update Initial</code>?</summary>

Both migrations stay in the list, but `AddViews` gets the mark `(Pending)`: it was rolled back and `Initial` is the last applied. A new `database update` without arguments applies it again.

</details>

<details>
<summary>3. Why does the column in the <code>AddViews</code> migration have <code>defaultValue: 0</code>?</summary>

The column is declared `NOT NULL`, and the table may already have rows. For the database to accept such a column, existing rows need a value: EF Core substitutes `0`, the default for `int`. A different starting value is set in the migration by hand or by a separate data migration.

</details>

## Common beginner mistakes

- ❌ Editing an already applied migration → ✅ create a new one: other databases have applied it already.
- ❌ Deleting a migration file by hand → ✅ `dotnet ef migrations remove` (only for a migration that is not applied).
- ❌ Not reading the generated migration → ✅ check that a rename did not turn into "drop and create".
- ❌ Using `EnsureCreated` together with migrations → ✅ choose one of the two.
- ❌ Forgetting that `Down` must be checked → ✅ it is generated automatically only for structural operations, and data does not come back on rollback.
- ❌ The `dotnet-ef` version does not match the EF Core version → ✅ install the same one.

## Summary

- A migration is a step in the schema history: a class with `Up` and `Down`, a model snapshot and a record in the `__EFMigrationsHistory` table.
- `dotnet ef migrations add` compares the model with the snapshot and creates a migration, `database update` applies, and with a migration name rolls back.
- `dotnet ef migrations script` shows the SQL the migrations will run; `migrations remove` removes one that is not applied.
- From code migrations are applied with `Database.Migrate()`, and `IMigrator` can go to any target.
- A migration must be read after creation, and SQL for changing data can be added to it.

**Next:** the schema and data are written, and now related data must be read: an order together with its customer and lines. [Loading related data](../07-loading-related-data/basics.en.md) shows `Include` and the "N+1" problem.

## Related materials

- [Module overview](overview.en.md)
- Next level: [advanced theory](advanced.en.md): SQL scripts, bundles, data migrations, teamwork
- Before: [05 · Relationships](../05-relationships/basics.en.md)
- Next module: [07 · Loading related data](../07-loading-related-data/basics.en.md)
- [C# · EF Core](../../../csharp/modules/15-ef-core/basics.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)

## Sources

- [Migrations overview](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
- [EF Core tools reference (.NET CLI)](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)
