---
title: "Exercises: 08 · Async in traits and closures"
lang: en
track: rust-async
kind: module
doc: exercises
slug: 08-async-traits-and-closures
part: 2
tags: [rust, async-traits, async-closures, trait-objects, send]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Exercises: 08 · Async in traits and closures

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A supplier with a cache

**Task:** write `Cached<S>` that is itself a `Supplier` and remembers prices.

<details>
<summary>Solution</summary>


```rust
struct Cached<S> {
    inner: S,
    prices: tokio::sync::Mutex<HashMap<String, Option<u32>>>,
}

impl<S: Supplier> Supplier for Cached<S> {
    async fn price(&self, tea: &str) -> Option<u32> {
        let mut prices = self.prices.lock().await;
        if let Some(price) = prices.get(tea) {
            return *price;
        }
        let price = self.inner.price(tea).await;
        prices.insert(tea.to_string(), price);
        price
    }
}
```

The Tokio mutex is held during the request: a second customer waits instead of asking the same.


</details>

## 2. Measuring time

**Task:** write a function `timed` that runs an asynchronous action and returns the result and the duration.

<details>
<summary>Hint</summary>


The action is called once.


</details>

<details>
<summary>Solution</summary>


```rust
async fn timed<T>(action: impl AsyncFnOnce() -> T) -> (T, Duration) {
    let start = Instant::now();
    let result = action().await;
    (result, start.elapsed())
}

let (price, spent) = timed(async || supplier.price("sencha").await).await;
```


</details>

## 3. A category tree

**Task:** count asynchronously the products in a category and all nested ones.

<details>
<summary>Solution</summary>


```rust
async fn count(category: u32) -> u32 {
    let mut total = products_in(category).await;
    for child in children_of(category).await {
        total += Box::pin(count(child)).await;
    }
    total
}
```


</details>
