---
title: "News feed: advanced"
lang: en
track: system-design
kind: recipe
doc: advanced
slug: news-feed
part: 2
tags: [news-feed,fan-out,pagination,caching,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-25
---

# News feed: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The celebrity problem

An author with 10 million followers causes 10 million writes per post under push. The hybrid: push for ordinary authors, pull at read time for popular ones.

```csharp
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
```

[Ex03_Hybrid.cs](code/Examples/Ex03_Hybrid.cs)

Two details: a `before` cursor instead of an offset (a new post does not shift pages) and removal of duplicates, because an author may cross the threshold after some posts were already fanned out.

## Diagram

```mermaid
flowchart LR
  C["client"] --> G["API gateway"]
  G --> P["post service"]
  G --> F["feed service"]
  P --> DB[("posts")]
  P --> Q["queue: PostCreated"]
  Q --> W["fan-out workers"]
  W --> I[("inbox cache")]
  F --> I
  F --> DB
```

Publishing answers right after storing the post and the event; fan-out is asynchronous. To avoid losing the event use an [outbox](../../modules/10-distributed-transactions/overview.en.md).

## Bottlenecks

| Bottleneck | Remedy |
|---|---|
| fan-out lags | more workers, partitioning by `reader_id`, monitor queue lag |
| inbox memory | cap the length, do not build for long-inactive users |
| a hot post | cache the post body separately |
| `posts` grows | shard by `author_id` or by time |

## The feed cache

An inbox holds only identifiers: the texts are fetched by a separate batched request and cached. Editing or deleting a post changes one record, not millions of copies.

| Decision | What it gives | What to mind |
|---|---|---|
| the inbox is a list in memory (say a sorted set in Redis) | the first page in one call | trim to a few hundred records |
| pages beyond the limit | assembled by a pull query | they are rarely needed |
| inactive readers | no feed is built | on return it is assembled once and then maintained by push |

For 10 million readers with 500 identifiers of 16 bytes that is about 80 GB of raw data; storage structures multiply the number several times.

## Following and unfollowing

After a follow the inbox is back-filled with the author's latest posts by a background job. After an unfollow the records are not cleaned urgently: reads filter by current follows, blocks and deletions. Because of the filter a page may come out shorter than the limit, so take extra.

## Common mistakes

- ❌ Fanning out synchronously inside the publish request.
- ❌ Paging with `OFFSET`: see the [pagination recipe](../../../postgresql/recipes/pagination/overview.en.md).
- ❌ Treating the inbox as the source of truth.

## Related materials

- [Messaging and events](../../modules/08-messaging-and-events/overview.en.md)

## Sources

- [Asynchronous messaging options](https://learn.microsoft.com/azure/architecture/guide/technology-choices/messaging)
