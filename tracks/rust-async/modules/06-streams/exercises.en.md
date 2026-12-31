---
title: "Exercises: 06 · Streams"
lang: en
track: rust-async
kind: module
doc: exercises
slug: 06-streams
part: 2
tags: [rust, tokio, streams, concurrency-limits, backpressure]
versions: "Rust 1.101, Tokio 1.55, futures 0.3"
status: draft
updated: 2026-12-31
---

# Exercises: 06 · Streams

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Five big orders

**Task:** a stream gives pairs "number, sum". Collect five orders above 1000 without reading more than needed.

<details>
<summary>Solution</summary>


```rust
let big: Vec<(u32, u32)> = orders()
    .filter(|(_, sum)| futures::future::ready(*sum > 1000))
    .take(5)
    .collect()
    .await;
```

`take` after `filter` stops reading as soon as five are collected.


</details>

## 2. Checking addresses with a limit

**Task:** check 100 addresses, at most eight at once, each no longer than two seconds; return the unreachable ones.

<details>
<summary>Hint</summary>


Put the time limit inside the future.


</details>

<details>
<summary>Solution</summary>


```rust
let down: Vec<String> = stream::iter(urls)
    .map(|url| async move {
        let ok = matches!(timeout(Duration::from_secs(2), ping(&url)).await, Ok(Ok(())));
        (!ok).then_some(url)
    })
    .buffer_unordered(8)
    .filter_map(futures::future::ready)
    .collect()
    .await;
```


</details>

## 3. Stopping a stream by a signal

**Task:** process a stream until a [token](../05-timeouts-and-shutdown/overview.en.md) is cancelled.

<details>
<summary>Solution</summary>


```rust
let mut orders = Box::pin(orders().take_until(stop.cancelled_owned()));
while let Some(id) = orders.next().await {
    handle(id).await;
}
```

`take_until` ends the stream when the future is ready; a started `handle` runs to the end.


</details>
