using Examples;
using Solutions;

namespace Tests;

public class Ex02_ExplicitTests
{
    [Fact]
    public void Rollback() => Assert.Equal((8, 6), Explicit.RollbackUndoesBoth(new ShopDatabase()));

    [Fact]
    public void Commit() => Assert.Equal(8, Explicit.CommitKeepsBoth(new ShopDatabase()));

    [Fact]
    public void DisposeRollsBack() => Assert.Equal(6, Explicit.DisposeWithoutCommit(new ShopDatabase()));

    [Fact]
    public void SavepointKeepsOnlyFirst() => Assert.Equal(["Keep"], Explicit.Savepoint(new ShopDatabase()));

    [Fact]
    public void BulkAndTracked_Commit() => Assert.Equal((1m, 0), Explicit.BulkAndTrackedTogether(new ShopDatabase(), true));

    [Fact]
    public void BulkAndTracked_Rollback() => Assert.Equal((25m, 5), Explicit.BulkAndTrackedTogether(new ShopDatabase(), false));

    [Fact]
    public void SharedTransaction() => Assert.Equal((1, 0), Explicit.SharedTransaction(new ShopDatabase()));
}

public class Ex03_BehaviorTests
{
    [Fact]
    public void DefaultIsAtomic() => Assert.Equal(("DbUpdateException", 0), Behavior.DefaultIsAtomic(new ShopDatabase()));

    [Fact]
    public void NeverLeavesPartial() => Assert.Equal(("DbUpdateException", 1), Behavior.NeverLeavesPartialResult(new ShopDatabase()));

    [Fact]
    public void CurrentTransaction() => Assert.Equal((false, true, false), Behavior.CurrentTransaction(new ShopDatabase()));

    [Fact]
    public void IsolationLevels()
    {
        string[] results = Behavior.IsolationLevels(new ShopDatabase());
        Assert.Equal(["Serializable:ok", "ReadCommitted:ok", "ReadUncommitted:ok"], results);
    }
}

public class Ex04_StrategyTests
{
    [Fact]
    public void Default() => Assert.Equal("NonRetryingExecutionStrategy", StrategyExamples.DefaultStrategy(new ShopDatabase()));

    [Fact]
    public void RetriesWholeUnit() => Assert.Equal((3, 1), StrategyExamples.RetriesTheWholeUnit(new ShopDatabase()));

    [Fact]
    public void StaleTracker() => Assert.Equal(("DbUpdateException", "InvalidOperationException"), StrategyExamples.StaleTrackerBreaksRetry(new ShopDatabase()));

    [Fact]
    public void NonTransient() => Assert.Equal((1, "InvalidOperationException"), StrategyExamples.NonTransientIsNotRetried(new ShopDatabase()));

    [Fact]
    public void LimitExceeded() => Assert.Equal((4, "RetryLimitExceededException"), StrategyExamples.LimitExceeded(new ShopDatabase()));
}

public class SolutionTests
{
    [Fact]
    public void Exercise1()
    {
        Assert.Equal((true, 6), Exercises.Sell(new ShopDatabase(), "Robot", 1));
        Assert.Equal((false, 5), Exercises.Sell(new ShopDatabase(), "Chess", 9));
    }

    [Fact]
    public void Exercise2() => Assert.Equal(["First"], Exercises.KeepFirstOnly(new ShopDatabase()));

    [Fact]
    public void Exercise3() => Assert.Equal(3, Exercises.RetryUnit(new ShopDatabase()));

    [Fact]
    public void Exercise4() => Assert.Equal(0, Exercises.LeftBehindByDefault(new ShopDatabase()));
}
