---
title: "06 · Streams"
lang: en
track: rust-async
kind: module
doc: overview
slug: 06-streams
part: 2
levels: [1, 2, 3, 4]
tags: [rust, tokio, streams, concurrency-limits, backpressure]
versions: "Rust 1.101, Tokio 1.55, futures 0.3"
status: draft
updated: 2026-12-31
---

# 06 · Streams

🌐 [Русский](overview.ru.md) · **English**

> A `Stream` is an asynchronous iterator: each next value has to be waited for. Adapters filter, collect into batches and limit the number of simultaneous operations.

## In short

The module covers reading a stream, creating your own, parallel processing with a limit, and errors.

## Key ideas

- `next().await` returns `Some`, or `None` at the end.
- A stream is lazy: nothing happens until it is read.
- `buffered(n)` keeps at most `n` operations and preserves order.
- `try_collect` stops at the first error.
- A channel receiver becomes a stream with a wrapper.

## Minimal example

```rust
use futures::StreamExt;
use futures::stream;

#[tokio::main]
async fn main() {
    let mut orders = stream::iter(["sencha", "assam", "oolong"]);
    while let Some(tea) = orders.next().await {
        println!("order: {tea}");
    }

    let total: u32 = stream::iter([450, 390, 520])
        .filter(|price| futures::future::ready(*price < 500))
        .map(|price| price * 2)
        .fold(0, |sum, price| async move { sum + price })
        .await;
    println!("total {total}");
}
```

```text
order: sencha
order: assam
order: oolong
total 1680
```

## When to use it and when not

| Task | Tool |
|---|---|
| values arrive over time | a `Stream` |
| everything is already in memory | an ordinary iterator |
| hundreds of requests with a limit | `buffer_unordered` |
| simply reading a channel | `recv` in a loop |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `Stream`, `while let`, adapters |
| [2. Advanced](advanced.en.md) | limiting concurrency, errors in a stream, time |
| [3. Expert](expert.en.md) | `poll_next`, a custom stream, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rust-async 06-streams level 5` |
| 6. Tests | not created yet — `/learn rust-async 06-streams level 6` |

## Related materials

- [Channels and synchronization](../03-channels-and-sync/overview.en.md)
- [Timeouts and shutdown](../05-timeouts-and-shutdown/overview.en.md)
- [Closures and iterators (Rust)](../../../rust/modules/10-closures-and-iterators/overview.en.md)
- [asyncio (Python)](../../../python/modules/14-asyncio/overview.en.md)
