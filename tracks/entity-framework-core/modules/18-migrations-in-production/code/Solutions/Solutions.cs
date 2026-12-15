// Solutions to the exercises of module entity-framework-core/18-migrations-in-production.
// Tests: dotnet test --filter "FullyQualifiedName~Solution"
using Examples;
using Microsoft.EntityFrameworkCore;

namespace Solutions;

public static class Exercises
{
    // Exercise 1: the columns of Customers after each of the three migrations.
    public static string[][] ColumnsPerStep()
    {
        using var db = new MigratedDb();
        List<string[]> steps = [];
        foreach (string id in new[] { Ids.Create, Ids.Expand, Ids.Contract })
        {
            db.MigrateTo(id);
            steps.Add(db.Columns());
        }

        return steps.ToArray();
    }

    // Exercise 2: lint the three migrations.
    public static string[] Lint() => MigrationLinter.CheckAll(new M001_Create(), new M002_AddFullName(), new M003_DropName());

    // Exercise 3: how many batches does a 1000-row backfill with batches of 300 take?
    public static int Batches() => BatchExamples.Backfill(1000, 300).batches;

    // Exercise 4: the migrations still pending on a database migrated only to Create.
    public static string[] PendingAfterCreate()
    {
        using var db = new MigratedDb();
        db.MigrateTo(Ids.Create);
        using SchemaContext context = db.Schema();
        return context.Database.GetPendingMigrations().ToArray();
    }
}
