---
title: "News feed: basics"
lang: en
track: system-design
kind: recipe
doc: basics
slug: news-feed
part: 2
tags: [news-feed,fan-out,pagination,caching,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# News feed: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [design process](../../modules/01-design-process/basics.en.md), [caching](../../modules/03-caching/basics.en.md) · **Time:** ~1.5 h

## The design plan

Walk every problem in the same order: requirements → estimates → API → data → diagram → bottlenecks → failures. Do not start with technology names.

## 1. Requirements

**Functional:** publish a post; follow an author; open a feed of posts from followed authors, newest first; page further.

**Non-functional:** the feed opens fast (target p99 under 200 ms); a post may appear a few seconds late; availability matters more than strict consistency.

**Out of scope:** recommendations, comments, direct messages. Saying so is part of the answer.

## 2. Estimates

Assumptions (stated and confirmed, not silently invented): 10 million daily active users, each opens the feed 10 times and publishes 0.1 posts; 200 followers on average.

| What | Calculation | Result |
|---|---|---|
| feed reads | 10M × 10 / 86 400 | ≈ 1 160 per second, 3× at peak |
| publications | 10M × 0.1 / 86 400 | ≈ 12 per second |
| inbox writes | 12 × 200 | ≈ 2 300 per second |

Reads outnumber publications by two orders of magnitude: it pays to do work at write time.

## 3. API

| Request | Response |
|---|---|
| `POST /posts` `{ "text": "…" }` | `201`, the post id |
| `PUT /follows/{author}` | `204`, idempotent |
| `GET /feed?limit=20&before={id}` | posts and the next page cursor |

## 4. Data

`posts(id, author_id, text, created_at)` is the source of truth; `follows(reader_id, author_id)` indexed both ways; `inbox(reader_id, post_id)` is the prepared feed and can be rebuilt.

## 5. Two basic approaches

**Fan-out on read (pull):** the feed is assembled at request time from all authors' posts.

```csharp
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
```

[Ex01_Pull.cs](code/Examples/Ex01_Pull.cs)

**Fan-out on write (push):** a post is copied into every follower's inbox.

```csharp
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
```

[Ex02_Push.cs](code/Examples/Ex02_Push.cs)

| | Pull | Push |
|---|---|---|
| write | cheap | one write per follower |
| read | grows with the number of followees | fast |
| a new follower | sees old posts at once | does not without backfill |
| storage | posts only | plus copies of references |

## Beginner mistakes

- ❌ Drawing a broker and three databases first → ✅ requirements and numbers first.
- ❌ Choosing an approach without the read/write ratio.
- ❌ Copying post text into inboxes → ✅ store the post id; the example keeps the object only for brevity.

## Related materials

- [Design case studies](../../modules/17-design-case-studies/overview.en.md)

## Sources

- [Event-driven architecture](https://learn.microsoft.com/azure/architecture/guide/architecture-styles/event-driven)
