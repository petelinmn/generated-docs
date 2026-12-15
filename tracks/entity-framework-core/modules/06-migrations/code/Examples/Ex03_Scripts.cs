// Example: scripts, EnsureCreated and detecting model drift.
// Module: entity-framework-core/06-migrations (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex03"
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Examples;

public static class ScriptExamples
{
    // A script is plain SQL for a range of migrations: what a DBA reviews before production.
    public static string Script(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        return context.GetService<IMigrator>().GenerateScript();
    }

    // The idempotent form guards each step with a history check; SQLite does not support it.
    public static string IdempotentOnSqlite(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        try
        {
            return context.GetService<IMigrator>().GenerateScript(options: MigrationsSqlGenerationOptions.Idempotent);
        }
        catch (NotSupportedException)
        {
            return nameof(NotSupportedException);
        }
    }

    // EnsureCreated builds the schema from the model and leaves no migration history.
    public static (bool historyExists, bool postsExists) EnsureCreatedHasNoHistory(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        context.Database.EnsureCreated();
        return (TableExists(context, "__EFMigrationsHistory"), TableExists(context, "Posts"));
    }

    // After EnsureCreated, Migrate fails: the tables already exist and the history is empty.
    public static string MigrateAfterEnsureCreated(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        context.Database.EnsureCreated();
        try
        {
            context.Database.Migrate();
            return "ok";
        }
        catch (Microsoft.Data.Sqlite.SqliteException)
        {
            return nameof(Microsoft.Data.Sqlite.SqliteException);
        }
    }

    // The model and the last snapshot agree when no migration is missing.
    public static bool HasPendingModelChanges(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        return context.Database.HasPendingModelChanges();
    }

    static bool TableExists(BlogContext context, string name) =>
        context.Database.SqlQuery<int>($"SELECT COUNT(*) AS \"Value\" FROM sqlite_master WHERE name = {name}").Single() > 0;
}
