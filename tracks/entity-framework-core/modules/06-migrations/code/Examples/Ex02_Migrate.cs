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
