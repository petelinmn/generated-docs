using Solutions;

namespace Tests;

public class SolutionsTests
{
    [Fact]
    public void S01_word_frequency_ignores_case()
    {
        var freq = Exercises.WordFrequency("The cat and the hat. The end!");
        Assert.Equal(5, freq.Count);
        Assert.Equal(3, freq["the"]);
        Assert.Equal(1, freq["end"]);
    }

    [Fact]
    public void S02_distinct_keeps_order() => Assert.Equal([3, 1, 2], Exercises.Distinct([3, 1, 3, 2, 1]));

    [Fact]
    public void S03_modifying_during_foreach_throws()
    {
        Assert.Throws<InvalidOperationException>(() => Exercises.RemoveEvensInForeach([1, 2, 3, 4, 5, 6]));
        List<int> nums = [1, 2, 3, 4, 5, 6];
        Assert.Equal(3, Exercises.RemoveEvens(nums));
        Assert.Equal([1, 3, 5], nums);
    }

    [Fact]
    public void S04_max_of_a_sequence()
    {
        Assert.Equal(9, Exercises.Max([3, 9, 2]));
        Assert.Equal("zebra", Exercises.Max(["pear", "apple", "zebra"]));
        Assert.Throws<InvalidOperationException>(() => Exercises.Max(Array.Empty<int>()));
    }

    [Fact]
    public void S05_least_recently_used_is_evicted()
    {
        var cache = new LruCache<string, int>(2);
        cache.Put("a", 1);
        cache.Put("b", 2);
        Assert.True(cache.TryGet("a", out var a));
        Assert.Equal(1, a);
        cache.Put("c", 3);
        Assert.False(cache.TryGet("b", out _));
        Assert.True(cache.TryGet("a", out _));
        Assert.True(cache.TryGet("c", out _));
        Assert.Equal(2, cache.Count);
    }
}
