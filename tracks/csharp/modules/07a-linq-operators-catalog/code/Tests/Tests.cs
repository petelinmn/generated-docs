using Examples;
using Solutions;

public class FilteringTests
{
    [Fact] public void Where() => Assert.Equal(("Ann Cid Eve", "Ann Cid Eve"), Filtering.Where());
    [Fact] public void OfType() => Assert.Equal(("1 3", "InvalidCastException"), Filtering.OfTypeAndCast());
    [Fact] public void Distinct() => Assert.Equal(("a B A b c", "a B c", "Ann Bob Dee"), Filtering.Distinct());
    [Fact] public void Skip_and_take() => Assert.Equal(("3 4 5", "3 4 5", "8 9 10", "1 2"), Filtering.SkipTake());
    [Fact] public void While() => Assert.Equal(("1 2", "9 1 2", "1 2 1 2"), Filtering.While());
}

public class ProjectionTests
{
    [Fact] public void Select() => Assert.Equal(("ANN BOB CID DEE EVE", "1.Ann 2.Bob 3.Cid"), Projection.Select());
    [Fact] public void SelectMany() => Assert.Equal(("a b c", "1x 1y 2x 2y"), Projection.SelectMany());
    [Fact] public void Index() => Assert.Equal("0:a 1:b", Projection.Index());
    [Fact] public void Zip() => Assert.Equal(("(1, a) (2, b)", "(1, a, True) (2, b, False)"), Projection.Zip());
    [Fact] public void Chunk() => Assert.Equal("1 2 3 | 4 5 6 | 7", Projection.Chunk());
}

public class ElementTests
{
    [Fact]
    public void First_and_single() =>
        Assert.Equal(("Bob", null, "Oslo", "Sequence contains more than one matching element"), Elements.FirstAndSingle());

    [Fact] public void Defaults() => Assert.Equal((0, -1, -1, "42"), Elements.Defaults());
    [Fact] public void ElementAt() => Assert.Equal((11, 14, 0, "ArgumentOutOfRangeException"), Elements.ElementAt());
    [Fact] public void Quantifiers() => Assert.Equal((true, true, true, true, false), Elements.Quantifiers());
}

public class AggregationTests
{
    [Fact] public void Basic() => Assert.Equal((5, 160, 32.0, 25, 42), Aggregation.Basic());
    [Fact] public void Empty() => Assert.Equal((0, "Sequence contains no elements.", null, 0), Aggregation.Empty());
    [Fact] public void MinMaxBy() => Assert.Equal(("Bob", "Cid", 42), Aggregation.MinMaxBy());
    [Fact] public void Aggregate() => Assert.Equal((1234, "((((0+1)+2)+3)+4)", "sum=10"), Aggregation.Aggregate());

    [Fact]
    public void CountBy() =>
        Assert.Equal(("Oslo:2 Rome:2 Kyiv:1", "Ann:42 Cid:5 Zed:9"), Aggregation.CountByAndAggregateBy());

    [Fact] public void TryGetCount() => Assert.Equal((true, 3, false), Aggregation.TryGetCount());
}

public class SortingTests
{
    [Fact] public void OrderBy() => Assert.Equal("Dee Cid Ann Eve Bob", Sorting.OrderBy());
    [Fact] public void Order() => Assert.Equal(("1 2 3", "3 2 1", "A B a b"), Sorting.Order());
    [Fact] public void Stable() => Assert.Equal("Bob Dee Ann Eve Cid", Sorting.Stable());
    [Fact] public void Second_order_by() => Assert.Equal(("Dee Bob Ann Eve Cid", "Dee Bob Ann Eve Cid"), Sorting.SecondOrderBy());
    [Fact] public void Reverse_and_shuffle() => Assert.Equal(("5 4 3 2 1", true), Sorting.ReverseAndShuffle());
}

public class GroupingTests
{
    [Fact]
    public void GroupBy() =>
        Assert.Equal(("Oslo:Ann Cid; Rome:Bob Eve; Kyiv:Dee", "Oslo:73 Rome:62 Kyiv:25"), Grouping.GroupBy());

    [Fact] public void Lookup() => Assert.Equal((2, 0, true), Grouping.Lookup());
    [Fact] public void Join() => Assert.Equal("Ann-1 Ann-3 Cid-2", Grouping.Join_());
    [Fact] public void GroupJoin() => Assert.Equal("Ann:2 Bob:0 Cid:1 Dee:0 Eve:0", Grouping.GroupJoin());

    [Fact]
    public void Outer_joins() =>
        Assert.Equal(
            ("Ann-1 Ann-3 Bob-none Cid-2", "Ann-1 Cid-2 Ann-3 none-4", "Ann-1 Ann-3 Bob-none Cid-2 none-4"),
            Grouping.OuterJoins());

    [Fact] public void Tuple_join() => Assert.Equal("Ann-1 Ann-3", Grouping.TupleJoin());
}

public class SetAndGenerationTests
{
    [Fact] public void Sets_() => Assert.Equal(("1 2 3 4", "3", "1 2", "1 2 2 3 3 4 4"), Sets.SetOperations());
    [Fact] public void By_key() => Assert.Equal(("Ann Dee", "Bob", "Ann Bob Fay"), Sets.ByKey());
    [Fact] public void Append() => Assert.Equal(("1 2 3 4", "2 3"), Sets.AppendPrepend());
    [Fact] public void Range() => Assert.Equal(("5 6 7", "ha ha ha", 0), Generation.RangeRepeatEmpty());
    [Fact] public void Sequences() => Assert.Equal(("0 3 6 9", "5 3 1", "1 11 21"), Generation.Sequences());
}

public class MaterializationTests
{
    [Fact] public void Snapshot() => Assert.Equal((3, 2), Materialization.Snapshot());

    [Fact]
    public void Dictionaries()
    {
        var (age, error, rome) = Materialization.Dictionaries();
        Assert.Equal(("31", 2), (age, rome));
        Assert.Contains("Oslo", error);
    }

    [Fact] public void HashSet() => Assert.Equal((3, true), Materialization.HashSet());
}

public class ExecutionTests
{
    [Fact] public void Streaming() => Assert.Equal("yield1 got10 yield2 got20 yield3 got30", Execution.Streaming());
    [Fact] public void Buffering() => Assert.Equal("yield1 yield2 yield3 got3 got2 got1", Execution.Buffering());
    [Fact] public void Pulled() => Assert.Equal((1, 5, 7, 100), Execution.PulledElements());

    [Fact]
    public void Order_then_first_is_linear()
    {
        var (smallest, comparisons) = Execution.OrderThenFirst();
        Assert.Equal("0", smallest);
        Assert.InRange(comparisons, 999, 1100);
    }

    [Fact] public void Selector_calls() => Assert.Equal((3, 1, 0), Execution.SelectorCalls());
    [Fact] public void Deferred_arguments() => Assert.Equal((true, true), Execution.DeferredArguments());
}

public class CustomAsyncQueryableTests
{
    [Fact]
    public void Custom_operator()
    {
        Assert.Equal([1, 4, 7], Enumerable.Range(1, 8).EveryNth(3));
        Assert.True(Enumerable.Empty<int>().IsEmpty);
        Assert.Throws<ArgumentOutOfRangeException>(() => new[] { 1 }.EveryNth(0));
    }

    [Fact] public async Task Async_operators() => Assert.Equal(("4 16 36", 21, 4), await AsyncLinq.Operators());
    [Fact] public async Task From_sync() => Assert.Equal(3, await AsyncLinq.FromSync());
    [Fact] public void Expressions() => Assert.Equal(("OrderBy", "Ann Cid Eve"), Queryables.Expressions());
    [Fact] public void As_enumerable() => Assert.Equal("Dee Eve", Queryables.SwitchToMemory());
}

public class SolutionsTests
{
    [Fact]
    public void Top_per_region()
    {
        Sale[] sales = [new("N", "a", 1), new("S", "b", 5), new("N", "c", 3), new("N", "d", 2)];
        var top = Reports.TopPerRegion(sales, 2).Select(r => $"{r.Region}:{string.Join(",", r.Top.Select(s => s.Product))}");
        Assert.Equal(["N:c,d", "S:b"], top);
    }

    [Fact]
    public void Most_common() =>
        Assert.Equal([("to", 2), ("be", 2)], Words.MostCommon("To be, or not to be!", 2).Reverse().ToArray());

    [Fact]
    public void Scan() => Assert.Equal([1, 3, 6], new[] { 1, 2, 3 }.Scan(0, (s, x) => s + x));

    [Fact]
    public void Chunk_while()
    {
        var runs = new[] { 1, 2, 3, 7, 8, 10 }.ChunkWhile((a, b) => b == a + 1).Select(c => string.Join(",", c));
        Assert.Equal(["1,2,3", "7,8", "10"], runs);
        Assert.Empty(Array.Empty<int>().ChunkWhile((_, _) => true));
    }

    [Fact]
    public void Merge_sorted()
    {
        Assert.Equal([1, 2, 3, 4, 9], new[] { 1, 3, 9 }.MergeSorted([2, 4]));
        var evens = Enumerable.InfiniteSequence(0, 2);
        var odds = Enumerable.InfiniteSequence(1, 2);
        Assert.Equal([0, 1, 2, 3, 4], evens.MergeSorted(odds).Take(5));
    }

    [Fact]
    public async Task Batch()
    {
        var batches = await Enumerable.Range(1, 5).ToAsyncEnumerable().Batch(2).ToListAsync();
        Assert.Equal(["1,2", "3,4", "5"], batches.Select(b => string.Join(",", b)));
    }
}
