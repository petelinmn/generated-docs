// Example: fan-out on write - every new post is copied into the inbox of each follower.
//
// Module: system-design/recipes/news-feed (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Push"
namespace Feed.Examples;

#region push
public sealed class PushFeed(int inboxSize)
{
    private readonly Dictionary<string, HashSet<string>> _followers = [];
    private readonly Dictionary<string, LinkedList<Post>> _inboxes = [];
    private long _nextId;

    // Total inbox writes: one post by an author with N followers costs N writes.
    public long Writes { get; private set; }

    public void Follow(string reader, string author)
    {
        if (!_followers.TryGetValue(author, out var set)) _followers[author] = set = [];
        set.Add(reader);
    }

    public Post Publish(string author, string text)
    {
        var post = new Post(++_nextId, author, text);
        foreach (var reader in _followers.GetValueOrDefault(author) ?? [])
        {
            if (!_inboxes.TryGetValue(reader, out var inbox)) _inboxes[reader] = inbox = [];
            inbox.AddFirst(post);
            if (inbox.Count > inboxSize) inbox.RemoveLast();   // the inbox is a cache, not the archive
            Writes++;
        }
        return post;
    }

    public IReadOnlyList<Post> Read(string reader, int limit) =>
        _inboxes.TryGetValue(reader, out var inbox) ? inbox.Take(limit).ToList() : [];
}
#endregion
