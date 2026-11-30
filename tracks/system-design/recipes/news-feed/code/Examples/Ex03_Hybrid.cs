// Example: hybrid fan-out - push for ordinary authors, pull for very popular ones.
//
// Module: system-design/recipes/news-feed (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Hybrid"
namespace Feed.Examples;

#region hybrid
public sealed class HybridFeed(int celebrityThreshold)
{
    private readonly Dictionary<string, HashSet<string>> _followers = [];
    private readonly Dictionary<string, HashSet<string>> _following = [];
    private readonly Dictionary<string, List<Post>> _outboxes = [];
    private readonly Dictionary<string, List<Post>> _inboxes = [];
    private long _nextId;

    public long Writes { get; private set; }

    public bool IsCelebrity(string author) =>
        _followers.TryGetValue(author, out var set) && set.Count >= celebrityThreshold;

    public void Follow(string reader, string author)
    {
        Bucket(_followers, author).Add(reader);
        Bucket(_following, reader).Add(author);
    }

    public Post Publish(string author, string text)
    {
        var post = new Post(++_nextId, author, text);
        List(_outboxes, author).Add(post);                 // the source of truth
        if (IsCelebrity(author)) return post;              // readers will pull it
        foreach (var reader in _followers.GetValueOrDefault(author) ?? [])
        {
            List(_inboxes, reader).Add(post);
            Writes++;
        }
        return post;
    }

    public IReadOnlyList<Post> Read(string reader, int limit, long? before = null)
    {
        var pushed = _inboxes.GetValueOrDefault(reader) ?? [];
        var pulled = (_following.GetValueOrDefault(reader) ?? [])
            .Where(IsCelebrity)
            .SelectMany(a => _outboxes.GetValueOrDefault(a) ?? []);
        return pushed.Concat(pulled)
            .Where(p => before is null || p.Id < before)   // keyset cursor, not an offset
            .DistinctBy(p => p.Id)                         // an author may have crossed the threshold
            .OrderByDescending(p => p.Id)
            .Take(limit)
            .ToList();
    }

    private static HashSet<string> Bucket(Dictionary<string, HashSet<string>> map, string key) =>
        map.TryGetValue(key, out var set) ? set : map[key] = [];

    private static List<Post> List(Dictionary<string, List<Post>> map, string key) =>
        map.TryGetValue(key, out var list) ? list : map[key] = [];
}
#endregion
