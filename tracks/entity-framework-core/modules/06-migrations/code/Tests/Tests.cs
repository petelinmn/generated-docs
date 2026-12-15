using Examples;
using Solutions;

namespace Tests;

public class Ex02_MigrateTests
{
    [Fact]
    public void PendingAndApplied()
    {
        using var db = new BlogDatabase();
        Assert.Equal((3, 0, 3), MigrateExamples.PendingAndApplied(db));
    }

    [Fact]
    public void HistoryHasOneRowPerMigration()
    {
        using var db = new BlogDatabase();
        Assert.Equal(["AddViews", "BackfillViews", "Initial"], MigrateExamples.HistoryRows(db).Order().ToArray());
    }

    [Fact]
    public void MigrateToTarget_GoesToInitialAndBack()
    {
        using var db = new BlogDatabase();
        (string[] initial, string[] after) = MigrateExamples.MigrateToTarget(db);
        Assert.Equal(["Id", "Title"], initial);
        Assert.Equal(["Id", "Title", "Views"], after);
    }

    [Fact]
    public void RollbackToZero_DropsTables()
    {
        using var db = new BlogDatabase();
        Assert.Equal((1, 0), MigrateExamples.RollbackEverything(db));
    }

    [Fact]
    public void DataMigration_BackfillsExistingRows()
    {
        using var db = new BlogDatabase();
        Assert.Equal([5, 2], MigrateExamples.DataMigrationBackfills(db));
    }
}

public class Ex03_ScriptTests
{
    [Fact]
    public void Script_ContainsCreateAndAlter()
    {
        using var db = new BlogDatabase();
        string script = ScriptExamples.Script(db);
        Assert.Contains("CREATE TABLE \"Posts\"", script);
        Assert.Contains("ALTER TABLE \"Posts\" ADD \"Views\"", script);
    }

    [Fact]
    public void Idempotent_IsNotSupportedOnSqlite()
    {
        using var db = new BlogDatabase();
        Assert.Equal("NotSupportedException", ScriptExamples.IdempotentOnSqlite(db));
    }

    [Fact]
    public void EnsureCreated_LeavesNoHistory()
    {
        using var db = new BlogDatabase();
        Assert.Equal((false, true), ScriptExamples.EnsureCreatedHasNoHistory(db));
    }

    [Fact]
    public void MigrateAfterEnsureCreated_Fails()
    {
        using var db = new BlogDatabase();
        Assert.Equal("SqliteException", ScriptExamples.MigrateAfterEnsureCreated(db));
    }

    [Fact]
    public void NoPendingModelChanges()
    {
        using var db = new BlogDatabase();
        Assert.False(ScriptExamples.HasPendingModelChanges(db));
    }
}

public class SolutionTests
{
    [Fact]
    public void Exercise1() => Assert.Equal(["Initial", "AddViews"], Exercises.ApplyUpTo(new BlogDatabase(), "AddViews"));

    [Fact]
    public void Exercise2() => Assert.Equal(["AddViews", "BackfillViews"], Exercises.PendingAfterFirst(new BlogDatabase()));

    [Fact]
    public void Exercise3()
    {
        using var db = new BlogDatabase();
        var ex = Assert.Throws<InvalidOperationException>(() => Exercises.EnsureUpToDate(db));
        Assert.Equal("3 migration(s) pending", ex.Message);
    }

    [Fact]
    public void Exercise4() => Assert.Equal(2, Exercises.RollbackOne(new BlogDatabase()));
}
