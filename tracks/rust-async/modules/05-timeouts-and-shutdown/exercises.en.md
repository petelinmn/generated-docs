---
title: "Exercises: 05 · Timeouts and shutdown"
lang: en
track: rust-async
kind: module
doc: exercises
slug: 05-timeouts-and-shutdown
part: 2
tags: [rust, tokio, timeouts, graceful-shutdown, cancellation]
versions: "Rust 1.101, Tokio 1.55, tokio-util 0.7"
status: draft
updated: 2026-12-31
---

# Exercises: 05 · Timeouts and shutdown

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A backup supplier

**Task:** ask the main supplier for a price; if there is no answer in 200 ms, ask the backup one.

<details>
<summary>Solution</summary>


```rust
let price = match timeout(Duration::from_millis(200), ask("main")).await {
    Ok(price) => price,
    Err(_) => ask("backup").await,
};
```

The backup needs a limit too: wrap the second call as well.


</details>

## 2. The queue on shutdown

**Task:** after the signal the handler must finish the orders already in the channel but take no new ones.

<details>
<summary>Hint</summary>


`Receiver::close` closes the channel but gives out what has been collected.


</details>

<details>
<summary>Solution</summary>


```rust
loop {
    tokio::select! {
        _ = stop.cancelled() => {
            orders.close();
            while let Some(id) = orders.recv().await {
                handle(id).await;
            }
            break;
        }
        Some(id) = orders.recv() => handle(id).await,
    }
}
```


</details>

## 3. Retries within a deadline

**Task:** repeat a request until an overall limit of one second ends.

<details>
<summary>Solution</summary>


```rust
let result = timeout(Duration::from_secs(1), async {
    loop {
        match ask("main").await {
            Ok(price) => break price,
            Err(_) => sleep(Duration::from_millis(100)).await,
        }
    }
})
.await;
```

The limit is around the whole loop, so there is no need to count attempts.


</details>
