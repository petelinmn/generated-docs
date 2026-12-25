using Suggest.Examples;
using Suggest.Solutions;

namespace Suggest.Tests;

public class TrieTests
{
    private static readonly SuggestionIndex Index = new(
        [new("car", 10), new("cat", 30), new("cart", 20), new("dog", 99)], size: 2);

    [Fact]
    public void Returns_the_heaviest_phrases_for_a_prefix()
    {
        Assert.Equal(["cat", "cart"], Index.Suggest("ca"));
        Assert.Equal(["cart", "car"], Index.Suggest("car"));
    }

    [Fact]
    public void Input_is_normalized_and_unknown_prefixes_are_empty()
    {
        Assert.Equal(["dog"], Index.Suggest("  DO "));
        Assert.Empty(Index.Suggest("x"));
    }
}

public class RefreshTests
{
    [Fact]
    public void A_rebuild_replaces_the_index_and_filters_blocked_phrases()
    {
        var service = new SuggestionService(size: 5, new HashSet<string> { "bad word" });
        service.Rebuild([new("book", 1), new("Bad Word", 100)]);

        Assert.Equal(["book"], service.Suggest("b"));

        service.Rebuild([new("bike", 1)]);
        Assert.Equal(["bike"], service.Suggest("b"));
    }

    [Fact]
    public void Old_popularity_decays()
    {
        var merged = SuggestionService.Merge([new("old", 100), new("gone", 1)], [new("new", 60), new("Old", 5)], 0.5)
            .ToDictionary(p => p.Text, p => p.Weight);

        Assert.Equal(55, merged["old"]);
        Assert.Equal(60, merged["new"]);
        Assert.False(merged.ContainsKey("gone"));
    }
}

public class SolutionsTests
{
    [Theory]
    [InlineData("apple", 0)]
    [InlineData("kiwi", 1)]
    [InlineData("zebra", 2)]
    public void Sharding(string prefix, int shard) => Assert.Equal(shard, Exercises.Shard(prefix, ["h", "q"]));

    [Fact]
    public void Client_waits_for_a_pause()
    {
        Assert.False(Exercises.ShouldQuery("a", TimeSpan.FromSeconds(1), 2, TimeSpan.FromMilliseconds(100)));
        Assert.False(Exercises.ShouldQuery("ab", TimeSpan.FromMilliseconds(50), 2, TimeSpan.FromMilliseconds(100)));
        Assert.True(Exercises.ShouldQuery("ab", TimeSpan.FromMilliseconds(100), 2, TimeSpan.FromMilliseconds(100)));
    }

    [Fact]
    public void Top_k() => Assert.Equal(["c", "a"], Exercises.TopK([("a", 5), ("b", 1), ("c", 9)], 2));
}

public class FreshTests
{
    [Fact]
    public void A_recent_phrase_can_overtake_an_old_one()
    {
        var top = FreshSuggestions.Merge(
            [new("cat food", 900), new("car rental", 800)],
            [new("cat video", 100), new("car rental", 5)],
            boost: 10, size: 2);

        Assert.Equal(["cat video", "cat food"], top);
    }

    [Fact]
    public void Composed_and_decomposed_text_is_one_fresh_phrase()
    {
        var composed = "caf\u00e9";
        var decomposed = "cafe\u0301";

        Assert.NotEqual(composed, decomposed);
        Assert.Equal(FreshSuggestions.Canonical(composed), FreshSuggestions.Canonical(decomposed));
        Assert.Single(FreshSuggestions.Merge([new(composed, 1)], [new(decomposed, 1)], 1, 10));
    }
}
