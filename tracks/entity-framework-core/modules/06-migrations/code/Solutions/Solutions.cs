// Solutions to the exercises of module entity-framework-core/06-migrations.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using Examples;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Solutions;

public static class Exercises
{
    // Exercise 1: apply the database up to (and including) a migration identified by its name suffix.
    public static string[] ApplyUpTo(BlogDatabase db, string name)
    {
        using BlogContext context = db.CreateContext();
        string target = context.Database.GetMigrations().Single(m => m.EndsWith("_" + name));
        context.GetService<IMigrator>().Migrate(target);
        return context.Database.GetAppliedMigrations().Select(m => m[(m.IndexOf('_') + 1)..]).ToArray();
    }

    // Exercise 2: the names of migrations that are still pending after applying the first one.
    public static string[] PendingAfterFirst(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        context.GetService<IMigrator>().Migrate(context.Database.GetMigrations().First());
        return context.Database.GetPendingMigrations().Select(m => m[(m.IndexOf('_') + 1)..]).ToArray();
    }

    // Exercise 3: a startup check: throw when the database is behind the code.
    public static void EnsureUpToDate(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        string[] pending = context.Database.GetPendingMigrations().ToArray();
        if (pending.Length > 0)
        {
            throw new InvalidOperationException($"{pending.Length} migration(s) pending");
        }
    }

    // Exercise 4: roll back one step (the last migration) and return the remaining applied count.
    public static int RollbackOne(BlogDatabase db)
    {
        using BlogContext context = db.CreateContext();
        context.Database.Migrate();
        string[] applied = context.Database.GetAppliedMigrations().ToArray();
        context.GetService<IMigrator>().Migrate(applied[^2]);
        return context.Database.GetAppliedMigrations().Count();
    }
}
