using Examples;
using Solutions;

namespace Tests;

public class Ex01_InterceptorsTests
{
    [Fact]
    public void Stamps()
    {
        (DateTime created, DateTime updated) = SaveInterceptorExamples.Stamps();
        Assert.Equal(new DateTime(2026, 1, 1, 10, 0, 0), created);
        Assert.Equal(new DateTime(2026, 1, 2, 10, 0, 0), updated);
    }

    [Fact]
    public void SoftDelete()
    {
        (string[] visible, string[] all, bool flag) = SaveInterceptorExamples.SoftDelete();
        Assert.Equal(["keep"], visible);
        Assert.Equal(["keep", "drop"], all);
        Assert.True(flag);
    }

    [Fact]
    public void AuditLog() => Assert.Equal(
    [
        "Added - Title=draft",
        "Modified 1 Title: draft -> final, UpdatedAt: 01/01/2026 10:00:00 -> 01/01/2026 11:00:00",
        "Modified 1 DeletedAt: null -> 01/01/2026 11:00:00, IsDeleted: False -> True",
    ], SaveInterceptorExamples.AuditLog());

    [Fact]
    public void Tenants()
    {
        (string[] t1, string[] t2, string[] everyone, string stamped) = SaveInterceptorExamples.Tenants();
        Assert.Equal(["a1", "a2"], t1);
        Assert.Equal(["b1"], t2);
        Assert.Equal(["a1", "a2", "b1"], everyone);
        Assert.Equal("t2", stamped);
    }

    [Fact]
    public void ReadOnly() => Assert.Equal((0, 0), SaveInterceptorExamples.ReadOnly());

    [Fact]
    public async Task SyncOnlyMissesAsync() => Assert.Equal((true, false), await SaveInterceptorExamples.SyncOnlyMissesAsync());
}

public class Ex02_CommandsAndEventsTests
{
    [Fact]
    public void CommandTag() => Assert.Equal((1, true, "-- source: learn-app"), CommandAndEventExamples.CommandTag());

    [Fact]
    public void TagWith() => Assert.Equal("-- dashboard: recent notes", CommandAndEventExamples.TagWith());

    [Fact]
    public void Events() => Assert.Equal(
    [
        "Tracked(Unchanged, fromQuery=True)",
        "SavingChanges",
        "StateChanged(Unchanged->Modified)",
        "StateChanged(Modified->Unchanged)",
        "SavedChanges(1)",
    ], CommandAndEventExamples.Events());

    [Fact]
    public void Failure()
    {
        (string[] log, bool threw) = CommandAndEventExamples.Failure();
        Assert.Equal(["SaveChangesFailed(DbUpdateException)"], log);
        Assert.True(threw);
    }
}

public class SolutionTests
{
    [Fact]
    public void BlankTitle() => Assert.Equal(("A note needs a title.", 0), Exercises.BlankTitle());

    [Fact]
    public void Restore() => Assert.Equal((0, 1), Exercises.Restore());

    [Fact]
    public void AuditRows() => Assert.Equal(2, Exercises.AuditRows());

    [Fact]
    public void VisibleTo()
    {
        Assert.Equal(2, Exercises.VisibleTo("t1"));
        Assert.Equal(1, Exercises.VisibleTo("t2"));
    }
}

public class Ex02_BypassTests
{
    [Fact]
    public void ExecuteUpdateBypass() => Assert.Equal((false, 1), CommandAndEventExamples.ExecuteUpdateBypass());

    [Fact]
    public void SharedInstance() => Assert.Equal(2, CommandAndEventExamples.SharedInstance());
}
