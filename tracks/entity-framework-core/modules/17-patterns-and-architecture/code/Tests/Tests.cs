using Examples;
using Solutions;

namespace Tests;

public class Ex01_AggregateTests
{
    [Fact]
    public void Merge() => Assert.Equal((2, 3, 141m), AggregateExamples.Merge());

    [Fact]
    public void Refusals() => Assert.Equal(
        ["zero quantity", "An empty cart cannot be checked out.", "The cart is already checked out."],
        AggregateExamples.Refusals());

    [Fact]
    public void RoundTrip() => Assert.Equal((2, true, CartStatus.CheckedOut), AggregateExamples.RoundTrip());

    [Fact]
    public void UnitOfWork() => Assert.Equal((1, 2), AggregateExamples.UnitOfWork());

    [Fact]
    public void Events() => Assert.Equal((0, 1, "Ada 90"), AggregateExamples.Events());

    [Fact]
    public void Specifications()
    {
        (string[] names, string sql) = AggregateExamples.Specifications();
        Assert.Equal(["Ada1"], names);
        Assert.Equal("WHERE \"c\".\"Status\" = 0 AND \"c\".\"Customer\" = 'Ada'", sql);
    }
}

public class Ex02_CqrsTests
{
    [Fact]
    public void Projection()
    {
        (CartSummary[] rows, int tracked, string sql) = CqrsExamples.Projection();
        Assert.Equal([new CartSummary(1, "Ada", 2), new CartSummary(2, "Linus", 1)], rows);
        Assert.Equal(0, tracked);
        Assert.Contains("COUNT(*)", sql);
    }

    [Fact]
    public void DapperRead() => Assert.Equal([new CartRow(1, "Ada", 2), new CartRow(2, "Linus", 1)], CqrsExamples.DapperRead());

    [Fact]
    public void SharedTransactionCommits() => Assert.Equal((3, 0), CqrsExamples.SharedTransaction(commit: true));

    [Fact]
    public void SharedTransactionRollsBack() => Assert.Equal((2, 1), CqrsExamples.SharedTransaction(commit: false));
}

public class Ex03_CodeReviewTests
{
    [Fact]
    public void FilterInMemory() => Assert.Equal((3, 1), CodeReviewExamples.FilterInMemoryVsInDatabase());

    [Fact]
    public void Invariants() => Assert.Equal((true, true), CodeReviewExamples.InvariantsBeforeAndAfter());

    [Fact]
    public void ListScreen() => Assert.Equal((9, 0, 8, 3), CodeReviewExamples.ListScreen());
}

public class SolutionTests
{
    [Fact]
    public void CheckedOutOf() => Assert.Equal(1, Exercises.CheckedOutOf("Ada"));

    [Fact]
    public void ItemCounts() => Assert.Equal([(1L, 2L), (2L, 1L)], Exercises.ItemCounts());

    [Fact]
    public void EmptyCheckout() => Assert.Equal("An empty cart cannot be checked out.", Exercises.EmptyCheckout());

    [Fact]
    public void EventQueue() => Assert.Equal((1, 0), Exercises.EventQueue());
}
