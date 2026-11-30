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
updated: 2026-11-30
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

## Related materials

- [Replication and partitioning](../../modules/06-replication-and-partitioning/overview.en.md)
- [Observability](../../modules/14-observability-and-slo/overview.en.md)

## Sources

- [RFC 9562: UUID version 7](https://www.rfc-editor.org/rfc/rfc9562)
