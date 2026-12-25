using Feed.Examples;
using Feed.Solutions;

namespace Feed.Tests;

public class PullTests
{
    [Fact]
    public void Read_merges_followed_authors_newest_first()
    {
        var feed = new PullFeed();
        feed.Follow("ann", "bob");
        feed.Follow("ann", "cat");
        feed.Publish("bob", "1");
        feed.Publish("cat", "2");
        feed.Publish("dan", "not followed");

        Assert.Equal(["2", "1"], feed.Read("ann", 10).Select(p => p.Text));
        Assert.Equal(2, feed.AuthorsVisited);
    }
}

public class PushTests
{
    [Fact]
    public void Publish_costs_one_write_per_follower_and_the_inbox_is_bounded()
    {
        var feed = new PushFeed(inboxSize: 2);
        foreach (var reader in new[] { "a", "b", "c" }) feed.Follow(reader, "bob");

        feed.Publish("bob", "1");
        feed.Publish("bob", "2");
        feed.Publish("bob", "3");

        Assert.Equal(9, feed.Writes);
        Assert.Equal(["3", "2"], feed.Read("a", 10).Select(p => p.Text));
    }

    [Fact]
    public void A_new_follower_does_not_see_earlier_posts()
    {
        var feed = new PushFeed(inboxSize: 10);
        feed.Publish("bob", "old");
        feed.Follow("ann", "bob");

        Assert.Empty(feed.Read("ann", 10));
    }
}

public class HybridTests
{
    private static HybridFeed Build()
    {
        var feed = new HybridFeed(celebrityThreshold: 3);
        feed.Follow("ann", "friend");
        foreach (var reader in new[] { "ann", "x", "y" }) feed.Follow(reader, "star");
        return feed;
    }

    [Fact]
    public void Celebrity_posts_are_not_fanned_out_but_still_appear()
    {
        var feed = Build();
        feed.Publish("friend", "hi");
        feed.Publish("star", "news");

        Assert.Equal(1, feed.Writes);
        Assert.Equal(["news", "hi"], feed.Read("ann", 10).Select(p => p.Text));
    }

    [Fact]
    public void Cursor_returns_the_next_page_without_repeats()
    {
        var feed = Build();
        for (var i = 1; i <= 5; i++) feed.Publish(i % 2 == 0 ? "star" : "friend", i.ToString());

        var first = feed.Read("ann", 2);
        feed.Publish("friend", "6");                          // arrives between the two requests
        var second = feed.Read("ann", 2, before: first[^1].Id);

        Assert.Equal(["5", "4"], first.Select(p => p.Text));
        Assert.Equal(["3", "2"], second.Select(p => p.Text));
    }

    [Fact]
    public void Crossing_the_threshold_does_not_duplicate_posts()
    {
        var feed = new HybridFeed(celebrityThreshold: 2);
        feed.Follow("ann", "bob");
        feed.Publish("bob", "pushed");
        feed.Follow("x", "bob");                              // bob becomes a celebrity

        Assert.Single(feed.Read("ann", 10));
    }
}

public class SolutionsTests
{
    [Fact]
    public void Capacity_estimate() =>
        Assert.Equal(231_481, Exercises.FanoutWritesPerSecond(100_000_000, 200));

    [Fact]
    public void Merge_takes_the_newest_across_sources()
    {
        static Post P(long id) => new(id, "a", "");
        var merged = Exercises.MergeNewest([[P(9), P(3)], [P(8), P(7)], []], 3);

        Assert.Equal([9L, 8L, 7L], merged.Select(p => p.Id));
    }

    [Fact]
    public void Deleted_and_blocked_posts_are_filtered_on_read()
    {
        Post[] inbox = [new(1, "bob", ""), new(2, "troll", ""), new(3, "bob", "")];
        var visible = Exercises.Visible(inbox, new HashSet<long> { 3 }, new HashSet<string> { "troll" });

        Assert.Equal([1L], visible.Select(p => p.Id));
    }
}

public class RankedPageTests
{
    private static readonly Ranked[] Posts = [new(1, 50), new(2, 70), new(3, 50), new(4, 50), new(5, 10)];

    [Fact]
    public void Equal_scores_are_neither_skipped_nor_repeated()
    {
        var seen = new List<long>();
        Ranked? cursor = null;
        do
        {
            var page = RankedPages.Page(Posts, limit: 2, cursor);
            seen.AddRange(page.Items.Select(p => p.Id));
            cursor = page.Next;
        } while (cursor is not null);

        Assert.Equal([2, 4, 3, 1, 5], seen);
    }

    [Fact]
    public void A_score_that_changes_between_pages_repeats_a_post()
    {
        var first = RankedPages.Page(Posts, limit: 2);
        var changed = Posts.Select(p => p.Id == 2 ? p with { Score = 20 } : p);

        var second = RankedPages.Page(changed, limit: 4, first.Next);

        Assert.Contains(2L, second.Items.Select(p => p.Id));   // already shown on the first page
    }
}
