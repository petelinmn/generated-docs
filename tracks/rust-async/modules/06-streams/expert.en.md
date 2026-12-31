---
title: "06 · Streams: expert"
lang: en
track: rust-async
kind: module
doc: expert
slug: 06-streams
part: 2
tags: [rust, tokio, streams, concurrency-limits, backpressure]
versions: "Rust 1.101, Tokio 1.55, futures 0.3"
status: draft
updated: 2026-12-31
---

# 06 · Streams: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## Inside

A `Stream` resembles a `Future`, but `poll_next` returns `Poll<Option<T>>`:

```rust
use futures::{Stream, StreamExt};
use std::pin::Pin;
use std::task::{Context, Poll};

struct Countdown(u32);

impl Stream for Countdown {
    type Item = u32;

    fn poll_next(mut self: Pin<&mut Self>, _cx: &mut Context<'_>) -> Poll<Option<u32>> {
        if self.0 == 0 {
            return Poll::Ready(None);
        }
        self.0 -= 1;
        Poll::Ready(Some(self.0 + 1))
    }

    fn size_hint(&self) -> (usize, Option<usize>) {
        (self.0 as usize, Some(self.0 as usize))
    }
}

#[tokio::main]
async fn main() {
    println!("{:?}", Countdown(3).collect::<Vec<_>>().await);
}
```

```text
[3, 2, 1]
```

| Result | Meaning |
|---|---|
| `Pending` | no value yet, the stream will wake the task |
| `Ready(Some(x))` | the next item |
| `Ready(None)` | the end; do not poll further unless the stream is `fuse`d |

`size_hint` lets `collect` allocate memory in advance.

## Pinning

`next()` needs `Unpin`, while a stream from `stream!` or an `async` block refers to itself and is not such:

```rust
use futures::{Stream, StreamExt};

fn teas() -> impl Stream<Item = u32> {
    async_stream::stream! {
        yield 1;
    }
}

#[tokio::main]
async fn main() {
    let mut teas = teas();
    println!("{:?}", teas.next().await);
}
```

```text
error[E0277]: `{async block@lib.rs:193:9}` cannot be unpinned
    --> src/main.rs:12:27
     |
  12 |     println!("{:?}", teas.next().await);
     |                           ^^^^ within `__Origin<'_, u32, {async block@lib.rs:193:9}>`, the trait `Unpin` is not implemented for `{async block@lib.rs:193:9}`
     |
     = note: consider using the `pin!` macro
             consider using `Box::pin` if you need to access the pinned value outside of the current scope
```

The cures are `tokio::pin!(teas)` on the stack or `Box::pin(teas)` on the heap. `collect` and `for_each` take the whole stream, and it need not be pinned for them. Details are in [module 10](../10-pin-and-self-references/overview.en.md).

## Adapter reference

| Adapter | Action |
|---|---|
| `then` | an asynchronous transformation one by one |
| `buffered`, `buffer_unordered` | the same in parallel, with order and without |
| `for_each_concurrent(n, f)` | processing without a result, with a limit |
| `ready_chunks(n)` | everything already ready, without waiting |
| `merge`, `select` | two streams into one as items become ready |
| `chain` | one after another |
| `throttle`, `timeout` (tokio-stream) | a pause between items, a limit on waiting for an item |
| `try_for_each`, `try_fold` | stopping on an error |

## Gotchas

- `for_each_concurrent(None, …)` has no limit.
- If long work is done between calls of `next()`, the futures inside `buffered` are not polled: their connections may time out. The processing is moved into the stream itself.
- `BroadcastStream` gives `Err(Lagged)` if the reader fell behind. The error must not be taken for the end.
- Dropping a stream cancels all operations started inside `buffered`.
- `size_hint` is a hint: correctness must not rely on it.

## Interview questions

<details>
<summary>How does a `Stream` differ from an `Iterator`?</summary>


It can return `Pending`: the next value has to be waited for.


</details>

<details>
<summary>How does `buffered` differ from `buffer_unordered`?</summary>


The former keeps the order, the latter gives results as they become ready.


</details>

<details>
<summary>Does `buffered` work on several cores?</summary>


No, everything is in one task.


</details>

<details>
<summary>Why does `next()` sometimes need `pin!`?</summary>


A stream may refer to itself and is then not `Unpin`.


</details>

<details>
<summary>How to stop at the first error?</summary>


`try_collect`, `try_for_each`.


</details>

<details>
<summary>How does a stream create backpressure?</summary>


The consumer asks for values; without polling the source stands still.


</details>

<details>
<summary>How to stop an endless stream?</summary>


Drop it or apply `take`, `take_until`.


</details>

<details>
<summary>What is `chunks_timeout` for?</summary>


To collect batches without delaying the last items.


</details>

<details>
<summary>Is `Stream` in the standard library?</summary>


Not in stable, the `futures` crate provides it.


</details>

<details>
<summary>What is dangerous about `for_each_concurrent(None, …)`?</summary>


The number of simultaneous operations is unlimited.


</details>

## Code review checklist

- Parallel processing has a limit.
- Item errors are not lost.
- Order is guaranteed where it matters.
- No long work between calls of `next()`.
- No `collect` on a stream without an end.

## Related materials

- [Channels and synchronization](../03-channels-and-sync/overview.en.md)
- [Timeouts and shutdown](../05-timeouts-and-shutdown/overview.en.md)
- [Closures and iterators (Rust)](../../../rust/modules/10-closures-and-iterators/overview.en.md)
- [asyncio (Python)](../../../python/modules/14-asyncio/overview.en.md)

## Sources

- [Stream](https://docs.rs/futures/0.3/futures/stream/trait.Stream.html)
- [tokio_stream::StreamExt](https://docs.rs/tokio-stream/0.1/tokio_stream/trait.StreamExt.html)
- [BroadcastStream](https://docs.rs/tokio-stream/0.1/tokio_stream/wrappers/struct.BroadcastStream.html)
