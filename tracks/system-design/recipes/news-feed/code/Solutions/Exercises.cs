// Solutions to the news feed exercises.
//
// Module: system-design/recipes/news-feed (exercises)
// Tests: dotnet test --filter "FullyQualifiedName~Solutions"
using Feed.Examples;

namespace Feed.Solutions;

public static class Exercises
{
    #region capacity
    // Exercise 1: how many inbox writes per second does pure fan-out on write cause?
    public static long FanoutWritesPerSecond(long postsPerDay, long averageFollowers) =>
        postsPerDay * averageFollowers / 86_400;
    #endregion

    #region merge
    // Exercise 2: merge already sorted (newest first) lists without sorting everything again.
    public static IReadOnlyList<Post> MergeNewest(IReadOnlyList<IReadOnlyList<Post>> sources, int limit)
    {
        var queue = new PriorityQueue<(int Source, int Index), long>();
        for (var s = 0; s < sources.Count; s++)
            if (sources[s].Count > 0) queue.Enqueue((s, 0), -sources[s][0].Id);

        var result = new List<Post>(limit);
        while (result.Count < limit && queue.TryDequeue(out var head, out _))
        {
            result.Add(sources[head.Source][head.Index]);
            var next = head.Index + 1;
            if (next < sources[head.Source].Count)
                queue.Enqueue((head.Source, next), -sources[head.Source][next].Id);
        }
        return result;
    }
    #endregion

    #region visible
    // Exercise 3: deletions and blocks are applied when reading, so inboxes need no rewrite.
    public static IReadOnlyList<Post> Visible(
        IEnumerable<Post> inbox, IReadOnlySet<long> deleted, IReadOnlySet<string> blocked) =>
        inbox.Where(p => !deleted.Contains(p.Id) && !blocked.Contains(p.Author)).ToList();
    #endregion
}
