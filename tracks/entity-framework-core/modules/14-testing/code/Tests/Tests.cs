using Examples;
using Solutions;

namespace Tests;

public class Ex02_ProvidersTests
{
    [Fact]
    public void UniqueIndex() => Assert.Equal((2, true), Providers.UniqueIndex());

    [Fact]
    public void ForeignKey() => Assert.Equal((1, true), Providers.ForeignKey());

    [Fact]
    public void RelationalFeatures() => Assert.Equal((true, true), Providers.RelationalFeatures());
}

public class Ex03_PatternsTests
{
    [Fact]
    public void FixedTime() => Assert.Equal(new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.Zero), TestPatterns.FixedTime());

    [Fact]
    public void RollbackPerTest() => Assert.Equal((1, 0), TestPatterns.RollbackPerTest());

    [Fact]
    public void CommandCounts() => Assert.Equal((4, 1), TestPatterns.CommandCounts());
}

public class Ex04_IsolationTests
{
    [Fact]
    public void FreshDatabase() => Assert.Equal(0, Isolation.FreshDatabasePerTest());

    [Fact]
    public void SharedWithRollback() => Assert.Equal((0, 0), Isolation.SharedWithRollback());

    [Fact]
    public void SharedWithCleanup() => Assert.Equal((1, 0), Isolation.SharedWithCleanup());

    [Fact]
    public void StaleContext() => Assert.Equal(("old@x", "new@x"), Isolation.StaleContext());
}

public class SolutionTests
{
    [Fact]
    public void Exercise1()
    {
        Assert.False(Exercises.DuplicateEmailFails(sqlite: false));
        Assert.True(Exercises.DuplicateEmailFails(sqlite: true));
    }

    [Fact]
    public void Exercise2() => Assert.Equal((true, false, 1), Exercises.RegisterTwice());

    [Fact]
    public void Exercise3() => Assert.Equal(new DateTimeOffset(2030, 1, 2, 3, 4, 5, TimeSpan.Zero), Exercises.PostDate(new DateTimeOffset(2030, 1, 2, 3, 4, 5, TimeSpan.Zero)));

    [Fact]
    public void Exercise4() => Assert.Equal((4, 1), Exercises.NPlusOne());
}
