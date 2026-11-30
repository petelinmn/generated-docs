// Example: fan-out on read - the feed is assembled when it is requested.
//
// Module: system-design/recipes/news-feed (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Pull"
namespace Feed.Examples;

public sealed record Post(long Id, string Author, string Text);

#region pull
public sealed class PullFeed
{
    private readonly Dictionary<string, List<Post>> _posts = [];
    private readonly Dictionary<string, HashSet<string>> _follows = [];
    private long _nextId;

    // How many authors a read has to visit: the cost grows with the number of followees.
    public int AuthorsVisited { get; private set; }

    public void Follow(string reader, string author) => Set(reader).Add(author);

    public Post Publish(string author, string text)
    {
        var post = new Post(++_nextId, author, text);
        if (!_posts.TryGetValue(author, out var list)) _posts[author] = list = [];
        list.Add(post);
        return post;
    }

    public IReadOnlyList<Post> Read(string reader, int limit)
    {
        var authors = Set(reader);
        AuthorsVisited = authors.Count;
        return authors
            .SelectMany(a => _posts.TryGetValue(a, out var list) ? list.TakeLast(limit) : [])
            .OrderByDescending(p => p.Id)
            .Take(limit)
            .ToList();
    }

    private HashSet<string> Set(string reader) =>
        _follows.TryGetValue(reader, out var set) ? set : _follows[reader] = [];
}
#endregion
