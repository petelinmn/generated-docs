---
title: "06 · Streams: basics"
lang: en
track: rust-async
kind: module
doc: basics
slug: 06-streams
part: 2
tags: [rust, tokio, streams, concurrency-limits, backpressure]
versions: "Rust 1.101, Tokio 1.55, futures 0.3"
status: draft
updated: 2026-12-31
---

# 06 · Streams: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 05](../05-timeouts-and-shutdown/basics.en.md), [iterators](../../../rust/modules/10-closures-and-iterators/basics.en.md) · **Time:** ~1 h

## What this module is about

The catalogue of a "Tea Stall" supplier comes in pages, and orders arrive all day long. The result is not one value but many, and each has to be waited for. A `Future` gives one value, and an iterator cannot wait. By the end of the module the reader can:

- read a stream of values;
- transform it with adapters;
- create a stream from a channel or pages.

## Model: a sushi belt

Dishes travel on a belt with pauses. A guest takes the next one when it arrives and may leave at any moment. A **stream** is such a belt. It differs from an [iterator](../../../rust/modules/10-closures-and-iterators/basics.en.md) in one thing: between the items the task yields to others.

| | one value | many values |
|---|---|---|
| at once | `T` | `Iterator` |
| with waiting | `Future` | `Stream` |

```mermaid
flowchart LR
  P[pages / channel / timer] --> S[Stream]
  S --> F[filter] --> M[map] --> C[collect / while let]
  C -.->|next: give me one more| S
```

The arrow back matters: the consumer asks for values. So a slow consumer slows the source down by itself.

## Setup

The project of [module 02](../02-runtime-and-tasks/basics.en.md) and crates: `cargo add futures tokio-stream async-stream`. The `Stream` trait is not in the standard library yet, `futures` defines it.

## Reading a stream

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

Walkthrough:

- `for` does not work with a stream; `while let Some(x) = stream.next().await` replaces it.
- `StreamExt` adds `next`, `map`, `filter`, `fold` and the other methods.
- `filter` expects a future from the closure, not a `bool`. `future::ready` wraps a ready answer.

## A stream from a channel

```rust
use futures::StreamExt;
use std::time::Duration;
use tokio::sync::mpsc;
use tokio_stream::wrappers::ReceiverStream;

fn orders() -> impl futures::Stream<Item = u32> {
    let (tx, rx) = mpsc::channel(4);
    tokio::spawn(async move {
        for id in 1.. {
            if tx.send(id).await.is_err() {
                println!("reader is gone, stopped at {id}");
                break;
            }
            tokio::time::sleep(Duration::from_millis(5)).await;
        }
    });
    ReceiverStream::new(rx)
}

#[tokio::main]
async fn main() {
    let first: Vec<u32> = orders().take(3).collect().await;
    println!("{first:?}");
    tokio::time::sleep(Duration::from_millis(50)).await;
}
```

```text
[1, 2, 3]
reader is gone, stopped at 4
```

Walkthrough:

- `ReceiverStream` turns a [channel receiver](../03-channels-and-sync/basics.en.md) into a stream.
- `take(3)` ended, the stream was dropped together with the receiver, and the sender learnt of it from the `send` error. An endless source stopped by itself.

## A stream from pages

The `stream!` macro lets you write a source as an ordinary loop and give values out with the word `yield`:

```rust
use futures::{Stream, StreamExt};

async fn load_page(page: u32) -> Vec<String> {
    println!("loading page {page}");
    if page > 3 {
        return Vec::new();
    }
    (1..=2).map(|n| format!("tea-{page}{n}")).collect()
}

fn catalog() -> impl Stream<Item = String> {
    async_stream::stream! {
        for page in 1.. {
            let teas = load_page(page).await;
            if teas.is_empty() {
                break;
            }
            for tea in teas {
                yield tea;
            }
        }
    }
}

#[tokio::main]
async fn main() {
    let teas: Vec<String> = catalog().take(3).collect().await;
    println!("{teas:?}");
}
```

```text
loading page 1
loading page 2
["tea-11", "tea-12", "tea-21"]
```

Only two pages were loaded although there are three: three names were needed, and nobody polled the stream further. The consumer does not see that there are pages inside.

## When to use

| Criterion | `Stream` | a loop with `recv` | a `Vec` from an `async fn` |
|---|---|---|---|
| the first result | at once | at once | when everything is ready |
| memory | one item | a queue | everything |
| adapters | yes | no | of the iterator |
| simplicity | medium | high | high |

Counterparts: [`IAsyncEnumerable` in C#](../../../csharp/modules/10-async-await/overview.en.md) and [asynchronous generators in Python](../../../python/modules/14-asyncio/overview.en.md).

## Try it yourself

<details>
<summary>Remove `.take(3)` in the channel example. What happens?</summary>


The program does not end: the stream is endless, and `collect` waits for the end.


</details>

<details>
<summary>Create `catalog()` and do not read it. Does the line `loading page 1` appear?</summary>


No: a stream is lazy, just like a future.


</details>

## Beginner mistakes

- ❌ `collect` on an endless stream → ✅ `take` or a loop.
- ❌ `next()` without `await` → ✅ it is a future and has to be awaited.
- ❌ `StreamExt` from both `futures` and `tokio_stream` → ✅ one of them: the methods have the same names, and the call is ambiguous.

## Summary

- A `Stream` is many values with waiting between them.
- It is read with a `while let` loop or adapters.
- The consumer sets the pace.
- `stream!` and `ReceiverStream` create a stream without a manual implementation.

**Next:** where bytes come from: sockets and reading in parts: [module 07](../07-networking-and-io/overview.en.md).

## Related materials

- [Channels and synchronization](../03-channels-and-sync/overview.en.md)
- [Timeouts and shutdown](../05-timeouts-and-shutdown/overview.en.md)
- [Closures and iterators (Rust)](../../../rust/modules/10-closures-and-iterators/overview.en.md)
- [asyncio (Python)](../../../python/modules/14-asyncio/overview.en.md)

## Sources

- [Tokio: streams](https://tokio.rs/tokio/tutorial/streams)
- [futures::StreamExt](https://docs.rs/futures/0.3/futures/stream/trait.StreamExt.html)
- [async-stream](https://docs.rs/async-stream/0.3/async_stream/)
