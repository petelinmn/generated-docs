---
title: "Exercises: 12 · Performance and delivery"
lang: en
track: rust-web
kind: module
doc: exercises
slug: 12-delivery
part: 3
tags: [rust, cargo, docker, load-testing, deployment, performance]
versions: "Rust 1.101, axum 0.8, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Exercises: 12 · Performance and delivery

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Your own profiles

**Task:** build your service with the profiles `dev`, `release` and `small`, write down the size and the build time. Which to choose for a release?

<details>
<summary>Solution</summary>


Usually `release`; `small` is justified if the image is often sent over a network and the extra build seconds do not matter. The decision is confirmed by your own numbers.


</details>

## 2. An open generator

**Task:** change the generator: requests leave at a rate of 2000 per second regardless of the responses.

<details>
<summary>Hint</summary>


`tokio::time::interval` and a `spawn` for every request; count the latency from the **planned** moment.


</details>

<details>
<summary>Solution</summary>


```rust
let mut tick = tokio::time::interval(Duration::from_micros(500));
tick.set_missed_tick_behavior(MissedTickBehavior::Burst);
let mut tasks = JoinSet::new();
for _ in 0..10_000 {
    let planned = tick.tick().await;
    let request = client.get(&url).send();
    tasks.spawn(async move {
        let ok = request.await.is_ok_and(|response| response.status().is_success());
        (ok, planned.elapsed())
    });
}
```

A Tokio timer has a precision of about a millisecond, so requests leave in small batches. For an exact rate take `wrk2` or `oha`.


</details>

## 3. Read the graph

**Task:** up to 8000 requests per second p99 = 20 ms, at 9000 it is 60 ms, at 10000 it is 900 ms. Which load to allow for one instance?

<details>
<summary>Solution</summary>


The knee is about 9000. With a margin of 60–70% it is roughly 5500–6000 requests per second, and beyond that instances are added.


</details>
