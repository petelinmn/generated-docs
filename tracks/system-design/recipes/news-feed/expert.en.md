---
title: "News feed: expert"
lang: en
track: system-design
kind: recipe
doc: expert
slug: news-feed
part: 2
tags: [news-feed,fan-out,pagination,caching,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-25
---

# News feed: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Failures

| Failure | Effect | Response |
|---|---|---|
| workers stop | new posts do not appear | the queue holds them; they catch up; alert on lag |
| inbox cache lost | empty feeds | rebuild from `posts` and `follows`, pull meanwhile |
| redelivered event | duplicates in inboxes | uniqueness on `(reader_id, post_id)` |
| deleted post | stays in inboxes | filter on read, clean later |

## Ordering and identifiers

A cursor needs a monotonic key. Within one process a counter works; across several, a time-ordered id (for example UUID v7 or Snowflake-like), remembering that node clocks differ and the order is approximate.

## Ranking

A chronological feed is simple. With score ranking an `id` cursor no longer works: freeze a snapshot of the results or encode score and `id` in the cursor.

## Gotchas

- The celebrity threshold changes: deduplication is needed (there is a test).
- A new follower under push sees no old posts without backfill.
- Blocks and privacy are checked on read, otherwise already fanned-out posts stay visible.

## The cursor with ranking

If a score defines the order, the cursor consists of the score and the identifier: the identifier settles ties.

```csharp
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
```

[Ex04_RankedCursor.cs](code/Examples/Ex04_RankedCursor.cs)

This works while scores do not change between pages. The second test shows the opposite: a post whose score fell after the first page appears again. So the first request freezes a snapshot — a list of a few hundred identifiers with a short lifetime — and pages through it.

## How ranking is built

| Stage | What it does | Volume |
|---|---|---|
| candidate selection | posts from the inbox, celebrities, recommendations | thousands |
| light scoring | cheap features: freshness, closeness to the author | hundreds |
| heavy model | probability of a reaction | tens |
| rules | author diversity, filters, ads | a page |

The model must not block the feed: if it fails or exceeds its time, chronological order is served. Impressions and reactions are recorded as an event stream apart from the read path.

## Interview questions

**1. When is pull better than push?**

<details><summary>Answer</summary>

Few reads relative to writes, authors with huge audiences, inactive readers.

</details>

**2. How do you not lose the post event?**

<details><summary>Answer</summary>

An outbox in the same transaction and an idempotent consumer.

</details>

**3. Why a cursor instead of a page number?**

<details><summary>Answer</summary>

New posts shift offsets and rows repeat.

</details>

**4. What do you measure?**

<details><summary>Answer</summary>

p99 of feed reads, delay from publish to appearance, queue lag, cache miss rate.

</details>

**5. A celebrity deleted a post. What should be done?**

<details><summary>Answer</summary>

Mark it in `posts` and drop the cached post body. References in inboxes are filtered at read time.

</details>

**6. A worker delivered a post to half the followers and died. What happens on retry?**

<details><summary>Answer</summary>

The first half gets a repeated insert, cut off by the uniqueness of `(reader_id, post_id)`. A large fan-out is split into portions so that only unfinished ones are repeated.

</details>

**7. A trick: does an author need their own post immediately after publishing?**

<details><summary>Answer</summary>

Yes: otherwise publishing seems to have failed. Own posts are mixed in at read time without waiting for fan-out.

</details>

**8. How is the celebrity threshold chosen?**

<details><summary>Answer</summary>

Compare the cost of writing (followers × posts) with reading (active readers × celebrity follows) and check by measurement. There is no universal number.

</details>

**9. Why not shard inboxes by `author_id`?**

<details><summary>Answer</summary>

Reading a feed would hit every shard. Inboxes are split by `reader_id`, posts by `author_id`.

</details>

**10. How are all feeds rebuilt after a fan-out bug?**

<details><summary>Answer</summary>

Gradually and on demand: mark a feed stale and assemble it at the next read with a rate limit, so as not to overload `posts`.

</details>

## Code review checklist

- [ ] Fan-out is asynchronous and idempotent, and the event is not lost.
- [ ] The cursor is unambiguous for equal keys; no `OFFSET`.
- [ ] Deletions, blocks and privacy are checked at read time.
- [ ] Inbox length is limited.
- [ ] Posts are loaded in a batch, not one by one.
- [ ] A ranking failure does not break the feed.

## Related materials

- [Replication and partitioning](../../modules/06-replication-and-partitioning/overview.en.md)
- [Observability](../../modules/14-observability-and-slo/overview.en.md)

## Sources

- [RFC 9562: UUID version 7](https://www.rfc-editor.org/rfc/rfc9562)
