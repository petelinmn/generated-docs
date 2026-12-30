using Solutions;

namespace Tests;

public class SolutionsTests
{
    [Fact]
    public void S01_filter_order_take() =>
        Assert.Equal(["banana", "cherry", "apple"], Exercises.Top(["apple", "fig", "banana", "kiwi", "cherry", "date"]));

    [Fact]
    public void S02_group_and_count() =>
        Assert.Equal(["a:2", "b:2", "c:1"], Exercises.ByFirstLetter(["apple", "avocado", "banana", "blueberry", "cherry"]));

    // Exercise 3 is about counting enumerations, so the test is the solution.
    [Fact]
    public void S03_materialize_once()
    {
        var evaluations = 0;
        IEnumerable<int> Source() { foreach (var i in new[] { 1, 2, 3 }) { evaluations++; yield return i; } }

        var lazy = Source();
        Assert.Equal((3, 6), (lazy.Count(), lazy.Sum()));
        Assert.Equal(6, evaluations);

        evaluations = 0;
        var snapshot = Source().ToList();
        Assert.Equal((3, 6), (snapshot.Count, snapshot.Sum()));
        Assert.Equal(3, evaluations);
    }

    [Fact]
    public void S04_customers_without_orders_stay()
    {
        Customer[] customers = [new(1, "Ann"), new(2, "Bob"), new(3, "Cid")];
        Order[] orders = [new(1, 10m), new(1, 5m), new(2, 7m)];
        Assert.Equal(["Ann=15", "Bob=7", "Cid=0"], Exercises.Totals(customers, orders));
    }

    [Fact]
    public void S05_batches_and_eager_validation()
    {
        Assert.Equal(["1,2,3", "4,5,6", "7"], Exercises.Batch(Enumerable.Range(1, 7), 3).Select(b => string.Join(",", b)));
        // thrown by the call itself, without enumerating
        Assert.Equal("size", Assert.Throws<ArgumentOutOfRangeException>(() => Exercises.Batch([1, 2, 3], 0)).ParamName);
    }
}
