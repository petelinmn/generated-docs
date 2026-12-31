---
title: "Exercises: 03 · Channels and synchronization"
lang: en
track: rust-async
kind: module
doc: exercises
slug: 03-channels-and-sync
part: 1
tags: [rust, tokio, channels, mutex, backpressure]
versions: "Rust 1.101, Tokio 1.55"
status: draft
updated: 2026-12-31
---

# Exercises: 03 · Channels and synchronization

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A "count" command

**Task:** add to the actor a command returning the stock.

<details>
<summary>Solution</summary>


```rust
Command::Count { tea, reply } => {
    let _ = reply.send(stock.get(&tea).copied().unwrap_or(0));
}
```

Replace the single-pattern `while let` with `while let Some(command)` and `match`.


</details>

## 2. Several handlers

**Task:** drain an `mpsc` queue with three handlers.

<details>
<summary>Hint</summary>


There is one receiver.


</details>

<details>
<summary>Solution</summary>


One dispatcher reads the `mpsc` and runs work in a `JoinSet` with a semaphore of three permits. Another option is `Arc<tokio::sync::Mutex<Receiver<_>>>`, taking the lock only for `recv`.


</details>

## 3. Settings on the fly

**Task:** hand the current markup to tasks.

<details>
<summary>Solution</summary>


```rust
let (tx, rx) = tokio::sync::watch::channel(10);
// in a task: let markup = *rx.borrow();
tx.send(15)?;
```

The value is copied at once, no reference is held across an `await`.


</details>
