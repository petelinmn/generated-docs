using System.Collections.Immutable;
using System.Collections.ObjectModel;
using Examples;
using Solutions;

namespace Tests;

public class SequencesTests
{
    [Fact]
    public void List_capacity_doubles() =>
        Assert.Equal([4, 8, 16, 32, 64], Sequences.CapacityHistory(40));

    [Fact]
    public void RemoveAll_keeps_order() =>
        Assert.Equal([1, 3, 5], Sequences.WithoutEven([1, 2, 3, 4, 5, 6]));

    [Fact]
    public void Linked_list_moves_the_same_node() =>
        Assert.Equal("c,a,b,d", Sequences.MoveToFront(["a", "b", "c", "d"], "c"));

    [Fact]
    public void Array_segment_writes_through() =>
        Assert.Equal([1, 4, 6, 4], Sequences.DoubleMiddle([1, 2, 3, 4]));

    [Fact]
    public void Span_over_list() => Assert.Equal(6, Sequences.SumViaSpan([1, 2, 3]));
}

public class QueuesAndStacksTests
{
    [Fact]
    public void Bfs_counts_steps()
    {
        var graph = new Dictionary<string, string[]>
        {
            ["a"] = ["b", "c"], ["b"] = ["d"], ["c"] = ["d"], ["d"] = ["e"],
        };
        Assert.Equal(3, QueuesAndStacks.Steps(graph, "a", "e"));
        Assert.Equal(-1, QueuesAndStacks.Steps(graph, "e", "a"));
    }

    [Theory]
    [InlineData("([]{})", true)]
    [InlineData("([)]", false)]
    [InlineData("((", false)]
    [InlineData(")", false)]
    public void Brackets(string text, bool expected) => Assert.Equal(expected, QueuesAndStacks.Balanced(text));

    [Fact]
    public void Min_heap_and_max_heap()
    {
        Assert.Equal(["fix", "test", "docs"], QueuesAndStacks.ByPriority([("docs", 3), ("fix", 1), ("test", 2)]));
        Assert.Equal([9, 5, 3, 1], QueuesAndStacks.Descending([3, 9, 1, 5]));
    }

    [Fact]
    public void Dijkstra_skips_stale_entries()
    {
        var graph = new Dictionary<string, (string, int)[]>
        {
            ["a"] = [("b", 5), ("c", 1)],
            ["c"] = [("b", 1)],
            ["b"] = [("d", 1)],
        };
        var dist = QueuesAndStacks.ShortestDistances(graph, "a");
        Assert.Equal(2, dist["b"]);
        Assert.Equal(3, dist["d"]);
    }
}

public class DictionariesTests
{
    [Fact]
    public void Word_count_is_case_insensitive()
    {
        var counts = Dictionaries.WordCount("To be or not to BE");
        Assert.Equal(2, counts["to"]);
        Assert.Equal(2, counts["be"]);
        Assert.Equal(4, counts.Count);
    }

    [Fact]
    public void Alternate_lookup_by_span() =>
        Assert.Equal(5, Dictionaries.CountKnown(new() { ["apple"] = 2, ["pear"] = 3 }, "apple, kiwi ,pear"));

    [Fact]
    public void Sorted_dictionaries()
    {
        var (tree, arrays) = Dictionaries.SortedViews([new(3, "c"), new(1, "a"), new(2, "b")]);
        Assert.Equal("1,2,3", tree);
        Assert.Equal("1..3", arrays);
    }

    [Fact]
    public void Ordered_dictionary_keeps_positions() =>
        Assert.Equal("restore,build,test | [2]=test:6 | IndexOf(build)=1", Dictionaries.Ordered());

    [Fact]
    public void Lookup_missing_key_is_empty() =>
        Assert.Equal((2, 0), Dictionaries.ByFirstLetter(["apple", "Avocado", "banana"]));
}

public class SetsTests
{
    [Fact]
    public void Set_algebra() => Assert.Equal(("2,3", "1", true), Sets.Compare([1, 2, 3], [2, 3, 4]));

    [Fact]
    public void Sorted_view_is_live() => Assert.Equal(("5,10", "5,7,10"), Sets.Range([1, 5, 10, 15], 4, 12, 7));

    [Fact]
    public void Ceiling()
    {
        var set = new SortedSet<int> { 10, 20, 30 };
        Assert.Equal(20, Sets.Ceiling(set, 11));
        Assert.Equal(10, Sets.Ceiling(set, 10));
        Assert.Null(Sets.Ceiling(set, 31));
    }

    [Fact]
    public void Sieve() => Assert.Equal([2, 3, 5, 7, 11, 13, 17, 19], Sets.Primes(20));
}

public class ObjectModelTests
{
    [Fact]
    public void Collection_hooks_normalize_every_path()
    {
        var tags = new Tags { " CSharp " };
        tags.Insert(0, "DotNet");
        tags[1] = "Linq ";
        Assert.Equal(["dotnet", "linq"], tags);
        Assert.Throws<ArgumentException>(() => tags.Add(" "));
    }

    [Fact]
    public void Keyed_collection_has_index_and_order()
    {
        var catalog = new Catalog { new("B-2", "Bolt"), new("A-1", "Anchor") };
        Assert.Equal("Anchor", catalog["A-1"].Name);
        Assert.Equal("Bolt", catalog[0].Name); // int indexer: position
        Assert.Throws<ArgumentException>(() => catalog.Add(new("A-1", "Duplicate")));
    }

    [Fact]
    public void Observable_events() =>
        Assert.Equal(["add a at 0", "add b at 1", "move 1->0", "remove a", "reset"], ObjectModel.Events());

    [Fact]
    public void Read_only_view_sees_changes() => Assert.Equal((3, 2), ObjectModel.ViewVersusCopy());

    [Fact]
    public void Observable_cannot_change_inside_handler_with_two_subscribers()
    {
        var items = new ObservableCollection<int>();
        items.CollectionChanged += (_, _) => { };
        items.CollectionChanged += (_, _) => { if (items.Count < 3) items.Add(items.Count); };
        Assert.Throws<InvalidOperationException>(() => items.Add(0));
    }
}

public class ImmutableTests
{
    [Fact]
    public void Old_versions_stay_valid() => Assert.Equal((3, 4, 3), Immutable.Versions());

    [Fact]
    public void Ignored_result_is_a_bug()
    {
        var list = ImmutableList<int>.Empty;
        _ = list.Add(1); // the new list is thrown away
        Assert.Empty(list);
    }

    [Fact]
    public void Builders()
    {
        Assert.Equal(2, Immutable.Index(["a", "b", "a"])["a"]);
        Assert.Equal([1, 4, 9], Immutable.Squares(3));
        var builder = ImmutableArray.CreateBuilder<int>(4);
        builder.Add(1);
        Assert.Throws<InvalidOperationException>(() => builder.MoveToImmutable());
    }

    [Fact]
    public void Default_immutable_array_throws()
    {
        ImmutableArray<int> array = default;
        Assert.True(array.IsDefault);
        Assert.Throws<NullReferenceException>(() => array.Length);
    }

    [Fact]
    public void Flags_under_parallel_writes()
    {
        var flags = new Immutable.FeatureFlags();
        Parallel.For(0, 100, i => flags.Enable("f" + i));
        Assert.True(Enumerable.Range(0, 100).All(i => flags.IsOn("f" + i)));
    }
}

public class FrozenTests
{
    [Theory]
    [InlineData("index.HTML", "text/html")]
    [InlineData("logo.svg", "image/svg+xml")]
    [InlineData("data.bin", "application/octet-stream")]
    public void Mime(string file, string expected) => Assert.Equal(expected, Frozen.MimeType(file));

    // Implementation details of .NET 11: the strategy names may change between versions.
    [Fact]
    public void Strategy_depends_on_keys()
    {
        Assert.Equal("LengthBucketsFrozenDictionary`1", Frozen.Strategy(["a", "bb", "ccc"]));
        Assert.Equal("WithFullValues`3", Frozen.Strategy(Enumerable.Range(0, 1000)));
        Assert.Equal("Int32FrozenDictionary`1", Frozen.Strategy(Enumerable.Range(0, 1000).Select(i => i * 1_000_003)));
    }
}

public class ConcurrentTests
{
    [Fact]
    public void GetOrAdd_factory_runs_more_than_once_under_a_race() =>
        Assert.True(Concurrent.FactoryCalls(8) > 1);

    [Fact]
    public void Lazy_value_runs_once() => Assert.Equal(1, Concurrent.FactoryCallsWithLazy(8));

    [Fact]
    public void AddOrUpdate_counts_everything() =>
        Assert.Equal(10_000, Concurrent.CountParallel(Enumerable.Range(0, 10_000).Select(i => "w" + i % 7)));

    [Fact]
    public void Bounded_pipeline_keeps_fifo_order() =>
        Assert.Equal(Enumerable.Range(0, 100), Concurrent.Pipeline(100, 4));
}

public class LegacyTests
{
    [Fact]
    public void Hashtable_returns_null() => Assert.Equal((null, true), Legacy.HashtableBehaviour());

    [Fact]
    public void Name_value_collection() => Assert.Equal(("a,b", 2), Legacy.QueryValues());

    [Fact]
    public void Bit_vector_sections() => Assert.Equal(9 + (5 << 4), Legacy.PackedFlags());
}

// Implementation details of .NET 11 read by reflection; they may change in another runtime version.
public class InternalsTests
{
    [Fact]
    public void Prime_bucket_sizes() => Assert.Equal([3, 7, 17, 37, 89, 197, 431], Internals.BucketSizes(200));

    [Fact]
    public void Free_slot_is_reused() => Assert.Equal("d,b,c", Internals.OrderAfterRemove());

    [Fact]
    public void Four_ary_heap() => Assert.Equal("a,e,d,b,c,f", Internals.HeapArray());

    [Fact]
    public void Queue_wraps_around() => Assert.Equal((2, 1, 4), Internals.QueueRing());

    [Fact]
    public void Concurrent_dictionary_locks_per_cpu() =>
        Assert.Equal((37, Environment.ProcessorCount), Internals.ConcurrentLayout());

    [Fact]
    public void Misc()
    {
        Assert.True(Internals.LinkedListIsCircular());
        Assert.Equal(16, Internals.BitArrayBytes(100));
        Assert.Equal("System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer", Internals.StringComparerInside());
    }
}

public class SolutionTests
{
    [Fact]
    public void Solution_first_repeated()
    {
        Assert.True(Repeats.TryFirstRepeated([3, 1, 4, 1, 5, 3], out var r));
        Assert.Equal(1, r);
        Assert.False(Repeats.TryFirstRepeated([1, 2, 3], out _));
    }

    [Fact]
    public void Solution_top_k() =>
        Assert.Equal(["b", "a", "c"], TopWords.Top("a b c b a b d c e".Split(' '), 3));

    [Fact]
    public void Solution_lru()
    {
        var cache = new LruCache<string, int>(2);
        cache.Put("a", 1);
        cache.Put("b", 2);
        Assert.True(cache.TryGet("a", out _)); // a is now the most recent
        cache.Put("c", 3);                     // evicts b
        Assert.False(cache.TryGet("b", out _));
        cache.Put("a", 10);
        Assert.True(cache.TryGet("a", out var a));
        Assert.Equal(10, a);
        Assert.Equal(["a", "c"], cache.KeysByRecency());
        Assert.Equal(2, cache.Count);
    }

    [Fact]
    public void Solution_bookings()
    {
        var b = new Bookings();
        Assert.True(b.TryBook(10, 20));
        Assert.True(b.TryBook(20, 30));   // touching is fine: [10,20) and [20,30)
        Assert.False(b.TryBook(15, 25));
        Assert.False(b.TryBook(5, 11));
        Assert.True(b.TryBook(0, 10));
        Assert.False(b.TryBook(29, 40));
        Assert.Equal([(0, 10), (10, 20), (20, 30)], b.All);
    }

    [Fact]
    public void Solution_memo_runs_once_and_forgets_failures()
    {
        var calls = 0;
        var memo = new Memo<int, int>(k => { Interlocked.Increment(ref calls); Thread.Sleep(20); return k * 2; });
        Parallel.For(0, 16, _ => Assert.Equal(42, memo.Get(21)));
        Assert.Equal(1, calls);

        var attempts = 0;
        var flaky = new Memo<int, int>(k => ++attempts == 1 ? throw new InvalidOperationException() : k);
        Assert.Throws<InvalidOperationException>(() => flaky.Get(1));
        Assert.Equal(1, flaky.Get(1)); // the failure was not cached
    }

    [Fact]
    public void Solution_merge()
    {
        int[][] sources = [[1, 4, 9], [2, 3, 10], [], [5]];
        Assert.Equal([1, 2, 3, 4, 5, 9, 10], Merge.Sorted(sources));
        Assert.Equal([1, 2], Merge.Sorted(sources).Take(2)); // lazy: stops early
    }
}
