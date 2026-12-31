---
title: "06 · Streams: advanced"
lang: en
track: rust-async
kind: module
doc: advanced
slug: 06-streams
part: 2
tags: [rust, tokio, streams, concurrency-limits, backpressure]
versions: "Rust 1.101, Tokio 1.55, futures 0.3"
status: draft
updated: 2026-12-31
---

# 06 · Streams: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## Bounded concurrency

The prices of a thousand products are needed. One by one takes long, all at once gets you blocked by the supplier. `map` creates a stream of **futures**, and `buffered` runs them in a group no bigger than given:

```rust
use futures::StreamExt;
use futures::stream;
use std::sync::atomic::{AtomicU32, Ordering};
use std::time::Duration;

static NOW: AtomicU32 = AtomicU32::new(0);
static PEAK: AtomicU32 = AtomicU32::new(0);

async fn price(id: u64) -> u64 {
    PEAK.fetch_max(NOW.fetch_add(1, Ordering::SeqCst) + 1, Ordering::SeqCst);
    tokio::time::sleep(Duration::from_millis(60 - id * 10)).await;
    NOW.fetch_sub(1, Ordering::SeqCst);
    id * 100
}

#[tokio::main]
async fn main() {
    let ordered: Vec<u64> = stream::iter(1..=5).map(price).buffered(3).collect().await;
    println!("buffered {ordered:?}, peak {}", PEAK.swap(0, Ordering::SeqCst));

    let mut any: Vec<u64> = stream::iter(1..=5).map(price).buffer_unordered(3).collect().await;
    print!("buffer_unordered first {}, ", any[0]);
    any.sort();
    println!("sorted {any:?}, peak {}", PEAK.load(Ordering::SeqCst));
}
```

```text
buffered [100, 200, 300, 400, 500], peak 3
buffer_unordered first 300, sorted [100, 200, 300, 400, 500], peak 3
```

Walkthrough:

- Three requests worked at the same time.
- `buffered` gives results in the original order: the ready ones wait for the slow one.
- `buffer_unordered` gives them as they become ready. The third came first: it was the fastest in the first three.
- All of this is one task: the futures take turns but do not run on different cores. For computations wrap each in `tokio::spawn`.

## Errors in a stream

```rust
use futures::stream;
use futures::{StreamExt, TryStreamExt};

fn lines() -> impl futures::Stream<Item = Result<u32, String>> {
    stream::iter(["450", "39O", "520"]).map(|line| line.parse().map_err(|_| format!("bad price {line}")))
}

#[tokio::main]
async fn main() {
    let all: Result<Vec<u32>, String> = lines().try_collect().await;
    println!("{all:?}");

    let good: Vec<u32> = lines()
        .filter_map(|line| async move { line.inspect_err(|e| println!("skipped: {e}")).ok() })
        .collect()
        .await;
    println!("{good:?}");
}
```

```text
Err("bad price 39O")
skipped: bad price 39O
[450, 520]
```

`try_collect` stops at the first error, and the third price is not read. `filter_map` skips the bad lines. The choice depends on the meaning: a price list import is usually rejected as a whole, a visit log is not.

## Batches with a waiting time

A database takes rows faster in batches, but the last row must not wait forever:

```rust
use std::time::Duration;
use tokio::sync::mpsc;
use tokio_stream::StreamExt;
use tokio_stream::wrappers::ReceiverStream;

#[tokio::main]
async fn main() {
    let (tx, rx) = mpsc::channel(16);
    tokio::spawn(async move {
        for id in 1..=5 {
            tx.send(id).await.unwrap();
        }
        tokio::time::sleep(Duration::from_millis(200)).await;
        tx.send(6).await.unwrap();
    });

    let batches = ReceiverStream::new(rx).chunks_timeout(3, Duration::from_millis(50));
    tokio::pin!(batches);
    while let Some(batch) = batches.next().await {
        println!("save {batch:?}");
    }
}
```

```text
save [1, 2, 3]
save [4, 5]
save [6]
```

`chunks_timeout` from `tokio-stream` gives a batch when three items have been collected or 50 ms have passed. There are no empty batches.

## Related materials

- [Channels and synchronization](../03-channels-and-sync/overview.en.md)
- [Timeouts and shutdown](../05-timeouts-and-shutdown/overview.en.md)
- [Closures and iterators (Rust)](../../../rust/modules/10-closures-and-iterators/overview.en.md)
- [asyncio (Python)](../../../python/modules/14-asyncio/overview.en.md)

## Sources

- [buffered](https://docs.rs/futures/0.3/futures/stream/trait.StreamExt.html#method.buffered)
- [TryStreamExt](https://docs.rs/futures/0.3/futures/stream/trait.TryStreamExt.html)
- [chunks_timeout](https://docs.rs/tokio-stream/0.1/tokio_stream/trait.StreamExt.html#method.chunks_timeout)
