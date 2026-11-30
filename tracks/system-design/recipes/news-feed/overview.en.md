---
title: "Designing a news feed"
lang: en
track: system-design
kind: recipe
doc: overview
slug: news-feed
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [news-feed,fan-out,pagination,caching,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Designing a news feed

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

How to design a follow feed: from requirements and estimates to hybrid fan-out and failures.

## Key ideas

- Start with requirements and numbers.
- Push works at write time, pull at read time.
- Celebrities break pure push: use a hybrid.
- Page with a cursor.
- Inboxes are a rebuildable cache.

## Minimal example

```csharp
var feed = new HybridFeed(celebrityThreshold: 3);
feed.Follow("ann", "bob");
feed.Publish("bob", "hello");
var page = feed.Read("ann", limit: 20);
```

## When to use and when not

- ✅ Follows and a stream of events for many readers.
- ❌ A small application: a `JOIN` with an index is enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | design plan, estimates, pull and push |
| [2. Advanced](advanced.en.md) | hybrid, diagram, bottlenecks |
| [3. Expert](expert.en.md) | failures, ordering, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | [code/Examples](code/Examples/Ex03_Hybrid.cs) |
| 6. Tests | [code/Tests](code/Tests/FeedTests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [design process](../../modules/01-design-process/overview.en.md)
- Next: [notification service](../notification-service/overview.en.md), [messenger](../chat-messenger/overview.en.md)
