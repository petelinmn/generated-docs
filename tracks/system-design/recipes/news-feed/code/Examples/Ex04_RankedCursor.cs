// Example: paging a ranked feed with a cursor made of the score and the identifier.
//
// Module: system-design/recipes/news-feed (expert)
// Tests: dotnet test --filter "FullyQualifiedName~Ranked"
namespace Feed.Examples;

#region ranked
public sealed record Ranked(long Id, int Score);

public static class RankedPages
{
    // The identifier breaks ties: without it equal scores would be skipped or repeated.
    public static (IReadOnlyList<Ranked> Items, Ranked? Next) Page(
        IEnumerable<Ranked> snapshot, int limit, Ranked? after = null)
    {
        var items = snapshot
            .Where(p => after is null
                || p.Score < after.Score
                || (p.Score == after.Score && p.Id < after.Id))
            .OrderByDescending(p => p.Score)
            .ThenByDescending(p => p.Id)
            .Take(limit)
            .ToList();
        return (items, items.Count == limit ? items[^1] : null);
    }
}
#endregion
