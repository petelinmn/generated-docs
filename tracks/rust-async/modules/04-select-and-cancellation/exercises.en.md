---
title: "Exercises: 04 · select! and cancellation"
lang: en
track: rust-async
kind: module
doc: exercises
slug: 04-select-and-cancellation
part: 1
tags: [rust, tokio, select, cancellation, cancellation-safety]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Exercises: 04 · select! and cancellation

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. The fastest of three

**Task:** ask three suppliers for a price, return the first **successful** answer and skip errors.

<details>
<summary>Hint</summary>


A branch with the pattern `Ok(price) = …` is disabled if the pattern does not match.


</details>

<details>
<summary>Solution</summary>


```rust
let price = tokio::select! {
    Ok(price) = ask("a") => Some(price),
    Ok(price) = ask("b") => Some(price),
    Ok(price) = ask("c") => Some(price),
    else => None,
};
```

`else` runs when all three failed.


</details>

## 2. An idle timer

**Task:** finish the handler if there were no orders for 30 seconds.

<details>
<summary>Solution</summary>


```rust
loop {
    tokio::select! {
        order = orders.recv() => match order {
            Some(id) => handle(id).await,
            None => break,
        },
        _ = sleep(Duration::from_secs(30)) => break,
    }
}
```

`sleep` is created anew on each step, so the countdown starts from the last order.


</details>

## 3. Find the loss

**Task:** a `select!` branch holds `file.write_all(&buffer)`, next to it is a stop signal. What can break and how to fix it?

<details>
<summary>Solution</summary>


On stopping, the write is cut in the middle and part of the data stays in the file. The write is moved to a separate task that gets data through a channel, and on stopping it is awaited.


</details>
