using Examples;
using Microsoft.EntityFrameworkCore;
using Solutions;

namespace Tests;

public class Ex02_IdentityTests
{
    [Fact]
    public void Entries() => Assert.Equal((6, 0), Identity.EntriesAfterQuery(new ShopDatabase()));

    [Fact]
    public void SameRow() => Assert.Equal((true, false), Identity.SameRowTwice(new ShopDatabase()));

    [Fact]
    public void QueryDoesNotOverwrite() => Assert.Equal((99m, 25m), Identity.QueryDoesNotOverwrite(new ShopDatabase()));

    [Fact]
    public void FindUsesTracker() => Assert.Equal(1, Identity.FindCommands(new ShopDatabase()));

    [Fact]
    public void States()
    {
        Dictionary<EntityState, int> states = Identity.StatesAfterEdits(new ShopDatabase());
        Assert.Equal(4, states[EntityState.Unchanged]);
        Assert.Equal(1, states[EntityState.Modified]);
        Assert.Equal(1, states[EntityState.Deleted]);
        Assert.Equal(1, states[EntityState.Added]);
    }
}

public class Ex03_ValuesTests
{
    [Fact]
    public void PropertyEntry() => Assert.Equal((25m, 27m, true), Values.PropertyEntry(new ShopDatabase()));

    [Fact]
    public void ModifiedProperties() => Assert.Equal(["Price", "Stock"], Values.ModifiedProperties(new ShopDatabase()));

    [Fact]
    public void SetValues()
    {
        (int changed, string sql) = Values.SetValuesFromDto(new ShopDatabase());
        Assert.Equal(1, changed);
        Assert.Contains("SET \"Price\" = @p0", sql);
        Assert.DoesNotContain("\"Name\"", sql);
    }

    [Fact]
    public void DatabaseValues() => Assert.Equal((25m, 100m), Values.DatabaseValues(new ShopDatabase()));

    [Fact]
    public void Reload() => Assert.Equal((99m, 25m, EntityState.Unchanged), Values.ReloadDiscardsChanges(new ShopDatabase()));
}

public class Ex04_NoTrackingTests
{
    [Fact]
    public void Instances() => Assert.Equal((5, 3), NoTracking.CustomerInstances(new ShopDatabase()));

    [Fact]
    public void UntrackedChangeIsIgnored() => Assert.Equal((0, 25m), NoTracking.ChangingUntrackedIsIgnored(new ShopDatabase()));

    [Fact]
    public void DefaultBehavior() => Assert.Equal((0, 6), NoTracking.DefaultBehavior(new ShopDatabase()));

    [Fact]
    public void Events()
    {
        (int tracked, string[] transitions) = NoTracking.Events(new ShopDatabase());
        Assert.Equal(1, tracked);
        Assert.Equal(["Unchanged->Modified", "Modified->Unchanged"], transitions);
    }
}

public class Ex05_PerformanceTests
{
    [Fact]
    public void HasChanges() => Assert.Equal((false, true), TrackerCosts.HasChanges(new ShopDatabase()));

    [Fact]
    public void ManualDetect() => Assert.Equal((EntityState.Unchanged, EntityState.Modified), TrackerCosts.ManualDetect(new ShopDatabase()));

    [Fact]
    public void Clear() => Assert.Equal((0, true), TrackerCosts.ClearForgets(new ShopDatabase()));

    [Fact]
    public void LongLived() => Assert.Equal(9, TrackerCosts.EntriesAfterManyQueries(new ShopDatabase()));
}

public class SolutionTests
{
    [Fact]
    public void Exercise1() => Assert.Equal((5, 1), Exercises.CountStates(new ShopDatabase()));

    [Fact]
    public void Exercise2() => Assert.Equal((6, 3, 0), Exercises.ReportRead(new ShopDatabase()));

    [Fact]
    public void Exercise3() => Assert.Equal(["Price"], Exercises.ApplyDto(new ShopDatabase(), 3, "Robot", 30m));

    [Fact]
    public void Exercise4() => Assert.Equal((25m, EntityState.Unchanged), Exercises.Undo(new ShopDatabase()));
}
